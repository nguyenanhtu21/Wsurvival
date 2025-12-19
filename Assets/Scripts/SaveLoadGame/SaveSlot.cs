using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SaveSlot : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public int slotIndex;
    public SaveData saveData;

    public TextMeshProUGUI daytText;
    public TextMeshProUGUI dateText;
    public TextMeshProUGUI playtimeText;
    public Image slotHoverImage;
    public TextMeshProUGUI emptyText;

    public bool isSelected = false;
    public SaveUI parentUI;
    public LoadUI parentLoadUI;


    void Start()
    {
        UpdateUI();
    }

    public void SetSlotInfo(int dayNumber, string date, string playtime)
    {
        daytText.text = "Day " + dayNumber;
        dateText.text = "Date: " + date;
        playtimeText.text = "Playtime: " + playtime;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!isSelected)
            slotHoverImage.enabled = false;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        slotHoverImage.enabled = true;
    }

    // public void Selected()
    // {
    //     parentUI.ClearSelected();
    //     slotHoverImage.enabled = true;
    //     isSelected = true;
    //     parentUI.selectedSlot = this;
    //     parentLoadUI.selectedSlot = this;
    // }

    public void Clear()
    {
        slotHoverImage.enabled = false;
        isSelected = false;
        saveData = null;

        dateText.enabled = false;
        playtimeText.enabled = false;
        daytText.enabled = false;
        emptyText.enabled = true;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (parentUI != null)
        {
            parentUI.ClearSelected();
            isSelected = true;
            slotHoverImage.enabled = true;
            parentUI.selectedSlot = this;
        }
        else if (parentLoadUI != null)
        {
            foreach (var slot in parentLoadUI.saveSlots)
                slot.isSelected = false;
            parentLoadUI.ClearSelected();
            isSelected = true;
            slotHoverImage.enabled = true;
            parentLoadUI.selectedSlot = this;
        }

        SoundManager.Instance.PlayClick();
    }

    public void UpdateUI()
    {
        if (saveData != null)
        {
            dateText.enabled = true;
            playtimeText.enabled = true;
            daytText.enabled = true;
            emptyText.enabled = false;
        }
        else
        {
            Clear();
        }
    }
}
