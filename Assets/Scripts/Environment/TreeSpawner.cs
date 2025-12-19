using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class TreeSpawner : MonoBehaviour
{
    public GameObject treePrefab;
    public LayerMask groundMask = 1;
    public float brushRadius = 3f;
    public int density = 5;
    public float minScale = 0.9f;
    public float maxScale = 1.2f;
    public float randomRotationY = 360f;
}
