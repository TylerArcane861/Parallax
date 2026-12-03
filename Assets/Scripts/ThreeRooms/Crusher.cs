using UnityEngine;

namespace ParallaxGame
{
    // Crusher
    // -------------------------------------------------------------------------
    // A heavy stamping slab that waits up high, slams down to the floor, then
    // rises again. If the player is under it when it is down, they are crushed
    // and sent back to the last checkpoint.
    //
    // Its timing is a "phase" that counts up. The phase is saved in the rewind
    // history, so reversing time runs the stompers backward too.
    // Put a RewindBody and a (kinematic) collider on the same object.
    public class Crusher : MonoBehaviour, IRewindState
    {
        [SerializeField] private float period = 3f;
        [SerializeField] private float startOffset = 0f;
        [SerializeField] private float upY = 3.4f;
        [SerializeField] private float downY = 0.55f;

        private float phase;
        private float downAmount;
        private RewindBody body;
        private Transform player;
        private Collider slabCollider;
        private float baseX, baseZ;

        private void Awake()
        {
            body = GetComponent<RewindBody>();
            slabCollider = GetComponent<Collider>();
            baseX = transform.position.x;
            baseZ = transform.position.z;
            phase = startOffset;
        }

        private void Start()
        {
            PlayerMovement movement = FindFirstObjectByType<PlayerMovement>();
            if (movement != null) player = movement.transform;
        }

        private void Update()
        {
            bool rewinding = body != null && body.RewindingNow;
            if (!rewinding) phase += Time.deltaTime;

            // Shape of one cycle (as fractions of the period).
            float t = Mathf.Repeat(phase, period) / period;
            if (t < 0.55f) downAmount = 0f;                                   // waiting up high
            else if (t < 0.65f) downAmount = Mathf.SmoothStep(0f, 1f, (t - 0.55f) / 0.10f);   // slam down
            else if (t < 0.82f) downAmount = 1f;                              // resting on the floor
            else downAmount = 1f - Mathf.SmoothStep(0f, 1f, (t - 0.82f) / 0.18f);            // rise

            if (!rewinding)
            {
                transform.position = new Vector3(baseX, Mathf.Lerp(upY, downY, downAmount), baseZ);
            }

            // Crush check.
            if (!rewinding && downAmount > 0.45f && player != null && slabCollider != null)
            {
                Bounds b = slabCollider.bounds;
                b.Expand(new Vector3(-0.25f, 0.2f, -0.2f));
                if (b.Contains(player.position) && GameFlow.Instance != null)
                {
                    GameFlow.Instance.KillPlayer("Crushed!");
                }
            }
        }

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
