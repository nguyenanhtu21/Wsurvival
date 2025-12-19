using UnityEngine;

public class HealthBarUIManager : MonoBehaviour
{
    public static HealthBarUIManager Instance;
    public HealthBarUI healthBarPrefab;

    private HealthBarUI currentBar;
    private Transform target;
    private Vector3 offset = new Vector3(0, 2f, 0);

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void LateUpdate()
    {
        if (currentBar != null && target != null)
        {
            Vector3 screenPos = Camera.main.WorldToScreenPoint(target.position + offset);
            currentBar.transform.position = screenPos;
        }
    }

    public void ShowHealthBar(Transform targetTransform, float currentHP, float maxHP)
    {
        if (healthBarPrefab == null) return;

        // Tạo nếu chưa có
        if (currentBar == null)
        {
            currentBar = Instantiate(healthBarPrefab, transform);
        }

        target = targetTransform;
        currentBar.SetHealth(currentHP, maxHP);
    }

    public void HideHealthBar()
    {
        if (currentBar != null)
            currentBar.Hide();
    }
}
