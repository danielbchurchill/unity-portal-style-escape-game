using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class CameraLinkedHealthDisplay : MonoBehaviour
{
    private SimplePlayerHealth playerHealth;
    private Text healthText;
    private Image healthBar;
    private Image healthBarGlow;
    private Image panelBackground;
    private Canvas healthCanvas;
    private RectTransform healthBarRect;

    // Game message display components
    private Text gameMessageText;
    private Image gameMessageBackground;
    private Button restartButton;
    private bool gameOverShown = false;
    private bool escapeMessageShown = false;
    public bool gameEnded = false; // Track if game has ended to freeze movement

    // Animation and styling variables
    private float targetFillAmount = 1f;
    private Color targetBarColor = Color.green;

    void Start()
    {
        // Get the player health component
        playerHealth = GetComponent<SimplePlayerHealth>();
        if (playerHealth == null)
        {
            Debug.LogError("CameraLinkedHealthDisplay requires SimplePlayerHealth component!");
            return;
        }

        CreateLiquidGlassHealthHUD();
    }
    void CreateLiquidGlassHealthHUD()
    {
        Debug.Log("Creating Liquid Glass Health HUD with Apple styling...");

        // Find player camera
        Camera playerCamera = GetComponentInChildren<Camera>();
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        if (playerCamera == null)
        {
            Debug.LogError("No camera found for health HUD!");
            return;
        }

        // Clean up any existing canvases
        Canvas[] existingCanvases = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
        foreach (Canvas existingCanvas in existingCanvases)
        {
            Object.DestroyImmediate(existingCanvas.gameObject);
        }

        // Create Canvas with explicit camera linking (using working pattern from test)
        GameObject canvasGO = new GameObject("LiquidGlassHealthCanvas");
        healthCanvas = canvasGO.AddComponent<Canvas>();
        healthCanvas.renderMode = RenderMode.ScreenSpaceCamera; // Keep camera linked for proper HUD behavior
        healthCanvas.worldCamera = playerCamera; // Link to player camera for proper movement
        healthCanvas.planeDistance = 1f; // Close to camera for proper rendering
        healthCanvas.sortingOrder = 1000; // Higher sorting order to ensure it's on top

        // Add CanvasScaler (using working pattern from test)
        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        // Add GraphicRaycaster for button interaction
        GraphicRaycaster raycaster = canvasGO.AddComponent<GraphicRaycaster>();
        raycaster.blockingObjects = GraphicRaycaster.BlockingObjects.None; // Ensure nothing blocks the raycaster
        raycaster.blockingMask = 0; // Don't block on any layer

        // Ensure EventSystem exists for UI interaction
        EventSystem existingEventSystem = FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>();
        if (existingEventSystem == null)
        {
            GameObject eventSystemGO = new GameObject("EventSystem");
            EventSystem eventSystem = eventSystemGO.AddComponent<UnityEngine.EventSystems.EventSystem>();
            StandaloneInputModule inputModule = eventSystemGO.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

            Debug.Log("✅ Created new EventSystem for UI interaction");
        }
        else
        {
            Debug.Log("✅ EventSystem already exists");
        }

        // Create main health panel with liquid glass effect (using working sizing pattern)
        GameObject healthPanel = new GameObject("LiquidGlassHealthPanel");
        healthPanel.transform.SetParent(canvasGO.transform, false);

        RectTransform panelRect = healthPanel.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0, 1);
        panelRect.anchorMax = new Vector2(0, 1);
        panelRect.pivot = new Vector2(0, 1);
        panelRect.anchoredPosition = new Vector2(50, -50); // Using working positioning from test
        panelRect.sizeDelta = new Vector2(800, 200); // EXACT SAME SIZE AS TEST - 800x200!

        // Create liquid glass panel background with proper translucency
        panelBackground = healthPanel.AddComponent<Image>();
        panelBackground.color = new Color(0.1f, 0.1f, 0.15f, 0.9f); // Much more visible than before - almost opaque!

        // Create simple blur effect for liquid glass appearance
        GameObject glassOverlay = new GameObject("GlassOverlay");
        glassOverlay.transform.SetParent(healthPanel.transform, false);
        RectTransform overlayRect = glassOverlay.AddComponent<RectTransform>();
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.offsetMin = Vector2.zero;
        overlayRect.offsetMax = Vector2.zero;

        Image overlayImage = glassOverlay.AddComponent<Image>();
        overlayImage.color = new Color(1f, 1f, 1f, 0.08f); // Subtle glass highlight

        // Create subtle border effect with increased corner radius feeling
        GameObject borderPanel = new GameObject("GlassBorder");
        borderPanel.transform.SetParent(healthPanel.transform, false);
        RectTransform borderRect = borderPanel.AddComponent<RectTransform>();
        borderRect.anchorMin = Vector2.zero;
        borderRect.anchorMax = Vector2.one;
        borderRect.offsetMin = Vector2.zero;
        borderRect.offsetMax = Vector2.zero;

        Image borderImage = borderPanel.AddComponent<Image>();
        borderImage.color = new Color(1f, 1f, 1f, 0.15f); // More visible subtle border

        // Create health text with better typography and larger size
        GameObject healthTextObj = new GameObject("HealthText");
        healthTextObj.transform.SetParent(healthPanel.transform, false);

        healthText = healthTextObj.AddComponent<Text>();
        healthText.text = "Health: 100/100";
        healthText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        healthText.fontSize = 28; // Larger font size: was 18, now 28
        healthText.color = new Color(1f, 1f, 1f, 0.98f); // More opaque white
        healthText.fontStyle = FontStyle.Bold;
        healthText.alignment = TextAnchor.MiddleCenter;

        RectTransform textRect = healthTextObj.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0, 0.6f); // Better positioning for larger panel
        textRect.anchorMax = new Vector2(1, 1f);
        textRect.offsetMin = new Vector2(30, 0); // More padding: was 15, now 30
        textRect.offsetMax = new Vector2(-30, -10);

        // Create health bar container with enhanced rounded corners effect
        GameObject healthBarContainer = new GameObject("HealthBarContainer");
        healthBarContainer.transform.SetParent(healthPanel.transform, false);

        RectTransform containerRect = healthBarContainer.AddComponent<RectTransform>();
        containerRect.anchorMin = new Vector2(0, 0);
        containerRect.anchorMax = new Vector2(1, 0.5f); // Larger health bar area: was 0.45f, now 0.5f
        containerRect.offsetMin = new Vector2(30, 20); // More padding: was 15, now 30/20
        containerRect.offsetMax = new Vector2(-30, -10);

        // Health bar background with enhanced glass effect
        GameObject healthBarBG = new GameObject("GlassHealthBarBG");
        healthBarBG.transform.SetParent(healthBarContainer.transform, false);

        Image bgImage = healthBarBG.AddComponent<Image>();
        bgImage.color = new Color(0f, 0f, 0f, 0.4f); // Darker, more prominent background

        RectTransform bgRect = healthBarBG.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        // Create enhanced glow effect with larger offset
        GameObject glowObj = new GameObject("HealthBarGlow");
        glowObj.transform.SetParent(healthBarContainer.transform, false);

        healthBarGlow = glowObj.AddComponent<Image>();
        healthBarGlow.color = new Color(0f, 1f, 0.3f, 0.4f); // More prominent green glow
        healthBarGlow.type = Image.Type.Filled;
        healthBarGlow.fillMethod = Image.FillMethod.Horizontal;

        RectTransform glowRect = glowObj.GetComponent<RectTransform>();
        glowRect.anchorMin = Vector2.zero;
        glowRect.anchorMax = Vector2.one;
        glowRect.offsetMin = new Vector2(-6, -6); // Larger glow: was -3, now -6
        glowRect.offsetMax = new Vector2(6, 6);

        // Create enhanced liquid health bar with better gradient effect
        GameObject healthBarObj = new GameObject("LiquidHealthBar");
        healthBarObj.transform.SetParent(healthBarContainer.transform, false);

        healthBar = healthBarObj.AddComponent<Image>();
        healthBar.color = new Color(0f, 1f, 0.4f, 0.95f); // More opaque vibrant green
        healthBar.type = Image.Type.Filled;
        healthBar.fillMethod = Image.FillMethod.Horizontal;

        healthBarRect = healthBarObj.GetComponent<RectTransform>();
        healthBarRect.anchorMin = Vector2.zero;
        healthBarRect.anchorMax = Vector2.one;
        healthBarRect.offsetMin = Vector2.zero;
        healthBarRect.offsetMax = Vector2.zero;

        // Create enhanced shine effect overlay with Apple-like highlight
        GameObject shineObj = new GameObject("HealthBarShine");
        shineObj.transform.SetParent(healthBarContainer.transform, false);

        Image shineImage = shineObj.AddComponent<Image>();
        shineImage.color = new Color(1f, 1f, 1f, 0.3f); // More prominent white shine
        shineImage.type = Image.Type.Filled;
        shineImage.fillMethod = Image.FillMethod.Horizontal;

        RectTransform shineRect = shineObj.GetComponent<RectTransform>();
        shineRect.anchorMin = new Vector2(0, 0.7f); // Better positioned highlight
        shineRect.anchorMax = new Vector2(1, 1f);
        shineRect.offsetMin = Vector2.zero;
        shineRect.offsetMax = Vector2.zero;

        // Create secondary inner shine for depth
        GameObject innerShineObj = new GameObject("InnerHealthBarShine");
        innerShineObj.transform.SetParent(healthBarContainer.transform, false);

        Image innerShineImage = innerShineObj.AddComponent<Image>();
        innerShineImage.color = new Color(1f, 1f, 1f, 0.15f); // Subtle inner glow
        innerShineImage.type = Image.Type.Filled;
        innerShineImage.fillMethod = Image.FillMethod.Horizontal;

        RectTransform innerShineRect = innerShineObj.GetComponent<RectTransform>();
        innerShineRect.anchorMin = new Vector2(0, 0.3f);
        innerShineRect.anchorMax = new Vector2(1, 0.7f);
        innerShineRect.offsetMin = Vector2.zero;
        innerShineRect.offsetMax = Vector2.zero;

        // Create game message display (Game Over / You Escaped!)
        CreateGameMessageDisplay();

        Debug.Log($"✨ LARGE Liquid Glass Health HUD created successfully!");
        Debug.Log($"🔗 Linked to camera: {playerCamera.name}");
        Debug.Log($"📐 Panel size: 560x160 (2x larger than before)");
        Debug.Log($"💎 Features: Enhanced blur layers, prominent glow, dual shine effects");
    }

    void CreateGameMessageDisplay()
    {
        // Create center screen message panel for Game Over / You Escaped!
        GameObject messagePanel = new GameObject("GameMessagePanel");
        messagePanel.transform.SetParent(healthCanvas.transform, false);

        RectTransform messagePanelRect = messagePanel.AddComponent<RectTransform>();
        messagePanelRect.anchorMin = Vector2.zero;
        messagePanelRect.anchorMax = Vector2.one;
        messagePanelRect.offsetMin = Vector2.zero;
        messagePanelRect.offsetMax = Vector2.zero;

        // Create semi-transparent background
        gameMessageBackground = messagePanel.AddComponent<Image>();
        gameMessageBackground.color = new Color(0f, 0f, 0f, 0f); // Start fully transparent

        // Create message text
        GameObject messageTextObj = new GameObject("GameMessageText");
        messageTextObj.transform.SetParent(messagePanel.transform, false);

        gameMessageText = messageTextObj.AddComponent<Text>();
        gameMessageText.text = ""; // Start empty
        gameMessageText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        gameMessageText.fontSize = 72; // Large dramatic text
        gameMessageText.color = new Color(1f, 1f, 1f, 0f); // Start transparent
        gameMessageText.fontStyle = FontStyle.Bold;
        gameMessageText.alignment = TextAnchor.MiddleCenter;

        RectTransform messageTextRect = messageTextObj.GetComponent<RectTransform>();
        messageTextRect.anchorMin = Vector2.zero;
        messageTextRect.anchorMax = Vector2.one;
        messageTextRect.offsetMin = Vector2.zero;
        messageTextRect.offsetMax = Vector2.zero;

        // Create restart button
        GameObject restartButtonObj = new GameObject("RestartButton");
        restartButtonObj.transform.SetParent(messagePanel.transform, false);
        restartButtonObj.transform.SetAsLastSibling(); // Ensure it's rendered last (on top)

        RectTransform buttonRect = restartButtonObj.AddComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0.2f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.2f);
        buttonRect.pivot = new Vector2(0.5f, 0.5f);
        buttonRect.sizeDelta = new Vector2(400, 100); // Larger button for easier testing

        // Create button background FIRST
        Image buttonImage = restartButtonObj.AddComponent<Image>();
        buttonImage.color = new Color(0.2f, 0.6f, 1f, 0.8f); // Blue button background
        buttonImage.raycastTarget = true; // Ensure it can be clicked

        // Add button component AFTER image
        restartButton = restartButtonObj.AddComponent<Button>();
        restartButton.targetGraphic = buttonImage; // Set the image as the target graphic

        // Configure button colors for better feedback
        ColorBlock colors = restartButton.colors;
        colors.normalColor = new Color(0.2f, 0.6f, 1f, 0.8f);
        colors.highlightedColor = new Color(0.3f, 0.7f, 1f, 1f);
        colors.pressedColor = new Color(0.1f, 0.5f, 0.9f, 1f);
        colors.selectedColor = new Color(0.25f, 0.65f, 1f, 0.9f);
        restartButton.colors = colors;

        // Configure navigation for better interaction
        Navigation navigation = new Navigation();
        navigation.mode = Navigation.Mode.None; // Disable navigation for single button
        restartButton.navigation = navigation;

        // Enable interactable
        restartButton.interactable = true;

        Debug.Log($"✅ Button created: interactable={restartButton.interactable}, targetGraphic={restartButton.targetGraphic != null}");

        // Create button text
        GameObject buttonTextObj = new GameObject("ButtonText");
        buttonTextObj.transform.SetParent(restartButtonObj.transform, false);

        Text buttonText = buttonTextObj.AddComponent<Text>();
        buttonText.text = "PLAY AGAIN";
        buttonText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        buttonText.fontSize = 32;
        buttonText.color = Color.white;
        buttonText.fontStyle = FontStyle.Bold;
        buttonText.alignment = TextAnchor.MiddleCenter;

        RectTransform buttonTextRect = buttonTextObj.GetComponent<RectTransform>();
        buttonTextRect.anchorMin = Vector2.zero;
        buttonTextRect.anchorMax = Vector2.one;
        buttonTextRect.offsetMin = Vector2.zero;
        buttonTextRect.offsetMax = Vector2.zero;

        // Set button click event
        restartButton.onClick.AddListener(TestButtonClick);
        restartButton.onClick.AddListener(RestartGame);

        // Hide initially
        messagePanel.SetActive(false);
    }

    void ShowGameOverMessage()
    {
        if (gameMessageText != null && gameMessageBackground != null)
        {
            // Freeze the game
            FreezeGame();

            // Show the message panel
            gameMessageText.transform.parent.gameObject.SetActive(true);

            // Set Game Over text
            gameMessageText.text = "GAME OVER";
            gameMessageText.color = new Color(1f, 0.2f, 0.2f, 1f); // Red text

            // Dark background overlay
            gameMessageBackground.color = new Color(0f, 0f, 0f, 0.8f);

            // Show restart button
            if (restartButton != null)
            {
                restartButton.gameObject.SetActive(true);
                restartButton.interactable = true;
                Debug.Log("Restart button activated for Game Over");
            }
            else
            {
                Debug.LogError("Restart button is null!");
            }

            Debug.Log("Game Over message displayed!");
        }
    }
    void ShowEscapeMessage()
    {
        if (gameMessageText != null && gameMessageBackground != null && !escapeMessageShown)
        {
            // Freeze the game
            FreezeGame();

            // Show the message panel
            gameMessageText.transform.parent.gameObject.SetActive(true);

            // Set escape text
            gameMessageText.text = "YOU ESCAPED!";
            gameMessageText.color = new Color(0.2f, 1f, 0.4f, 1f); // Green text

            // Light background overlay
            gameMessageBackground.color = new Color(0f, 0f, 0f, 0.5f);

            // Show restart button
            if (restartButton != null)
            {
                restartButton.gameObject.SetActive(true);
                restartButton.interactable = true;
                Debug.Log("Restart button activated for Escape");
            }
            else
            {
                Debug.LogError("Restart button is null!");
            }

            escapeMessageShown = true;
            Debug.Log("You Escaped message displayed!");
        }
    }

    void FreezeGame()
    {
        gameEnded = true;

        // Disable player movement components
        var playerController = GetComponent<SimplePlayerController>();
        if (playerController != null)
        {
            playerController.enabled = false;
        }

        var characterController = GetComponent<CharacterController>();
        if (characterController != null)
        {
            characterController.enabled = false;
        }

        // Disable player carry system
        var carrySystem = GetComponent<PlayerCarrySystem>();
        if (carrySystem != null)
        {
            carrySystem.enabled = false;
        }

        // Disable all ghost movement
        GhostCollisionAnimator[] ghosts = FindObjectsByType<GhostCollisionAnimator>(FindObjectsSortMode.None);
        foreach (var ghost in ghosts)
        {
            ghost.enabled = false;
        }

        Debug.Log("Game frozen - all movement disabled");
    }

    public void TestButtonClick()
    {
        Debug.Log("TEST: Button was clicked successfully!");
    }

    public void RestartGame()
    {
        Debug.Log("RestartGame() method called!");
        Debug.Log($"Current scene: {SceneManager.GetActiveScene().name}");

        try
        {
            // Reload the current scene
            Scene currentScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(currentScene.name);
            Debug.Log("Scene reload initiated successfully");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to restart game: {e.Message}");
        }
    }
    void CheckEscapeCondition()
    {
        if (escapeMessageShown) return;

        // Get player position
        Transform playerTransform = transform;
        Vector3 playerPos = playerTransform.position;

        // Check if player is past the door (door is at x = -5, escape is beyond x = -8)
        // Player needs to go through the door and further west to "escape"
        if (playerPos.x < -8f) // Player has gone well past the door area
        {
            ShowEscapeMessage();
        }
    }

    void Update()
    {
        if (playerHealth != null && healthText != null && healthBar != null)
        {
            // Update health display
            int currentHealth = playerHealth.currentHealth;
            int maxHealth = playerHealth.maxHealth;
            float healthPercentage = (float)currentHealth / maxHealth;

            // Update text with smooth fade
            healthText.text = $"Health: {currentHealth}/{maxHealth}";

            // Check for Game Over condition
            if (currentHealth <= 0 && !gameOverShown)
            {
                ShowGameOverMessage();
                gameOverShown = true;
            }

            // Check for escape condition (player position beyond door/wall)
            CheckEscapeCondition();

            // Manual restart test with R key (bypass button issues)
            if ((gameOverShown || escapeMessageShown) && Input.GetKeyDown(KeyCode.R))
            {
                Debug.Log("R key pressed - testing restart functionality");
                RestartGame();
            }

            // Smooth liquid-like animation for health bar
            targetFillAmount = healthPercentage;

            // Determine target color based on health with enhanced smooth transitions
            if (healthPercentage > 0.7f)
                targetBarColor = new Color(0f, 1f, 0.4f, 0.95f); // Vibrant green
            else if (healthPercentage > 0.4f)
                targetBarColor = new Color(1f, 0.9f, 0f, 0.95f); // Rich golden yellow
            else if (healthPercentage > 0.2f)
                targetBarColor = new Color(1f, 0.5f, 0f, 0.95f); // Vibrant orange
            else
                targetBarColor = new Color(1f, 0.2f, 0.2f, 0.95f); // Critical red

            // Enhanced liquid animation with improved speed
            float animationSpeed = 4f; // Slightly faster: was 3f, now 4f
            healthBar.fillAmount = Mathf.Lerp(healthBar.fillAmount, targetFillAmount, Time.deltaTime * animationSpeed);
            healthBar.color = Color.Lerp(healthBar.color, targetBarColor, Time.deltaTime * animationSpeed * 1.5f);

            // Update glow effect to match bar color with enhanced visibility
            if (healthBarGlow != null)
            {
                Color glowColor = targetBarColor;
                glowColor.a = 0.4f; // More prominent glow: was 0.3f, now 0.4f
                healthBarGlow.color = Color.Lerp(healthBarGlow.color, glowColor, Time.deltaTime * animationSpeed);
                healthBarGlow.fillAmount = healthBar.fillAmount;
            }

            // Enhanced breathing effect with Apple-like subtlety
            if (panelBackground != null)
            {
                float breathe = 0.6f + Mathf.Sin(Time.time * 1.5f) * 0.08f; // More visible: was 0.4f + 0.05f, now 0.6f + 0.08f
                Color bgColor = new Color(0.08f, 0.08f, 0.12f, breathe);
                panelBackground.color = Color.Lerp(panelBackground.color, bgColor, Time.deltaTime * 3f);
            }

            // Add subtle pulse effect when health is low
            if (healthPercentage < 0.3f)
            {
                float pulseIntensity = (1f - healthPercentage) * 0.5f;
                float pulse = 1f + Mathf.Sin(Time.time * 4f) * pulseIntensity;
                if (healthBarRect != null)
                {
                    Vector3 scale = Vector3.one * pulse;
                    scale.y = 1f; // Only scale horizontally for liquid effect
                    healthBarRect.localScale = Vector3.Lerp(healthBarRect.localScale, scale, Time.deltaTime * 5f);
                }
            }
            else
            {
                if (healthBarRect != null)
                {
                    healthBarRect.localScale = Vector3.Lerp(healthBarRect.localScale, Vector3.one, Time.deltaTime * 5f);
                }
            }
        }
    }

    void OnDestroy()
    {
        // Clean up canvas when player is destroyed
        if (healthCanvas != null)
        {
            DestroyImmediate(healthCanvas.gameObject);
        }
    }

    // Optional: Call this method when health changes to create a flash effect
    public void OnHealthChanged(bool isHealing)
    {
        if (panelBackground != null)
        {
            StartCoroutine(FlashEffect(isHealing));
        }
    }

    private System.Collections.IEnumerator FlashEffect(bool isHealing)
    {
        Color flashColor = isHealing ? new Color(0f, 1f, 0.3f, 0.6f) : new Color(1f, 0.2f, 0.2f, 0.6f);
        Color originalColor = panelBackground.color;

        // Flash to the effect color
        float duration = 0.2f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            panelBackground.color = Color.Lerp(originalColor, flashColor, Mathf.Sin(t * Mathf.PI));
            yield return null;
        }

        panelBackground.color = originalColor;
    }
}