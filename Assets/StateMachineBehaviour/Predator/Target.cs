using System.Collections.Generic;
using UnityEngine;

public static class Target
{
    public static List<string> listTargetTag = new List<string> { "Player", "Prey" };
    public static Transform FindClosestTarget(Vector3 fromPosition, List<string> targetTags , float detectionRadius)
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