using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NotificationPrefab: MonoBehaviour
{
    public Image icon;
    public TextMeshProUGUI message;

    public void Bind(Sprite sprite, string mes)
    {
        icon.sprite = sprite;
        message.text = mes;
    }
}