using UnityEngine;

public class EffectManager : MonoBehaviour
{
    public static EffectManager Instance;

    [Header("Particle Effects")]
    public ParticleSystem woodImpactFX;
    public ParticleSystem rockImpactFX;
    public ParticleSystem fleshImpactFX;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void PlayImpactFX(string type, Vector3 position)
    {
        ParticleSystem prefab = null;

        switch (type)
        {
            case "Wood":
                prefab = woodImpactFX;
                break;
            case "Rock":
                prefab = rockImpactFX;
                break;
            case "Flesh":
                prefab = fleshImpactFX;
                break;
        }

        if (prefab == null)
        {
            Debug.LogWarning($"Không tìm thấy FX cho loại: {type}");
            return;
        }

        ParticleSystem fxInstance = Instantiate(prefab, position, Quaternion.identity);
        fxInstance.Play();
        Destroy(fxInstance.gameObject, fxInstance.main.duration + fxInstance.main.startLifetime.constantMax);
    }
}

