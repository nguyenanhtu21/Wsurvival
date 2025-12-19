using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;


public class EquipManager : MonoBehaviour
{
    public static EquipManager Instance;

    [Header("Data & References")]
    public EquipData equipData;
    public Transform toolSpawn;
    public GameObject currentTool;
    public int currentIndex = -1;

    [Header("UI")]
    public List<EquipSlotUI> inventoryEquipSlots;
    public List<EquipSlotUI> hudEquipSlots;
    void Awake() => Instance = this;

    void Start()
    {
        RefreshAll();
    }

    void Update()
    {
        for (int i = 0; i < inventoryEquipSlots.Count; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i) || Input.GetKeyDown(KeyCode.Keypad1 + i))
            {
                EquipToolAtSlot(i);
                break;
            }
        }

    }

    public void EquipToolAtSlot(int index)
    {
        if (index == currentIndex) return;

        // Xóa tool cũ
        if (currentTool != null)
        {
            Destroy(currentTool);
            currentTool = null;
        }

        currentIndex = index;
        Debug.Log(currentIndex);
        // Kiểm tra slot hợp lệ
        if (index < 0 || index >= equipData.slots.Count) return;

        var slot = equipData.slots[index];
        if (slot == null || slot.item == null || !slot.item.isEquipable)
        {
            return;
        }

        var item = slot.item;

        // Spawn tool prefab lên tay
        if (item.handPrefab != null && toolSpawn != null)
        {
            currentTool = Instantiate(item.handPrefab, toolSpawn);

            var toolComp = currentTool.GetComponent<Tool>();
            if (toolComp != null)
            {
                currentTool.transform.localPosition = toolComp.handOffsetPosition;
                currentTool.transform.localEulerAngles = toolComp.handOffsetRotation;
            }
            else
            {
                currentTool.transform.localPosition = Vector3.zero;
                currentTool.transform.localRotation = Quaternion.identity;
            }
        }

        RefreshHUD();
    }

    public void ReduceDurability(int index, int amount = 1)
    {
        if (index < 0 || index >= equipData.slots.Count) return;
        var slot = equipData.slots[index];
        Debug.Log(index);
        if (slot == null || slot.IsEmpty) return;
        if (slot.item.type != ItemData.ItemType.Tool && slot.item.type != ItemData.ItemType.Weapon) return;

        slot.durability -= amount;
        slot.durability = Mathf.Clamp(slot.durability, 0, slot.item.durability);

        if (slot.durability <= 0)
        {
            UIManager.Instance.ShowNotification($"{slot.item.name} was broken!");
            UnequipSlot(index);
        }

        RefreshHUD();
    }



    public void UnequipSlot(int index)
    {
        if (index == currentIndex)
        {
            if (currentTool != null)
            {
                Destroy(currentTool);
                inventoryEquipSlots[index].slotData.Clear();
                hudEquipSlots[index].slotData.Clear();
                currentTool = null;
            }

            currentIndex = -1;
            RefreshHUD();
        }
    }

    public void RefreshAll()
    {
        for (int i = 0; i < equipData.slots.Count; i++)
        {
            if (i < inventoryEquipSlots.Count)
                inventoryEquipSlots[i].Bind(equipData.slots[i]);

            if (i < hudEquipSlots.Count)
                hudEquipSlots[i].Bind(equipData.slots[i]);
        }
    }

    public void RefreshHUD()
    {
        foreach (var slot in hudEquipSlots)
            slot.RefreshUI();
    }

    public ItemData GetEquippedItem(int index)
    {
        if (index < 0 || index >= equipData.slots.Count) return null;
        return equipData.slots[index].item;
    }

    public void LoadEquippedData(List<EquipmentSlotData> loadedSlots)
    {
        if (loadedSlots == null || loadedSlots.Count == 0)
            return;

        for (int i = 0; i < equipData.slots.Count; i++)
        {
            if (i >= loadedSlots.Count || loadedSlots[i] == null)
            {
                equipData.slots[i].Clear();
            }
            else
            {
                var data = loadedSlots[i];

                ItemData item = ItemDatabase.Instance.GetItem(data.equipmentID);

                if (item != null)
                {
                    equipData.slots[i].item = item;
                    equipData.slots[i].durability = data.durability;
                }
                else
                {
                    equipData.slots[i].Clear();
                }
            }
        }

        // Refresh UI
        RefreshAll();

        if (currentIndex >= 0 && currentIndex < equipData.slots.Count)
        {
            EquipToolAtSlot(currentIndex);
        }
    }

}
