using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class IdleState : StateMachineBehaviour
{
    float timer;
    public float idleTimeMin = 2f;
    public float idleTimeMax = 5f;
    Transform target;
    NavMeshAgent agent;

    public float detectionRadius = 20f;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        agent = animator.GetComponent<NavMeshAgent>();
        timer = Random.Range(idleTimeMin, idleTimeMax);
        agent.isStopped = true; // đứng yên
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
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

        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            int nextAction = Random.Range(0, 3);

            switch (nextAction)
            {
                case 1:
                    animator.SetBool("Walk", true);
                    break;
                case 2:
                    animator.SetBool("Eat", true);
                    break;
                default:
                    timer = Random.Range(idleTimeMin, idleTimeMax);
                    break;
            }
        }
    }
}
