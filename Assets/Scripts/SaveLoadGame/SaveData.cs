using System;
using System.Collections.Generic;

[Serializable]
public class InventorySlotData
{
    public string itemID;
    public int quantity;
    public float durability;
}

[Serializable]
public class EquipmentSlotData
{
    public string equipmentID;
    public int durability;
}

public class SaveData
{
    // Player
    public float playerPosX;
    public float playerPosY;
    public float playerPosZ;

    // Player Status
    public float health;
    public float hunger;
    public float thirst;
    public float stamina;
    public float cold;
    public float fatigue;

    //Day and Time
    public int dayNumber;
    public float timeOfDay;
    public string saveDate;
    public string playtime;


    // Inventory
    public List<InventorySlotData> inventorySlots = new List<InventorySlotData>();
    // Equipment
    public List<EquipmentSlotData> equipmentSlots = new List<EquipmentSlotData>();

}