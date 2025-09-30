using UnityEngine;

/// <summary>
/// Simple player movement controller - Phase 1 of fresh start
/// Just basic WASD movement and mouse look, nothing fancy
/// </summary>
public class SimplePlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float mouseSensitivity = 2f;
    public float jumpHeight = 1f;
    public float gravity = 10f;

    private CharacterController characterController;
    private Camera playerCamera;
    private float verticalRotation = 0;
    private float verticalVelocity = 0;

    void Start()
    {
        // Get components
        characterController = GetComponent<CharacterController>();
        playerCamera = GetComponentInChildren<Camera>();

        // Lock cursor
        Cursor.lockState = CursorLockMode.Locked;

        Debug.Log("Simple Player Controller initialized - WASD to move, mouse to look, SPACE to jump");
    }

    void Update()
    {
        HandleMovement();
        HandleMouseLook();
    }

    void HandleMovement()
    {
        // Get input
        float horizontal = Input.GetAxis("Horizontal"); // A/D
        float vertical = Input.GetAxis("Vertical");     // W/S

        // Calculate movement direction (horizontal only)
        Vector3 direction = transform.right * horizontal + transform.forward * vertical;

        // Handle jumping
        if (characterController.isGrounded)
        {
            // Reset vertical velocity when on ground
            verticalVelocity = -2f; // Small downward force to keep grounded

            // Jump input
            if (Input.GetButtonDown("Jump")) // Space bar
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * 2f * gravity);
                Debug.Log("Jump!");
            }
        }
        else
        {
            // Apply gravity when in air
            verticalVelocity -= gravity * Time.deltaTime;
        }

        // Apply vertical movement
        direction.y = verticalVelocity;

        // Move
        characterController.Move(direction * moveSpeed * Time.deltaTime);
    }

    void HandleMouseLook()
    {
        // Get mouse input
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Rotate left/right (Y axis)
        transform.Rotate(Vector3.up * mouseX);

        // Rotate up/down (X axis) - on camera only
        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, -90f, 90f);
        playerCamera.transform.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
    }
}