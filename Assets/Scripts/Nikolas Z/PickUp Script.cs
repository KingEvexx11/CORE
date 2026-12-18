using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


[RequireComponent(typeof(LineRenderer))]

public class PickUpScript : MonoBehaviour
{

    [Header("Object Reference/Radius")]
    [Tooltip("The main object (Most likely the player character) that piviots the grabbed object")]
    public Transform anchorPoint;
    [Tooltip("The maximum range where the grabbed object can be away from the anchor point")]
    public float maxRadius;


    [Header("Following speed/Drag")]
    [Range(1f, 15f)]
    public float followSpeed;

    public float heldLinearDamping;
    


    [Header("Colors")]
    public Color normalLineColor;
    public Color maxStretchLineColor;



    [Header("Layer(s)")]
    [Tooltip("The specified layers that can be grabbed/interacted with")]
    public LayerMask targetLayer;
    private Camera mainCamera;
   private Rigidbody2D grabbedRb;
    private Vector2 graboffset;

    private float originalLinearDamping;
    private float originalMass;
    private float originalGravityScale;

    private LayerMask originalExlcudeLayers;

    private LineRenderer lineRenderer;

    private float heldMass = 0.5f;



    private Rigidbody2D pendingRestoreRb;
    private LayerMask pendingOgExcludeLayers;
    private ContactFilter2D playerContactFilter;




    private void Awake()
    {
        mainCamera = Camera.main;


        if(!TryGetComponent(out lineRenderer))
        {
            lineRenderer = gameObject.AddComponent<LineRenderer>();
        }

        lineRenderer.positionCount = 2;
        lineRenderer.useWorldSpace = true;
        lineRenderer.enabled = false;

        playerContactFilter = new ContactFilter2D();
        playerContactFilter.SetLayerMask(LayerMask.GetMask("Player"));
        playerContactFilter.useTriggers = false;


    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
   

    // Update is called once per frame
    void Update()
    {

        if (Mouse.current == null) return;



        if (Mouse.current.leftButton.wasPressedThisFrame)
            tryGrabObject();

        else if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            ReleaseObj();
        }


        
    }


     void FixedUpdate()
    {
       if (grabbedRb != null)
        {
            MoveGrabbedObject();
        }


        CheckPendingLayerRestore();
    }


    private void LateUpdate()
    {
        updateVisualLine();
    }


    //Excludes a specified layer so that colliders do not affect the anchor object when grabbed (Mainly made for the player)
    public void ExcludeLayer(string layerName)
    {
        int layerIndex = LayerMask.NameToLayer(layerName);
        if (layerIndex == -1)
            return;

        originalExlcudeLayers = grabbedRb.excludeLayers;


        grabbedRb.excludeLayers |= (1 << layerIndex); 
    }

    //Restores the excluded layer when the grabbed object is release so that the anchor object (Player) can interacted with the released object
    //public void RestoreLayers()
    //{
    //    if (grabbedRb == null) return;
    //    grabbedRb.excludeLayers = originalExlcudeLayers;
    //}

    private void CheckPendingLayerRestore()
    {
        if (pendingRestoreRb == null) return;

        List<Collider2D> attachedColliders = new List<Collider2D>();
        pendingRestoreRb.GetAttachedColliders(attachedColliders);


        bool stillOverlappingPlayer = false;
        List<Collider2D> overlapResults = new List<Collider2D>();

        foreach (Collider2D col in attachedColliders)
        {
            if (col.Overlap(playerContactFilter, overlapResults) > 0)
            {
                stillOverlappingPlayer = true;
                break;
            }
        }
        if (!stillOverlappingPlayer)
        {
            pendingRestoreRb.excludeLayers = pendingOgExcludeLayers;
            pendingRestoreRb = null;
        }


    }




