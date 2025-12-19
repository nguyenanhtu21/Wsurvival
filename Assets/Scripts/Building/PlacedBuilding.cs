using UnityEngine;

[System.Serializable]
public class PlacedBuilding
{
    public string recipeName;
    public Vector3 position;
    public Quaternion rotation;

    public PlacedBuilding(string name, Vector3 pos, Quaternion rot)
    {
        recipeName = name;
        position = pos;
        rotation = rot;
    }
}
