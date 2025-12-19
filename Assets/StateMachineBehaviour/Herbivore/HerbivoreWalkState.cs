using UnityEngine;
using UnityEngine.AI;

public class HerbivoreWalkState : StateMachineBehaviour
{
    float timer;
    public float walkDuration = 5f;
    public float wanderRadius = 10f;
    public float walkSpeed = 3f;
    public float detectionRadius = 20f;

    NavMeshAgent agent;
    Transform threat;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        agent = animator.GetComponent<NavMeshAgent>();

        agent.isStopped = false;
        agent.speed = walkSpeed;
        timer = 0;

        // Chọn điểm ngẫu nhiên
        Vector3 newPos = RandomNavSphere(animator.transform.position, wanderRadius, -1);
        agent.SetDestination(newPos);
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

        if (timer >= walkDuration)
        {
            int next = Random.Range(0, 2);
            if (next == 1)
                animator.SetBool("Eat", true);
            else
                animator.SetBool("Walk", false);

            timer = 0;
        }

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            Vector3 newPos = RandomNavSphere(animator.transform.position, wanderRadius, -1);
            agent.SetDestination(newPos);
        }
    }

    public static Vector3 RandomNavSphere(Vector3 origin, float dist, int layermask)
    {
        Vector3 randDirection = Random.insideUnitSphere * dist;
        randDirection += origin;
        NavMesh.SamplePosition(randDirection, out NavMeshHit navHit, dist, layermask);
        return navHit.position;
    }
}
