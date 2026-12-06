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
    [SerializeField] private float maxFogDensity = 0.045f;
    [SerializeField] private float indoorTransitionSpeed = 1f;
    private float indoorBlend = 0f;
    [Header("Indoor Settings")]
    [SerializeField] private float indoorFogMultiplier = 0.1f;
    private bool isIndoors;
    public bool IsInDoors => isIndoors;

    [Header("Audio Settings")]
    [SerializeField] private AudioSource coldWindAudio;
    [SerializeField] private AudioSource blizzardWindAudio;
    [SerializeField] private float minColdWindVolume = 0.15f;
    [SerializeField] private float maxColdWindVolume = 0.4f;
    [SerializeField] private float maxBlizzardVolume = 0.8f;
    [SerializeField] private AudioLowPassFilter coldWindFilter;
    [SerializeField] private AudioLowPassFilter blizzardWindFilter;
    [SerializeField] private float outdoorCutoff = 22000f;
    [SerializeField] private float indoorCutoff = 800f;
    [SerializeField] private float indoorVolumeMultiplier = 0.25f;

    [Header("Weather Progression")]
    [SerializeField] private AnimationCurve weatherIntensityCurve;
    [SerializeField] private DayNightCycle dayNightCycle;

    [Header("Snow Color Settings")]
    [SerializeField] private Gradient snowColorGradient;
    [SerializeField] private Material snowMaterial;
    public float WeatherIntensity => weatherIntensity;

    public float CurrentWindSpeed => Mathf.Lerp(minWindSpeed, maxWindSpeed, weatherIntensity);

    public float CurrentFallSpeed => Mathf.Lerp(minFallSpeed, maxFallSpeed, weatherIntensity);

    public void SetWeatherIntensity(float intensity)
    {
        weatherIntensity = Mathf.Clamp01(intensity);
    }
    private void Update()
    {
        UpdateWeatherProgression();
        UpdateIndoorBlend();
        UpdateIndoorAudio();
        UpdateSnow();
        UpdateSnowColor();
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
        float fogDensity = Mathf.Lerp(minFogDensity, maxFogDensity, weatherIntensity);

        fogDensity *= Mathf.Lerp(1f, indoorFogMultiplier, indoorBlend);

        RenderSettings.fogDensity = fogDensity;
    }

    private void UpdateWindAudio()
    {
        float volumeMultiplier = Mathf.Lerp(1f, indoorVolumeMultiplier, indoorBlend);
        float blizzardIntensity = weatherIntensity * weatherIntensity;

        coldWindAudio.volume = Mathf.Lerp(maxColdWindVolume, minColdWindVolume, weatherIntensity);

        blizzardWindAudio.volume = Mathf.Lerp(0f, maxBlizzardVolume, blizzardIntensity);
        coldWindAudio.volume *= volumeMultiplier;
        blizzardWindAudio.volume *= volumeMultiplier;
    }

    public void SetInDoors(bool inDoors)
    {
        isIndoors = inDoors;
    }


    private void UpdateIndoorBlend()
    {
        float target = isIndoors ? 1f : 0f;
        indoorBlend = Mathf.MoveTowards(indoorBlend, target, indoorTransitionSpeed * Time.deltaTime);
    }

    private void UpdateIndoorAudio()
    {
        float cutoff = Mathf.Lerp(outdoorCutoff, indoorCutoff, indoorBlend);
        coldWindFilter.cutoffFrequency = cutoff;
        blizzardWindFilter.cutoffFrequency = cutoff;
    }
    private void UpdateWeatherProgression()
    {
        SetWeatherIntensity(weatherIntensityCurve.Evaluate(dayNightCycle.DayProgress));
    }

    private void UpdateSnowColor()
    {
        Color snowColor = snowColorGradient.Evaluate(dayNightCycle.DayProgress);
        snowMaterial.SetColor("_Color", snowColor);
    }
}
