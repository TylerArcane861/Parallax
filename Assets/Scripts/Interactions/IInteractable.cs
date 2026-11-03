// IInteractable
// -----------------------------------------------------------------------------
// An "interface" is like a checklist. Any script that says it is an IInteractable
// promises to have the three things listed below.
//
// PlayerInteraction looks for IInteractable objects near the Player. This means
// the Player can talk to NPCs, examine notes, and press switches using the
// exact same button, without PlayerInteraction needing to know what each
// object actually is.
public interface IInteractable
{
    // The short text shown in the on-screen prompt, for example "Talk to Archivist".
    string PromptText { get; }

    // Returns true when the object can be used right now.
    // (A switch that is in the middle of moving might return false.)
    bool CanInteract { get; }

    // Called when the Player presses the Interact button near this object.
    void Interact();
}
