using UnityEngine;

public class GameSaver : MonoBehaviour
{
    public static GameSaver Instance;

    public Transform player;
    public PlayerStatus playerStatus;
    public DayNightCycleManager dayNight;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public SaveData CreateSaveData()
    {
        SaveData data = new SaveData();

        // Player position
        Vector3 pos = player.position;
        data.playerPosX = pos.x;
        data.playerPosY = pos.y;
        data.playerPosZ = pos.z;

        // Player Status
        data.health = playerStatus.health;
        data.hunger = playerStatus.hunger;
        data.thirst = playerStatus.thirst;

        // Time
        data.timeOfDay = dayNight.currentTimeOfDay;

        // Inventory
        foreach (var slot in InventoryManager.Instance.inventoryData.slots)
        {
            if (slot.item != null)
            {
                data.inventorySlots.Add(new InventorySlotData
                {
                    itemID = slot.item.itemID,
                    quantity = slot.quantity,
                    durability = slot.durability
                });
            }
        }

        // Equipment
        foreach (var slot in EquipManager.Instance.equipData.slots)
        {
            // Kiểm tra slot không null VÀ có item
            if (slot != null && slot.item != null)
            {
                data.equipmentSlots.Add(new EquipmentSlotData
                {
                    equipmentID = slot.item.itemID,
                    durability = slot.durability
                });
                Debug.Log($"Saved equipment: {slot.item.itemID}");
            }
            else
            {
                data.equipmentSlots.Add(null);
                Debug.Log("Added null equipment slot");
            }
        }

        // Meta info
        data.saveDate = System.DateTime.Now.ToString("dd/MM/yyyy HH:mm");
        data.dayNumber = TimeManager.Instance.dayInGame;
        data.playtime = DayTimer.Instance.GetFormattedPlaytime();

        return data;
    }

    public void SaveGameToSlot(int slotIndex)
    {
        SaveData data = CreateSaveData();
        SaveSystem.SaveGame(data, slotIndex);
        Debug.Log("Saved slot: " + slotIndex);
    }
}
