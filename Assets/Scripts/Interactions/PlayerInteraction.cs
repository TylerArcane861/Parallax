using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    // How close the Player must be to interact with an object.
    [SerializeField] private float interactionRange = 2f;

    private void Update()
    {
        // Check whether the Player pressed the interact button.
        if (!InteractButtonPressed())
        {
            return;
        }

        // Find colliders near the Player.
        Collider[] nearbyObjects = Physics.OverlapSphere(
            transform.position,
            interactionRange
        );

        // Check each nearby object.
        foreach (Collider nearbyObject in nearbyObjects)
        {
            // Look for the examination script on the object.
            ExaminableObject examinableObject =
                nearbyObject.GetComponent<ExaminableObject>();

            // If the object can be examined, examine it.
            if (examinableObject != null)
            {
                examinableObject.Examine();

                // Stop after finding the first examinable object.
                return;
            }
        }
    }

    private bool InteractButtonPressed()
    {
        // Press E on the keyboard to interact.
        bool keyboardPressed =
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame;

        // Press the bottom button on a controller:
        // A on Xbox or Cross on PlayStation.
        bool controllerPressed =
            Gamepad.current != null &&
            Gamepad.current.buttonSouth.wasPressedThisFrame;

        return keyboardPressed || controllerPressed;
    }

    private void OnDrawGizmosSelected()
    {
        // Shows the interaction range in the Scene window.
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
    }
}