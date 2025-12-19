using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BuildingPopupUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject panel;
    public Image icon;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI warningText;
    public Button buildButton;
    public Button cancelButton;

    [HideInInspector] public BuildingRecipe currentRecipe;

    private void Awake()
    {
        panel.SetActive(false);
        if (warningText != null)
            warningText.gameObject.SetActive(false);
    }

    public void Show(BuildingRecipe recipe)
    {
        currentRecipe = recipe;
        panel.SetActive(true);

        if (icon != null)
            icon.sprite = recipe.displayImage;
        if (nameText != null)
            nameText.text = recipe.displayName;
        if (warningText != null)
            warningText.gameObject.SetActive(false);
    }

    public void Hide()
    {
        panel.SetActive(false);
    }

    public void OnBuildClicked()
    {
        if (currentRecipe == null) return;

        bool hasAllMaterials = true;
        foreach (var ing in currentRecipe.ingredients)
        {
            int owned = InventoryManager.Instance.GetItemCount(ing.item);
            if (owned < ing.requiredAmount)
            {
                hasAllMaterials = false;
                break;
            }
        }

        if (!hasAllMaterials)
        {
            if (warningText != null)
            {
                warningText.text = "Not enough materials!";
                warningText.color = Color.red;
                warningText.gameObject.SetActive(true);
            }
            return;
        }

        foreach (var ing in currentRecipe.ingredients)
        {
            InventoryManager.Instance.RemoveItem(ing.item, ing.requiredAmount);
        }

        BuildManager.Instance.StartBuild(currentRecipe);
        Hide();
        Debug.Log($"Đã bắt đầu xây {currentRecipe.displayName}, nguyên liệu đã được trừ!");
    }

}
