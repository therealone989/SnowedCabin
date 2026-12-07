using System;
using UnityEngine;

public class PlayerWarmth : MonoBehaviour
{
    [SerializeField] private float maxWarmth = 100f;
    [SerializeField] private float outsideLossRate = 0.5f;
    [SerializeField] private float insideLossRate = 0.1f;
    [SerializeField] private float warmthGainRate = 2f;

    [Header("Cold Damage")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private float coldDamage = 5f;
    [SerializeField] private float coldDamageInterval = 3f;

    [Header("Weather Settings")]
    [SerializeField] private WeatherManager weatherManager;
    [SerializeField, Min(1f)] private float maxColdMultiplier = 3f;
    
    [Header("Insulation Settings")]
    [SerializeField] private CabinInsulation cabinInsulation;

    [SerializeField, Min(1f)]
    private float maxInsideLossMultiplier = 5f;

    [SerializeField, Range(0f, 1f)]
    private float minWarmthGainMultiplier = 0.15f;

    private float coldDamageTimer;
    private bool isPaused;

    public float CurrentWarmth {  get; private set; }

    public bool isInside {  get; private set; }
    public bool isHeated { get; private set; }

    public event Action OnWarmthChanged;

    private void Awake()
    {
        CurrentWarmth = maxWarmth;
    }

    private void Update()
    {
        if (isPaused)
        {
            return;
        }
        if (isInside && isHeated)
        {
            ChangeWarmth(warmthGainRate * GetWarmthGainMultiplier() * Time.deltaTime);
        } else if(isInside)
        {
            ChangeWarmth(-insideLossRate * GetInsideColdMultiplier() * Time.deltaTime);
        } else
        {
            ChangeWarmth((GetOutsideColdMultiplier() * -outsideLossRate)  * Time.deltaTime);
        }

        TakeColdDamage();
    }
    public void ChangeWarmth(float amount)
    {
        float newWarmth = Mathf.Clamp(CurrentWarmth + amount, 0f, maxWarmth);

        if (newWarmth == CurrentWarmth) return;

        CurrentWarmth = newWarmth;

        OnWarmthChanged?.Invoke();
    }

    private void TakeColdDamage()
    {
        if(CurrentWarmth <= 0f)
        {
            coldDamageTimer += Time.deltaTime;

            if(coldDamageTimer >= coldDamageInterval)
            {
                playerHealth.TakeDamage(coldDamage);
                coldDamageTimer = 0f;
            }
        } else
        {
            coldDamageTimer = 0f;
        }
    }
    public void SetInside(bool value)
    {
        isInside = value;
    }

    public void SetHeated(bool value) {
        isHeated = value; 
    }

    public float GetWarmthNormalized()
    {
        return CurrentWarmth / maxWarmth;
    }

    private float GetOutsideColdMultiplier()
    {
        float weatherMultiplier = Mathf.Lerp(1f, maxColdMultiplier, weatherManager.WeatherIntensity);
        return weatherMultiplier;
    }

    public void SetPaused(bool paused)
    {
        isPaused = paused;
    }

    private float GetInsideColdMultiplier()
    {
        return Mathf.Lerp(1f,maxInsideLossMultiplier, cabinInsulation.HeatLeak);
    }

    private float GetWarmthGainMultiplier()
    {
        return Mathf.Lerp(1f, minWarmthGainMultiplier, cabinInsulation.HeatLeak);
    }
}