    // Checks to see if the object can be grabbed
    // PreCondition: Object must have the same target layer(s)
    private void tryGrabObject()
    {
        Vector2 MouseWorldPos = GetMouseWorldPosition();

        if (anchorPoint != null && Vector2.Distance(anchorPoint.position, MouseWorldPos) > maxRadius)
        {
            return;
        }

        Collider2D hitCollider = Physics2D.OverlapPoint(MouseWorldPos, targetLayer);


        // "Is the object grabbable?"
        if(hitCollider != null && hitCollider.attachedRigidbody != null)
        {
            if(pendingRestoreRb != null && hitCollider.attachedRigidbody != null)
            {
                grabbedRb = pendingRestoreRb;
                originalExlcudeLayers = pendingOgExcludeLayers;
                pendingRestoreRb = null;
            }
            else
            {
                if(pendingRestoreRb != null)
                {
                    pendingRestoreRb.excludeLayers = pendingOgExcludeLayers;
                    pendingRestoreRb = null;
                }

                grabbedRb = hitCollider.attachedRigidbody;
                ExcludeLayer("Player");

            }

           




            graboffset = grabbedRb.position - MouseWorldPos;

            originalLinearDamping = grabbedRb.linearDamping;
            originalGravityScale = grabbedRb.gravityScale;
            originalMass = grabbedRb.mass;

            grabbedRb.linearDamping = heldLinearDamping;

            ////Does not change the mass on a specified layer
            ////Precondition: LayerMask.NameToLayer() != null
            if(grabbedRb.gameObject.layer != LayerMask.NameToLayer("Interactable Hinge"))
            {
                grabbedRb.mass = heldMass;
            }

            grabbedRb.gravityScale = 0f;
            grabbedRb.linearVelocity = Vector2.zero;
            
        }




        if (anchorPoint != null && grabbedRb != null)
        {
            lineRenderer.enabled = true;
            updateVisualLine();
        }

    }


    // Allows for the player to move the object freely when grabbed
    private void MoveGrabbedObject()
    {
        Vector2 MouseWorldPos = GetMouseWorldPosition();
        Vector2 targetPosition = MouseWorldPos + graboffset;


        if(anchorPoint != null)
        {
            Vector2 anchorPos = anchorPoint.position;
            Vector2 offsetFromAnchor = targetPosition - anchorPos;

            offsetFromAnchor = Vector2.ClampMagnitude(offsetFromAnchor, maxRadius);
            targetPosition = anchorPos + offsetFromAnchor;
        }

        Vector2 smoothedPosition = Vector2.Lerp(
            grabbedRb.position,
            targetPosition,
            followSpeed * Time.fixedDeltaTime
        );



        grabbedRb.MovePosition(smoothedPosition);
    }

    // Draws a visual line that connects to the player and the grabbed object 
    private void updateVisualLine()
    {
        if (lineRenderer == null) return;


        if(grabbedRb == null || anchorPoint == null)
        {
            lineRenderer.enabled = false;
            return;
        }


        lineRenderer.enabled = true;

        Vector3 startPos = anchorPoint.position;
        Vector3 endPos = grabbedRb.transform.position;
        startPos.z = 0f;
        endPos.z = 0f;
            

        lineRenderer.SetPosition(0, startPos);
        lineRenderer.SetPosition(1, endPos);





        float stretchRaito = maxRadius > 0f
            ? Vector2.Distance(anchorPoint.position, grabbedRb.position) / maxRadius
            : 0f;

        Color currentColor = Color.Lerp(normalLineColor, maxStretchLineColor, stretchRaito);
        lineRenderer.startColor = currentColor;
        lineRenderer.endColor = currentColor;



    }


    // Releases the grabbed object from the player
    private void ReleaseObj()
    {
        if (grabbedRb != null)
        {
            grabbedRb.linearDamping = originalLinearDamping;
            grabbedRb.gravityScale = originalGravityScale;
            grabbedRb.mass = originalMass;

            pendingRestoreRb = grabbedRb;
            pendingOgExcludeLayers = originalExlcudeLayers;


            grabbedRb = null;
        }


        lineRenderer.enabled = false;
    }



    // Gets the mouse's Position within the game, to check and see if the mouse is hovering over a grabbable object
    private Vector2 GetMouseWorldPosition()
    {
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();

        Vector3 screenPoswithDepth = new Vector3(mouseScreenPos.x, mouseScreenPos.y, -mainCamera.transform.position.z);
        return mainCamera.ScreenToWorldPoint(screenPoswithDepth);
    }



    private void OnDrawGizmosSelected()
    {
        
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(anchorPoint.position, maxRadius);
    }

}
