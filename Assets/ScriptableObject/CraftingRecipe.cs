using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Data/Crafting Recipe")]
public class CraftingRecipe : ScriptableObject
{
    public ItemData resultItem;
    public int resultAmount = 1;
    public float craftTime = 5f;

    [System.Serializable]
    public class Ingredient
    {
        public ItemData item;
        public int requiredAmount = 1;
    }

    public List<Ingredient> ingredients = new List<Ingredient>();
}
