using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;

public class OpenDoor : MonoBehaviour, IInteractable
{
    [SerializeField] private float openAngle = -90f;
    [SerializeField] private Transform pivot;
    [SerializeField] private float openSpeed = 3f;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip openDoorAudio;
    [SerializeField] AudioClip closeDoorAudio;
    private Quaternion closedRotation;
    private Quaternion openRotation;

    public bool IsOpen {  get; private set; }

    private void Awake()
    {
        closedRotation = pivot.localRotation;
        openRotation = closedRotation * Quaternion.Euler(0, openAngle, 0);
    }


    private void Update()
    {
        Quaternion targetRotation = IsOpen ? openRotation : closedRotation;
        pivot.localRotation = Quaternion.Slerp(pivot.localRotation, targetRotation, openSpeed * Time.deltaTime);

    }

    public void Interact()
    {
        IsOpen = !IsOpen;
        if(IsOpen)
        {
            audioSource.PlayOneShot(openDoorAudio);
        } else
        {
            audioSource.PlayOneShot(closeDoorAudio);
        }
    }
}
