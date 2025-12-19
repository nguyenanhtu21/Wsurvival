using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Building/BuildingDatabase")]
public class BuildingDatabase : ScriptableObject
{
    public List<BuildingRecipe> recipes = new List<BuildingRecipe>();
}