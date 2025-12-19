using System.Collections.Generic;
using UnityEngine;

public static class Threat
{
    public static List<string> listThreatTag = new List<string> { "Player", "Predator" };
    public static Transform FindClosestThreat(Vector3 fromPosition, List<string> targetTags , float detectionRadius)
    {
        float closestDist = Mathf.Infinity;
        Transform closest = null;

        foreach (string tag in targetTags)
        {
            GameObject[] candidates = GameObject.FindGameObjectsWithTag(tag);
            foreach (GameObject c in candidates)
            {
                float dist = Vector3.Distance(fromPosition, c.transform.position);
                if (dist < closestDist && dist <= detectionRadius)
                {
                    closestDist = dist;
                    closest = c.transform;
                }
            }
        }

        return closest;
    }
}