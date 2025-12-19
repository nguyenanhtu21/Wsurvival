using UnityEngine;

public class BuildingPreview : MonoBehaviour
{
    public Material validMat;
    public Material invalidMat;
    private bool lastState = true;
    private Renderer[] renderers;

    private void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();
    }

    public void SetValid(bool isValid)
    {
        if (lastState == isValid) return;
        lastState = isValid;

        foreach (var r in renderers)
        {
            r.material = isValid ? validMat : invalidMat;
        }
    }
}
