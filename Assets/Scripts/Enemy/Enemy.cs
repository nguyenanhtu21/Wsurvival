using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Enemy Stats")]
    public string animalName = "Animal";
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("References")]
    public Animator animator;
    public LootContainer lootContainer;
    public BoxCollider col;
    public AudioSource audioSource;
    public AudioClip deathClip;
    public AudioClip attackClip;
    public AudioClip chaseClip;
    public AudioClip eatClip;
    public bool isDead = false;

    protected virtual void Awake()
    {
        currentHealth = maxHealth;
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        if (lootContainer == null)
        {
            lootContainer = GetComponent<LootContainer>();
        }

        lootContainer.enabled = false;

        col = GetComponent<BoxCollider>();

        col.enabled = false;
    }

    public virtual void TakeDamage(float damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        Debug.Log($"{animalName} bị tấn công! Mất {damage} máu. Còn lại: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    protected virtual void Die(Enemy killer = null)
    {
        isDead = true;
        animator.SetTrigger("Die");
        PlayDeathSound();
        Debug.Log($"{animalName} đã chết!");
        var agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (agent) agent.isStopped = true;
        if (col)
        {
            col.enabled = true;
        }
        lootContainer.enabled = true;
        Destroy(gameObject, 180f);
    }

    public void PlayOneShot(AudioClip clip)
    {
        if (clip == null) return;
        audioSource.PlayOneShot(clip);
    }

    public void PlayChaseSound() => PlayOneShot(chaseClip);
    public void PlayAttackSound() => PlayOneShot(attackClip);
    public void PlayDeathSound() => PlayOneShot(deathClip);
    public void PlayEatSound() => PlayOneShot(eatClip);
}
