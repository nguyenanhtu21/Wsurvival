using UnityEngine;
using System.Collections;

public class Crossbow : MonoBehaviour
{
    [Header("References")]
    public Animator animator;
    public Transform firePoint;
    public GameObject boltPrefab;
    public ItemData boltItem;

    [Header("Settings")]
    public float shootCooldown = 1.0f;
    public float reloadTime = 1.5f;
    public float boltSpeed = 40f;
    public float aimDelay = 0.25f;

    private bool isReloading = false;
    private bool isAiming = false;
    private bool hasBoltLoaded = false;
    private float lastShootTime = -999f;
    private float aimStartTime = -999f;

    private readonly int AimHash = Animator.StringToHash("isAiming");
    private readonly int ShootHash = Animator.StringToHash("Aim Shoot");
    private readonly int ReloadHash = Animator.StringToHash("Reload");

    void Start()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        TryLoadBoltAtStart();
    }

    void Update()
    {
        HandleInput();
    }

    void HandleInput()
    {
        if (Input.GetMouseButtonDown(1))
        {
            isAiming = true;
            animator.SetBool(AimHash, true);
            aimStartTime = Time.time;
        }
        else if (Input.GetMouseButtonUp(1))
        {
            isAiming = false;
            animator.SetBool(AimHash, false);
            aimStartTime = -999f;
        }

        if (Input.GetMouseButtonDown(0) && !isReloading && hasBoltLoaded)
        {
            bool readyToShoot = isAiming && (Time.time - aimStartTime >= aimDelay);
            if (readyToShoot && Time.time - lastShootTime >= shootCooldown)
            {
                Shoot();
            }
        }

        if (Input.GetKeyDown(KeyCode.R) && !isReloading)
        {
            StartCoroutine(ReloadRoutine());
        }
    }

    void Shoot()
    {
        if (boltItem == null || InventoryManager.Instance == null)
        {
            Debug.LogWarning("Bolt Item hoặc InventoryManager chưa được gán!");
            return;
        }

        if (!InventoryManager.Instance.HasItem(boltItem))
        {
            Debug.Log("Hết bolt trong kho, không thể bắn!");
            hasBoltLoaded = false;
            return;
        }

        InventoryManager.Instance.RemoveItem(boltItem, 1);

        lastShootTime = Time.time;
        hasBoltLoaded = false;
        animator.ResetTrigger(ShootHash);
        animator.SetTrigger(ShootHash);
    }

    public void FireProjectile()
    {
        if (boltPrefab == null || firePoint == null) return;

        GameObject bolt = Instantiate(boltPrefab, firePoint.position, firePoint.rotation);
        ReduceDurabilityOnUse();
        Rigidbody rb = bolt.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = firePoint.right * boltSpeed;
            bolt.transform.up = rb.linearVelocity.normalized;
        }

        SoundManager.Instance.PlayCrossbowShoot();
    }



    private IEnumerator ReloadRoutine()
    {
        isReloading = true;

        if (boltItem == null || InventoryManager.Instance == null)
        {
            Debug.LogWarning("Bolt Item hoặc InventoryManager chưa được gán!");
            isReloading = false;
            yield break;
        }

        // Kiểm tra có bolt trong inventory không
        if (!InventoryManager.Instance.HasItem(boltItem))
        {
            Debug.Log("Không còn bolt để nạp!");
            isReloading = false;
            yield break;
        }

        animator.ResetTrigger(ReloadHash);
        animator.SetTrigger(ReloadHash);
        SoundManager.Instance.PlayCrossbowReload();

        yield return new WaitForSeconds(reloadTime);

        // Khi reload xong, nạp đạn
        if (InventoryManager.Instance.HasItem(boltItem))
        {
            hasBoltLoaded = true;
        }
        else
        {
            Debug.Log("Hết bolt trong kho sau reload!");
            hasBoltLoaded = false;
        }

        isReloading = false;
    }

    private void TryLoadBoltAtStart()
    {
        if (boltItem == null || InventoryManager.Instance == null)
        {
            hasBoltLoaded = false;
            return;
        }

        hasBoltLoaded = InventoryManager.Instance.HasItem(boltItem);
    }

    private void ReduceDurabilityOnUse()
    {
        int index = EquipManager.Instance.currentIndex;

        if (index < 0)
            return;

        var slot = EquipManager.Instance.equipData.slots[index];
        if (slot == null || slot.IsEmpty) return;

        int loss = slot.item.durabilityLossPerUse > 0 ? slot.item.durabilityLossPerUse : 1;

        EquipManager.Instance.ReduceDurability(index, loss);
    }
}
