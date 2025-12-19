using UnityEngine;

public class Bolt : MonoBehaviour
{
    [Header("Settings")]
    public float lifeTimeAfterHit = 10f;
    public bool stickToTarget = true;
    public int damage = 50;

    private Rigidbody rb;
    private bool hasHit = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (hasHit) return;
        hasHit = true;

        // Dừng vật lý
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;

        // Lấy điểm va chạm chính
        Vector3 hitPoint = collision.contacts.Length > 0 ? collision.contacts[0].point : transform.position;
        Vector3 hitNormal = collision.contacts.Length > 0 ? collision.contacts[0].normal : transform.forward * -1f;
        EffectManager.Instance.PlayImpactFX("Flesh", hitPoint);

        if (stickToTarget)
        {
            transform.position = hitPoint;
            transform.rotation = Quaternion.LookRotation(gameObject.transform.up, Vector3.up);
            transform.SetParent(collision.transform, true);
        }

        if (collision.collider.TryGetComponent(out Hitbox hitbox))
        {
            hitbox.TakeHit(damage);
        }
        else if (collision.collider.TryGetComponent(out Enemy animal))
        {
            animal.TakeDamage(damage);
        }
        else
        {
            Debug.Log("Bolt va chạm vật thể không phải động vật.");
        }

        Destroy(gameObject, lifeTimeAfterHit);
    }
}
