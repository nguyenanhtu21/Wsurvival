using UnityEngine;

public class EatState : StateMachineBehaviour
{
    float timer;
    public float eatDuration = 4f;
    Transform target;
    Enemy selfEnemy;
    public float detectionRadius = 20f;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        timer = 0;
        selfEnemy = animator.GetComponent<Enemy>();
        selfEnemy.PlayEatSound();
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        timer += Time.deltaTime;
        target = Target.FindClosestTarget(animator.transform.position, Target.listTargetTag, Mathf.Infinity);
        if (target != null)
        {
            float distance = Vector3.Distance(animator.transform.position, target.position);
            if (distance <= detectionRadius)
            {
                animator.SetBool("Run", true);
                return;
            }
        }

        if (timer >= eatDuration)
        {
            animator.SetBool("Eat", false);
        }
    }
}
