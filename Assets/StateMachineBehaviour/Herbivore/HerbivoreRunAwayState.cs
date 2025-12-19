using UnityEngine;
using UnityEngine.AI;

public class HerbivoreRunAwayState : StateMachineBehaviour
{
    Transform threat;
    NavMeshAgent agent;

    public float runSpeed = 8f;
    public float fleeRadius = 15f;
    public float distanceStopRun = 15f;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        agent = animator.GetComponent<NavMeshAgent>();
        agent.isStopped = false;
        agent.speed = runSpeed;

        threat = Threat.FindClosestThreat(animator.transform.position, Threat.listThreatTag, Mathf.Infinity);
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        threat = Threat.FindClosestThreat(animator.transform.position, Threat.listThreatTag, Mathf.Infinity);

        if (threat == null)
        {
            animator.SetBool("RunAway", false);
            return;
        }

        float distance = Vector3.Distance(animator.transform.position, threat.position);

        if (distance > distanceStopRun)
        {
            animator.SetBool("RunAway", false);
            return;
        }

        Vector3 dirAway = (animator.transform.position - threat.position).normalized;
        Vector3 runPos = animator.transform.position + dirAway * fleeRadius;

        if (NavMesh.SamplePosition(runPos, out NavMeshHit hit, fleeRadius, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }

    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (agent != null)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }
        animator.SetBool("RunAway", false); // 🔧 Đảm bảo animation tắt
    }
}
