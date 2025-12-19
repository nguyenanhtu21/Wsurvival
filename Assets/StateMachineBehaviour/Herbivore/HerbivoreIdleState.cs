using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class HerbivoreIdleState : StateMachineBehaviour
{
    float timer;
    public float idleTimeMin = 2f;
    public float idleTimeMax = 5f;
    Transform threat;
    NavMeshAgent agent;

    public float detectionRadius = 15f;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        agent = animator.GetComponent<NavMeshAgent>();
        timer = Random.Range(idleTimeMin, idleTimeMax);
        agent.isStopped = true; // đứng yên
        threat = Threat.FindClosestThreat(animator.transform.position, Threat.listThreatTag, Mathf.Infinity);
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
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
