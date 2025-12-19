using System;
using UnityEngine;
using UnityEngine.AI;

public class AttackState : StateMachineBehaviour
{
    Transform target;
    NavMeshAgent agent;
    public float detectionRadius = 20f;
    Enemy selfEnemy;

    public float stopAttackDistance = 2.5f;
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        agent = animator.GetComponent<NavMeshAgent>();
        selfEnemy = animator.GetComponent<Enemy>();
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        target = Target.FindClosestTarget(animator.transform.position, Target.listTargetTag, Mathf.Infinity);
        LookAtTarget();
        float distance = Vector3.Distance(animator.transform.position, target.position);
        if (distance > stopAttackDistance)
        {
            animator.SetBool("Attack", false);
        }

        if (target.GetComponent<Enemy>())
        {
            bool isDead = target.GetComponent<Enemy>().isDead;
            if (isDead)
            {
                animator.SetBool("Attack", false);
            }
        }
    }

    private void LookAtTarget()
    {
        Vector3 direction = target.position - agent.transform.position;
        agent.transform.rotation = Quaternion.LookRotation(direction);
        var yRotation = agent.transform.eulerAngles.y;
        agent.transform.rotation = Quaternion.Euler(0, yRotation, 0);
    }
}
