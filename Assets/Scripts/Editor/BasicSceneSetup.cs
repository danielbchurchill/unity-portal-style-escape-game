using UnityEngine;
using UnityEditor;
using UnityEngine.EventSystems;
using System.Linq;

/// <summary>
/// Simple scene setup helper - Clean version with working health HUD
/// Creates basic geometry and player with proper UI system
/// </summary>
public class BasicSceneSetup : EditorWindow
{
    [MenuItem("Fresh Start/Create Basic Scene")]
    public static void ShowWindow()
    {
        GetWindow(typeof(BasicSceneSetup));
    }

    void OnGUI()
    {
        GUILayout.Label("Fresh Start - Basic Scene Setup", EditorStyles.largeLabel);
        GUILayout.Space(10);

        EditorGUILayout.HelpBox("Phase 1: Let's start simple and test each piece", MessageType.Info);

        if (GUILayout.Button("1. Create Ground + Walls"))
        {
            CreateBasicGeometry();
        }

        GUILayout.Space(5);

        if (GUILayout.Button("2. Create Simple Player"))
        {
            CreateSimplePlayer();
        }

        GUILayout.Space(10);

        EditorGUILayout.HelpBox("Test: After step 2, try Play Mode. You should be able to move with WASD and look with mouse.", MessageType.None);

        GUILayout.Space(15);

        // Phase 2
        EditorGUILayout.HelpBox("Phase 2: Add simple interactive objects", MessageType.Info);

        if (GUILayout.Button("3. Create Test Pressure Plate"))
        {
            CreateTestPressurePlate();
        }

        GUILayout.Space(5);

        if (GUILayout.Button("4. Create Test Door"))
        {
            CreateTestDoor();
        }

        GUILayout.Space(10);

        EditorGUILayout.HelpBox("Test Phase 2: Step on pressure plate (should turn green), Press O to open door, C to close door.", MessageType.None);

        GUILayout.Space(15);

        // Phase 3
        EditorGUILayout.HelpBox("Phase 3: Connect pressure plate to door", MessageType.Info);

        if (GUILayout.Button("5. Connect Pressure Plate to Door"))
        {
            ConnectPressurePlateToDoor();
        }

        GUILayout.Space(10);

        EditorGUILayout.HelpBox("Test Phase 3: Step on pressure plate - door should open automatically! Step off - door should close!", MessageType.None);

        GUILayout.Space(15);

        // Phase 4
        EditorGUILayout.HelpBox("Phase 4: Add player health and HUD", MessageType.Info);

        if (GUILayout.Button("6. Add Player Health System"))
        {
            AddPlayerHealthSystem();
        }

        GUILayout.Space(5);

        if (GUILayout.Button("7. Create Health HUD"))
        {
            Step7_CreateCameraLinkedHealthHUD();
        }

        GUILayout.Space(5);

        if (GUILayout.Button("8. Add Halloween Pumpkin"))
        {
            Step8_AddHalloweenPumpkin();
        }

        GUILayout.Space(10);

        EditorGUILayout.HelpBox("Phase 4: Press H for damage, G to heal. Features large-scale Apple-inspired liquid glass UI with rounded corners, enhanced blur effects, and smooth animations (2x size).", MessageType.Info);

        GUILayout.Space(5);

        EditorGUILayout.HelpBox("Phase 5: Press E near pumpkin to pick it up! Interactive Halloween collectible with glowing effects.", MessageType.Info);

        GUILayout.Space(15);

        // Phase 6 - Ghost Character
        EditorGUILayout.HelpBox("Phase 6: Add animated ghost character", MessageType.Info);

        if (GUILayout.Button("9. Add Animated Ghost"))
        {
            Step9_AddAnimatedGhost();
        }

        GUILayout.Space(10);

        EditorGUILayout.HelpBox("Phase 6: Animated ghost with collision-triggered looping animation. Walk into the ghost to activate its animation!", MessageType.Info);
    }

