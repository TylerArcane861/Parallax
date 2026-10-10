using UnityEngine;
using UnityEngine.InputSystem;

// Automatically adds a Character Controller to the Player
// if the Player does not already have one.
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    // The Player's movement speed.
    // You can change this value in Unity's Inspector.
    [SerializeField] private float moveSpeed = 5f;

    // The force pulling the Player downward.
    // A negative value represents gravity.
    [SerializeField] private float gravity = -9.81f;

    // Stores the Character Controller attached to the Player.
    private CharacterController controller;

    // Stores the Player's current vertical speed.
    private float verticalVelocity;

    private void Awake()
    {
        // Finds the Character Controller attached to this Player.
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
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
            // Read the movement of the controller's left stick.
            Vector2 gamepadInput = Gamepad.current.leftStick.ReadValue();

            // Use the controller input if the left stick is being moved.
            if (gamepadInput.sqrMagnitude > 0.01f)
            {
                input = gamepadInput;
            }
        }

        // Convert the 2D keyboard/controller input into 3D movement.
        // The Y value is initially 0 because the Player is moving along the ground.
        Vector3 move = new Vector3(input.x, 0f, input.y);

        // Prevent the Player from moving faster diagonally.
        move = Vector3.ClampMagnitude(move, 1f);

        // If the Player is touching the ground and falling,
        // keep the Player slightly grounded.
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        // Apply gravity over time.
        verticalVelocity += gravity * Time.deltaTime;

        // Multiply the horizontal movement by the movement speed.
        Vector3 velocity = move * moveSpeed;

        // Add the vertical movement caused by gravity.
        velocity.y = verticalVelocity;

        // Move the Player using the Character Controller.
        // Time.deltaTime keeps the movement consistent across different computers.
        controller.Move(velocity * Time.deltaTime);
    }
}