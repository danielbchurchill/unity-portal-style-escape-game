using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Simple Pressure Plate - Phase 2
/// Responds to both Player and Carryable objects, tracks multiple objects
/// </summary>
public class SimplePressurePlate : MonoBehaviour
{
    [Header("Visual Settings")]
    public Color normalColor = Color.gray;
    public Color pressedColor = Color.green;

    private Renderer plateRenderer;
    private bool isPressed = false;
    private HashSet<Collider> objectsOnPlate = new HashSet<Collider>(); // Track multiple objects

    void Start()
    {
        plateRenderer = GetComponent<Renderer>();

        // Set initial color
        if (plateRenderer != null)
        {
            plateRenderer.material.color = normalColor;
        }

        Debug.Log($"Simple Pressure Plate '{gameObject.name}' initialized");
    }

    void OnTriggerEnter(Collider other)
    {
        // Respond to both Player and Carryable objects (like the pumpkin)
        if (other.CompareTag("Player") || other.CompareTag("Carryable"))
        {
            Debug.Log($"Pressure plate '{gameObject.name}' detected {other.name} with tag '{other.tag}' entering trigger");

            objectsOnPlate.Add(other);

            if (!isPressed)
            {
                isPressed = true;
                UpdateVisuals();
                Debug.Log($"Pressure plate '{gameObject.name}' PRESSED by {other.name}! (Objects on plate: {objectsOnPlate.Count})");
            }
            else
            {
                Debug.Log($"Pressure plate '{gameObject.name}' already pressed. Total objects: {objectsOnPlate.Count}");
            }
        }
        else
        {
            Debug.Log($"Pressure plate '{gameObject.name}' ignored object {other.name} with tag '{other.tag}'");
        }
    }

    void OnTriggerExit(Collider other)
    {
        // Respond to both Player and Carryable objects (like the pumpkin)
        if (other.CompareTag("Player") || other.CompareTag("Carryable"))
        {
            Debug.Log($"Pressure plate '{gameObject.name}' detected {other.name} with tag '{other.tag}' exiting trigger");

            objectsOnPlate.Remove(other);

            // Only release if no objects remain on the plate
            if (isPressed && objectsOnPlate.Count == 0)
            {
                isPressed = false;
                UpdateVisuals();
                Debug.Log($"Pressure plate '{gameObject.name}' RELEASED by {other.name}! (Objects on plate: {objectsOnPlate.Count})");
            }
            else if (objectsOnPlate.Count > 0)
            {
                Debug.Log($"Pressure plate '{gameObject.name}' still has {objectsOnPlate.Count} objects, staying pressed");
            }
        }
    }

    void UpdateVisuals()
    {
        if (plateRenderer != null)
        {
            plateRenderer.material.color = isPressed ? pressedColor : normalColor;
        }
    }

    // Public method for other scripts to check if pressed
    public bool IsPressed()
    {
        return isPressed;
    }
}