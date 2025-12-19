using UnityEngine;

public class Tool : MonoBehaviour
{
    [Header("Tool Info")]
    public ItemData toolData;
    public Vector3 handOffsetPosition;
    public Vector3 handOffsetRotation;

    [Header("Attack Settings")]
    public float damageCooldown = 0.7f;
    public float hitRadius = 0.6f;
    public LayerMask hitMask;
    public string toolTag = "Axe";
    public Transform hitPoint;
    public Animator animator;
    public string animationTriggerName;
    public AudioSource audioSource;
    public AudioClip toolAttackSound;

    private float lastDamageTime = -999f;

    void Start()
    {
        if (hitPoint == null)
            hitPoint = transform;
    }

    private void Update()
    {
        if (UIManager.Instance.IsOpen) return;
        if (Input.GetMouseButtonDown(0))
        {
            animator.SetTrigger(animationTriggerName);
        }
    }

    public void TryHitTarget()
    {
        audioSource.PlayOneShot(toolAttackSound);
        if (Time.time - lastDamageTime < damageCooldown)
            return;

        Collider[] hits = Physics.OverlapSphere(hitPoint.position, hitRadius, hitMask);

        bool hasHit = false;

        foreach (Collider hit in hits)
        {
            if (TryDamageTarget(hit))
            {
                hasHit = true;
            }
        }

        if (hasHit)
        {
            lastDamageTime = Time.time;
            ReduceDurabilityOnUse();
        }
    }

    private bool TryDamageTarget(Collider other)
    {
        bool didDamage = false;

        Damageable dmg = other.GetComponent<Damageable>();
        if (dmg != null)
        {
            float dmgValue = toolData ? toolData.attackDamage : 10f;
            Vector3 hitPos = other.ClosestPoint(hitPoint.position);
            EffectManager.Instance.PlayImpactFX(dmg.nameeffect, hitPos);

            dmg.TakeDamage(dmgValue, toolTag);
            didDamage = true;
        }

        Hitbox hitbox = other.GetComponent<Hitbox>();
        if (hitbox != null)
        {
            float dmgValue = toolData ? toolData.attackDamage : 10f;
            Vector3 hitPos = other.ClosestPoint(hitPoint.position);
            EffectManager.Instance.PlayImpactFX("Flesh", hitPos);
            hitbox.TakeHit(dmgValue);
            didDamage = true;
        }

        return didDamage;
    }


    private void ReduceDurabilityOnUse()
    {
        int index = EquipManager.Instance.currentIndex;

        if (index < 0)
            return;

        var slot = EquipManager.Instance.equipData.slots[index];
        if (slot == null || slot.IsEmpty) return;

        int loss = slot.item.durabilityLossPerUse > 0 ? slot.item.durabilityLossPerUse : 1;

        EquipManager.Instance.ReduceDurability(index, loss);
    }


    private void OnDrawGizmosSelected()
    {
        if (hitPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(hitPoint.position, hitRadius);
    }
}
