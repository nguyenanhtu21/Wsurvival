using UnityEngine;

public class HerbivoreEatState : StateMachineBehaviour
{
    float timer;
    public float eatDuration = 4f;
    Transform threat;
    public float detectionRadius = 20f;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        timer = 0;
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        timer += Time.deltaTime;
        threat = Threat.FindClosestThreat(animator.transform.position, Threat.listThreatTag, Mathf.Infinity);
        if (threat != null)
        {
            float distance = Vector3.Distance(animator.transform.position, threat.position);
            if (distance <= detectionRadius)
            {
                animator.SetBool("RunAway", true);
                return;
            }
        }

        if (timer >= eatDuration)
        {
            animator.SetBool("Eat", false);
        }
    }
}
