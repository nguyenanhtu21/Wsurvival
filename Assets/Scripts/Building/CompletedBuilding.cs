using UnityEngine;

[System.Serializable]
public class CompletedBuilding
{
    public BuildingRecipe recipe;
    public GameObject prefab;

    public CompletedBuilding(BuildingRecipe recipe)
    {
        this.recipe = recipe;
        this.prefab = recipe.buildPrefab;
    }
}
