using System.Collections.Generic;
using UnityEngine;
public class RockMine : Damageable
{
    public List<DropItem> dropItems = new List<DropItem>();

    private void AddLootToInventory()
    {
        foreach (var drop in dropItems)
        {
            if (drop.itemData == null) continue;
            if (Random.value > drop.dropChance) continue;

            int count = Random.Range(drop.minAmount, drop.maxAmount + 1);

            // Thêm trực tiếp vào inventory
            bool success = InventoryManager.Instance.AddItem(drop.itemData, count);

            if (success)
            {

                NotificationUI.Instance?.Show(drop.itemData, count);
            }
        }

        Destroy(gameObject, 2f);
    }
    protected override void OnHit(string toolTag)
    {
       SoundManager.Instance?.PlayStrikeStone();
    }

    protected override void OnDeath(string toolTag)
    {
        SoundManager.Instance?.PlayStoneBreak();
        AddLootToInventory();
    }
}
