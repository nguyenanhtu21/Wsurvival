using System.Collections.Generic;
using UnityEngine;

public class ItemDatabase : MonoBehaviour
{
    public static ItemDatabase Instance;

    public List<ItemData> items = new List<ItemData>();
    private Dictionary<string, ItemData> itemDict = new Dictionary<string, ItemData>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        
        foreach (var item in items)
        {
            if (item != null && !itemDict.ContainsKey(item.itemID))
                itemDict.Add(item.itemID, item);
        }
    }

    public ItemData GetItem(string id)
    {
        if (itemDict.TryGetValue(id, out ItemData item))
            return item;

        Debug.LogWarning("Không tìm thấy itemID: " + id);
        return null;
    }
}
