using System;
using UnityEngine;

namespace ParallaxGame
{
    // CollapseTrap
    // -------------------------------------------------------------------------
    // An invisible trigger area. The first time the player WALKS INTO it, it
    // releases a set of CollapsingPlanks (a falling beam, a bridge collapsing...)
    // one after another.
    //
    // It remembers whether it has fired. When time is reversed far enough, the
    // trap un-fires, so the collapse has "not happened yet". If the player is
    // still standing inside the area, it does not fire again until they leave
    // and come back in.
    // Put a RewindBody on the same object.
    public class CollapseTrap : MonoBehaviour, IRewindState
    {
        // Other scripts (the story) listen to these.
        public static event Action<CollapseTrap> Fired;
        public static event Action<CollapseTrap> Restored;

        [SerializeField] private string trapId = "";
        [SerializeField] private CollapsingPlank[] parts;
        [SerializeField] private float[] delays;
        [SerializeField] private Vector3 zoneSize = new Vector3(4f, 3f, 2f);

        public string TrapId { get { return trapId; } }

        private bool fired;
        private bool wasInside;
        private Transform player;
        private RewindBody body;

        private void Awake()
        {
            body = GetComponent<RewindBody>();
        }

        private void Start()
        {
            PlayerMovement movement = FindFirstObjectByType<PlayerMovement>();
            if (movement != null) player = movement.transform;
        }

        private void Update()
        {
            if (player == null) return;
            if (body != null && body.RewindingNow) return;

            bool inside = new Bounds(transform.position, zoneSize).Contains(player.position);

            if (inside && !wasInside && !fired)
            {
                Fire();
            }

            wasInside = inside;
        }

        private void Fire()
        {
            fired = true;

            for (int i = 0; i < parts.Length; i++)
            {
                float delay = (delays != null && i < delays.Length) ? delays[i] : 0f;
                if (parts[i] != null) parts[i].Release(delay);
            }

            if (Fired != null) Fired(this);
        }

        public void CaptureRewindState(out int id, out float value)
        {
            id = fired ? 1 : 0;
            value = 0f;
        }

        public void ApplyRewindState(int id, float value)
        {
            bool nowFired = id == 1;

            if (fired && !nowFired && Restored != null)
            {
                fired = false;
                Restored(this);
            }

            fired = nowFired;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.4f, 0.2f, 0.6f);
            Gizmos.DrawWireCube(transform.position, zoneSize);
        }
    }
}
