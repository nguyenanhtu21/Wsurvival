using UnityEngine;

public class HeatSource : MonoBehaviour
{
    [Header("Heat Settings")]
    public float heatRadius = 5f; 
    public float warmAmount = 10f;
    public bool isActive = true;

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.5f, 0f, 0.25f);
        Gizmos.DrawSphere(transform.position, heatRadius);
    }
}
