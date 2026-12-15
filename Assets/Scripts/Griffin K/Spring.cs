using UnityEngine;

public class AnimationTrigger : MonoBehaviour
{
    public Animator targetAnimator;
    public string triggerName = "Activate";

    // Use OnTriggerEnter2D(Collider2D other) if making a 2D game
    private void OnTriggerEnter(Collider other)
    {
        // Make sure your player GameObject has the "Player" tag
        if (other.CompareTag("Player"))
        {
            targetAnimator.SetTrigger(triggerName);
        }
    }
}