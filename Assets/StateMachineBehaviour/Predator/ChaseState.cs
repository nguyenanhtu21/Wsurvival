using UnityEngine;
using UnityEngine.AI;

public class ChaseState : StateMachineBehaviour
{
    Transform target;
    NavMeshAgent agent;
    Enemy selfEnemy;

    [Header("Chase Settings")]
    public float chaseSpeed = 8f;
    public float detectionRadius = 20f;
    public float stopChaseDistance = 25f;
    public float attackRange = 2.5f;
    public float maxChaseTime = 8f;

    private float chaseTimer;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        agent = animator.GetComponent<NavMeshAgent>();
        selfEnemy = animator.GetComponent<Enemy>();
        agent.isStopped = false;
        agent.speed = chaseSpeed;

        target = Target.FindClosestTarget(animator.transform.position, Target.listTargetTag, Mathf.Infinity);

        chaseTimer = 0f; // reset thời gian đuổi

        if (target == null)
        {
            animator.SetBool("Run", false);
        }
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        chaseTimer += Time.deltaTime;

        if (chaseTimer > maxChaseTime)
        {
            animator.SetBool("Run", false);
            return;
        }

        target = Target.FindClosestTarget(animator.transform.position, Target.listTargetTag, detectionRadius);

        if (target == null)
        {
            animator.SetBool("Run", false);
            return;
        }

        agent.isStopped = false;
        agent.SetDestination(target.position);
        animator.transform.LookAt(target);

        float distToTarget = Vector3.Distance(target.position, animator.transform.position);

        if (distToTarget > stopChaseDistance)
        {
            animator.SetBool("Run", false);
            return;
        }

        // Nếu target chết
        Enemy animal = target.GetComponent<Enemy>();
        if (animal && animal.isDead)
        {
            animator.SetBool("Run", false);
            agent.isStopped = true;
            return;
        }

        // Trong tầm tấn công
        if (distToTarget <= attackRange)
        {
            animator.SetBool("Run", false);
            animator.SetBool("Attack", true);
            agent.isStopped = true;
        }
    }

    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (agent != null)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }

        animator.SetBool("Run", false);
    }
}
