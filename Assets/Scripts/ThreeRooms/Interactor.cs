using UnityEngine;
using UnityEngine.InputSystem;

namespace ParallaxGame
{
    // Interactor
    // -------------------------------------------------------------------------
    // Lives on the Player. Every frame it finds the closest Interactable within
    // reach, shows its prompt, and uses it when the Interact button is pressed.
    //
    //   Keyboard:   E
    //   Controller: West button (X on Xbox, Square on PlayStation)
    //
    // (The South button is reserved for reversing time.)
    public class Interactor : MonoBehaviour
    {
        private Interactable current;

        private void Update()
        {
            ParallaxHUD hud = ParallaxHUD.Instance;
            current = null;

            // No interacting during dialogue or the ending.
            if (hud != null && (hud.DialogueOpen || hud.EndingShown))
            {
                return;
            }

            // Find the closest usable object (ignoring height).
            float best = float.MaxValue;
            for (int i = 0; i < Interactable.All.Count; i++)
            {
                Interactable item = Interactable.All[i];
                if (!item.CanInteract) continue;

                Vector3 offset = item.transform.position - transform.position;
                offset.y = 0f;
                float distance = offset.magnitude;

                if (distance <= item.Reach && distance < best)
                {
                    best = distance;
                    current = item;
                }
            }

            if (hud != null)
            {
                if (current != null) hud.ShowPrompt(current.Prompt);
                else hud.HidePrompt();
            }

            if (current != null && InteractPressed())
            {
                // Do not reuse the same key press that just closed a dialogue.
                if (hud == null || Time.frameCount != hud.LastDialogueCloseFrame)
                {
                    current.Interact();
                }
            }
        }

        private bool InteractPressed()
        {
            bool key = Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
            bool pad = Gamepad.current != null && Gamepad.current.buttonWest.wasPressedThisFrame;
            return key || pad;
        }
    }
}
