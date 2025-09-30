using UnityEngine;

/// <summary>
/// World Space Health Display - Alternative to GUI
/// Creates 3D text in the world that follows the player
/// This bypasses all GUI/Canvas rendering issues
/// </summary>
public class WorldSpaceHealthDisplay : MonoBehaviour
{
    [Header("Settings")]
    public float followDistance = 2f;
    public float followHeight = 1.5f;

    private SimplePlayerHealth playerHealth;
    private GameObject healthTextObject;
    private TextMesh healthTextMesh;
    private Transform playerTransform;

    void Start()
    {
        // Find player and health component
        playerHealth = FindFirstObjectByType<SimplePlayerHealth>();
        if (playerHealth != null)
        {
            playerTransform = playerHealth.transform;
        }

        if (playerHealth == null || playerTransform == null)
        {
            Debug.LogError("WorldSpaceHealthDisplay couldn't find player or health component!");
            return;
        }

        CreateWorldSpaceText();
        Debug.Log("World Space Health Display created - should appear as 3D text near player");
    }

    void CreateWorldSpaceText()
    {
        // Create a 3D text object
        healthTextObject = new GameObject("HealthDisplay3D");
        healthTextMesh = healthTextObject.AddComponent<TextMesh>();

        // Set up the text
        healthTextMesh.text = "Health: 100/100";
        healthTextMesh.fontSize = 20;
        healthTextMesh.color = Color.white;
        healthTextMesh.anchor = TextAnchor.MiddleCenter;
        healthTextMesh.alignment = TextAlignment.Center;

        // Make it larger so it's easy to see
        healthTextObject.transform.localScale = Vector3.one * 0.1f;

        // Position it in front of the player
        UpdatePosition();
    }

    void Update()
    {
        if (playerHealth == null || healthTextMesh == null || playerTransform == null) return;

        // Update health display
        int currentHealth = playerHealth.GetCurrentHealth();
        int maxHealth = playerHealth.GetMaxHealth();
        float healthPercent = playerHealth.GetHealthPercentage();

        healthTextMesh.text = $"Health: {currentHealth}/{maxHealth}\nHP: {healthPercent:P0}\nH=Damage G=Heal";

        // Update color based on health
        if (healthPercent > 0.6f)
            healthTextMesh.color = Color.green;
        else if (healthPercent > 0.3f)
            healthTextMesh.color = Color.yellow;
        else
            healthTextMesh.color = Color.red;

        // Update position to follow player
        UpdatePosition();

        // Make it face the camera
        Camera playerCamera = Camera.main;
        if (playerCamera != null)
        {
            healthTextObject.transform.LookAt(playerCamera.transform);
            healthTextObject.transform.Rotate(0, 180, 0); // Flip it around
        }
    }

    void UpdatePosition()
    {
        if (playerTransform != null && healthTextObject != null)
        {
            // Position it above and in front of the player
            Vector3 targetPosition = playerTransform.position +
                                   Vector3.up * followHeight +
                                   playerTransform.forward * followDistance;

            healthTextObject.transform.position = targetPosition;
        }
    }

    void OnDestroy()
    {
        if (healthTextObject != null)
        {
            DestroyImmediate(healthTextObject);
        }
    }
}