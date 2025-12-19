using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/Equip Data")]
public class EquipData : ScriptableObject
{
    public List<EquipSlotData> slots = new List<EquipSlotData>(4);
}
