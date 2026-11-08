using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// ITimeStateful
// -----------------------------------------------------------------------------
// Some objects have extra "state" besides where they are, such as a door that is
// Open or Closed with a countdown. If a script on the same object implements this
// interface, TimeReversibleObject will record that state too and restore it
// when time is rewound.
public interface ITimeStateful
{
    // Give the current state to the recorder (a whole number and a decimal number).
    void CaptureState(out int stateId, out float stateValue);

    // Put the object back into a state that was recorded earlier.
    void ApplyState(int stateId, float stateValue);
}

// TimeReversibleObject  (REPAIRED)
// -----------------------------------------------------------------------------
// The old version of this script only turned the object's renderer on and off.
// This version performs REAL rewinding:
//
//   * While time is moving normally, it saves a "snapshot" of the object
//     (position, rotation, and any extra state) 50 times per second.
//   * While the rewind button is held, it stops saving and instead plays the
//     snapshots back in reverse order, one per physics step (real time speed).
//   * It only remembers the last few seconds (Inspector: History Seconds).
//
// Nothing is hidden or deleted. The object is really moved back to where it was.
//
// Put this on anything that should rewind. In the playtest scene that is the door
// and the button ONLY. The Player does not have this script, so the Player is
// not rewound and keeps full control while time runs backward for the puzzle.
// (If you ever add it to an object with a CharacterController, it will be
// moved back along its recorded path, which is why the Player is left out.)
// If the scene has no TimeRewindController, the object falls back to the old
// behaviour (toggle visibility with R) so older test scenes keep working.
public class TimeReversibleObject : MonoBehaviour
{
    // One saved moment in time for this object.
    private struct Snapshot
    {
        public Vector3 position;
        public Quaternion rotation;
        public int stateId;
        public float stateValue;
    }

    // Every TimeReversibleObject in the scene (used to ask "how much history is left?").
    private static readonly List<TimeReversibleObject> allObjects = new List<TimeReversibleObject>();

    // How many seconds of history exist, counting the object with the most history.
    public static float SecondsOfHistoryAvailable()
    {
        int most = 0;
        for (int i = 0; i < allObjects.Count; i++)
        {
            most = Mathf.Max(most, allObjects[i].history.Count - 1);
        }
        return most * Time.fixedDeltaTime;
    }

    // How many seconds of the past are remembered.
    [SerializeField] private float historySeconds = 5f;

    // The list of saved snapshots. The LAST entry is the newest.
    private readonly List<Snapshot> history = new List<Snapshot>();

    // Optional extra state (for example, a door script).
    private ITimeStateful stateful;

    // Set if this object is the Player (it has a CharacterController).
    private CharacterController characterController;

    // Used only by the old fallback behaviour.
    private Renderer objectRenderer;
    private Collider objectCollider;

    private void Awake()
    {
        stateful = GetComponent<ITimeStateful>();
        characterController = GetComponent<CharacterController>();
        objectRenderer = GetComponent<Renderer>();
        objectCollider = GetComponent<Collider>();
    }

    private void OnEnable()
    {
        allObjects.Add(this);
    }

    private void OnDisable()
    {
        allObjects.Remove(this);
    }

    private void Start()
    {
        // Save the starting moment so there is always something to return to.
        history.Clear();
        history.Add(TakeSnapshot());
    }

    // FixedUpdate runs at a steady rate (50 times per second by default).
    // Using a steady rate means every object records and rewinds in lockstep.
    private void FixedUpdate()
    {
        // No rewind controller in this scene? Then there is nothing to record.
        if (TimeRewindController.Instance == null)
        {
            return;
        }

        if (TimeRewindController.IsRewinding)
        {
            StepBackward();
        }
        else
        {
            Record();
        }
    }

    // Old behaviour, kept only for scenes that do not use the new rewind system.
    private void Update()
    {
        if (TimeRewindController.Instance != null)
        {
            return;
        }

        bool pressed =
            (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame) ||
            (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame);

        if (pressed)
        {
            if (objectRenderer != null)
            {
                objectRenderer.enabled = !objectRenderer.enabled;
            }

            if (objectCollider != null)
            {
                objectCollider.enabled = !objectCollider.enabled;
            }
        }
    }

    // Saves the object's current position, rotation and extra state.
    private Snapshot TakeSnapshot()
    {
        Snapshot s = new Snapshot();
        s.position = transform.position;
        s.rotation = transform.rotation;

        if (stateful != null)
        {
            stateful.CaptureState(out s.stateId, out s.stateValue);
        }

        return s;
    }

    // Adds a new snapshot and forgets the oldest ones.
    private void Record()
    {
        history.Add(TakeSnapshot());

        int maxEntries = Mathf.CeilToInt(historySeconds / Time.fixedDeltaTime);

        while (history.Count > maxEntries)
        {
            history.RemoveAt(0);
        }
    }

    // Goes back one snapshot and puts the object exactly where it was.
    private void StepBackward()
    {
        // Keep the oldest snapshot so we never run out completely.
        if (history.Count > 1)
        {
            history.RemoveAt(history.Count - 1);
        }

        Snapshot s = history[history.Count - 1];

        // A CharacterController can overrule direct position changes,
        // so switch it off for a moment while we move the Player.
        bool controllerWasOn = characterController != null && characterController.enabled;

        if (characterController != null)
        {
            characterController.enabled = false;
        }

        transform.SetPositionAndRotation(s.position, s.rotation);

        if (characterController != null)
        {
            characterController.enabled = controllerWasOn;
        }

        // Restore extra state (door open/closed, button used, and so on).
        if (stateful != null)
        {
            stateful.ApplyState(s.stateId, s.stateValue);
        }
    }
}
