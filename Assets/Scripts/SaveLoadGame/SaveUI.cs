using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class SaveUI : MonoBehaviour
{
    public List<SaveSlot> saveSlots = new List<SaveSlot>();
    public Button saveButton;
    public Button deleteButton;

    public SaveSlot selectedSlot;

    void Start()
    {
        saveButton.onClick.AddListener(OnSaveButtonClicked);
        deleteButton.onClick.AddListener(OnDeleteButtonClicked);

        // Gán UI parent cho từng slot
        for (int i = 0; i < saveSlots.Count; i++)
        {
            saveSlots[i].slotIndex = i;
            saveSlots[i].parentUI = this;
        }

        RefreshSaveSlots();
    }

    public void ClearSelected()
    {
        foreach (var slot in saveSlots)
        {
            slot.isSelected = false;
            slot.slotHoverImage.enabled = false;
        }
    }

    private void OnSaveButtonClicked()
    {
        if (selectedSlot == null) return;

        SaveData data = GameSaver.Instance.CreateSaveData();

        SaveSystem.SaveGame(data, selectedSlot.slotIndex);
        selectedSlot.saveData = data;
        RefreshSaveSlots();
    }

    private void OnDeleteButtonClicked()
    {
        if (selectedSlot == null) return;

        SaveSystem.DeleteSave(selectedSlot.slotIndex);
        selectedSlot.Clear();
    }

    private void RefreshSaveSlots()
    {
        for (int i = 0; i < saveSlots.Count; i++)
        {
            SaveData data = SaveSystem.LoadGame(i);
            saveSlots[i].saveData = data;

            if (data != null)
            {
                saveSlots[i].SetSlotInfo(
                    data.dayNumber,
                    data.saveDate,
                    data.playtime
                );
            }

            saveSlots[i].UpdateUI();
        }
    }
}
