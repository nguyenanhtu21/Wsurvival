using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class NotificationUI : MonoBehaviour
{
    public static NotificationUI Instance;

    [Header("References")]
    public Transform contentParent;
    public GameObject notificationPrefab;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }


    public void Show(ItemData item, int amount)
    {
        if (notificationPrefab == null || contentParent == null) return;

        GameObject obj = Instantiate(notificationPrefab, contentParent);
        NotificationPrefab notifi = obj.GetComponent<NotificationPrefab>();

        if (item != null)
        {
            string qty = $"+{amount}";
            notifi.Bind(item.icon, qty);
        }
        Destroy(obj, 2.5f);
    }


    public void Show(ItemData item, string message)
    {

        if (notificationPrefab == null || contentParent == null) return;

        GameObject obj = Instantiate(notificationPrefab, contentParent);
        NotificationPrefab notifi = obj.GetComponent<NotificationPrefab>();

        if (item != null)
        {
            notifi.Bind(item.icon, message);
        }
        Destroy(obj, 2.5f);
    }

    public void Show(Sprite icon, string message, bool destroy)
    {

        if (notificationPrefab == null || contentParent == null) return;

        GameObject obj = Instantiate(notificationPrefab, contentParent);
        NotificationPrefab notifi = obj.GetComponent<NotificationPrefab>();

        if (icon != null)
        {
            notifi.Bind(icon, message);
        }

        Destroy(obj, 5f);
    }

    public void Show(string message, Color color)
    {
        if (notificationPrefab == null || contentParent == null) return;

        GameObject obj = Instantiate(notificationPrefab, contentParent);
        var icon = obj.transform.Find("Icon")?.GetComponent<Image>();
        var text = obj.transform.Find("Text")?.GetComponent<TextMeshProUGUI>();

        if (icon) icon.enabled = false;
        if (text)
        {
            text.text = message;
            text.color = color;
        }

        Destroy(obj, 2.5f);
    }
}
