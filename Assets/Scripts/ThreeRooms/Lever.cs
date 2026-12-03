using UnityEngine;

namespace ParallaxGame
{
    // Lever
    // -------------------------------------------------------------------------
    // A lever the player pulls with the Interact button.
    //
    //   Latch Seconds = 0  -> a normal switch: pull it to turn it on or off.
    //   Latch Seconds > 0  -> a TIMED lever: it turns on, then turns itself off
    //                         after that many seconds. A bar next to it shows
    //                         how much time is left.
    //
    // The lever remembers its state in the rewind history, so reversing time can
    // give a timed lever its seconds back (or undo a pull).
    public class Lever : Interactable, IRewindState
    {
        [SerializeField] private float latchSeconds = 0f;
        [SerializeField] private Transform handle;
        [SerializeField] private Transform timerBar;
        [SerializeField] private Renderer indicator;
        [SerializeField] private Material onMaterial;
        [SerializeField] private Material offMaterial;
        [SerializeField] private float handleAngle = 38f;

        // True while the lever is on.
        public bool IsOn { get; private set; }

        private float timer;
        private RewindBody body;
        private Vector3 barScale;
        private Vector3 barPosition;

        private void Awake()
        {
            body = GetComponent<RewindBody>();

            if (timerBar != null)
            {
                barScale = timerBar.localScale;
                barPosition = timerBar.localPosition;
            }
        }

        // Turns the lever on or off from code (the bell lock uses this to silence the bells).
        public void SetOn(bool on)
        {
            IsOn = on;
            timer = (on && latchSeconds > 0f) ? latchSeconds : 0f;
        }

        public override void Interact()
        {
            if (latchSeconds > 0f)
            {
                IsOn = true;
                timer = latchSeconds;
            }
            else
            {
                IsOn = !IsOn;
            }
        }

        private void Update()
        {
            // Count down (but not while this lever is being rewound).
            bool rewinding = body != null && body.RewindingNow;

            if (!rewinding && IsOn && latchSeconds > 0f)
            {
                timer -= Time.deltaTime;
                if (timer <= 0f)
                {
                    timer = 0f;
                    IsOn = false;
                }
            }

            // Handle swings between the two positions.
            if (handle != null)
            {
                Quaternion target = Quaternion.Euler(0f, 0f, IsOn ? -handleAngle : handleAngle);
                handle.localRotation = Quaternion.Slerp(handle.localRotation, target, 12f * Time.deltaTime);
            }

            // Timer bar shrinks as time runs out.
            if (timerBar != null)
            {
                float fraction = !IsOn ? 0f : (latchSeconds > 0f ? Mathf.Clamp01(timer / latchSeconds) : 1f);
                timerBar.gameObject.SetActive(IsOn && latchSeconds > 0f);

                Vector3 scale = barScale;
                scale.y = Mathf.Max(0.001f, barScale.y * fraction);
                timerBar.localScale = scale;

                // Keep the bar anchored at the bottom while it shrinks.
                timerBar.localPosition = barPosition + new Vector3(0f, -barScale.y * (1f - fraction) * 0.5f, 0f);
            }

            // Light changes between off and on materials.
            if (indicator != null && onMaterial != null && offMaterial != null)
            {
                Material wanted = IsOn ? onMaterial : offMaterial;
                if (indicator.sharedMaterial != wanted) indicator.sharedMaterial = wanted;
            }
        }

        // --- Rewind support ---
        public void CaptureRewindState(out int id, out float value)
        {
            id = IsOn ? 1 : 0;
            value = timer;
        }

        public void ApplyRewindState(int id, float value)
        {
            IsOn = id == 1;
            timer = value;
        }
    }
}
