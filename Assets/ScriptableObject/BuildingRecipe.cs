using UnityEngine;

[CreateAssetMenu(menuName = "Building/BuildingRecipe")]
public class BuildingRecipe : ScriptableObject
{
    [Header("Info")]
    public string displayName;
    public Sprite displayImage;
    [TextArea] public string description;

    [Header("Prefabs")]
    public GameObject buildPrefab;
    public GameObject previewPrefab;

    [Header("Build parameters")]
    public float buildTime = 5f;
    public bool snapToGrid = true;
    public float gridSize = 1f;
    public Vector3 footprintSize = Vector3.one;

    [System.Serializable]
    public class Ingredient
    {
        public ItemData item;
        public int requiredAmount = 1;
    }

    [Header("Requirements")]
    public Ingredient[] ingredients;
}
