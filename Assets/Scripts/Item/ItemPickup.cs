using System;
using UnityEngine;

public class ItemPickup : MonoBehaviour, IInteractable
{
    public ItemData data;

    public string GetPrompt()
    {
       if (data == null) return "";

        string actionText = data.type switch
        {
            ItemData.ItemType.Material => "Acquire materials",
            ItemData.ItemType.Weapon => "Equip weapon",
            ItemData.ItemType.Consumable => "Collect",
            _ => "Pick up"
        };

        return $"[E]: {actionText}";
    }

    public void Interact(GameObject interactor)
    {
        InventoryManager.Instance.AddItem(data);
        InventoryUI.Instance.HidePrompt();
        Destroy(gameObject);
    }
}