using Unity.VisualScripting;
using UnityEngine;

public class BouncePlatform : MonoBehaviour
{
    [Header("Force")]
    [Tooltip("Amount of force that is outputed to the touched object (Higher the force, the more high up the object goes)")]
    public float bounceForce;

    [SerializeField] private ParticleSystem effect;


    [Header("Box raycast settings")]
    [Tooltip("The raycast box offset from the player (Commonly placed at the bottom of the player)")]
    [SerializeField] private Vector2 _boxOffset;
    [Tooltip("The size of the raycast box that can be tweaked to the player's size")]
    [SerializeField] private Vector2 _boxSize;
    [Tooltip("The layer(s) that the player can walk on")]
    [SerializeField] private LayerMask _boxLayer;




    private Animator anim;

    private void Awake()
    {
        anim = GetComponentInParent<Animator>();
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        Rigidbody2D parentRb = GetComponentInParent<Rigidbody2D>();
        Rigidbody2D otherRb = collision.gameObject.GetComponent<Rigidbody2D>();


        if (otherRb != null && otherRb.gravityScale != 0 && parentRb.gravityScale != 0 && otherRb.bodyType != RigidbodyType2D.Static && IsGrounded() == true)
        {
            otherRb.linearVelocity = new Vector2(otherRb.linearVelocity.x, 0f);


            otherRb.AddForce(Vector2.up * bounceForce, ForceMode2D.Impulse);
            effect.Play();
            anim.SetTrigger("Trigger");
        }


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
