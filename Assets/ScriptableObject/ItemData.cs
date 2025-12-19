using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Item")]
public class ItemData : ScriptableObject
{
    [Header("Basic Info")]
    public string itemID;
    public string itemName;
    public Sprite icon;
    [TextArea]
    public string description;
    public bool isStackable = true;
    public int maxStack = 99;
    public bool isEquipable;
    public int durabilityLossPerUse = 1;
    public GameObject handPrefab;   // Prefab khi cầm trên tay
    public ItemType type;

    public enum ItemType { Consumable, Weapon, Water, Material, Tool, Projectile }
    [Header("Consumable Effects")]
    public float restoreHealth;  // Hồi máu
    public float restoreHunger;  // Hồi no
    public float restoreThirst;  // Hồi khát
    public float useTime = 3f;

    [Header("Weapon / Tool Info")]
    public float attackDamage;
    public int durability = 100;

    [Header("Crafting Info")]
    public bool isCraftMaterial;

    [Header("Cooking Info")]
    public bool canCook = false;
    public ItemData cookResultItem;
    public float cookTime = 5f;

    public bool CanUse()
    {
        return type == ItemType.Consumable;
    }

    public string GetEffectDescription()
    {
        if (type != ItemType.Consumable)
            return "";

        string effect = "";

        if (restoreHealth != 0)
            effect += $"<color=#FF5555>Health {(restoreHealth > 0 ? "+" : "")}{restoreHealth}</color>\n";
        if (restoreHunger != 0)
            effect += $"<color=#FFA500>Hunger {(restoreHunger > 0 ? "+" : "")}{restoreHunger}</color>\n";
        if (restoreThirst != 0)
            effect += $"<color=#00BFFF>Thirst {(restoreThirst > 0 ? "+" : "")}{restoreThirst}</color>\n";

        return effect.TrimEnd('\n');
    }
}
