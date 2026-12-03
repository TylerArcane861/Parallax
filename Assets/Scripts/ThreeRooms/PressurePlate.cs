using UnityEngine;

namespace ParallaxGame
{
    // PressurePlate
    // -------------------------------------------------------------------------
    // A floor plate that is pressed by WEIGHT. Anything with a Rigidbody (a crate,
    // a barrel) or the player standing on it counts. It checks a small box just
    // above the plate using real physics, so it works with pushed crates.
    //
    // Other scripts (like Door) simply read IsPressed.
    public class PressurePlate : MonoBehaviour
    {
        [Tooltip("Half-size of the box that detects weight, above the plate.")]
        [SerializeField] private Vector3 halfExtents = new Vector3(0.7f, 0.25f, 0.7f);

        [SerializeField] private bool playerCounts = true;

        [Tooltip("The part of the plate that sinks when pressed.")]
        [SerializeField] private Transform plateTop;
        [SerializeField] private float sinkDepth = 0.08f;

        [SerializeField] private Renderer indicator;
        [SerializeField] private Material onMaterial;
        [SerializeField] private Material offMaterial;

        [Tooltip("Cable pieces that light up while the plate is pressed.")]
        [SerializeField] private Renderer[] cables;
        [SerializeField] private Material cableOn;
        [SerializeField] private Material cableOff;

        public bool IsPressed { get; private set; }

        private Vector3 topRest;
        private readonly Collider[] hits = new Collider[16];

        private void Awake()
        {
            if (plateTop != null) topRest = plateTop.localPosition;
        }

        private void FixedUpdate()
        {
            Vector3 center = transform.position + Vector3.up * 0.3f;
            int count = Physics.OverlapBoxNonAlloc(center, halfExtents, hits, transform.rotation, ~0, QueryTriggerInteraction.Ignore);

            bool pressed = false;
            for (int i = 0; i < count; i++)
            {
                Collider c = hits[i];
                if (c.attachedRigidbody != null && c.attachedRigidbody.transform != transform)
                {
                    pressed = true;
                    break;
                }

                if (playerCounts && c.GetComponentInParent<PlayerMovement>() != null)
                {
                    pressed = true;
                    break;
                }
            }

            IsPressed = pressed;
        }

        private void Update()
        {
            if (plateTop != null)
            {
                Vector3 target = topRest + (IsPressed ? Vector3.down * sinkDepth : Vector3.zero);
                plateTop.localPosition = Vector3.Lerp(plateTop.localPosition, target, 14f * Time.deltaTime);
            }

            if (indicator != null && onMaterial != null && offMaterial != null)
            {
                Material wanted = IsPressed ? onMaterial : offMaterial;
                if (indicator.sharedMaterial != wanted) indicator.sharedMaterial = wanted;
            }

            if (cables != null && cableOn != null && cableOff != null)
            {
                Material wanted = IsPressed ? cableOn : cableOff;
                for (int i = 0; i < cables.Length; i++)
                {
                    if (cables[i] != null && cables[i].sharedMaterial != wanted) cables[i].sharedMaterial = wanted;
                }
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.matrix = Matrix4x4.TRS(transform.position + Vector3.up * 0.3f, transform.rotation, Vector3.one);
            Gizmos.DrawWireCube(Vector3.zero, halfExtents * 2f);
        }
    }
}
