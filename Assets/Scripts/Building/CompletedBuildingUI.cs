using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CompletedBuildingUI : MonoBehaviour
{
    public Image icon;
    public TextMeshProUGUI nameTMP;
    public Button placeButton;

    private CompletedBuilding buildingData;

    public void Bind(CompletedBuilding data)
    {
        buildingData = data;
        icon.sprite = data.recipe.displayImage;
        nameTMP.text = data.recipe.displayName;

        placeButton.onClick.RemoveAllListeners();
        placeButton.onClick.AddListener(OnPlaceClicked);
    }

    public void OnPlaceClicked()
    {
        Debug.Log($"Bắt đầu đặt công trình: {buildingData.recipe.displayName}");
        PlacementManager.Instance.StartPlacement(buildingData.recipe);
        buildingData = null;
        Destroy(gameObject);
    }
}
