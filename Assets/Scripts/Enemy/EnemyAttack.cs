using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public float damage = 10f;
    public float attackRadius = 1.5f;
    public Transform attackPoint;
    public LayerMask targetLayer;

    private Enemy selfAnimal;

    private void Awake()
    {
        selfAnimal = GetComponent<Enemy>();
    }

    public void Attack()
    {
        if (selfAnimal != null && selfAnimal.isDead) return;
        selfAnimal.PlayAttackSound();

        Collider[] hits = Physics.OverlapSphere(attackPoint.position, attackRadius, targetLayer);

        foreach (Collider hit in hits)
        {
            Enemy target = hit.GetComponent<Enemy>();

            if (target != null && target != selfAnimal && !target.isDead)
            {
                target.TakeDamage(damage);
            }

            PlayerStatus player = hit.GetComponent<PlayerStatus>();

            if (player != null && player != selfAnimal && !player.isDead)
            {
                player.TakeDamage(damage);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }
}
