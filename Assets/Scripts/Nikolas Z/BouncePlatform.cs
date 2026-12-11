using Unity.VisualScripting;
using UnityEngine;

public class BouncePlatform : MonoBehaviour
{
    [Header("Force")]
    [Tooltip("Amount of force that is outputed to the touched object (Higher the force, the more high up the object goes)")]
    public float bounceForce;

    [SerializeField] private ParticleSystem effect;

    private Animator anim;

    private void Awake()
    {
        anim = GetComponentInParent<Animator>();
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        Rigidbody2D parentRb = GetComponentInParent<Rigidbody2D>();
        Rigidbody2D otherRb = collision.gameObject.GetComponent<Rigidbody2D>();


        if (otherRb != null && otherRb.gravityScale != 0 && parentRb.gravityScale != 0 && otherRb.bodyType != RigidbodyType2D.Static)
        {
            otherRb.linearVelocity = new Vector2(otherRb.linearVelocity.x, 0f);


            otherRb.AddForce(Vector2.up * bounceForce, ForceMode2D.Impulse);
            effect.Play();
            anim.SetTrigger("Trigger");
        }


    }


    
}
