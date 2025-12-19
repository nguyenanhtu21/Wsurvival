using UnityEngine;

public class InteractionManager : MonoBehaviour
{
    public static InteractionManager Instance;
    [Header("Interaction Settings")]
    [SerializeField] private float interactRange = 3f;
    [SerializeField] private float interactRadius = 0.8f; // bán kính kiểm tra
    [SerializeField] private Camera playerCamera;

    private IInteractable currentTarget;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }


    void Update()
    {
        CheckForInteractable();

        if (currentTarget != null && Input.GetKeyDown(KeyCode.E))
        {
            currentTarget.Interact(gameObject);
        }
    }

    void CheckForInteractable()
    {
        Vector3 checkOrigin = playerCamera.transform.position + playerCamera.transform.forward * interactRange * 0.5f;

        int layerMask = ~LayerMask.GetMask("Tool");

        Collider[] colliders = Physics.OverlapSphere(checkOrigin, interactRadius, layerMask);

        IInteractable bestInteractable = null;
        float closestDist = Mathf.Infinity;

        foreach (var col in colliders)
        {
            var interactable = col.GetComponent<IInteractable>();
            if (interactable != null)
            {
                float dist = Vector3.Distance(playerCamera.transform.position, col.transform.position);
                if (dist < closestDist)
                {
                    closestDist = dist;
                    bestInteractable = interactable;
                }
            }
        }

        if (bestInteractable != null)
        {
            if (currentTarget != bestInteractable)
            {
                currentTarget = bestInteractable;
                InventoryUI.Instance.ShowPrompt(currentTarget.GetPrompt());
            }
        }
        else
        {
            if (currentTarget != null)
            {
                currentTarget = null;
                InventoryUI.Instance.HidePrompt();
            }
        }
    }

    public void ForceRefreshPrompt()
    {
        if (currentTarget != null)
        {
            InventoryUI.Instance.ShowPrompt(currentTarget.GetPrompt());
        }
    }

    void OnDrawGizmosSelected()
    {
        if (playerCamera == null) return;
        Gizmos.color = Color.yellow;
        Vector3 checkOrigin = playerCamera.transform.position + playerCamera.transform.forward * interactRange * 0.5f;
        Gizmos.DrawWireSphere(checkOrigin, interactRadius);
    }
}
