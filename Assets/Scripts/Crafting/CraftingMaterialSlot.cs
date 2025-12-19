using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CraftingMaterialSlot : MonoBehaviour
{
    public Image icon;
    public TMP_Text quantityText;

    private CraftingRecipe.Ingredient ingredient;

    public void Bind(CraftingRecipe.Ingredient data)
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnInventoryChanged -= RefreshSlot;

        ingredient = data;

        if (ingredient == null || ingredient.item == null)
        {
            icon.enabled = false;
            icon.sprite = null;
            if (quantityText != null) quantityText.text = "";
            return;
        }

        icon.enabled = true;
        icon.sprite = ingredient.item.icon;

        RefreshSlot();

        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnInventoryChanged += RefreshSlot;
    }

    private void OnEnable()
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnInventoryUpdated += RefreshSlot;
    }

    private void OnDisable()
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnInventoryUpdated -= RefreshSlot;
    }


    void RefreshSlot()
    {
        if (ingredient == null || ingredient.item == null) return;

        int owned = 0;
        if (InventoryManager.Instance != null)
            owned = InventoryManager.Instance.GetItemCount(ingredient.item);

        if (quantityText != null)
        {
            quantityText.text = $"{owned}/{ingredient.requiredAmount}";
            quantityText.color = owned < ingredient.requiredAmount ? Color.red : Color.white;
        }
    }
}
