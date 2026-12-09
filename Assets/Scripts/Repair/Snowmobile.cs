using Mono.Cecil;
using UnityEngine;

[RequireComponent(typeof(Repairable))]
public class Snowmobile : MonoBehaviour, IInteractable, IInteractionPrompt
{
    [Header("References")]
    [SerializeField] private PlayerInventory playerInventory;

    [Header("Snowmobile Settings")]
    [SerializeField, Min(1)] private int requiredParts = 3;
    
    [SerializeField] private GameManager gameManager;

    private Repairable repairable;
    private int installedParts;

    public int RequiredParts => requiredParts;
    public int InstalledParts => installedParts;
    
    public bool HasAllParts => installedParts >= requiredParts;
    public bool IsReadyToEscape => repairable.IsFullyRepaired && HasAllParts;
    
    public string InteractionName => $"Snowmobile ({installedParts}/{requiredParts} Parts)";

    public string InteractionPrompt
    {
        get
        {
            if (IsReadyToEscape)
                return "Escape";

            if (!repairable.IsFullyRepaired)
                return "Not repaired";

            if (playerInventory.Parts == 0)
                return "Missing Parts";

            return "Install Part";
        }
    }

    private void Awake()
    {
        repairable = GetComponent<Repairable>();
    }
    
    public void Interact()
    {
        if (!repairable.IsFullyRepaired)
        {
            return;
        }

        if (IsReadyToEscape)
        {
            Escape();
        }
        else
        {
            InstallPart();
        }
    }
    private void InstallPart()
    {
        if (HasAllParts)
            return;

        if (playerInventory.RemoveRessource(RessourceType.Parts, 1))
        {
            installedParts++;
        }
    }

    private void Escape()
    {
        gameManager.WinGame();
    }
    
}