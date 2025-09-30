using UnityEngine;

/// <summary>
/// Simple Door - Phase 2  
/// Manual open/close for testing, no automatic triggers yet
/// </summary>
public class SimpleDoor : MonoBehaviour
{
    [Header("Door Settings")]
    public Vector3 openOffset = new Vector3(0, 3, 0); // Move up by 3 units
    public float moveSpeed = 2f;

    private Vector3 closedPosition;
    private Vector3 openPosition;
    private bool isOpen = false;
    private bool isMoving = false;

    void Start()
    {
        closedPosition = transform.position;
        openPosition = closedPosition + openOffset;

        Debug.Log($"Simple Door '{gameObject.name}' initialized - Press O to open, C to close");
    }

    void Update()
    {
        // Handle manual input for testing
        if (Input.GetKeyDown(KeyCode.O))
        {
            OpenDoor();
        }
        else if (Input.GetKeyDown(KeyCode.C))
        {
            CloseDoor();
        }

        // Handle movement animation
        if (isMoving)
        {
            Vector3 target = isOpen ? openPosition : closedPosition;
            transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);

            // Check if reached target
            if (Vector3.Distance(transform.position, target) < 0.01f)
            {
                transform.position = target;
                isMoving = false;
                Debug.Log($"Door '{gameObject.name}' finished moving - Now {(isOpen ? "OPEN" : "CLOSED")}");
            }
        }
    }

    public void OpenDoor()
    {
        if (!isOpen && !isMoving)
        {
            Debug.Log($"Door '{gameObject.name}' starting to OPEN");
            isOpen = true;
            isMoving = true;
        }
    }

    public void CloseDoor()
    {
        if (isOpen && !isMoving)
        {
            Debug.Log($"Door '{gameObject.name}' starting to CLOSE");
            isOpen = false;
            isMoving = true;
        }
    }

    // Public methods for other scripts
    public bool IsOpen()
    {
        return isOpen;
    }

    public bool IsMoving()
    {
        return isMoving;
    }
}