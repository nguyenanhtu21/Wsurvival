using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadUI : MonoBehaviour
{
    public SaveSlot selectedSlot;
    public List<SaveSlot> saveSlots = new List<SaveSlot>();


    void Start()
    {
        RefreshSaveSlots();
        selectedSlot = null;
    }
    public void OnLoadButtonClicked()
    {
        if (selectedSlot == null)
        {
            Debug.Log("No slot selected!");
            return;
        }

        SaveData data = SaveSystem.LoadGame(selectedSlot.slotIndex);
        if (data == null)
        {
            Debug.Log("This slot is empty!");
            return;
        }

        SaveGameCache.loadedData = data;
        SaveGameCache.lastLoadedSlot = selectedSlot.slotIndex;

        LoadingScreen.Instance.LoadScene("MainScene");
    }

    private void RefreshSaveSlots()
    {
        for (int i = 0; i < saveSlots.Count; i++)
        {
            SaveData data = SaveSystem.LoadGame(i);

            saveSlots[i].slotIndex = i;
            saveSlots[i].parentLoadUI = this;
            saveSlots[i].saveData = data;

            if (data != null)
            {
                saveSlots[i].SetSlotInfo(data.dayNumber, data.saveDate, data.playtime);
            }

            saveSlots[i].UpdateUI();
        }
    }

    public static int GetLatestSaveSlot()
    {
        int latestSlot = -1;
        DateTime latestTime = DateTime.MinValue;

        for (int i = 0; i < 5; i++)
        {
            SaveData data = SaveSystem.LoadGame(i);
            if (data == null) continue;

            DateTime saveTime;
            if (!DateTime.TryParse(data.saveDate, out saveTime))
                continue;

            if (saveTime > latestTime)
            {
                latestTime = saveTime;
                latestSlot = i;
            }
        }

        return latestSlot;
    }

    public void ClearSelected()
    {
        foreach (var slot in saveSlots)
        {
            slot.isSelected = false;
            slot.slotHoverImage.enabled = false;
        }
    }

    public void OnDeleteButtonClicked()
    {
        if (selectedSlot == null)
        {
            Debug.Log("No slot selected to delete!");
            return;
        }

        int index = selectedSlot.slotIndex;

        SaveSystem.DeleteSave(index);

        selectedSlot.Clear();

        RefreshSaveSlots();
    }

}
