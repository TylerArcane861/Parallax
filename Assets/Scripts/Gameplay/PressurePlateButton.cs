using UnityEngine;

// PressurePlateButton
// -----------------------------------------------------------------------------
// A floor button. When the Player steps on it, it opens the door.
//
// IMPORTANT: the button works only ONCE. After it has been used it stays used
// (and stays pressed down), so if the Player misses the open door there is no
// way to open it again... except by rewinding time. Rewinding restores the
// button to its unused state, because "used" is saved in the rewind history.
//
// Put this on the button object (and also add a TimeReversibleObject to it).
public class PressurePlateButton : MonoBehaviour, ITimeStateful
{
    // The door this button opens.
    [SerializeField] private TimedDoor door;

    // Half the width of the pressure plate. The Player must stand within this.
    [SerializeField] private float halfSize = 1f;

    // How far the plate sinks when pressed.
    [SerializeField] private float pressDepth = 0.06f;

    // Colours: not pressed yet, and already used.
    [SerializeField] private Color readyColor = new Color(0.25f, 0.55f, 1f);
    [SerializeField] private Color usedColor = new Color(0.35f, 0.35f, 0.4f);

    // True once the button has been pressed.
    private bool used;

    private Transform player;
    private Renderer plateRenderer;
    private float restY;

    private void Awake()
    {
        plateRenderer = GetComponent<Renderer>();
        restY = transform.position.y;
    }

    private void Start()
    {
        // Find the Player by looking for the movement script.
        PlayerMovement movement = FindFirstObjectByType<PlayerMovement>();

        if (movement != null)
        {
            player = movement.transform;
        }
    }

    private void Update()
    {
        // While rewinding, the saved history controls this object.
        if (!TimeRewindController.IsRewinding)
        {
            // Press the button if the Player is standing on it.
            if (!used && player != null && PlayerIsOnPlate())
            {
                used = true;

                if (door != null)
                {
                    door.Open();
                }

                if (PuzzleHUD.Instance != null)
                {
                    PuzzleHUD.Instance.ShowMessage("Door open! Run to the exit!", 3f);
                }
            }

            // Sink the plate down when used.
            Vector3 position = transform.position;
            position.y = used ? restY - pressDepth : restY;
            transform.position = position;
        }

        // Colour follows the state (also while rewinding).
        if (plateRenderer != null)
        {
            plateRenderer.material.color = used ? usedColor : readyColor;
        }
    }

    // True if the Player is standing on the plate (ignoring height).
    private bool PlayerIsOnPlate()
    {
        Vector3 offset = player.position - transform.position;
        return Mathf.Abs(offset.x) <= halfSize && Mathf.Abs(offset.z) <= halfSize;
    }

    // ITimeStateful: save "used or not" for the rewind history.
    public void CaptureState(out int stateId, out float stateValue)
    {
        stateId = used ? 1 : 0;
        stateValue = 0f;
    }

    // ITimeStateful: restore "used or not" from the rewind history.
    public void ApplyState(int stateId, float stateValue)
    {
        used = (stateId == 1);
    }
}
