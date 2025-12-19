using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CraftingRecipeUI : MonoBehaviour
{
    public Image resultIcon;
    public TextMeshProUGUI resultQtyTMP;
    public TextMeshProUGUI resultItemName;
    public TextMeshProUGUI craftimeTMP;
    public TextMeshProUGUI resultItemDes;
    public List<CraftingMaterialSlot> craftingMaterialSlots;
    private CraftingRecipe currentRecipe;

    void Start()
    {
        gameObject.GetComponent<Button>().onClick.AddListener(() => OnClickRecipe());
    }

    public void SetRecipe(CraftingRecipe recipe)
    {
        currentRecipe = recipe;

        if (recipe.resultItem != null && recipe.resultItem.icon != null)
        {
            resultIcon.enabled = true;
            resultIcon.sprite = recipe.resultItem.icon;
        }
        else
        {
            resultIcon.enabled = false;
            resultIcon.sprite = null;
        }

        string nameToShow = recipe.resultItem != null
            ? (!string.IsNullOrEmpty(recipe.resultItem.itemName) ? recipe.resultItem.itemName : recipe.resultItem.name)
            : "Unknown";
        resultItemName.text = nameToShow;
        resultItemDes.text = recipe.resultItem != null ? recipe.resultItem.description : "";

        resultQtyTMP.text = $"(x{recipe.resultAmount})";
        craftimeTMP.text = $"{recipe.craftTime}s";


        for (int i = 0; i < craftingMaterialSlots.Count; i++)
        {
            if (i < recipe.ingredients.Count)
            {
                craftingMaterialSlots[i].Bind(recipe.ingredients[i]);
            }
            else
            {
                craftingMaterialSlots[i].Bind(null); // clear slot
            }
        }
    }

    public void OnClickRecipe()
    {
        if (CraftingUI.Instance != null)
        {
            CraftingUI.Instance.ShowPopup(currentRecipe);
        }
    }

}
