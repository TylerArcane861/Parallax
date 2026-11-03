using UnityEngine;
using UnityEngine.InputSystem;

public class TimeReversibleObject : MonoBehaviour
{
    private Renderer objectRenderer;
    private Collider objectCollider;

    private void Awake()
    {
        objectRenderer = GetComponent<Renderer>();
        objectCollider = GetComponent<Collider>();
    }

    private void Update()
    {
        // Press R on the keyboard.
        bool keyboardPressed =
            Keyboard.current != null &&
            Keyboard.current.rKey.wasPressedThisFrame;

        // Press A on Xbox or Cross on PlayStation.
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
        if (objectRenderer == null)
        {
            return;
        }

        // Toggle the object's visibility.
        bool shouldBeVisible = !objectRenderer.enabled;

        objectRenderer.enabled = shouldBeVisible;

        // Toggle collision with the object.
        if (objectCollider != null)
        {
            objectCollider.enabled = shouldBeVisible;
        }
    }
}