using UnityEngine;
using UnityEngine.InputSystem;

// Opens the door while the player holds the time-reversal button.
public class ReversibleDoor : MonoBehaviour
{
    [SerializeField] private float openHeight = 5f;
    [SerializeField] private float movementSpeed = 4f;

    private Vector3 closedPosition;
    private Vector3 openPosition;

    private bool surpriseShown = false;
    private float surpriseTimer = 0f;

    private void Awake()
    {
        // Remember where the closed door begins.
        closedPosition = transform.position;

        // The reversed position is above the doorway.
        openPosition = closedPosition + Vector3.up * openHeight;
    }

    private void Update()
    {
        bool reverseHeld =
            (Keyboard.current != null &&
             Keyboard.current.rKey.isPressed) ||

            (Gamepad.current != null &&
             Gamepad.current.buttonSouth.isPressed);

        // Show the player's surprise the first time time reversal works.
        if (reverseHeld && !surpriseShown)
        {
            surpriseShown = true;
            surpriseTimer = 3f;
        }

        // Count down the surprise message.
        if (surpriseTimer > 0f)
        {
            surpriseTimer -= Time.deltaTime;
        }

        // Holding R opens the door.
        // Releasing R closes it again.
        Vector3 targetPosition =
            reverseHeld ? openPosition : closedPosition;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            movementSpeed * Time.deltaTime
        );
    }

    private void OnGUI()
    {
        if (surpriseTimer <= 0f)
        {
            return;
        }

        GUIStyle surpriseStyle = new GUIStyle(GUI.skin.box);
        surpriseStyle.fontSize = 28;
        surpriseStyle.alignment = TextAnchor.MiddleCenter;
        surpriseStyle.normal.textColor = Color.white;

        GUI.Box(
            new Rect(
                Screen.width / 2 - 275,
                Screen.height / 2 - 70,
                550,
                140
            ),
            "PLAYER:\nWait... I just reversed time?!",
            surpriseStyle
        );
    }
}