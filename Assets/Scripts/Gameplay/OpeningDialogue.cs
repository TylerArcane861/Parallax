using UnityEngine;
using UnityEngine.InputSystem;

// Shows the opening story and game instructions.
public class OpeningDialogue : MonoBehaviour
{
    private string[] dialogueLines =
    {
        "What... just happened?",
        "The door was closed a moment. It open an by itself, even the crack from it collapsing are gone.",
        "I did not touch anything, but the room feels like it is pulling backward.",
        "Maybe I can undo what just happened."
    };

    private int currentLine = 0;
    private bool dialogueActive = true;

    private PlayerMovement playerMovement;
    private PlayerInteraction playerInteraction;

    private void Start()
    {
        // Stop movement and interaction while the opening dialogue is visible.
        playerMovement = GetComponent<PlayerMovement>();
        playerInteraction = GetComponent<PlayerInteraction>();

        if (playerMovement != null)
        {
            playerMovement.enabled = false;
        }

        if (playerInteraction != null)
        {
            playerInteraction.enabled = false;
        }
    }

    private void Update()
    {
        if (!dialogueActive)
        {
            return;
        }

        // Press Space, Enter, or controller A/Cross to continue.
        bool continuePressed =
            (Keyboard.current != null &&
            (Keyboard.current.spaceKey.wasPressedThisFrame ||
             Keyboard.current.enterKey.wasPressedThisFrame)) ||

            (Gamepad.current != null &&
             Gamepad.current.buttonSouth.wasPressedThisFrame);

        if (continuePressed)
        {
            currentLine++;

            // Close the dialogue after the final line.
            if (currentLine >= dialogueLines.Length)
            {
                dialogueActive = false;

                if (playerMovement != null)
                {
                    playerMovement.enabled = true;
                }

                if (playerInteraction != null)
                {
                    playerInteraction.enabled = true;
                }
            }
        }
    }

    private void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = 22;
        style.alignment = TextAnchor.MiddleLeft;
        style.normal.textColor = Color.white;
        style.padding = new RectOffset(25, 25, 15, 15);

        // Display the opening dialogue.
        if (dialogueActive)
        {
            string dialogueText =
                "PLAYER\n\n" +
                dialogueLines[currentLine] +
                "\n\nPress SPACE or A to continue";

            GUI.Box(
                new Rect(60, Screen.height - 240, Screen.width - 120, 180),
                dialogueText,
                style
            );
        }

        // Keep the controls visible during the game.
        GUI.Box(
            new Rect(20, 20, 360, 125),
            "CONTROLS\n\n" +
            "WASD / Left Stick: Move\n" +
            "E: Interact\n" +
            "Hold R: Reverse Time",
            style
        );
    }
}