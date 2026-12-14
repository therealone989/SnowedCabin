using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float interactDistance = 3f;
    [SerializeField] private InputActionReference interactReference;
    [SerializeField] private PlayerRepair playerRepair;
    [SerializeField] private PlayerConsumable playerConsumable;
    private IInteractable currentInteractable;
    public IInteractable CurrentInteractable => currentInteractable;
    private void Update()
    {
        if(Time.timeScale == 0) return;
        UpdateTarget();

        Repairable target = playerRepair.CurrentTarget;

        bool canInteract = target == null || target.IsFullyRepaired;

        playerRepair.UpdateRepair(interactReference.action.IsPressed());

        if (canInteract && interactReference.action.WasPressedThisFrame())
        {
            TryInteract();
        }
    }

    private void OnEnable()
    {
        interactReference.action.Enable();
    }

    private void OnDisable()
    {
        interactReference.action.Disable();
        
        currentInteractable = null;
        playerRepair.SetTarget(null);
        playerRepair.CancelRepair();
    }

    private void TryInteract()
    {
        if (currentInteractable != null)
        {
            currentInteractable.Interact();
        }
        else
        {
            playerConsumable.TryUseConsumable();
        }
    }
    
    private void UpdateTarget()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            currentInteractable = hit.collider.GetComponentInParent<IInteractable>();
            Repairable repairable = hit.collider.GetComponentInParent<Repairable>();
            playerRepair.SetTarget(repairable);
        }
        else
        {
            currentInteractable = null;
            playerRepair.SetTarget(null);
        }
    }
}
