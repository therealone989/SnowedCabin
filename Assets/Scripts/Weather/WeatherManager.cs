using UnityEngine;

public class WeatherManager : MonoBehaviour
{
    [Header ("References")]
    [SerializeField] private ParticleSystem snowParticles;

    [Header ("Weather")]
    [SerializeField, Range (0f, 1f)]
    private float weatherIntensity = 0f;

    [Header("Snow Settings")]
    [SerializeField] private float minEmission = 100f;
    [SerializeField] private float maxEmission = 700f;

    [Header("Wind Settings")]
    [SerializeField] private float minWindSpeed = 0.5f;
    [SerializeField] private float maxWindSpeed = 8f;
    [SerializeField] private float minFallSpeed = 2f;
    [SerializeField] private float maxFallSpeed = 5f;

    [Header("Fog Settings")]
    [SerializeField] private float minFogDensity = 0.002f;
    [SerializeField] private float maxFogDensity = 0.06f;

    [Header("Audio Settings")]
    [SerializeField] private AudioSource coldWindAudio;
    [SerializeField] private AudioSource blizzardWindAudio;

    [SerializeField] private float minColdWindVolume = 0.4f;
    [SerializeField] private float maxColdWindVolume = 0.15f;
    [SerializeField] private float maxBlizzardVolume = 0.8f;

    public float WeatherIntensity => weatherIntensity;

    public float CurrentWindSpeed => Mathf.Lerp(minWindSpeed, maxWindSpeed, weatherIntensity);

    public float CurrentFallSpeed => Mathf.Lerp(minFallSpeed, maxFallSpeed, weatherIntensity);

    public void SetWeatherIntensity(float intensity)
    {
        weatherIntensity = Mathf.Clamp01(intensity);
    }
    private void Update()
    {
        UpdateSnow();
        UpdateWind();
        UpdateFog();
        UpdateWindAudio();
    }
    private void UpdateSnow()
    {
        var emission = snowParticles.emission;
        emission.rateOverTime = Mathf.Lerp(minEmission, maxEmission, weatherIntensity);
    }

    private void UpdateWind()
    {
        var velocity = snowParticles.velocityOverLifetime;

        float windSpeed = Mathf.Lerp(minWindSpeed, maxWindSpeed, weatherIntensity);

        float fallSpeed = Mathf.Lerp(minFallSpeed, maxFallSpeed, weatherIntensity);

        velocity.x = new ParticleSystem.MinMaxCurve(windSpeed * 0.8f,windSpeed * 1.2f);

        velocity.y = new ParticleSystem.MinMaxCurve(-fallSpeed * 1.2f,-fallSpeed * 0.8f);
    }

    private void UpdateFog()
    {
        RenderSettings.fogDensity = Mathf.Lerp(minFogDensity, maxFogDensity, weatherIntensity);
    }

    private void UpdateWindAudio()
    {
        float blizzardIntensity = weatherIntensity * weatherIntensity;

        coldWindAudio.volume = Mathf.Lerp(maxColdWindVolume, minColdWindVolume, weatherIntensity);

        blizzardWindAudio.volume = Mathf.Lerp(0f, maxBlizzardVolume, blizzardIntensity);
    }
}
