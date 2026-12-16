using UnityEngine;

public class AnimationTrigger : MonoBehaviour
{
    public Animator targetAnimator;
    public string triggerName = "Activate";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            targetAnimator.SetTrigger(triggerName);
        }
    }
}