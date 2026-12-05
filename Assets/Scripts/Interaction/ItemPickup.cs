using UnityEngine;

public class ItemPickup : MonoBehaviour, IInteractable
{

    [SerializeField] private RessourceType ressourceType;
    [SerializeField] private int amount = 1;

    private PlayerInventory playerInventory;

    void Start()
    {
        playerInventory = FindFirstObjectByType<PlayerInventory>();
    }

    public void Interact()
    {
        if (playerInventory == null) return;

        playerInventory.AddRessource(ressourceType, amount);

        Destroy(gameObject);
    }

   
}
