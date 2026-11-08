using UnityEngine;

// Displays a completion message when the Player reaches the exit.
public class ExitZone : MonoBehaviour
{
    // Keeps track of whether the Player reached the exit.
    private bool playerReachedExit = false;

    private void OnTriggerEnter(Collider other)
    {
        // Checks whether the object entering the exit is the Player.
        if (other.GetComponentInParent<PlayerMovement>() != null)
        {
            playerReachedExit = true;

            // EDITED: Switch off the rewind power now that the puzzle is finished.
            // (Does nothing in scenes that have no TimeRewindController.)
            if (TimeRewindController.Instance != null)
            {
                TimeRewindController.Instance.Finish();
            }

            // EDITED: Tell the on-screen display the puzzle is complete, so it
            // stops showing "door closed" hints.
            if (PuzzleHUD.Instance != null)
            {
                PuzzleHUD.Instance.MarkComplete();
            }
        }
    }

    private void OnGUI()
    {
        // Do not display anything until the Player reaches the exit.
        if (!playerReachedExit)
        {
            return;
        }

        // Create a simple message style.
        GUIStyle messageStyle = new GUIStyle(GUI.skin.box);
        messageStyle.fontSize = 32;
        messageStyle.alignment = TextAnchor.MiddleCenter;
        messageStyle.normal.textColor = Color.white;

        // Display the completion message in the center of the screen.
        // EDITED: the text now reads "Prototype Complete!"
        GUI.Box(
            new Rect(
                Screen.width / 2 - 250,
                Screen.height / 2 - 50,
                500,
                100
            ),
            "Prototype Complete!",
            messageStyle
        );
    }
}
