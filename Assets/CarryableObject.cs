using UnityEngine;

/// <summary>
/// CarryableObject - Portal-style object that can be picked up and carried
/// Simple component that marks an object as carryable and handles its carried state
/// </summary>
public class CarryableObject : MonoBehaviour
{
    [Header("Carry Settings")]
    public float pickupRange = 2f;
    public bool showPrompt = true;
    public string promptText = "Press E to pick up";

    [Header("Carry Position")]
    public Vector3 carryOffset = new Vector3(0f, -0.3f, 1.2f); // In front of player, slightly down

    [Header("Physics Settings")]
    public bool lockPositionUntilPickup = true; // Keeps object at initial position until picked up

    [Header("Visual Effects")]
    public bool highlightWhenNearby = false;
    public Color highlightColor = Color.yellow;

    // State tracking
    private bool isBeingCarried = false;
    private bool hasBeenPickedUpBefore = false;
    private Vector3 initialPosition;
    private Transform originalParent;
    private Vector3 originalLocalScale;
    private Rigidbody objectRigidbody;
    private Collider objectCollider;
    private Material[] originalMaterials;
    private Renderer objectRenderer;

    // UI elements
    private GameObject promptUI;
    private Canvas worldCanvas;
    private UnityEngine.UI.Text promptUIText;

    void Start()
    {
        // Store original state
        originalParent = transform.parent;
        originalLocalScale = transform.localScale;
        initialPosition = transform.position; // Store the initial position

        // Get components
        objectRigidbody = GetComponent<Rigidbody>();
        objectCollider = GetComponent<Collider>();
        objectRenderer = GetComponent<Renderer>();

        // Set up initial physics state
        if (lockPositionUntilPickup && objectRigidbody != null)
        {
            // Keep object locked at initial position until first pickup
            objectRigidbody.isKinematic = true;
        }

        // Ensure proper collision detection mode for preventing tunneling
        if (objectRigidbody != null)
        {
            objectRigidbody.collisionDetectionMode = CollisionDetectionMode.Continuous;
        }

        // Store original materials for highlighting
        if (objectRenderer != null)
        {
            originalMaterials = objectRenderer.materials;
        }

        // Create pickup prompt if enabled
        if (showPrompt)
        {
            CreatePickupPrompt();
        }
    }

    void CreatePickupPrompt()
    {
        // Create world space canvas for pickup prompt
        GameObject canvasGO = new GameObject($"{gameObject.name}_CarryPrompt");
        canvasGO.transform.SetParent(transform);
        canvasGO.transform.localPosition = Vector3.up * 1.5f;

        worldCanvas = canvasGO.AddComponent<Canvas>();
        worldCanvas.renderMode = RenderMode.WorldSpace;
        worldCanvas.worldCamera = Camera.main;

        // Scale the canvas appropriately for world space
        RectTransform canvasRect = worldCanvas.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(300, 60);
        canvasRect.localScale = Vector3.one * 0.005f; // Small in world space

        // Create text for prompt
        GameObject textGO = new GameObject("PromptText");
        textGO.transform.SetParent(canvasGO.transform, false);

        promptUIText = textGO.AddComponent<UnityEngine.UI.Text>();
        promptUIText.text = promptText;
        promptUIText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        promptUIText.fontSize = 36;
        promptUIText.color = Color.white;
        promptUIText.alignment = TextAnchor.MiddleCenter;

        RectTransform textRect = textGO.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        // Start hidden
        promptUI = canvasGO;
        promptUI.SetActive(false);
    }

    void FixedUpdate()
    {
        // If object should be locked at initial position and hasn't been picked up yet
        if (lockPositionUntilPickup && !hasBeenPickedUpBefore && !isBeingCarried)
        {
            // Force position back to initial position to prevent gravity drift
            if (Vector3.Distance(transform.position, initialPosition) > 0.01f)
            {
                transform.position = initialPosition;
            }

            // Ensure rigidbody stays kinematic
            if (objectRigidbody != null && !objectRigidbody.isKinematic)
            {
                objectRigidbody.isKinematic = true;
            }
        }
    }

    public bool CanBePickedUp()
    {
        return !isBeingCarried;
    }

