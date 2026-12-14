using System;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public int Wood {  get; private set; }
    public int Scrap { get; private set; }
    public int Leather { get; private set; }
    public int Parts { get; private set; }
    
    public int TotalPartsCollected { get; private set; }
    public event Action OnInventoryChanged;
    public event Action<int> OnPartCollected;
    public void AddRessource(RessourceType type, int amount)
    {
        if (amount <= 0) return;

        switch(type)
        {
            case RessourceType.Wood:
                Wood += amount;
                break;
            case RessourceType.Scrap:
                Scrap += amount; 
                break;
            case RessourceType.Leather:
                Leather += amount;
                break;
            case RessourceType.Parts:
                Parts += amount;
                TotalPartsCollected += amount;

                OnPartCollected?.Invoke(TotalPartsCollected);
                break;

        }

        OnInventoryChanged?.Invoke();
    }

    public bool HasRessource(RessourceType type, int amount)
    {
        if(amount <= 0) return false;

        switch(type)
        {
            case RessourceType.Wood:
                return Wood >= amount;
            
            case RessourceType.Scrap:
                return Scrap >= amount;

            case RessourceType.Leather:
                return Leather >= amount;

            case RessourceType.Parts:
                return Parts >= amount;

            default: return false;
        }
    }

    public bool RemoveRessource(RessourceType type, int amount)
    {
        if(!HasRessource(type, amount)) return false;

        switch(type)
        {
            case RessourceType.Wood:
                Wood -= amount;
                break;
            case RessourceType.Scrap:
                Scrap -= amount;
                break;
            case RessourceType.Leather:
                Leather -= amount;
                break;
            case RessourceType.Parts:
                Parts -= amount;
                break;
        }

        OnInventoryChanged?.Invoke();

        return true;
    }
}
