using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;


public class TreeChop : Damageable
{
    [Header("References")]
    public Animator animator;

    [Header("Drop Settings")]
    public List<DropItem> dropItems = new List<DropItem>();

    private bool isFalling = false;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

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
        if (isFalling) return;

        animator?.SetTrigger("Shake");
        SoundManager.Instance?.PlayChop();
    }

    protected override void OnDeath(string toolTag)
    {
        animator?.SetTrigger("Fall Down");
        SoundManager.Instance?.PlayTreeFalling();
        AddLootToInventory();
    }
}
