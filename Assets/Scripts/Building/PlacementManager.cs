using UnityEngine;

public class PlacementManager : MonoBehaviour
{
    public static PlacementManager Instance;

    private BuildingRecipe currentRecipe;
    private GameObject currentPreview;
    private BuildingPreview previewScript;
    private bool isPlacing = false;
    private float rotationY = 0f;

    private Camera mainCam;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        mainCam = Camera.main;
    }

    public void StartPlacement(BuildingRecipe recipe)
    {
        if (recipe == null || recipe.previewPrefab == null)
        {
            Debug.LogWarning("Recipe hoặc previewPrefab null!");
            return;
        }
        UIManager.Instance.ToggleFeatureUI();
        CancelPlacement();

        currentRecipe = recipe;
        currentPreview = Instantiate(recipe.previewPrefab);
        previewScript = currentPreview.GetComponent<BuildingPreview>();
        isPlacing = true;
    }

    private void Update()
    {
        if (!isPlacing) return;

        HandlePlacement();
    }

    private void HandlePlacement()
    {
        Ray ray = mainCam.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 100f, LayerMask.GetMask("Ground")))
        {
            Vector3 targetPos = hit.point;

            if (currentRecipe.snapToGrid)
            {
                targetPos.x = Mathf.Round(targetPos.x / currentRecipe.gridSize) * currentRecipe.gridSize;
                targetPos.z = Mathf.Round(targetPos.z / currentRecipe.gridSize) * currentRecipe.gridSize;
            }

            currentPreview.transform.position = targetPos;
            currentPreview.transform.rotation = Quaternion.Euler(0, rotationY, 0);

            bool isValid = IsPlacementValid(targetPos);
            previewScript.SetValid(isValid);

            if (isValid && Input.GetMouseButtonDown(0))
            {
                PlaceBuilding(targetPos, Quaternion.Euler(0, rotationY, 0));
            }

            else if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
            {
                CancelPlacement();
            }
        }

        // Xoay
        if (Input.GetKey(KeyCode.R))
            rotationY -= 90 * Time.deltaTime;
        if (Input.GetKey(KeyCode.E))
            rotationY += 90 * Time.deltaTime;
    }

    private bool IsPlacementValid(Vector3 position)
    {
        Vector3 halfExtents = currentRecipe.footprintSize * 0.5f;
        Vector3 boxCenter = position + Vector3.up * halfExtents.y;
        int mask = ~LayerMask.GetMask("Ground");
        Collider[] overlaps = Physics.OverlapBox(boxCenter, halfExtents, Quaternion.identity, mask);

        return overlaps.Length == 0;
    }


    private void PlaceBuilding(Vector3 pos, Quaternion rot)
    {
        Instantiate(currentRecipe.buildPrefab, pos, rot);
        CancelPlacement();
    }

    public void CancelPlacement()
    {
        if (currentPreview != null)
            Destroy(currentPreview);

        currentRecipe = null;
        currentPreview = null;
        isPlacing = false;
    }
}
