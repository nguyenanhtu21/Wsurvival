using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuidingRecipeUI : MonoBehaviour
{
    public Image buildingImage;
    public TextMeshProUGUI buildingName;
    public TextMeshProUGUI buildTimeTMP;
    public TextMeshProUGUI buildingDes;
    public List<BuildingMaterialSlot> materialRequireSlots;
    private BuildingRecipe currentRecipe;
    public Button buildButton;

    public void SetRecipe(BuildingRecipe recipe)
    {
        currentRecipe = recipe;

        if (recipe != null && recipe.displayImage != null)
        {
            buildingImage.enabled = true;
            buildingImage.sprite = recipe.displayImage;
        }
        else
        {
            buildingImage.enabled = false;
            buildingImage.sprite = null;
        }

        string nameToShow = recipe != null
            ? (!string.IsNullOrEmpty(recipe.displayName) ? recipe.displayName : recipe.displayName)
            : "Unknown";
        buildingName.text = nameToShow;
        buildingDes.text = recipe != null ? recipe.description : "";
        buildTimeTMP.text = $"{recipe.buildTime}s";


        for (int i = 0; i < materialRequireSlots.Count; i++)
        {
            if (i < recipe.ingredients.Length)
            {
                materialRequireSlots[i].Bind(recipe.ingredients[i]);
            }
            else
            {
                materialRequireSlots[i].Bind(null);
            }
        }

        if (buildButton != null)
        {
            buildButton.onClick.RemoveAllListeners();
            buildButton.onClick.AddListener(() =>
            {
                if (BuildingUI.Instance != null && BuildingUI.Instance.popupUI != null)
                {
                    BuildingUI.Instance.popupUI.Show(recipe);
                }
            });
        }
    }
}