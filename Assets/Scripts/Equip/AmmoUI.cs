using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AmmoUI : MonoBehaviour
{
    [Header("References")]
    public ItemData ammoItem;
    public Image icon;
    public TextMeshProUGUI ammoText;

    [Header("Settings")]
    public bool autoHideWhenEmpty = true;

    private void Start()
    {
        if (ammoItem != null && icon != null)
            icon.sprite = ammoItem.icon;

        UpdateAmmoDisplay();
        InvokeRepeating(nameof(UpdateAmmoDisplay), 0.2f, 0.5f); 
    }

    public void UpdateAmmoDisplay()
    {
        if (ammoItem == null || ammoText == null)
            return;

        if (InventoryManager.Instance == null || InventoryManager.Instance.inventoryData == null)
        {
            ammoText.text = "0";
            return;
        }

        int count = InventoryManager.Instance.GetItemCount(ammoItem);

        ammoText.text = count.ToString();

        if (autoHideWhenEmpty)
        {
            bool hasAmmo = count > 0;
            icon.enabled = hasAmmo;
            ammoText.enabled = hasAmmo;
        }
    }
}
