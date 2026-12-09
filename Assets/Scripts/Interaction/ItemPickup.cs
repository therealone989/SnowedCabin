using UnityEngine;

public class ItemPickup : MonoBehaviour, IInteractable, IInteractionPrompt
{

    [SerializeField] private RessourceType ressourceType;
    [SerializeField] private int amount = 1;
    public string InteractionName => $"{ressourceType} x{amount}";

    public string InteractionPrompt => "Pick Up";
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