    void CreateBasicGeometry()
    {
        // Create ground with Earth and Rocks texture
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(5, 1, 5); // 50x50 units
        ApplyGroundMaterial(ground);

        // Create walls with Tileable Bricks texture
        CreateWall("WallNorth", new Vector3(0, 2.5f, 25), new Vector3(50, 5, 1));
        CreateWall("WallSouth", new Vector3(0, 2.5f, -25), new Vector3(50, 5, 1));
        CreateWall("WallEast", new Vector3(25, 2.5f, 0), new Vector3(1, 5, 50));
        CreateWall("WallWest", new Vector3(-25, 2.5f, 0), new Vector3(1, 5, 50));

        // Create connecting walls that form a barrier with the door as passage
        // These walls connect the perimeter to the door location at x=-5
        CreateConnectingWalls();
    }

    void CreateConnectingWalls()
    {
        // Door is at (-5, 2.5, 0) with width 3 (from z=-1.5 to z=1.5)
        // Create walls that connect the north/south perimeter walls to the door

        // North connecting wall: from north wall to north side of door
        // From (0, 2.5, 25) to (-5, 2.5, 1.5) 
        CreateWall("ConnectingWallNorth", new Vector3(-2.5f, 2.5f, 13.25f), new Vector3(5f, 5f, 23.5f));

        // South connecting wall: from south wall to south side of door
        // From (0, 2.5, -25) to (-5, 2.5, -1.5)
        CreateWall("ConnectingWallSouth", new Vector3(-2.5f, 2.5f, -13.25f), new Vector3(5f, 5f, 23.5f));
    }

