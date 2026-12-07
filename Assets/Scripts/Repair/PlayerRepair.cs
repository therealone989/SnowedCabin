using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerRepair : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInventory playerInventory;

    private Repairable currentTarget;
    private float repairTimer;
    private bool isRepairing;
    
    public Repairable CurrentTarget => currentTarget;
    public bool IsRepairing => isRepairing;

    public void SetTarget(Repairable target)
    {
        if (target == currentTarget)
        {
            return;
        }
        CancelRepair();
        currentTarget = target;
    }

    public void CancelRepair()
    {
        repairTimer = 0f;
        isRepairing = false;
    }

    private bool CanRepair()
    {
        if (currentTarget == null)
        {
            return false;
        }

        if (currentTarget.IsFullyRepaired)
        {
            return false;
        }

        return playerInventory.HasRessource(RessourceType.Scrap, 1);
    }

    public void UpdateRepair(bool isHoldingInteract)
    {
        if (!isHoldingInteract || !CanRepair())
        {
            CancelRepair();
            return;
        }
        isRepairing = true;
        repairTimer += Time.deltaTime;

        if (repairTimer >= currentTarget.RepairTimePerScrap)
        {

            if (currentTarget.TryRepair(playerInventory))
            {
                repairTimer = 0f;
            }
            else
            {
                CancelRepair();
            }
            
        }
    }

    public float DisplayedCondition
    {
        get
        {
            if (currentTarget == null)
            {
                return 0f;
            }
            
            float condition = currentTarget.CurrentCondition;

            if (!isRepairing)
            {
                return condition;
            }
            
            float progress = Mathf.Clamp01(repairTimer / currentTarget.RepairTimePerScrap);
            
            float repairAmount = Mathf.Min(currentTarget.ConditionPerScrap,100f - condition);
            return condition + repairAmount * progress;
        }
    }
}
