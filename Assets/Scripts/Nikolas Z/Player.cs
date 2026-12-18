using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(PlayerInput))]
public class PlayerScript : MonoBehaviour
{


    [Header("Player Settings")]

    [Tooltip("The max speed a player can move by itself")]
    [SerializeField] private float _topSpeed;

    [Tooltip("How fast the player accelerates to top Speed")]
    [SerializeField] private float _accel;
    [Tooltip("Dictates how high the player can jump (0 means that the player cannot jump)")]
    [SerializeField] private float _jumpHeight;

    [Header("Box raycast settings")]
    [Tooltip("The raycast box offset from the player (Commonly placed at the bottom of the player)")]
    [SerializeField] private Vector2 _boxOffset;
    [Tooltip("The size of the raycast box that can be tweaked to the player's size")]
    [SerializeField] private Vector2 _boxSize;
    [Tooltip("The layer(s) that the player can walk on")]
    [SerializeField] private LayerMask _boxLayer;

    [Header("Alignment Settings/References")]
    [Tooltip("How fast the player rotates when transitioning to a slope")]
    [SerializeField] private float rotationSpeed;

    [Tooltip("The Player's target Sprite to be used for aligning with the ground")]
    [SerializeField] private Transform spriteTransform;

    


    private Rigidbody2D _rb;
    private SpriteRenderer sprt;
    private Animator anim;

    private float _movement;


    private float accelOnSlope;
    private float ogAccel;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sprt = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        accelOnSlope = _accel * 2;
        ogAccel = _accel;
    }






    // Update is called once per frame
    private void Update()
    {

        RaycastHit2D hit = Physics2D.BoxCast(transform.position + (Vector3)_boxOffset, _boxSize, 0, Vector2.zero, 0, _boxLayer);
        float worldZ = Mathf.DeltaAngle(0f, transform.eulerAngles.z);
       

        if(Mathf.Abs(worldZ) > 25f)
        {
            _accel = accelOnSlope;
        }
        else
        {
            _accel = ogAccel;
        }

        _rb.AddForceX(_movement * _accel * Time.deltaTime);
        _rb.linearVelocityX = Mathf.Clamp(_rb.linearVelocityX, -_topSpeed, _topSpeed);
        anim.SetFloat("Speed", Mathf.Abs(_movement) / 10);


        if (IsGrounded() == true && hit.collider != null && !IsLayerExcluded(hit.collider))
        {

            // Rotates the player on the Z-axis to match with the floor (Z = Z axis value of the floor)
            float targetAngle = Mathf.Atan2(hit.normal.y, hit.normal.x) * Mathf.Rad2Deg - 90f;

            Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetAngle);
            spriteTransform.rotation = Quaternion.Lerp(spriteTransform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
        else
        {
            // Reset back to original orientation if the floor is flat or while in the air (Z = 0)
            Quaternion flatRotation = Quaternion.Euler(0f, 0f, 0f);
            spriteTransform.rotation = Quaternion.Lerp(spriteTransform.rotation, flatRotation, rotationSpeed * Time.deltaTime);
        }

        if (IsGrounded())
        {
            anim.SetBool("IsGrounded", true);
        }
        else
        {
            anim.SetBool("IsGrounded", false);
        }

    }


    private bool IsLayerExcluded(Collider2D col)
    {
        int myLayerMask = 1 << gameObject.layer;



        if ((col.excludeLayers & myLayerMask) != 0)
            return true;

        if (col.attachedRigidbody != null && (col.attachedRigidbody.excludeLayers & myLayerMask) != 0)
            return true;


        return false;

    }










    public void Move(InputAction.CallbackContext ctx)
    {
        _movement = ctx.ReadValue<Vector2>().x;

        if (_movement < 0)
            sprt.flipX = true;
        else if (_movement > 0)
            sprt.flipX = false;
    }

    public void Jump(InputAction.CallbackContext ctx)
    {

        if (ctx.canceled || !IsGrounded())
            return;

        _rb.linearVelocityY = _jumpHeight;
        anim.SetTrigger("Jump");


    }


   

    private bool IsGrounded()
    {
        RaycastHit2D hit = Physics2D.BoxCast(transform.position + (Vector3)_boxOffset, _boxSize, 0, Vector2.zero, 0, _boxLayer);

        return hit;
    }




    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position + (Vector3)_boxOffset, _boxSize);
    }
}