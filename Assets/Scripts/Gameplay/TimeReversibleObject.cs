using UnityEngine;
using UnityEngine.InputSystem;

public class TimeReversibleObject : MonoBehaviour
{
    private Renderer objectRenderer;
    private Collider objectCollider;

    private void Start()
    {
        objectRenderer = GetComponent<Renderer>();
        objectCollider = GetComponent<Collider>();
    }

    private void Update()
    {
        // Keyboard: R
        bool keyboardPressed =
            Keyboard.current != null &&
            Keyboard.current.rKey.wasPressedThisFrame;

        // Controller: A button on Xbox / Cross button on PlayStation
        bool controllerPressed =
            Gamepad.current != null &&
            Gamepad.current.buttonSouth.wasPressedThisFrame;

        if (keyboardPressed || controllerPressed)
        {
            ReverseTime();
        }
    }

    private void ReverseTime()
    {
        // Toggle the object's visibility and collision.
        bool shouldBeVisible = !objectRenderer.enabled;

        objectRenderer.enabled = shouldBeVisible;
        objectCollider.enabled = shouldBeVisible;
    }
}