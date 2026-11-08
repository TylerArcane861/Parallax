using UnityEngine;
using UnityEngine.InputSystem;

// Automatically adds a Character Controller to the Player
// if the Player does not already have one.
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    // EDITED: When this is true, the Player ignores movement input.
    // The time-rewind system turns it on while the rewind button is held,
    // so the Player is moved by the recorded history instead of the keyboard.
    // It is false by default, so scenes that do not use it behave as before.
    public static bool InputLocked;

    // The Player's movement speed.
    [SerializeField] private float moveSpeed = 5f;

    // How quickly the Player turns toward the movement direction.
    [SerializeField] private float rotationSpeed = 720f;

    // The force pulling the Player downward.
    [SerializeField] private float gravity = -9.81f;

    // Stores the Character Controller attached to the Player.
    private CharacterController controller;

    // Stores the Player's current vertical speed.
    private float verticalVelocity;

    private void Awake()
    {
        // Finds the Character Controller attached to this Player.
        controller = GetComponent<CharacterController>();

        // Make sure the Player can move when the scene starts.
        InputLocked = false;
    }

    private void Update()
    {
        // EDITED: While time is rewinding, do nothing here.
        // The rewind system is placing the Player at recorded positions.
        if (InputLocked)
        {
            // Reset falling speed so the Player does not "remember" a fall.
            verticalVelocity = -2f;
            return;
        }

        // Stores the direction the Player should move.
        Vector2 input = Vector2.zero;

        // Check whether a keyboard is connected.
        if (Keyboard.current != null)
        {
            // W and S control forward and backward movement.
            // A and D control left and right movement.
            input = new Vector2(
                (Keyboard.current.dKey.isPressed ? 1f : 0f) -
                (Keyboard.current.aKey.isPressed ? 1f : 0f),

                (Keyboard.current.wKey.isPressed ? 1f : 0f) -
                (Keyboard.current.sKey.isPressed ? 1f : 0f)
            );
        }

        // Check whether a game controller is connected.
        if (Gamepad.current != null)
        {
            // Read movement from the controller's left stick.
            Vector2 gamepadInput = Gamepad.current.leftStick.ReadValue();

            // Use controller input if the stick is being moved.
            if (gamepadInput.sqrMagnitude > 0.01f)
            {
                input = gamepadInput;
            }
        }

        // Convert 2D input into 3D ground movement.
        Vector3 move = new Vector3(input.x, 0f, input.y);

        // Prevent faster diagonal movement.
        move = Vector3.ClampMagnitude(move, 1f);

        // Rotate the Player to face the direction of movement.
        if (move.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(move, Vector3.up);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        // Keep the Player grounded.
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        // Apply gravity.
        verticalVelocity += gravity * Time.deltaTime;

        // Apply movement speed.
        Vector3 velocity = move * moveSpeed;

        // Add vertical movement.
        velocity.y = verticalVelocity;

        // Move the Player.
        controller.Move(velocity * Time.deltaTime);
    }
}
