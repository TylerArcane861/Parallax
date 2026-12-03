using UnityEngine;

namespace ParallaxGame
{
    // NoteInteractable
    // -------------------------------------------------------------------------
    // A readable object (a ledger page, a letter). When the player uses it, its
    // lines appear in the dialogue box. Good for clues.
    public class NoteInteractable : Interactable
    {
        [SerializeField] private string speaker = "";

        [TextArea(2, 5)]
        [SerializeField] private string[] lines;

        public override void Interact()
        {
            if (ParallaxHUD.Instance != null)
            {
                ParallaxHUD.Instance.ShowDialogue(speaker, lines, null);
            }
        }
    }
}
