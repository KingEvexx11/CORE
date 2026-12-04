using System.Collections;
using UnityEngine;

public class RandomIdle2d : MonoBehaviour
{

    [SerializeField] private Animator animator;
    [SerializeField] private string idleName;
    [SerializeField] private string TriggerName;
    [SerializeField] private float minDelay;
    [SerializeField] private float maxDelay;

    private Coroutine idleRoutine;





    private void Update()
    {
        bool isInbaseIdle = animator.GetCurrentAnimatorStateInfo(0).IsName(idleName)
            && !animator.IsInTransition(0);

        if(isInbaseIdle && idleRoutine == null)
        {
            idleRoutine = StartCoroutine(RandomIdleRoutine());
        }
        else if (!isInbaseIdle && idleRoutine != null)
        {
            StopCoroutine(idleRoutine);
            idleRoutine = null;
            animator.ResetTrigger(TriggerName);
        }
    }



    private IEnumerator RandomIdleRoutine()
    {
        while (true)
        {
            float waitTime = Random.Range(minDelay, maxDelay);
            yield return new WaitForSeconds(waitTime);

            //animator.ResetTrigger(TriggerName);
            animator.SetTrigger(TriggerName);
            


        }
    }

    







}