    public void StartCarrying(Transform playerTransform)
    {
        if (isBeingCarried) return;

        isBeingCarried = true;
        hasBeenPickedUpBefore = true; // Mark that this object has been interacted with

        // Disable physics
        if (objectRigidbody != null)
        {
            objectRigidbody.isKinematic = true;
        }

        // Make collider a trigger so it doesn't block player
        if (objectCollider != null)
        {
            objectCollider.isTrigger = true;
        }

        // Parent to player for consistent movement
        transform.SetParent(playerTransform);

        // Hide pickup prompt
        if (promptUI != null)
        {
            promptUI.SetActive(false);
        }

        // Apply highlight if enabled
        if (highlightWhenNearby)
        {
            ApplyHighlight(false);
        }
    }

    public void StopCarrying()
    {
        if (!isBeingCarried) return;

        isBeingCarried = false;

        // Restore original parent
        transform.SetParent(originalParent);

        // Re-enable physics - but only if object has been picked up before
        if (objectRigidbody != null)
        {
            if (hasBeenPickedUpBefore)
            {
                // Object has been picked up, so enable normal physics when dropped
                objectRigidbody.isKinematic = false;
                // Add gentler downward velocity to prevent falling through colliders
                objectRigidbody.linearVelocity = Vector3.down * 0.5f; // Reduced from 2f to 0.5f
                // Set collision detection to continuous to prevent tunneling through thin colliders
                objectRigidbody.collisionDetectionMode = CollisionDetectionMode.Continuous;
            }
            else if (lockPositionUntilPickup)
            {
                // First time dropping, keep kinematic if lock is enabled
                objectRigidbody.isKinematic = true;
            }
            else
            {
                // Normal physics enabled
                objectRigidbody.isKinematic = false;
                objectRigidbody.linearVelocity = Vector3.down * 0.5f; // Reduced from 2f to 0.5f
                objectRigidbody.collisionDetectionMode = CollisionDetectionMode.Continuous;
            }
        }

        // Restore solid collision
        if (objectCollider != null)
        {
            objectCollider.isTrigger = false;
        }
    }

    public void SetCarryPosition(Vector3 playerPosition, Vector3 playerForward, Vector3 playerRight)
    {
        if (!isBeingCarried) return;

        // Calculate target position based on player's orientation
        Vector3 targetPosition = playerPosition +
                                playerForward * carryOffset.z +
                                playerRight * carryOffset.x +
                                Vector3.up * carryOffset.y;

        // Smoothly move to target position
        transform.position = Vector3.Lerp(transform.position, targetPosition, 15f * Time.deltaTime);

        // Keep object upright
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.identity, 10f * Time.deltaTime);
    }

    public void ShowPickupPrompt(bool show)
    {
        if (promptUI != null && !isBeingCarried)
        {
            promptUI.SetActive(show);
        }
    }

    public void ApplyHighlight(bool highlight)
    {
        if (objectRenderer == null) return;

        if (highlight && !isBeingCarried)
        {
            // Create highlighted materials
            Material[] highlightedMaterials = new Material[originalMaterials.Length];
            for (int i = 0; i < originalMaterials.Length; i++)
            {
                highlightedMaterials[i] = new Material(originalMaterials[i]);
                highlightedMaterials[i].color = Color.Lerp(originalMaterials[i].color, highlightColor, 0.3f);
            }
            objectRenderer.materials = highlightedMaterials;
        }
        else
        {
            // Restore original materials
            objectRenderer.materials = originalMaterials;
        }
    }

    public bool IsBeingCarried()
    {
        return isBeingCarried;
    }

    public float GetPickupRange()
    {
        return pickupRange;
    }

    // Visualize pickup range in Scene view
    void OnDrawGizmosSelected()
    {
        Gizmos.color = isBeingCarried ? Color.green : Color.yellow;
        Gizmos.DrawWireSphere(transform.position, pickupRange);

        if (!isBeingCarried)
        {
            // Show carry offset position
            Gizmos.color = Color.cyan;
            Vector3 carryPos = transform.position + carryOffset;
            Gizmos.DrawWireCube(carryPos, Vector3.one * 0.2f);
        }
    }
}