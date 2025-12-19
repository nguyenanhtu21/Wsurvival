using UnityEngine;
using System;

public class Campfire : MonoBehaviour, IInteractable
{
    public ParticleSystem fire;
    public bool isBurning = false;
    public ItemData fuel;
    public int fuelRequireQuantity = 5;
    public int currentFuelQty = 0;
    public float fireTime = 60f;
    private float fireTimer = 0f;
    public HeatSource heatSource;
    public Light fireLight;

    // Events để UI lắng nghe
    public static event Action<Campfire> OnCampfireInteracted;
    public event Action<int, int> OnFuelUpdated;
    public event Action<bool> OnBurningStateChanged;

    void Start()
    {
        if (heatSource == null)
            heatSource = GetComponent<HeatSource>();
        if (fireLight == null)
            fireLight = GetComponent<Light>();
    }

    void Update()
    {
        if (isBurning)
        {
            fireTimer -= Time.deltaTime;
            if (fireTimer <= 0f)
            {
                ExtinguishFire();
            }
        }
    }

    public string GetPrompt()
    {
        return isBurning ? "[E] Cook" : "[E] Build a fire";
    }

    public void Interact(GameObject interactor)
    {
        OnCampfireInteracted?.Invoke(this);
    }

    public void AddFuel()
    {
        if (currentFuelQty >= fuelRequireQuantity) return;

        int fuelNeeded = fuelRequireQuantity - currentFuelQty;
        int fuelQtyInInventory = InventoryManager.Instance.GetItemCount(fuel);

        if (fuelQtyInInventory > 0)
        {
            int fuelToAdd = Mathf.Min(fuelNeeded, fuelQtyInInventory);
            currentFuelQty += fuelToAdd;
            InventoryManager.Instance.RemoveItem(fuel, fuelToAdd);

            OnFuelUpdated?.Invoke(currentFuelQty, fuelRequireQuantity);
        }
    }

    public void BuildFire()
    {
        if (!isBurning && currentFuelQty >= fuelRequireQuantity)
        {
            fire.Play();
            isBurning = true;
            heatSource.isActive = true;
            fireLight.enabled = true;
            fireTimer = fireTime;
            OnBurningStateChanged?.Invoke(true);
        }
    }

    private void ExtinguishFire()
    {
        fire.Stop();
        isBurning = false;
        fireLight.enabled = false;
        heatSource.isActive = false;
        currentFuelQty = 0;
        OnBurningStateChanged?.Invoke(false);
        OnFuelUpdated?.Invoke(0, fuelRequireQuantity);
    }
}