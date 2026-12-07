using System;
using UnityEngine;

[RequireComponent(typeof(Repairable))]
public class RepairDecay : MonoBehaviour
{
    [Header("References")] [SerializeField]
    private WeatherManager weatherManager;

    [Header("Decay Settings")] [SerializeField]
    private float maxDecayRate = 0.1f;

    private Repairable repairable;

    private void Awake()
    {
        repairable = GetComponent<Repairable>();
    }

    private void Update()
    {
        if (repairable.CurrentCondition <= 0f)
        {
            return;
        }
        float decayRate = maxDecayRate * weatherManager.WeatherIntensity;
        repairable.ChangeCondition(-decayRate * Time.deltaTime);
    }
}
