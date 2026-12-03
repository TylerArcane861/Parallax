using System.Collections.Generic;
using UnityEngine;

namespace ParallaxGame
{
    // IRewindState
    // -------------------------------------------------------------------------
    // Some objects have more going on than "where am I?". A door is open or
    // closed, a lever has a countdown. If a script on the same object implements
    // this interface, RewindBody saves that extra state too and puts it back
    // when time is rewound.
    public interface IRewindState
    {
        // Give the recorder the current state (a whole number and a decimal).
        void CaptureRewindState(out int id, out float value);

        // Put the object back into a state that was recorded earlier.
        void ApplyRewindState(int id, float value);
    }

    // RewindBody
    // -------------------------------------------------------------------------
    // Put this on anything that should travel back in time.
    //
    //  * While time runs forward, it saves a snapshot 50 times per second:
    //    position, rotation, physics velocity, and any extra state.
    //  * While the player holds the rewind button, it plays those snapshots
    //    backward (one per physics step, so at normal speed).
    //  * Physics objects are made "kinematic" during the rewind so they can be
    //    moved freely, then handed back to the physics engine with the velocity
    //    they had at that moment. A crate rewound out of a pit is a real crate
    //    again, not a fake.
    //
    // The PLAYER never has this script, so the player is never rewound.
    [DisallowMultipleComponent]
    public class RewindBody : MonoBehaviour
    {
        // One saved moment.
        private struct Snapshot
        {
            public Vector3 position;
            public Quaternion rotation;
            public Vector3 velocity;
            public Vector3 angularVelocity;
            public int stateId;
            public float stateValue;
        }

        // Every RewindBody in the scene.
        public static readonly List<RewindBody> All = new List<RewindBody>();

        // Only objects close to the player count (they are the ones that can rewind).
        private static bool Near(RewindBody b)
        {
            return RewindController.Instance == null || RewindController.Instance.InRange(b.transform.position);
        }

        // True if at least one body has history that can be played back.
        public static bool AnyHistory()
        {
            for (int i = 0; i < All.Count; i++)
            {
                if (!Near(All[i])) continue;
                if (All[i].history.Count > 1) return true;
            }
            return false;
        }

        // The largest amount of history (in seconds) held by any body.
        public static float MostHistorySeconds()
        {
            int most = 0;
            for (int i = 0; i < All.Count; i++)
            {
                if (!Near(All[i])) continue;
                most = Mathf.Max(most, All[i].history.Count - 1);
            }
            return most * Time.fixedDeltaTime;
        }

        [Tooltip("How many seconds of the past are remembered.")]
        [SerializeField] private float historySeconds = 8f;

        [Tooltip("If this object falls below Fall Y for a long time (stuck in a pit), put it back at its start.")]
        [SerializeField] private bool respawnWhenFallen = false;
        [SerializeField] private float fallY = -3f;
        [SerializeField] private float respawnDelay = 12f;

        [Tooltip("The glow colour while this object is rewinding.")]
        [SerializeField] private Color glowColor = new Color(0.6f, 0.45f, 1f);

        // Scripts set this to true while the object should stay frozen in place
        // when it is NOT rewinding (for example a plank still attached to a bridge).
        public bool HoldKinematic { get; set; }

        // True while this object is being played backward.
        public bool RewindingNow { get; private set; }

        private Rigidbody body;
        private IRewindState state;
        private readonly List<Snapshot> history = new List<Snapshot>();
        private Vector3 startPosition;
        private Quaternion startRotation;
        private int startStateId;
        private float startStateValue;
        private float fallenTimer;
        private float glow;
        private Vector3 lastSparkPosition;

        private Renderer[] glowRenderers;
        private MaterialPropertyBlock block;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            state = GetComponent<IRewindState>();
            startPosition = transform.position;
            startRotation = transform.rotation;

            if (state != null)
            {
                state.CaptureRewindState(out startStateId, out startStateValue);
            }

            // Remember which renderers can glow (URP Lit materials have _EmissionColor).
            List<Renderer> found = new List<Renderer>();
            foreach (Renderer r in GetComponentsInChildren<Renderer>())
            {
                if (r is ParticleSystemRenderer || r is TrailRenderer || r is LineRenderer) continue;
                if (r.sharedMaterial != null && r.sharedMaterial.HasProperty("_EmissionColor")) found.Add(r);
            }
            glowRenderers = found.ToArray();
            block = new MaterialPropertyBlock();
        }

        private void OnEnable() { All.Add(this); }
        private void OnDisable() { All.Remove(this); }

        private void Start()
        {
            history.Clear();
            history.Add(Take());
            lastSparkPosition = transform.position;
        }