    void CreateWall(string name, Vector3 position, Vector3 scale)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = name;
        wall.transform.position = position;
        wall.transform.localScale = scale;
        ApplyBrickMaterial(wall);
    }

    void ApplyGroundMaterial(GameObject ground)
    {
        // Load the ground texture
        Texture2D groundTexture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Texture_Me/Ground - Earth and Rocks - Free 'Texture B' (Hand-Painted)/Textures/floor 19.png");

        if (groundTexture != null)
        {
            // Create clean URP-compatible material
            Material urpGroundMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            urpGroundMaterial.SetTexture("_BaseMap", groundTexture);
            urpGroundMaterial.SetColor("_BaseColor", Color.white);
            urpGroundMaterial.name = "URP_GroundMaterial_Clean";

            // Set tiling for better coverage on large plane
            urpGroundMaterial.SetTextureScale("_BaseMap", new Vector2(10f, 10f));

            // Keep default material properties for clean appearance
            // No normal mapping, no occlusion, no fake effects

            // Apply to ground
            Renderer groundRenderer = ground.GetComponent<Renderer>();
            if (groundRenderer != null)
            {
                groundRenderer.material = urpGroundMaterial;
            }
        }
        else
        {
            Debug.LogError("Could not find ground texture at: Assets/Texture_Me/Ground - Earth and Rocks - Free 'Texture B' (Hand-Painted)/Textures/floor 19.png");
        }
    }

    void ApplyBrickMaterial(GameObject wall)
    {
        // Load the brick textures
        Texture2D brickDiffuse = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/TileableBricksWall/Textures/Bricks_diffuse.TGA");
        Texture2D brickNormal = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/TileableBricksWall/Textures/Bricks_normal.TGA");

        if (brickDiffuse != null)
        {
            // Create URP-compatible material
            Material urpBrickMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            urpBrickMaterial.SetTexture("_BaseMap", brickDiffuse);
            urpBrickMaterial.SetColor("_BaseColor", Color.white);
            urpBrickMaterial.name = "URP_BrickMaterial";

            // Apply normal map if available
            if (brickNormal != null)
            {
                urpBrickMaterial.SetTexture("_BumpMap", brickNormal);
                urpBrickMaterial.SetFloat("_BumpScale", 1f);
            }

            // Calculate proper tiling based on wall dimensions
            // For 2048x2048 square brick texture on rectangular walls
            Vector3 wallScale = wall.transform.localScale;

            // Use the largest two dimensions (ignore depth/thickness)
            float width = Mathf.Max(wallScale.x, wallScale.z); // Either X or Z will be the wall width
            float height = wallScale.y; // Y is always height

            // Calculate tiling - aim for roughly 2-4 meter bricks
            float tilingX = width / 2f; // 2 units per brick horizontally
            float tilingY = height / 2f; // 2 units per brick vertically

            Vector2 tiling = new Vector2(tilingX, tilingY);

            // Set tiling for proper brick proportions
            urpBrickMaterial.SetTextureScale("_BaseMap", tiling);
            if (brickNormal != null)
            {
                urpBrickMaterial.SetTextureScale("_BumpMap", tiling);
            }            // Apply to wall
            Renderer wallRenderer = wall.GetComponent<Renderer>();
            if (wallRenderer != null)
            {
                wallRenderer.material = urpBrickMaterial;
            }
        }
        else
        {
            Debug.LogError("Could not find brick texture at: Assets/TileableBricksWall/Textures/Bricks_diffuse.TGA");
        }
    }

    void CreateSimplePlayer()
    {
        // Create player object
        GameObject player = new GameObject("Player");
        player.transform.position = new Vector3(15, 1, 15);
        player.transform.rotation = Quaternion.Euler(0, 180, 0);

        // Add CharacterController
        CharacterController controller = player.AddComponent<CharacterController>();
        controller.height = 2f;
        controller.radius = 0.5f;

        // Add camera
        GameObject cameraObj = new GameObject("PlayerCamera");
        cameraObj.transform.SetParent(player.transform);
        cameraObj.transform.localPosition = new Vector3(0, 0.8f, 0);
        cameraObj.AddComponent<Camera>();

        // Add our simple movement script
        player.AddComponent<SimplePlayerController>();

        // Add Portal-style carry system
        try
        {
            // Find the MonoScript asset for PlayerCarrySystem
            string[] scriptGUIDs = AssetDatabase.FindAssets("PlayerCarrySystem t:MonoScript");
            if (scriptGUIDs.Length > 0)
            {
                string scriptPath = AssetDatabase.GUIDToAssetPath(scriptGUIDs[0]);
                MonoScript script = AssetDatabase.LoadAssetAtPath<MonoScript>(scriptPath);
                System.Type carrySystemType = script.GetClass();

                if (carrySystemType != null)
                {
                    Component carrySystem = player.AddComponent(carrySystemType);
                }
                else
                {
                    Debug.LogWarning("PlayerCarrySystem class not found in script");
                }
            }
            else
            {
                Debug.LogWarning("PlayerCarrySystem MonoScript not found in Assets");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to add PlayerCarrySystem component: {e.Message}");
        }
    }

    void CreateTestPressurePlate()
    {
        // Create pressure plate
        GameObject plate = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        plate.name = "TestPressurePlate";
        plate.transform.position = new Vector3(5, 0.1f, 0);
        plate.transform.localScale = new Vector3(2, 0.2f, 2);

        // Remove the default CapsuleCollider that comes with Cylinder (causes rolling issues)
        CapsuleCollider defaultCollider = plate.GetComponent<CapsuleCollider>();
        if (defaultCollider != null)
        {
            DestroyImmediate(defaultCollider);
        }

        // Add a BoxCollider for solid collision (better for flat surfaces)
        BoxCollider solidCollider = plate.AddComponent<BoxCollider>();
        solidCollider.isTrigger = false; // Keep it solid for standing on
        solidCollider.size = new Vector3(1f, 0.2f, 1f); // Match the visual thickness (0.2f scale)
        solidCollider.center = new Vector3(0, 0f, 0); // Centered on the plate

        // Add a second BoxCollider for trigger detection (slightly larger)
        BoxCollider triggerCollider = plate.AddComponent<BoxCollider>();
        triggerCollider.isTrigger = true;
        triggerCollider.size = new Vector3(1.2f, 1.5f, 1.2f); // Slightly larger and taller for detection
        triggerCollider.center = new Vector3(0, 0.5f, 0); // Raised up to detect objects above the plate

        // Add the pressure plate script
        plate.AddComponent<SimplePressurePlate>();

        // Make sure player has proper tag
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null)
        {
            player = GameObject.Find("Player");
            if (player != null)
            {
                player.tag = "Player";
            }
        }

        Debug.Log("Pressure plate created with BoxColliders (no CapsuleCollider issues)");
    }

    void CreateTestDoor()
    {
        // Create door
        GameObject door = GameObject.CreatePrimitive(PrimitiveType.Cube);
        door.name = "TestDoor";
        door.transform.position = new Vector3(-5, 2.5f, 0);
        door.transform.localScale = new Vector3(1, 5, 3);

        // Add the door script
        door.AddComponent<SimpleDoor>();
    }

    void ConnectPressurePlateToDoor()
    {
        // Find the pressure plate
        GameObject plate = GameObject.Find("TestPressurePlate");
        if (plate == null)
        {
            Debug.LogError("Pressure plate not found! Create it first with step 3.");
            return;
        }

        // Find the door
        GameObject door = GameObject.Find("TestDoor");
        if (door == null)
        {
            Debug.LogError("Door not found! Create it first with step 4.");
            return;
        }

        // Add the controller script directly to the pressure plate
        SimplePressurePlateController controller = plate.GetComponent<SimplePressurePlateController>();
        if (controller == null)
        {
            controller = plate.AddComponent<SimplePressurePlateController>();
        }

        // Connect the door (the controller finds the pressure plate component automatically)
        controller.targetDoor = door.GetComponent<SimpleDoor>();
    }

    void AddPlayerHealthSystem()
    {
        // Find the player
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null)
        {
            player = GameObject.Find("Player");
        }

        if (player == null)
        {
            Debug.LogError("Player not found! Create the player first with step 2.");
            return;
        }

        // Add health component
        SimplePlayerHealth healthComponent = player.GetComponent<SimplePlayerHealth>();
        if (healthComponent == null)
        {
            healthComponent = player.AddComponent<SimplePlayerHealth>();
        }
    }

    static void Step7_CreateCameraLinkedHealthHUD()
    {
        // Find the player
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null)
        {
            player = GameObject.Find("Player");
        }

        if (player == null)
        {
            Debug.LogError("Player not found! Create the player first with step 2.");
            return;
        }

        // Make sure player has health component
        SimplePlayerHealth healthComponent = player.GetComponent<SimplePlayerHealth>();
        if (healthComponent == null)
        {
            Debug.LogError("Player doesn't have SimplePlayerHealth component! Run step 6 first.");
            return;
        }

        // Clean up existing health displays and canvases
        CameraLinkedHealthDisplay[] existingDisplays = player.GetComponents<CameraLinkedHealthDisplay>();
        foreach (var display in existingDisplays)
        {
            Object.DestroyImmediate(display);
        }

        WorldSpaceHealthDisplay[] worldDisplays = player.GetComponents<WorldSpaceHealthDisplay>();
        foreach (var worldDisplay in worldDisplays)
        {
            Object.DestroyImmediate(worldDisplay);
        }

        // Remove all canvases to ensure clean state
        Canvas[] allCanvases = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
        foreach (Canvas canvas in allCanvases)
        {
            Object.DestroyImmediate(canvas.gameObject);
        }

        // Add new camera-linked health display
        CameraLinkedHealthDisplay newDisplay = player.AddComponent<CameraLinkedHealthDisplay>();

        if (newDisplay == null)
        {
            Debug.LogError("Failed to add CameraLinkedHealthDisplay component!");
        }

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
    }

    static void Step8_AddHalloweenPumpkin()
    {
        // Ensure "Carryable" tag exists
        CreateCarryableTag();

        // Check if pumpkin already exists
        GameObject existingPumpkin = GameObject.Find("HalloweenPumpkin");
        if (existingPumpkin != null)
        {
            Object.DestroyImmediate(existingPumpkin);
        }

        // Load the pumpkin model from Assets
        GameObject pumpkinPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Halloween Pumpkin/Pumpkin_01.fbx");

        if (pumpkinPrefab == null)
        {
            Debug.LogError("Could not find pumpkin model at Assets/Halloween Pumpkin/Pumpkin_01.fbx");
            return;
        }

        // Create pumpkin instance in the scene
        GameObject pumpkin = Object.Instantiate(pumpkinPrefab);
        pumpkin.name = "HalloweenPumpkin";
        pumpkin.tag = "Carryable"; // Add tag so it can trigger pressure plates
        pumpkin.transform.position = new Vector3(15f, 0f, 5f); // Position it on ground
        pumpkin.transform.localScale = Vector3.one * 1f; // Larger size: changed from 0.3f to 1f

        // Create URP-compatible pumpkin material using textures
        Texture2D pumpkinTexture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Halloween Pumpkin/Textures/pumpkin_01.png");

        if (pumpkinTexture != null)
        {
            // Create a new URP Lit material
            Material urpPumpkinMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            urpPumpkinMaterial.SetTexture("_BaseMap", pumpkinTexture);
            urpPumpkinMaterial.SetColor("_BaseColor", Color.white);
            urpPumpkinMaterial.name = "URP_PumpkinMaterial";

            // Try to load normal map and other textures
            Texture2D normalMap = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Halloween Pumpkin/Textures/pumpkin_01_nm.png");
            if (normalMap != null)
            {
                urpPumpkinMaterial.SetTexture("_BumpMap", normalMap);
                urpPumpkinMaterial.SetFloat("_BumpScale", 1f);
            }

            // Apply emission map if available
            Texture2D emissionMap = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Halloween Pumpkin/Textures/pumpkin_01_emit.png");
            if (emissionMap != null)
            {
                urpPumpkinMaterial.SetTexture("_EmissionMap", emissionMap);
                urpPumpkinMaterial.SetColor("_EmissionColor", new Color(1f, 0.6f, 0.2f, 1f)); // Orange glow
                urpPumpkinMaterial.EnableKeyword("_EMISSION");
            }

            // Apply to all renderers
            Renderer[] pumpkinRenderers = pumpkin.GetComponentsInChildren<Renderer>();
            foreach (Renderer renderer in pumpkinRenderers)
            {
                renderer.material = urpPumpkinMaterial;
            }
        }
        else
        {
            Debug.LogError("❌ Could not find pumpkin texture!");
            Debug.LogError("Expected texture path: Assets/Halloween Pumpkin/Textures/pumpkin_01.png");

            // Fallback: Create a simple orange material
            Material fallbackMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            fallbackMaterial.SetColor("_BaseColor", new Color(1f, 0.5f, 0.1f, 1f)); // Orange color
            fallbackMaterial.name = "Fallback_OrangeMaterial";

            Renderer[] renderers = pumpkin.GetComponentsInChildren<Renderer>();
            foreach (Renderer renderer in renderers)
            {
                renderer.material = fallbackMaterial;
            }
        }

        // Add collider for picking up (if not present)
        if (pumpkin.GetComponent<Collider>() == null)
        {
            SphereCollider sphereCollider = pumpkin.AddComponent<SphereCollider>();
            sphereCollider.radius = 0.35f; // Adjust as needed
        }

        // Add rigidbody for carry physics
        if (pumpkin.GetComponent<Rigidbody>() == null)
        {
            Rigidbody rb = pumpkin.AddComponent<Rigidbody>();
            rb.mass = 1f;
            rb.useGravity = true;
        }

        // Add CarryableObject component for Portal-style pickup
        try
        {
            // Find the MonoScript asset for CarryableObject
            string[] scriptGUIDs = AssetDatabase.FindAssets("CarryableObject t:MonoScript");
            if (scriptGUIDs.Length > 0)
            {
                string scriptPath = AssetDatabase.GUIDToAssetPath(scriptGUIDs[0]);
                MonoScript script = AssetDatabase.LoadAssetAtPath<MonoScript>(scriptPath);
                System.Type carryableType = script.GetClass();

                if (carryableType != null)
                {
                    Component carryable = pumpkin.AddComponent(carryableType);
                    Debug.Log("🎯 Added CarryableObject component - Press E to pick up!");
                }
                else
                {
                    Debug.LogWarning("CarryableObject class not found in script");
                }
            }
            else
            {
                Debug.LogWarning("CarryableObject MonoScript not found in Assets");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to add CarryableObject component: {e.Message}");
        }

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
    }

    static void Step9_AddAnimatedGhost()
    {
        // Check if ghost already exists
        GameObject existingGhost = GameObject.Find("AnimatedGhost");
        if (existingGhost != null)
        {
            Object.DestroyImmediate(existingGhost);
        }

        // Load the ghost prefab (try the animation version first)
        GameObject ghostPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GhostCharacter_Free/Prefabs/Ghost_animation.prefab");

        if (ghostPrefab == null)
        {
            // Fallback to regular ghost prefab
            ghostPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GhostCharacter_Free/Prefabs/Ghost.prefab");
        }

        if (ghostPrefab == null)
        {
            Debug.LogError("Could not find ghost prefab in Assets/GhostCharacter_Free/Prefabs/");
            return;
        }

        // Create ghost instance in the scene
        GameObject ghost = Object.Instantiate(ghostPrefab);
        ghost.name = "AnimatedGhost";
        ghost.transform.position = new Vector3(12f, 1f, -10f); // Position away from other objects
        ghost.transform.localScale = Vector3.one;

        // Ensure proper materials are applied (URP compatibility)
        ApplyGhostMaterials(ghost);

        // Add collision detection for player interaction
        SetupGhostCollision(ghost);

        // Add animation control script
        SetupGhostAnimation(ghost);

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
    }

    static void ApplyGhostMaterials(GameObject ghost)
    {
        // Load the ghost texture
        Texture2D ghostTexture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/GhostCharacter_Free/Textures/texture_ghost.png");
        Texture2D ghostOcclusion = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/GhostCharacter_Free/Textures/texture_ghost_occlusion.png");

        if (ghostTexture != null)
        {
            // Create a new URP Lit material (with transparency for ghost effect)
            Material urpGhostMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            urpGhostMaterial.SetTexture("_BaseMap", ghostTexture);
            urpGhostMaterial.SetColor("_BaseColor", new Color(1f, 1f, 1f, 0.8f)); // Slightly transparent for ghost effect
            urpGhostMaterial.name = "URP_GhostMaterial";

            // Enable transparency for ghost effect
            urpGhostMaterial.SetFloat("_Surface", 1); // Set to Transparent mode
            urpGhostMaterial.SetFloat("_Blend", 0); // Alpha blend mode
            urpGhostMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            urpGhostMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            urpGhostMaterial.SetInt("_ZWrite", 0);
            urpGhostMaterial.DisableKeyword("_ALPHATEST_ON");
            urpGhostMaterial.EnableKeyword("_ALPHABLEND_ON");
            urpGhostMaterial.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            urpGhostMaterial.renderQueue = 3000;

            // Apply occlusion map if available
            if (ghostOcclusion != null)
            {
                urpGhostMaterial.SetTexture("_OcclusionMap", ghostOcclusion);
                urpGhostMaterial.SetFloat("_OcclusionStrength", 1f);
            }

            // Add some emission for ghostly glow effect
            urpGhostMaterial.SetColor("_EmissionColor", new Color(0.2f, 0.3f, 1f, 1f)); // Blue ghostly glow
            urpGhostMaterial.EnableKeyword("_EMISSION");

            // Apply to all renderers in the ghost
            Renderer[] ghostRenderers = ghost.GetComponentsInChildren<Renderer>();
            foreach (Renderer renderer in ghostRenderers)
            {
                renderer.material = urpGhostMaterial;
            }

            Debug.Log("✨ Applied URP Ghost Material with transparency and emission");
        }
        else
        {
            Debug.LogError("❌ Could not find ghost texture at Assets/GhostCharacter_Free/Textures/texture_ghost.png");

            // Fallback: Create a simple semi-transparent white material with blue tint
            Material fallbackMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            fallbackMaterial.SetColor("_BaseColor", new Color(0.8f, 0.9f, 1f, 0.7f)); // Light blue tint, semi-transparent
            fallbackMaterial.name = "Fallback_GhostMaterial";

            // Enable transparency
            fallbackMaterial.SetFloat("_Surface", 1);
            fallbackMaterial.SetFloat("_Blend", 0);
            fallbackMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            fallbackMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            fallbackMaterial.SetInt("_ZWrite", 0);
            fallbackMaterial.EnableKeyword("_ALPHABLEND_ON");
            fallbackMaterial.renderQueue = 3000;

            Renderer[] renderers = ghost.GetComponentsInChildren<Renderer>();
            foreach (Renderer renderer in renderers)
            {
                renderer.material = fallbackMaterial;
            }
        }
    }

    static void SetupGhostCollision(GameObject ghost)
    {
        // Add a trigger collider for player detection if not already present
        Collider ghostCollider = ghost.GetComponent<Collider>();
        if (ghostCollider == null)
        {
            SphereCollider triggerCollider = ghost.AddComponent<SphereCollider>();
            triggerCollider.isTrigger = true;
            triggerCollider.radius = 2f; // Detection range around ghost
        }
        else
        {
            ghostCollider.isTrigger = true; // Make sure it's a trigger
        }

        // Add the ghost collision script for animation control
        if (ghost.GetComponent<GhostCollisionAnimator>() == null)
        {
            ghost.AddComponent<GhostCollisionAnimator>();
        }
    }

    static void SetupGhostAnimation(GameObject ghost)
    {
        // Check if ghost has an Animator component, add one if missing
        Animator animator = ghost.GetComponent<Animator>();
        if (animator == null)
        {
            animator = ghost.AddComponent<Animator>();
            Debug.Log("Added Animator component to ghost");
        }

        // Load and assign the AnimatorController
        RuntimeAnimatorController animatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/GhostCharacter_Free/Animators/AnimatorGhost.controller");

        if (animatorController != null)
        {
            animator.runtimeAnimatorController = animatorController;
            animator.enabled = true;
            Debug.Log("Ghost animator configured with AnimatorGhost controller");
        }
        else
        {
            Debug.LogError("Could not find AnimatorGhost.controller - ghost animations may not work");

            // Fallback: try to find any animation clips and play them directly
            AnimationClip idleClip = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/GhostCharacter_Free/AnimationClips/ghost_idle.anim");
            if (idleClip != null)
            {
                // Add Animation component as fallback
                Animation animationComponent = ghost.GetComponent<Animation>();
                if (animationComponent == null)
                {
                    animationComponent = ghost.AddComponent<Animation>();
                }
                animationComponent.AddClip(idleClip, "ghost_idle");
                animationComponent.clip = idleClip;
                animationComponent.wrapMode = WrapMode.Loop;
                Debug.Log("Added fallback Animation component with idle clip");
            }
        }
    }

    static void CreateCarryableTag()
    {
        // Get current tags
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tagsProp = tagManager.FindProperty("tags");

        // Check if "Carryable" tag already exists
        for (int i = 0; i < tagsProp.arraySize; i++)
        {
            SerializedProperty t = tagsProp.GetArrayElementAtIndex(i);
            if (t.stringValue.Equals("Carryable"))
            {
                return; // Tag already exists
            }
        }

        // Add the "Carryable" tag
        tagsProp.InsertArrayElementAtIndex(0);
        SerializedProperty newTagProp = tagsProp.GetArrayElementAtIndex(0);
        newTagProp.stringValue = "Carryable";
        tagManager.ApplyModifiedProperties();

        Debug.Log("Created 'Carryable' tag for pressure plate interactions");
    }
}