using UnityEngine;

namespace ParallaxGame
{
    // CharacterAnimatorDriver
    // -------------------------------------------------------------------------
    // Drives the protagonist's Animator from what the player is REALLY doing, and
    // keeps the feet on the floor.
    //
    //  * It measures the player's real ground speed and sends it to the Animator
    //    as the "Speed" parameter. Speed near 0 plays the Idle pose; otherwise
    //    the Walking animation plays.
    //  * It speeds the walk animation up or down ("WalkSpeed" parameter) so the
    //    feet match the ground speed instead of sliding.
    //  * Root motion is switched off, so the animation can never drag the
    //    character away from the player's collider.
    //  * Every frame it finds the lowest point of the feet and moves the model
    //    so that point rests exactly on the floor under the player. That stops
    //    the feet sinking into the ground (or floating above it).
    //
    // Put this on the character model that has the Animator (a child of the Player).
    [RequireComponent(typeof(Animator))]
    public class CharacterAnimatorDriver : MonoBehaviour
    {
        [Tooltip("The speed (metres per second) the Walking clip was made for.")]
        [SerializeField] private float clipWalkSpeed = 1.52f;

        [Tooltip("The walk animation never plays faster than this multiple of normal.")]
        [SerializeField] private float maxPlaybackSpeed = 2.6f;
        [SerializeField] private float minPlaybackSpeed = 0.7f;

        [Tooltip("How quickly the measured speed settles (higher = snappier).")]
        [SerializeField] private float speedSmoothing = 14f;

        [Header("Feet on the floor")]
        [SerializeField] private bool groundFeet = true;
        [SerializeField] private float footClearance = 0.0f;
        [SerializeField] private float playerHalfHeight = 1.0f;

        private Animator animator;
        private Transform frame;           // the Player
        private Vector3 lastPosition;
        private float speed;

        private bool hasSpeed;
        private bool hasWalkSpeed;

        private Transform footL, footR, toesL, toesR;
        private float heelAboveSole;
        private float toeAboveSole;
        private bool groundingReady;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            animator.applyRootMotion = false;                          // never drag the model away
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;  // keep poses up to date
            frame = transform.parent != null ? transform.parent : transform;

            hasSpeed = HasParameter("Speed");
            hasWalkSpeed = HasParameter("WalkSpeed");
        }

        private void OnEnable()
        {
            if (frame != null) lastPosition = frame.position;
            speed = 0f;
        }

        private void Start()
        {
            lastPosition = frame.position;

            if (!animator.isHuman) return;

            footL = animator.GetBoneTransform(HumanBodyBones.LeftFoot);
            footR = animator.GetBoneTransform(HumanBodyBones.RightFoot);
            toesL = animator.GetBoneTransform(HumanBodyBones.LeftToes);
            toesR = animator.GetBoneTransform(HumanBodyBones.RightToes);

            if (footL == null || footR == null) return;

            // Measure how far the ankles and toes are above the soles (in the starting pose).
            // The renderer bounds are used for the lowest point, not the raw mesh vertices,
            // because imported models often carry a x100 scale that makes vertex maths unreliable.
            float lowest = float.MaxValue;
            foreach (SkinnedMeshRenderer smr in GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                if (smr.bounds.min.y < lowest) lowest = smr.bounds.min.y;
            }

            if (lowest < float.MaxValue)
            {
                heelAboveSole = Mathf.Max(0f, Mathf.Min(footL.position.y, footR.position.y) - lowest);
                float toeY = toesL != null ? Mathf.Min(toesL.position.y, toesR != null ? toesR.position.y : toesL.position.y) : footL.position.y;
                toeAboveSole = Mathf.Max(0f, toeY - lowest);
                groundingReady = true;
            }
        }

        private void Update()
        {
            float dt = Mathf.Max(Time.deltaTime, 0.0001f);

            // Real horizontal speed of the player (not what the keys say).
            Vector3 moved = frame.position - lastPosition;
            moved.y = 0f;
            lastPosition = frame.position;

            float raw = moved.magnitude / dt;
            if (PlayerMovement.InputLocked) raw = 0f;   // dialogue, cutscenes: standing still

            speed = Mathf.Lerp(speed, raw, 1f - Mathf.Exp(-speedSmoothing * dt));

            if (hasSpeed) animator.SetFloat("Speed", speed);

            if (hasWalkSpeed)
            {
                float playback = Mathf.Clamp(speed / clipWalkSpeed, minPlaybackSpeed, maxPlaybackSpeed);
                animator.SetFloat("WalkSpeed", playback);
            }
        }

        // Runs after the Animator has posed the skeleton this frame.
        private void LateUpdate()
        {
            if (!groundFeet || !groundingReady) return;

            // Find the floor under the player.
            RaycastHit hit;
            if (!Physics.Raycast(frame.position, Vector3.down, out hit, 3f, ~0, QueryTriggerInteraction.Ignore))
            {
                return;
            }

            // In the air (falling off a ledge)? Do not snap the feet to the floor far below.
            float gap = frame.position.y - playerHalfHeight - hit.point.y;
            if (gap > 0.4f) return;

            // Lowest sole point among the feet and toes.
            float lowest = Mathf.Min(footL.position.y, footR.position.y) - heelAboveSole;
            if (toesL != null) lowest = Mathf.Min(lowest, toesL.position.y - toeAboveSole);
            if (toesR != null) lowest = Mathf.Min(lowest, toesR.position.y - toeAboveSole);

            float correction = hit.point.y + footClearance - lowest;
            correction = Mathf.Clamp(correction, -0.4f, 0.4f);

            transform.position += Vector3.up * correction;
        }

        private bool HasParameter(string parameterName)
        {
            if (animator.runtimeAnimatorController == null) return false;
            foreach (AnimatorControllerParameter p in animator.parameters)
            {
                if (p.name == parameterName) return true;
            }
            return false;
        }
    }
}
