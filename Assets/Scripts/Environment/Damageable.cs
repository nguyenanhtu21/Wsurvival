using UnityEngine;

public abstract class Damageable : MonoBehaviour
{
    [Header("Base Settings")]
    public float maxHP = 100f;
    protected float currentHP;
    public string requiredToolTag = "";
    public string nameeffect = "";

    protected virtual void Start()
    {
        currentHP = maxHP;
    }

    public virtual void TakeDamage(float amount, string toolTag)
    {
        // Kiểm tra loại công cụ có hợp lệ
        if (!string.IsNullOrEmpty(requiredToolTag) && requiredToolTag != toolTag)
        {
            UIManager.Instance.ShowNotification($"Require {requiredToolTag}");
            return;
        }

        currentHP -= amount;
        currentHP = Mathf.Max(0, currentHP);

        HealthBarUIManager.Instance?.ShowHealthBar(transform, currentHP, maxHP);

        if (currentHP <= 0)
        {
            OnDeath(toolTag);
            HealthBarUIManager.Instance?.HideHealthBar();
        }
        else
        {
            OnHit(toolTag);
        }
    }


    protected abstract void OnHit(string toolTag);


    protected abstract void OnDeath(string toolTag);
}
