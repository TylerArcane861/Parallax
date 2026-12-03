using UnityEngine;

namespace ParallaxGame
{
    // Door
    // -------------------------------------------------------------------------
    // A gate that slides down into the floor when its conditions are met.
    //
    //   * It watches a list of pressure plates and levers.
    //   * "Require All" = every one must be on (otherwise any one is enough).
    //   * "Hold Seconds" = how long the door stays open after the conditions stop
    //     being true (0 = closes right away).
    //
    // The door remembers whether it is open and how many hold-seconds are left,
    // so reversing time can hold a closing door open or bring back a closed one.
    // Put a RewindBody on the same object.
    public class Door : MonoBehaviour, IRewindState
    {
        [SerializeField] private PressurePlate[] plates;
        [SerializeField] private Lever[] levers;
        [SerializeField] private bool requireAll = true;
        [SerializeField] private float holdSeconds = 0f;
        [SerializeField] private Vector3 openOffset = new Vector3(0f, -1.9f, 0f);
        [SerializeField] private float speed = 3.5f;

        [Tooltip("Optional: open when this combination lock has been solved.")]
        [SerializeField] private SequenceLock sequence;

        [Header("Messages (optional)")]
        [SerializeField] private string openToastTitle = "";
        [SerializeField] private string openToastBody = "";
        [SerializeField] private string objectiveWhenOpened = "";
        [SerializeField] private string hintWhenOpened = "";

        // True while the door is open.
        public bool IsOpen { get; private set; }

        private float hold;
        private Vector3 closedPosition;
        private RewindBody body;
        private bool announced;
        private BoxCollider gateCollider;
        private readonly Collider[] blockers = new Collider[12];

        private void Awake()
        {
            closedPosition = transform.position;
            body = GetComponent<RewindBody>();
            gateCollider = GetComponent<BoxCollider>();
        }

        private void Update()
        {
            // While rewinding, the recorded history moves the door.
            if (body != null && body.RewindingNow) return;

            bool inputsOn = InputsOn();

            if (inputsOn) hold = holdSeconds;
            else if (hold > 0f) hold -= Time.deltaTime;

            bool shouldBeOpen = inputsOn || hold > 0f;

            if (shouldBeOpen && !IsOpen)
            {
                IsOpen = true;
                Announce();
            }
            else if (!shouldBeOpen)
            {
                IsOpen = false;
            }

            Vector3 target = IsOpen ? closedPosition + openOffset : closedPosition;

            // Anti-crush: while the gate is rising to close, wait if a crate or the player is in the way.
            bool closing = target.y > transform.position.y + 0.001f;
            if (closing && IsBlocked()) return;

            transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        }

        // True if a crate (or the player) is standing where the gate is about to rise.
        private bool IsBlocked()
        {
            if (gateCollider == null) return false;

            Bounds b = gateCollider.bounds;
            int count = Physics.OverlapBoxNonAlloc(b.center + Vector3.up * 0.2f, b.extents * 0.95f, blockers,
                                                   Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Collider c = blockers[i];
                if (c == gateCollider) continue;

                Rigidbody rb = c.attachedRigidbody;
                if (rb != null && !rb.isKinematic) return true;
                if (c.GetComponentInParent<PlayerMovement>() != null) return true;
            }
            return false;
        }

        private bool InputsOn()
        {
            if (sequence != null) return sequence.Solved;

            int total = 0;
            int on = 0;

            if (plates != null)
            {
                for (int i = 0; i < plates.Length; i++)
                {
                    if (plates[i] == null) continue;
                    total++;
                    if (plates[i].IsPressed) on++;
                }
            }

            if (levers != null)
            {
                for (int i = 0; i < levers.Length; i++)
                {
                    if (levers[i] == null) continue;
                    total++;
                    if (levers[i].IsOn) on++;
                }
            }

            if (total == 0) return false;
            return requireAll ? on == total : on > 0;
        }

        // Shows a message the first time the door opens.
        private void Announce()
        {
            if (announced) return;
            announced = true;

            ParallaxHUD hud = ParallaxHUD.Instance;
            if (hud == null) return;

            if (!string.IsNullOrEmpty(openToastTitle)) hud.Toast(openToastTitle, openToastBody, 3.5f);
            if (!string.IsNullOrEmpty(objectiveWhenOpened)) hud.SetObjective(objectiveWhenOpened);
            if (!string.IsNullOrEmpty(hintWhenOpened)) hud.SetHint(hintWhenOpened);
        }

        // --- Rewind support ---
        public void CaptureRewindState(out int id, out float value)
        {
            id = IsOpen ? 1 : 0;
            value = hold;
        }

        public void ApplyRewindState(int id, float value)
        {
            IsOpen = id == 1;
            hold = value;
        }
    }
}
