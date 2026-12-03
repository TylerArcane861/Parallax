using UnityEngine;

namespace ParallaxGame
{
    // MovingPlatform
    // -------------------------------------------------------------------------
    // A ferry (or lift) that travels back and forth between two points, pausing
    // at each end so things can get on and off.
    //
    //  * Crates ride it for real: it is a kinematic physics body, so friction and
    //    side rails carry them along.
    //  * The player rides it too: the player's CharacterController does not move
    //    with platforms by itself, so this script carries the player along.
    //  * Its place in the schedule is saved in the rewind history. Rewinding the
    //    world runs the ferry backward (it comes back to you if you missed it);
    //    the player is never rewound and keeps walking.
    //
    // Needs a Rigidbody, a BoxCollider (the deck), and a RewindBody.
    [RequireComponent(typeof(Rigidbody))]
    public class MovingPlatform : MonoBehaviour, IRewindState
    {
        [SerializeField] private Vector3 pointA;
        [SerializeField] private Vector3 pointB;

        [Tooltip("Seconds to travel from one end to the other.")]
        [SerializeField] private float travelSeconds = 7f;

        [Tooltip("Seconds to wait at each end.")]
        [SerializeField] private float waitSeconds = 3.5f;

        [Tooltip("Seconds into the schedule at the start (so it begins waiting at A).")]
        [SerializeField] private float startPhase = 1.5f;

        private Rigidbody body;
        private RewindBody rewind;
        private BoxCollider deck;
        private Transform player;
        private CharacterController controller;
        private Vector3 lastPosition;
        private float phase;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            rewind = GetComponent<RewindBody>();
            deck = GetComponent<BoxCollider>();

            body.isKinematic = true;
            if (rewind != null) rewind.HoldKinematic = true;   // never let physics take over

            phase = startPhase;
        }

        private void Start()
        {
            PlayerMovement movement = FindFirstObjectByType<PlayerMovement>();
            if (movement != null)
            {
                player = movement.transform;
                controller = movement.GetComponent<CharacterController>();
            }

            Vector3 start = Evaluate(phase);
            transform.position = start;
            body.position = start;
            lastPosition = start;
        }

        private void FixedUpdate()
        {
            // While rewinding, the saved history moves the platform.
            if (rewind != null && rewind.RewindingNow) return;

            phase += Time.fixedDeltaTime;
            body.MovePosition(Evaluate(phase));
        }

        // Carries the player along with the platform.
        private void LateUpdate()
        {
            Vector3 delta = transform.position - lastPosition;
            lastPosition = transform.position;

            if (controller == null || deck == null) return;
            if (delta.sqrMagnitude < 0.0000001f || delta.sqrMagnitude > 4f) return;

            if (PlayerIsOnDeck())
            {
                controller.Move(delta);
            }
        }

        private bool PlayerIsOnDeck()
        {
            Bounds b = deck.bounds;
            Vector3 p = player.position;

            bool inside = p.x > b.min.x + 0.1f && p.x < b.max.x - 0.1f &&
                          p.z > b.min.z + 0.1f && p.z < b.max.z - 0.1f;

            bool standing = Mathf.Abs(controller.bounds.min.y - b.max.y) < 0.35f;
            return inside && standing;
        }

        // Where the platform should be at a given moment of its schedule.
        private Vector3 Evaluate(float p)
        {
            float cycle = 2f * (travelSeconds + waitSeconds);
            float t = Mathf.Repeat(p, cycle);

            if (t < waitSeconds) return pointA;
            t -= waitSeconds;

            if (t < travelSeconds) return Vector3.Lerp(pointA, pointB, Mathf.SmoothStep(0f, 1f, t / travelSeconds));
            t -= travelSeconds;

            if (t < waitSeconds) return pointB;
            t -= waitSeconds;

            return Vector3.Lerp(pointB, pointA, Mathf.SmoothStep(0f, 1f, t / travelSeconds));
        }

        // --- Rewind support ---
        public void CaptureRewindState(out int id, out float value)
        {
            id = 0;
            value = phase;
        }

        public void ApplyRewindState(int id, float value)
        {
            phase = value;
        }
    }
}
