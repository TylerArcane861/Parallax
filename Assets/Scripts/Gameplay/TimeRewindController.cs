using UnityEngine;
using UnityEngine.InputSystem;

// TimeRewindController
// -----------------------------------------------------------------------------
// This is the "brain" of the rewind power. It does ONE job:
// it checks whether the rewind button is being HELD DOWN.
//
//   Keyboard:   hold R
//   Controller: hold the South button (A on Xbox, Cross on PlayStation)
//
// While the button is held, IsRewinding is true. Every TimeReversibleObject
// watches that flag: when it is true they stop recording and play their
// saved history backward. When the button is released, IsRewinding becomes
// false and everything continues forward from wherever time stopped.
//
// EDITED: the Player is NOT rewound. Only objects that have a
// TimeReversibleObject (the door and the button in the playtest scene) go
// back in time. The Player keeps full control and can walk around while the
// door and button rewind.
//
// Put ONE of these in the scene (for example on an empty "TimeRewindSystem" object).
public class TimeRewindController : MonoBehaviour
{
    // Lets other scripts find the controller. It is null if the scene has none.
    public static TimeRewindController Instance { get; private set; }

    // True while time is actually running backward for the rewindable objects.
    public static bool IsRewinding { get; private set; }

    // Set to true once the puzzle is finished, so rewinding is switched off.
    private bool finished;

    private void Awake()
    {
        Instance = this;
        IsRewinding = false;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            IsRewinding = false;
        }
    }

    private void Update()
    {
        // Is the rewind button being held down right now?
        bool held =
            (Keyboard.current != null && Keyboard.current.rKey.isPressed) ||
            (Gamepad.current != null && Gamepad.current.buttonSouth.isPressed);

        // How many seconds of history are saved?
        float available = TimeReversibleObject.SecondsOfHistoryAvailable();

        // We only rewind if the button is held, the puzzle is not finished,
        // and there is some history left to play back.
        IsRewinding = held && !finished && available > 0.02f;

        // Tell the on-screen display what is happening.
        if (PuzzleHUD.Instance != null)
        {
            PuzzleHUD.Instance.SetRewindState(held && !finished, IsRewinding, available);
        }
    }

    // Called by the exit when the puzzle is complete.
    public void Finish()
    {
        finished = true;
        IsRewinding = false;
    }
}
