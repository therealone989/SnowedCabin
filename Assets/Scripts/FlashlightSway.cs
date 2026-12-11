using UnityEngine;

public class FlashlightSway : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform playerCamera;

    [Header("Sway Settings")]
    [SerializeField] private float rotationSpeed = 8f;

    [Header("Bobbing Settings")]
    [SerializeField] private CharacterController characterController;

    [SerializeField] private float idleBobSpeed = 1.5f;
    [SerializeField] private float idleBobAmount = 0.2f;

    [SerializeField] private float walkBobSpeed = 8f;
    [SerializeField] private float walkBobAmount = 1f;

    [SerializeField] private float sprintBobSpeed = 12f;
    [SerializeField] private float sprintBobAmount = 2f;
    [SerializeField] private float sprintThreshold = 6f;

    [SerializeField] private float bobTransitionSpeed = 5f;

    private float currentBobSpeed;
    private float currentBobAmount;
    private float bobTimer;
    private Quaternion currentRotation;

    private void Start()
    {
        currentRotation = playerCamera.rotation;
        currentBobSpeed = idleBobSpeed;
        currentBobAmount = idleBobAmount;
    }

    private void LateUpdate()
    {
        if (Time.timeScale == 0f) return;
        currentRotation = Quaternion.Slerp(currentRotation,playerCamera.rotation, rotationSpeed * Time.deltaTime);
        transform.rotation = currentRotation * CalculateBobbing();
    }

    private Quaternion CalculateBobbing()
    {
        Vector3 velocity = characterController.velocity;
        velocity.y = 0f;
        float movementSpeed = velocity.magnitude;

        bool isMoving = movementSpeed > 0.1f;
        bool isSprinting = movementSpeed >= sprintThreshold;
        float bobSpeed;
        float bobAmount;
        if (isSprinting)
        {
            bobSpeed = sprintBobSpeed;
            bobAmount = sprintBobAmount;
        }
        else if (isMoving)
        {
            bobSpeed = walkBobSpeed;
            bobAmount = walkBobAmount;
        }
        else
        {
            bobSpeed = idleBobSpeed;
            bobAmount = idleBobAmount;
        }
        currentBobSpeed = Mathf.Lerp(currentBobSpeed, bobSpeed, bobTransitionSpeed * Time.deltaTime);
        currentBobAmount = Mathf.Lerp(currentBobAmount, bobAmount, bobTransitionSpeed * Time.deltaTime);
        bobTimer += Time.deltaTime * currentBobSpeed;

        float verticalBob = Mathf.Sin(bobTimer) * currentBobAmount;

        return Quaternion.Euler(verticalBob, 0f, 0f);
    }
}
