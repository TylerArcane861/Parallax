using UnityEngine;

// TimedDoor
// -----------------------------------------------------------------------------
// A door that slides down into the floor when opened, stays open for a few
// seconds, then slides back up and closes.
//
// This script also implements ITimeStateful. That means the rewind system saves
// "is the door open, and how many seconds are left?" and can restore it.
// The door is never hidden or deleted: it really slides back along its path.
//
// Put this on the door object (and also add a TimeReversibleObject to it).
public class TimedDoor : MonoBehaviour, ITimeStateful
{
    // The two things the door can be.
    private enum DoorState
    {
        Closed = 0,
        Open = 1
    }

    // How many seconds the door stays open.
    [SerializeField] private float openSeconds = 4f;

    // How far the door sinks into the floor when it opens.
    [SerializeField] private float slideDistance = 1.3f;

    // How fast the door slides.
    [SerializeField] private float slideSpeed = 4f;

    // Colours make the state easy to see.
    [SerializeField] private Color closedColor = new Color(0.85f, 0.2f, 0.2f);
    [SerializeField] private Color openColor = new Color(0.2f, 0.85f, 0.35f);

    private DoorState state = DoorState.Closed;
    private float timeLeft;
    private Vector3 closedPosition;
    private Renderer doorRenderer;

    private void Awake()
    {
        // Remember where the door sits when it is closed.
        closedPosition = transform.position;
        doorRenderer = GetComponent<Renderer>();
    }

    // Called by the button to open the door.
    public void Open()
    {
        state = DoorState.Open;
        timeLeft = openSeconds;
    }

    private void Update()
    {
        // While time is rewinding, the recorded history moves the door,
        // so this script must not fight against it.
        if (!TimeRewindController.IsRewinding)
        {
            // Count down while the door is open.
            if (state == DoorState.Open)
            {
                timeLeft -= Time.deltaTime;

                if (timeLeft <= 0f)
                {
                    state = DoorState.Closed;

                    // Tell the player what happened and what to do.
                    if (PuzzleHUD.Instance != null && !PuzzleHUD.Instance.IsComplete)
                    {
                        PuzzleHUD.Instance.ShowMessage(
                            "The door closed! Hold R to reverse time.", 5f);
                    }
                }
            }

            // Slide toward the open or closed position.
            float targetY = (state == DoorState.Open)
                ? closedPosition.y - slideDistance
                : closedPosition.y;

            Vector3 target = new Vector3(closedPosition.x, targetY, closedPosition.z);

            transform.position = Vector3.MoveTowards(
                transform.position, target, slideSpeed * Time.deltaTime);
        }

        // Colour always follows the state (also while rewinding).
        if (doorRenderer != null)
        {
            doorRenderer.material.color = (state == DoorState.Open) ? openColor : closedColor;
        }
    }

    // ITimeStateful: save the door's state for the rewind history.
    public void CaptureState(out int stateId, out float stateValue)
    {
        stateId = (int)state;
        stateValue = timeLeft;
    }

    // ITimeStateful: restore the door's state from the rewind history.
    public void ApplyState(int stateId, float stateValue)
    {
        state = (DoorState)stateId;
        timeLeft = stateValue;
    }
}
