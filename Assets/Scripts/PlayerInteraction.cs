using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float interactDistance = 3f;
    [SerializeField] private InputActionReference interactReference;


    void Update()
    {
        if(interactReference.action.WasPressedThisFrame())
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
    }

    private void TryInteract()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        if(Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();

            if(interactable != null)
            {
                interactable.Interact();
            }
        }
    }
}
