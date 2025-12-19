using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LootUI : MonoBehaviour
{
    public static LootUI Instance;

    [Header("UI References")]
    public GameObject lootPanel;
    public Image lootContainerImage;           
    public List<LootSlot> lootSlots = new List<LootSlot>();
    public Button lootAllButton;
    public Button closeButton;

    private LootContainer currentContainer;
    public bool IsLooting { get; private set; }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        lootAllButton.onClick.AddListener(LootAll);
        closeButton.onClick.AddListener(Close);
        Close();
    }

    public void Open(LootContainer container)
    {
        if (container == null) return;

        currentContainer = container;
        lootContainerImage.sprite = currentContainer.lootContainerSprite;
        lootPanel.SetActive(true);
        IsLooting = true;

        UIManager.Instance.ShowLootPanel(true);
        RefreshUI();
    }

    public void Close()
    {
        lootPanel.SetActive(false);
        ClearSlots();
        currentContainer = null;
        IsLooting = false;

        UIManager.Instance.ShowLootPanel(false);
    }

    public void RefreshUI()
    {
        ClearSlots();

        if (currentContainer == null) return;

        for (int i = 0; i < lootSlots.Count; i++)
        {
            if (i < currentContainer.lootItems.Count)
                lootSlots[i].Bind(currentContainer.lootItems[i]);
            else
                lootSlots[i].Bind(null);
        }
    }

    private void ClearSlots()
    {
        foreach (var slot in lootSlots)
            slot.Bind(null);
    }

    public void LootAll()
    {
        if (currentContainer == null) return;

        for (int i = currentContainer.lootItems.Count - 1; i >= 0; i--)
        {
            var data = currentContainer.lootItems[i];
            if (data != null && data.item != null)
            {
                if (InventoryManager.Instance.AddItem(data.item, data.quantity))
                    currentContainer.RemoveItem(data);
            }
        }

        RefreshUI();

        if (currentContainer.lootItems.Count == 0)
            Close();
    }
}
