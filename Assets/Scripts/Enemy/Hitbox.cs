using UnityEngine;

public class Hitbox : MonoBehaviour
{
    public float damageMultiplier = 1f;

    public Enemy parentAnimal;

    public void TakeHit(float baseDamage)
    {
        if (parentAnimal == null) return;
        float finalDamage = baseDamage * damageMultiplier;
        parentAnimal.TakeDamage(finalDamage);
    }
}
