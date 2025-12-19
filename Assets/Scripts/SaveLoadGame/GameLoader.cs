using UnityEngine;

public class GameLoader : MonoBehaviour
{
    public Transform player;
    public PlayerStatus playerStatus;
    public DayNightCycleManager dayNight;

    void Start()
    {
        LoadGameIfAvailable();
    }

    void LoadGameIfAvailable()
    {
        SaveData data = SaveGameCache.loadedData;
        if (data == null)
        {
            Debug.Log("No save loaded → start new game.");
            return;
        }

        // PLAYER POSITION
        player.position = new Vector3(
            data.playerPosX,
            data.playerPosY,
            data.playerPosZ
        );

        // PLAYER STATUS
        playerStatus.health  = data.health;
        playerStatus.hunger  = data.hunger;
        playerStatus.thirst  = data.thirst;

        // TIME
        dayNight.currentTimeOfDay = data.timeOfDay;
        TimeManager.Instance.dayInGame = data.dayNumber;

        // INVENTORY
        InventoryManager.Instance.ClearInventory();

        foreach (var slot in data.inventorySlots)
        {
            ItemData item = ItemDatabase.Instance.GetItem(slot.itemID);
            InventoryManager.Instance.AddItem(item, slot.quantity);
        }

        // EQUIPMENT
        int index = 0;
        foreach (var slotData in data.equipmentSlots)
        {
            if (slotData != null)
            {
                ItemData item = ItemDatabase.Instance.GetItem(slotData.equipmentID);
                EquipManager.Instance.LoadEquippedData(data.equipmentSlots);
            }
            index++;
        }

        Debug.Log("Load game complete!");
    }
}