        private void FixedUpdate()
        {
            // Should this body be played backward right now?
            bool rewind = RewindController.IsRewinding &&
                          RewindController.Instance != null &&
                          RewindController.Instance.InRange(transform.position);

            if (rewind)
            {
                if (!RewindingNow) BeginRewind();
                StepBack();
            }
            else
            {
                if (RewindingNow) EndRewind();
                Record();
                CheckFallen();
            }
        }

        private void Update()
        {
            // Smooth glow while rewinding.
            glow = Mathf.MoveTowards(glow, RewindingNow ? 1f : 0f, 5f * Time.deltaTime);

            if (glowRenderers != null && (glow > 0.001f || RewindingNow))
            {
                ApplyGlow(glow);
            }
            else if (glowRenderers != null && glow <= 0.001f && block != null && lastGlowApplied > 0f)
            {
                ApplyGlow(0f);
            }
        }

        private float lastGlowApplied;

        private void ApplyGlow(float amount)
        {
            lastGlowApplied = amount;
            for (int i = 0; i < glowRenderers.Length; i++)
            {
                Renderer r = glowRenderers[i];
                if (r == null) continue;

                // When the glow is finished, remove the override completely.
                if (amount <= 0.001f) { r.SetPropertyBlock(null); continue; }

                r.GetPropertyBlock(block);

                // Add glow on top of the material's own emission colour.
                Color baseEmission = r.sharedMaterial.GetColor("_EmissionColor");
                block.SetColor("_EmissionColor", baseEmission + glowColor * (amount * 2.2f));
                r.SetPropertyBlock(block);
            }
        }

        private Snapshot Take()
        {
            Snapshot s = new Snapshot();
            s.position = transform.position;
            s.rotation = transform.rotation;

            if (body != null && !body.isKinematic)
            {
                s.velocity = body.linearVelocity;
                s.angularVelocity = body.angularVelocity;
            }

            if (state != null)
            {
                state.CaptureRewindState(out s.stateId, out s.stateValue);
            }

            return s;
        }

        private void Record()
        {
            history.Add(Take());

            int max = Mathf.CeilToInt(historySeconds / Time.fixedDeltaTime);
            while (history.Count > max)
            {
                history.RemoveAt(0);
            }
        }

        private void BeginRewind()
        {
            RewindingNow = true;

            if (body != null)
            {
                // Kinematic = we move it by hand; physics leaves it alone.
                body.isKinematic = true;
            }
        }

        private void StepBack()
        {
            // Go back one snapshot (but never throw away the oldest one).
            if (history.Count > 1)
            {
                history.RemoveAt(history.Count - 1);
            }

            Snapshot s = history[history.Count - 1];
            Place(s);

            // Leave a trail of time sparks where the object moves.
            if ((transform.position - lastSparkPosition).sqrMagnitude > 0.0025f)
            {
                lastSparkPosition = transform.position;
                if (RewindController.Instance != null)
                {
                    RewindController.Instance.Spark(transform.position);
                }
            }
        }

        private void Place(Snapshot s)
        {
            transform.SetPositionAndRotation(s.position, s.rotation);

            if (body != null)
            {
                body.position = s.position;
                body.rotation = s.rotation;
            }

            if (state != null)
            {
                state.ApplyRewindState(s.stateId, s.stateValue);
            }
        }

        private void EndRewind()
        {
            RewindingNow = false;

            if (body != null)
            {
                body.isKinematic = HoldKinematic;

                if (!HoldKinematic)
                {
                    // Give the physics engine back the velocity from that moment.
                    Snapshot s = history[history.Count - 1];
                    body.linearVelocity = s.velocity;
                    body.angularVelocity = s.angularVelocity;
                    body.WakeUp();
                }
            }

            if (RewindController.Instance != null)
            {
                RewindController.Instance.Burst(transform.position, 10);
            }
        }

        // Safety net: an object stuck at the bottom of a pit goes back to its start.
        private void CheckFallen()
        {
            if (!respawnWhenFallen) return;

            if (transform.position.y < fallY)
            {
                fallenTimer += Time.fixedDeltaTime;

                if (fallenTimer >= respawnDelay)
                {
                    ResetToStart();
                }
            }
            else
            {
                fallenTimer = 0f;
            }
        }

        // Puts the object back exactly as it began.
        public void ResetToStart()
        {
            fallenTimer = 0f;

            if (body != null)
            {
                body.isKinematic = true;
                body.position = startPosition;
                body.rotation = startRotation;
            }

            transform.SetPositionAndRotation(startPosition, startRotation);

            if (state != null)
            {
                state.ApplyRewindState(startStateId, startStateValue);
            }

            if (body != null)
            {
                body.isKinematic = HoldKinematic;
                if (!body.isKinematic)
                {
                    body.linearVelocity = Vector3.zero;
                    body.angularVelocity = Vector3.zero;
                }
            }

            history.Clear();
            history.Add(Take());

            if (RewindController.Instance != null)
            {
                RewindController.Instance.Burst(startPosition, 24);
            }
        }
    }
}
