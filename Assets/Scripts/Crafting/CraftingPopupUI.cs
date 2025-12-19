using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CraftingPopupUI : MonoBehaviour
{
    [Header("References")]
    public Image itemIcon;
    public TextMeshProUGUI itemNameText;
    public TextMeshProUGUI amountText;
    public Button plusButton;
    public Button minusButton;
    public Button maxButton;

    [HideInInspector] public CraftingRecipe currentRecipe;

    private int craftAmount = 1;
    private int maxCraftAmount = 1;

    public void Initialize()
    {
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.OnInventoryChanged += UpdateUI;
        }
        plusButton.onClick.AddListener(() => ChangeAmount(1));
        minusButton.onClick.AddListener(() => ChangeAmount(-1));
        if (maxButton != null)
            maxButton.onClick.AddListener(SetMaxAmount);
    }

    public void SetupRecipe(CraftingRecipe recipe)
    {
        currentRecipe = recipe;
        CalculateMaxCraftAmount();
        craftAmount = 1;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (currentRecipe == null) return;


        itemIcon.sprite = currentRecipe.resultItem.icon;
        itemNameText.text = currentRecipe.resultItem.itemName;

        amountText.text = $"{craftAmount} / {maxCraftAmount}";

        minusButton.interactable = craftAmount > 1;
        plusButton.interactable = craftAmount < maxCraftAmount;

        if (maxButton != null)
            maxButton.interactable = craftAmount < maxCraftAmount;
    }

    void ChangeAmount(int delta)
    {
        craftAmount = Mathf.Clamp(craftAmount + delta, 1, maxCraftAmount);
        UpdateUI();
    }

    void SetMaxAmount()
    {
        craftAmount = maxCraftAmount;
        UpdateUI();
    }

    public int GetCraftAmount() => craftAmount;

    void CalculateMaxCraftAmount()
    {
        if (currentRecipe == null || currentRecipe.resultItem == null)
        {
            maxCraftAmount = 1;
            return;
        }

        if (!currentRecipe.resultItem.isStackable)
        {
            maxCraftAmount = 1;
            return;
        }

        int possible = int.MaxValue;

        foreach (var ingredient in currentRecipe.ingredients)
        {
            int owned = InventoryManager.Instance.GetItemCount(ingredient.item);
            int maxByThisIngredient = owned / ingredient.requiredAmount;
            possible = Mathf.Min(possible, maxByThisIngredient);
        }

        maxCraftAmount = Mathf.Max(1, possible);
    }
}
