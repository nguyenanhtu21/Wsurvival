using UnityEngine;

[System.Serializable]
public class SlotData
{
    public ItemData item;
    public int quantity;
    public int durability;

    public bool IsEmpty => item == null || quantity <= 0;

    public void Clear()
    {
        item = null;
        quantity = 0;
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
