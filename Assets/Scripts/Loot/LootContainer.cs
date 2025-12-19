using System.Collections.Generic;
using UnityEngine;

public class LootContainer : MonoBehaviour, IInteractable
{
    [Header("Loot Items")]
    public Sprite lootContainerSprite;
    public List<SlotData> lootItems = new List<SlotData>();

    public string GetPrompt()
    {
        return "[E] Loot";
    }

    public void Interact(GameObject interactor)
    {
        LootUI.Instance.Open(this);
    }

    public void RemoveItem(SlotData slotData)
    {
        lootItems.Remove(slotData);
    }

    public void ClearAll()
    {
        lootItems.Clear();
    }
}
