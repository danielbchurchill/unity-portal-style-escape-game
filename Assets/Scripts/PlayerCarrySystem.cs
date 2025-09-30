using UnityEngine;

/// <summary>
/// PlayerCarrySystem - Portal-style object carrying system
/// Handles E key input, object detection, and carrying management
/// Attach this to the player object
/// </summary>
public class PlayerCarrySystem : MonoBehaviour
{
    [Header("Carry Settings")]
    public KeyCode carryKey = KeyCode.E;
    public float interactionRange = 2.5f;
    public LayerMask carryableLayerMask = -1; // All layers by default

    [Header("Detection")]
    public bool showDebugRays = false;

    // Current state
    private CarryableObject currentlyCarriedObject = null;
    private CarryableObject nearbyCarryableObject = null;

    // Player components
    private Transform playerTransform;
    private Camera playerCamera;

    // Detection
    private float lastDetectionTime = 0f;
    private const float DETECTION_INTERVAL = 0.1f; // Check 10 times per second

    void Start()
    {
        playerTransform = transform;
        playerCamera = GetComponentInChildren<Camera>();

        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        Debug.Log("PlayerCarrySystem initialized - Press E to pick up/drop objects");
    }

    void Update()
    {
        HandleCarryInput();
        UpdateCarriedObject();
        DetectNearbyCarryables();
    }

    void HandleCarryInput()
    {
        if (Input.GetKeyDown(carryKey))
        {
            if (currentlyCarriedObject != null)
            {
                // Drop the currently carried object
                DropObject();
            }
            else if (nearbyCarryableObject != null)
            {
                // Pick up the nearby object
                PickupObject(nearbyCarryableObject);
            }
        }
    }

    void UpdateCarriedObject()
    {
        if (currentlyCarriedObject != null)
        {
            // Update the carried object's position relative to player
            Vector3 playerPos = playerTransform.position;
            Vector3 playerForward = playerTransform.forward;
            Vector3 playerRight = playerTransform.right;

            currentlyCarriedObject.SetCarryPosition(playerPos, playerForward, playerRight);
        }
    }

    void DetectNearbyCarryables()
    {
        // Only detect if we're not already carrying something and enough time has passed
        if (currentlyCarriedObject != null) return;
        if (Time.time - lastDetectionTime < DETECTION_INTERVAL) return;

        lastDetectionTime = Time.time;

        CarryableObject previousNearby = nearbyCarryableObject;
        nearbyCarryableObject = null;

        // Find all carryable objects in range
        Collider[] nearbyColliders = Physics.OverlapSphere(playerTransform.position, interactionRange, carryableLayerMask);

        float closestDistance = interactionRange + 1f;
        CarryableObject closestCarryable = null;

        foreach (Collider collider in nearbyColliders)
        {
            CarryableObject carryable = collider.GetComponent<CarryableObject>();
            if (carryable != null && carryable.CanBePickedUp())
            {
                float distance = Vector3.Distance(playerTransform.position, carryable.transform.position);
                if (distance <= carryable.GetPickupRange() && distance < closestDistance)
                {
                    closestDistance = distance;
                    closestCarryable = carryable;
                }
            }
        }

        nearbyCarryableObject = closestCarryable;

        // Update UI prompts
        if (previousNearby != nearbyCarryableObject)
        {
            // Hide prompt from previous object
            if (previousNearby != null)
            {
                previousNearby.ShowPickupPrompt(false);
                previousNearby.ApplyHighlight(false);
            }

            // Show prompt for new object
            if (nearbyCarryableObject != null)
            {
                nearbyCarryableObject.ShowPickupPrompt(true);
                nearbyCarryableObject.ApplyHighlight(true);
            }
        }

        // Debug visualization
        if (showDebugRays && nearbyCarryableObject != null)
        {
            Debug.DrawLine(playerTransform.position, nearbyCarryableObject.transform.position, Color.green, 0.1f);
        }
    }

    void PickupObject(CarryableObject objectToCarry)
    {
        if (objectToCarry == null || !objectToCarry.CanBePickedUp()) return;

        currentlyCarriedObject = objectToCarry;
        currentlyCarriedObject.StartCarrying(playerTransform);

        // Clear nearby object since we're now carrying it
        nearbyCarryableObject = null;

        Debug.Log($"Picked up: {currentlyCarriedObject.name}");
    }

    void DropObject()
    {
        if (currentlyCarriedObject == null) return;

        Debug.Log($"Dropped: {currentlyCarriedObject.name}");

        currentlyCarriedObject.StopCarrying();
        currentlyCarriedObject = null;
    }

    // Public methods for external access
    public bool IsCarryingSomething()
    {
        return currentlyCarriedObject != null;
    }

    public CarryableObject GetCarriedObject()
    {
        return currentlyCarriedObject;
    }

    public void ForceDropObject()
    {
        if (currentlyCarriedObject != null)
        {
            DropObject();
        }
    }

    // Visualize interaction range in Scene view
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, interactionRange);

        if (currentlyCarriedObject != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, currentlyCarriedObject.transform.position);
        }

        if (nearbyCarryableObject != null && currentlyCarriedObject == null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, nearbyCarryableObject.transform.position);
        }
    }
}