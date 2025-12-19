using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Linq;

public class CraftingUI : MonoBehaviour
{
    public static CraftingUI Instance;

    [Header("Tab Buttons")]
    public Button materialOption;
    public Button toolOption;
    public Button weaponOption;
    public Button medicineOption;
    public Button ammoOption;

    [Header("Recipe Grid")]
    public Transform gridParent;
    public GameObject craftingRecipePrefab;

    [Header("Crafting Data")]
    public CraftingDatabase craftingDatabase;

    [Header("Tab Colors")]
    public Color normalColor = Color.white;
    public Color selectedColor = new Color(1f, 0.85f, 0f); // vàng nhạt

    private ItemData.ItemType currentType;
    public TextMeshProUGUI tabTitleTMP;
    private List<Button> allTabs = new List<Button>();

    [Header("Popup References")]
    public GameObject popupPanel;
    public CraftingPopupUI popupUI;
    public Button popupCraftButton;
    public Button popupCancelButton;
    public TextMeshProUGUI noteText;


    private void Awake()
    {
        Instance = this;
        allTabs = new List<Button> { materialOption, toolOption, weaponOption, medicineOption, ammoOption };

        materialOption.onClick.AddListener(() => SwitchTab(ItemData.ItemType.Material));
        toolOption.onClick.AddListener(() => SwitchTab(ItemData.ItemType.Tool));
        weaponOption.onClick.AddListener(() => SwitchTab(ItemData.ItemType.Weapon));
        medicineOption.onClick.AddListener(() => SwitchTab(ItemData.ItemType.Consumable));
        ammoOption.onClick.AddListener(() => SwitchTab(ItemData.ItemType.Projectile));

        // Popup
        if (popupUI != null)
            popupUI.Initialize();

        popupCraftButton.onClick.AddListener(OnConfirmCraft);
        popupCancelButton.onClick.AddListener(HidePopup);
    }

    private void Start()
    {
        SwitchTab(ItemData.ItemType.Material);
    }

    void SwitchTab(ItemData.ItemType type)
    {
        currentType = type;
        HighlightTab(type);
        LoadRecipes(type);
        UpdateTabTitle(type);
    }

    void UpdateTabTitle(ItemData.ItemType type)
    {
        if (tabTitleTMP == null) return;

        string title = type switch
        {
            ItemData.ItemType.Material => "MATERIAL",
            ItemData.ItemType.Tool => "TOOL",
            ItemData.ItemType.Weapon => "WEAPON",
            ItemData.ItemType.Consumable => "MEDICINE",
            ItemData.ItemType.Projectile => "AMMO",
            _ => "CRAFTING"
        };

        tabTitleTMP.text = title;
    }


    void HighlightTab(ItemData.ItemType type)
    {
        foreach (var btn in allTabs)
        {
            var img = btn.GetComponent<Image>();
            if (img != null)
                img.color = normalColor;
        }

        var activeButton = GetButtonByType(type);
        if (activeButton != null)
        {
            var img = activeButton.GetComponent<Image>();
            if (img != null)
                img.color = selectedColor;
        }
    }


    Button GetButtonByType(ItemData.ItemType type)
    {
        switch (type)
        {
            case ItemData.ItemType.Material: return materialOption;
            case ItemData.ItemType.Tool: return toolOption;
            case ItemData.ItemType.Weapon: return weaponOption;
            case ItemData.ItemType.Consumable: return medicineOption;
            case ItemData.ItemType.Projectile: return ammoOption;
        }
        return null;
    }

    void LoadRecipes(ItemData.ItemType type)
    {
        foreach (Transform child in gridParent)
            Destroy(child.gameObject);

        var filtered = craftingDatabase.recipes
            .Where(r => r.resultItem != null && r.resultItem.type == type)
            .ToList();

        foreach (var recipe in filtered)
        {
            var slot = Instantiate(craftingRecipePrefab, gridParent);
            var ui = slot.GetComponent<CraftingRecipeUI>();
            ui.SetRecipe(recipe);
        }
    }

    public void ShowPopup(CraftingRecipe recipe)
    {
        if (popupPanel == null || popupUI == null) return;

        popupUI.SetupRecipe(recipe);
        popupPanel.SetActive(true);
    }

    public void HidePopup()
    {
        popupPanel.SetActive(false);
        noteText.gameObject.SetActive(false);
    }

    void OnConfirmCraft()
    {
        var recipe = popupUI.currentRecipe;
        if (recipe == null) return;

        int craftAmount = popupUI.GetCraftAmount();

        foreach (var ingredient in recipe.ingredients)
        {
            int owned = InventoryManager.Instance.GetItemCount(ingredient.item);
            if (owned < ingredient.requiredAmount * craftAmount)
            {
                noteText.text = "Not enough materials";
                noteText.gameObject.SetActive(true);
                return;
            }
        }

        HidePopup();

        ProgressUI.Instance.StartProgress(
            $"Crafting {recipe.resultItem.itemName}",
            recipe.craftTime,
            () =>
            {
                foreach (var ingredient in recipe.ingredients)
                {
                    int owned = InventoryManager.Instance.GetItemCount(ingredient.item);
                    if (owned < ingredient.requiredAmount * craftAmount)
                    {
                        Debug.Log("Craft thất bại: nguyên liệu đã thay đổi!");
                        return;
                    }
                }
                foreach (var ingredient in recipe.ingredients)
                {
                    InventoryManager.Instance.RemoveItem(ingredient.item, ingredient.requiredAmount * craftAmount);
                }
                InventoryManager.Instance.AddItem(recipe.resultItem, recipe.resultAmount * craftAmount);
                Debug.Log($"Đã chế tạo xong {recipe.resultItem.itemName} x{craftAmount}");
            }
        );
    }
}
