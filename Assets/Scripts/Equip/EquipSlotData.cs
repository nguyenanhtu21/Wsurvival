using UnityEngine;

[System.Serializable]
public class EquipSlotData
{
    public ItemData item;
    public int durability;

    public bool IsEmpty => item == null;
    public void Clear()
    {
        item = null;
        durability = 0;
    }

    public void InitializeDurability()
    {
        if (item != null && (item.type == ItemData.ItemType.Tool || item.type == ItemData.ItemType.Weapon))
        {
            if (durability <= 0)
                durability = item.durability;
        }
    }
}
