using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] InputActionReference moveReference;
    [SerializeField] InputActionReference jumpReference;
    [SerializeField] InputActionReference sprintReference;
    [SerializeField] private Transform cameraTransform;

    [Header("Movement")]
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float sprintSpeed = 8f;
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private float gravity = -20f;

    private float verticalVelocity;
    private bool isGrounded;
    private CharacterController characterController;

    Vector3 direction;
    Vector3 velocity;

    private void Start()
    {
        characterController = GetComponent<CharacterController>();

    }
    private void OnEnable()
    {
        moveReference.action.Enable();
        jumpReference.action.Enable();
        sprintReference.action.Enable();
    }

    private void OnDisable()
    {
        moveReference.action.Disable();
        jumpReference.action.Disable();
        sprintReference.action.Disable();
    }

    // Update is called once per frame
    void Update()
    {
        Walk();
        ApplyGravity();
        Jump();
    }

    private void Walk()
    {
        Vector2 input = moveReference.action.ReadValue<Vector2>();

        direction = (transform.forward * input.y + transform.right * input.x).normalized;

        if (sprintReference.action.IsPressed())
        {
            velocity = direction * sprintSpeed;
        }
        else
        {
            velocity = direction * moveSpeed;
        }

        velocity.y = verticalVelocity;

        characterController.Move(velocity * Time.deltaTime);

    }
    private void ApplyGravity()
    {
        isGrounded = characterController.isGrounded;

        if (isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;
    }
    private void Jump()
    {
        if (isGrounded && jumpReference.action.WasPressedThisFrame())
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }


}
