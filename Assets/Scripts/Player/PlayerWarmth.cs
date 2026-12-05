using System;
using UnityEngine;

public class PlayerWarmth : MonoBehaviour
{
    [SerializeField] private float maxWarmth = 100f;
    [SerializeField] private float outsideLossRate = 0.5f;
    [SerializeField] private float insideLossRate = 0.1f;
    [SerializeField] private float warmthGainRate = 2f;

    public float CurrentWarmth {  get; private set; }

    [field: SerializeField] public bool isInside {  get; private set; }
    [field: SerializeField] public bool isHeated { get; private set; }

    public event Action OnWarmthChanged;

    private void Awake()
    {
        CurrentWarmth = maxWarmth;
    }

    private void Update()
    {
        if (isInside && isHeated)
        {
            ChangeWarmth(warmthGainRate * Time.deltaTime);
        } else if(isInside)
        {
            ChangeWarmth(-insideLossRate * Time.deltaTime);
        } else
        {
            ChangeWarmth(-outsideLossRate * Time.deltaTime);
        }
    }
    public void ChangeWarmth(float amount)
    {
        float newWarmth = Mathf.Clamp(CurrentWarmth + amount, 0f, maxWarmth);

        if (newWarmth == CurrentWarmth) return;

        CurrentWarmth = newWarmth;

        OnWarmthChanged?.Invoke();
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
}
