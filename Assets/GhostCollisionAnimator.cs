using UnityEngine;

/// <summary>
/// GhostCollisionAnimator - Triggers looping animation when player collides with ghost
/// Attach this to the ghost character to enable collision-based animation and deal damage over time
/// </summary>
public class GhostCollisionAnimator : MonoBehaviour
{
    [Header("Animation Settings")]
    public string animationTrigger = "StartAnimation"; // Animator trigger parameter
    public string loopBoolParameter = "IsLooping"; // Animator bool for looping

    [Header("Detection Settings")]
    public float detectionRadius = 1f; // How close player needs to be

    [Header("Movement Settings")]
    public float moveSpeed = 2f; // Speed at which ghost moves towards player
    public float chaseRange = 10f; // Range at which ghost starts chasing player
    public float stopDistance = 1.5f; // Distance to maintain from player (don't overlap)

    [Header("Damage Settings")]
    public int damagePerSecond = 10; // Damage dealt per second while in contact
    public float damageTickRate = 0.5f; // How often to deal damage (in seconds)

    private Animator ghostAnimator;
    private Animation ghostAnimation; // Fallback animation component
    private bool isAnimating = false;
    private bool playerInRange = false;
    private SimplePlayerHealth playerHealth; // Reference to player's health component
    private float lastDamageTime = 0f; // Track when we last dealt damage

    // Movement tracking
    private Transform playerTransform; // Reference to player's transform
    private bool isChasing = false; // Whether ghost is currently chasing player

    void Start()
    {
        // Get the animator component
        ghostAnimator = GetComponent<Animator>();
        ghostAnimation = GetComponent<Animation>();

        if (ghostAnimator == null && ghostAnimation == null)
        {
            Debug.LogWarning($"GhostCollisionAnimator on {gameObject.name} - No Animator or Animation component found!");
        }

        // Ensure we have a trigger collider
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;
        }

        // Find the player for movement tracking
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null)
        {
            player = GameObject.Find("Player");
        }

        if (player != null)
        {
            playerTransform = player.transform;
        }
        else
        {
            Debug.LogWarning($"Ghost {gameObject.name} - Could not find player for movement tracking!");
        }
    }

    void Update()
    {
        // Deal damage over time while player is in range
        if (playerInRange && playerHealth != null)
        {
            // Check if enough time has passed to deal damage
            if (Time.time - lastDamageTime >= damageTickRate)
            {
                // Calculate damage for this tick
                int damage = Mathf.RoundToInt(damagePerSecond * damageTickRate);

                // Deal damage to player
                playerHealth.TakeDamage(damage);

                // Update last damage time
                lastDamageTime = Time.time;

                Debug.Log($"Ghost {gameObject.name} dealt {damage} damage to player! (Rate: {damagePerSecond}/sec)");
            }
        }

        // Handle ghost movement towards player
        MoveTowardsPlayer();
    }

    void MoveTowardsPlayer()
    {
        if (playerTransform == null) return;

        // Calculate distance to player
        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

        // Check if player is within chase range
        if (distanceToPlayer <= chaseRange && distanceToPlayer > stopDistance)
        {
            if (!isChasing)
            {
                isChasing = true;
                Debug.Log($"Ghost {gameObject.name} started chasing player!");
            }

            // Calculate direction to player
            Vector3 direction = (playerTransform.position - transform.position).normalized;

            // Only move horizontally (don't change Y position to avoid floating/sinking)
            direction.y = 0;
            direction.Normalize();

            // Move towards player
            transform.position += direction * moveSpeed * Time.deltaTime;

            // Rotate to face player
            if (direction != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(direction);
            }
        }
        else if (distanceToPlayer > chaseRange)
        {
            if (isChasing)
            {
                isChasing = false;
                Debug.Log($"Ghost {gameObject.name} stopped chasing - player out of range");
            }
        }
        // If player is too close (within stopDistance), ghost stops moving to avoid overlap
    }

    void OnTriggerEnter(Collider other)
    {
        // Check if player entered the ghost's area
        if (other.CompareTag("Player"))
        {
            playerInRange = true;

            // Get player's health component for damage dealing
            playerHealth = other.GetComponent<SimplePlayerHealth>();
            if (playerHealth == null)
            {
                Debug.LogWarning($"Ghost {gameObject.name} - Player doesn't have SimplePlayerHealth component!");
            }

            StartGhostAnimation();

            // Start dealing damage immediately
            lastDamageTime = Time.time;
            Debug.Log($"Ghost {gameObject.name} started dealing damage to player!");
        }
    }

    void OnTriggerExit(Collider other)
    {
        // Check if player left the ghost's area
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            playerHealth = null; // Clear reference to stop damage

            // Keep animation running for a bit after player leaves
            Invoke("CheckStopAnimation", 2f);

            Debug.Log($"Ghost {gameObject.name} stopped dealing damage - player left range!");
        }
    }

    void StartGhostAnimation()
    {
        if (isAnimating) return;

        isAnimating = true;

        // Try Animator component first
        if (ghostAnimator != null)
        {
            // Try different ways to trigger animation based on animator setup
            if (ghostAnimator.parameters.Length > 0)
            {
                // Try to find and trigger animation parameters
                foreach (AnimatorControllerParameter param in ghostAnimator.parameters)
                {
                    if (param.type == AnimatorControllerParameterType.Trigger)
                    {
                        ghostAnimator.SetTrigger(param.name);
                        Debug.Log($"Ghost animation triggered: {param.name}");
                        break;
                    }
                    else if (param.type == AnimatorControllerParameterType.Bool)
                    {
                        ghostAnimator.SetBool(param.name, true);
                        Debug.Log($"Ghost animation bool enabled: {param.name}");
                        break;
                    }
                }
            }
            else
            {
                // If no parameters, try to play default animation
                if (ghostAnimator.runtimeAnimatorController != null)
                {
                    ghostAnimator.enabled = true;
                    Debug.Log("Ghost animator enabled - playing default animation");
                }
            }
        }
        // Fallback to Animation component
        else if (ghostAnimation != null)
        {
            // Play the first available animation clip
            foreach (AnimationState state in ghostAnimation)
            {
                ghostAnimation.Play(state.name);
                Debug.Log($"Ghost animation (Legacy) playing: {state.name}");
                break;
            }
        }
    }

    void CheckStopAnimation()
    {
        if (!playerInRange)
        {
            StopGhostAnimation();
        }
    }

    void StopGhostAnimation()
    {
        if (!isAnimating) return;

        isAnimating = false;

        // Try to stop Animator animation
        if (ghostAnimator != null)
        {
            // Try to stop animation parameters
            if (ghostAnimator.parameters.Length > 0)
            {
                foreach (AnimatorControllerParameter param in ghostAnimator.parameters)
                {
                    if (param.type == AnimatorControllerParameterType.Bool)
                    {
                        ghostAnimator.SetBool(param.name, false);
                        Debug.Log($"Ghost animation bool disabled: {param.name}");
                        break;
                    }
                }
            }
        }
        // Stop Animation component
        else if (ghostAnimation != null)
        {
            ghostAnimation.Stop();
            Debug.Log("Ghost animation (Legacy) stopped");
        }
    }

    void OnDrawGizmosSelected()
    {
        // Draw detection radius in Scene view
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}