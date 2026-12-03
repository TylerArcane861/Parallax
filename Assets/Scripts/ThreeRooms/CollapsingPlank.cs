using UnityEngine;

namespace ParallaxGame
{
    // CollapsingPlank
    // -------------------------------------------------------------------------
    // A beam or bridge plank that hangs in place (frozen) until it is released.
    // Once released it becomes a normal physics object and falls under gravity.
    //
    // It remembers whether it has been released, so reversing time puts it back
    // up where it hung and freezes it again.
    // Needs a Rigidbody and a RewindBody on the same object.
    public class CollapsingPlank : MonoBehaviour, IRewindState
    {
        [Tooltip("How much random spin the piece gets when it falls (0 = drops straight).")]
        [SerializeField] private float tumble = 1.5f;

        private Rigidbody body;
        private RewindBody rewind;
        private bool released;
        private float delay = -1f;      // seconds until release (-1 = not scheduled)

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            rewind = GetComponent<RewindBody>();

            // Hang in place until released.
            body.isKinematic = true;
            if (rewind != null) rewind.HoldKinematic = true;
        }

        // Schedules the plank to fall after a short delay.
        public void Release(float afterSeconds)
        {
            if (released || delay >= 0f) return;
            delay = Mathf.Max(0f, afterSeconds);
        }

        private void Update()
        {
            if (rewind != null && rewind.RewindingNow) return;

            if (delay >= 0f)
            {
                delay -= Time.deltaTime;
                if (delay <= 0f)
                {
                    delay = -1f;
                    Drop();
                }
            }
        }

        private void Drop()
        {
            released = true;
            if (rewind != null) rewind.HoldKinematic = false;

            body.isKinematic = false;
            if (tumble > 0f) body.AddTorque(Random.onUnitSphere * tumble, ForceMode.VelocityChange);
        }

        public void CaptureRewindState(out int id, out float value)
        {
            id = released ? 1 : 0;
            value = delay;
        }

        public void ApplyRewindState(int id, float value)
        {
            released = id == 1;
            delay = value;
            if (rewind != null) rewind.HoldKinematic = !released;
        }
    }
}
