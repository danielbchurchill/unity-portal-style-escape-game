using UnityEngine;

/// <summary>
/// Simple Pressure Plate Controller - Phase 3
/// Connects a pressure plate to a door automatically
/// </summary>
public class SimplePressurePlateController : MonoBehaviour
{
    [Header("Connection Settings")]
    public SimpleDoor targetDoor; // Drag the door here in inspector

    private SimplePressurePlate pressurePlate;

    void Start()
    {
        pressurePlate = GetComponent<SimplePressurePlate>();

        if (pressurePlate == null)
        {
            Debug.LogError($"SimplePressurePlateController on '{gameObject.name}' needs a SimplePressurePlate component!");
            return;
        }

        if (targetDoor == null)
        {
            Debug.LogWarning($"SimplePressurePlateController on '{gameObject.name}' has no target door assigned!");
            return;
        }

        Debug.Log($"Pressure Plate Controller initialized - '{gameObject.name}' will control '{targetDoor.gameObject.name}'");
    }

    void Update()
    {
        if (pressurePlate == null || targetDoor == null) return;

        // Check if pressure plate state changed
        bool platePressed = pressurePlate.IsPressed();
        bool doorOpen = targetDoor.IsOpen();

        // Auto-control the door based on pressure plate
        if (platePressed && !doorOpen && !targetDoor.IsMoving())
        {
            targetDoor.OpenDoor();
            Debug.Log($"Pressure plate triggered - opening door '{targetDoor.gameObject.name}'");
        }
        else if (!platePressed && doorOpen && !targetDoor.IsMoving())
        {
            targetDoor.CloseDoor();
            Debug.Log($"Pressure plate released - closing door '{targetDoor.gameObject.name}'");
        }
    }
}