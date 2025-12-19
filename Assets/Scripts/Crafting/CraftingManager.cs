using UnityEngine;
public class CraftingManager : MonoBehaviour
{
    public static CraftingManager Instance;
    public CraftingDatabase craftingDatabase;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void CraftItem(CraftingRecipe recipe)
    {
        if (recipe == null)
        {
            Debug.LogWarning("Recipe is null. Cannot craft item.");
            return;
        }

        foreach (var ingredient in recipe.ingredients)
        {
            int owned = InventoryManager.Instance.GetItemCount(ingredient.item);
            if (owned < ingredient.requiredAmount)
            {
                Debug.Log("Craft thất bại: nguyên liệu đã thay đổi!");
                return;
            }
        }
        foreach (var ingredient in recipe.ingredients)
        {
            InventoryManager.Instance.RemoveItem(ingredient.item, ingredient.requiredAmount);
        }
        InventoryManager.Instance.AddItem(recipe.resultItem, recipe.resultAmount);
    }
}