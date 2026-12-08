using UnityEngine;
using System;

public class Repairable : MonoBehaviour
{
    [Header("Repair Settings")]
    [SerializeField] private string objectName = "Window";

    [SerializeField, Min(1)]
    private int requiredScrap = 5;

    [SerializeField, Range(0f, 100f)]
    private float startCondition = 100f;

    [SerializeField, Min(0.1f)]
    private float repairTimePerScrap = 1f;
    
    [Header("Audio Settings")]
    [SerializeField] private AudioClip repairClip;

    [SerializeField] private bool hideUIWhenRepaired;

    public bool HideUIWhenRepaired => hideUIWhenRepaired;
    public AudioClip RepairClip => repairClip;

    private float currentCondition;

    public string ObjectName => objectName;
    public float CurrentCondition => currentCondition;
    public int RequiredScrap => requiredScrap;
    public float RepairTimePerScrap => repairTimePerScrap;

    public bool IsFullyRepaired => currentCondition >= 99.999f;
    public float ConditionPerScrap => 100f / requiredScrap;

    public event Action OnConditionChanged;

    private void Awake()
    {
        currentCondition = startCondition;
    }

    public void ChangeCondition(float amount)
    {
        float newCondition = Mathf.Clamp(currentCondition + amount, 0f, 100f);

        if (Mathf.Approximately(newCondition, currentCondition))
        {
            return;   
        }

        currentCondition = newCondition;

        OnConditionChanged?.Invoke();
    }

    public bool TryRepair(PlayerInventory inventory)
    {
        if (IsFullyRepaired)
            return false;

        if (!inventory.RemoveRessource(RessourceType.Scrap, 1))
            return false;

        ChangeCondition(ConditionPerScrap);
        Debug.Log($"Condition: {CurrentCondition}%");
        return true;
    }
}