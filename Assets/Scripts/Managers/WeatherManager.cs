using UnityEngine;

public class WeatherManager : MonoBehaviour
{
    public static WeatherManager Instance;

    public enum WeatherType { Clear, Rain, Fog, Storm }
    public WeatherType currentWeather;

    [Header("References")]
    public ParticleSystem rainFX;
    public ParticleSystem stormFX;
    public Light directionalLight;
    public Material skyboxClear;
    public Material skyboxCloudy;

    [Header("Fog Settings")]
    public Color clearFogColor = Color.gray;
    public Color rainFogColor = new Color(0.4f, 0.4f, 0.4f);
    public float fogDensityClear = 0.002f;
    public float fogDensityRain = 0.01f;

    void Awake() => Instance = this;

    void Start()
    {
        ApplyWeather(currentWeather);
    }

    public void SetWeather(WeatherType newWeather)
    {
        if (newWeather == currentWeather) return;
        currentWeather = newWeather;
        ApplyWeather(newWeather);
    }

    void ApplyWeather(WeatherType weather)
    {
        RenderSettings.fog = true;

        // Reset effect
        if (rainFX) rainFX.Stop();
        if (stormFX) stormFX.Stop();

        switch (weather)
        {
            case WeatherType.Clear:
                RenderSettings.skybox = skyboxClear;
                RenderSettings.fogColor = clearFogColor;
                RenderSettings.fogDensity = fogDensityClear;
                break;

            case WeatherType.Rain:
                RenderSettings.skybox = skyboxCloudy;
                RenderSettings.fogColor = rainFogColor;
                RenderSettings.fogDensity = fogDensityRain;
                rainFX?.Play();
                break;

            case WeatherType.Fog:
                RenderSettings.skybox = skyboxCloudy;
                RenderSettings.fogColor = rainFogColor;
                RenderSettings.fogDensity = fogDensityRain * 1.5f;
                break;

            case WeatherType.Storm:
                RenderSettings.skybox = skyboxCloudy;
                RenderSettings.fogColor = rainFogColor;
                RenderSettings.fogDensity = fogDensityRain * 2f;
                stormFX?.Play();
                break;
        }
    }
}
