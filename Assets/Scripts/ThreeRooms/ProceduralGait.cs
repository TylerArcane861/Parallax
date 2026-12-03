using System.Collections.Generic;
using UnityEngine;

namespace ParallaxGame
{
    // ProceduralGait
    // -------------------------------------------------------------------------
    // The imported protagonist has no animation clips and no Animator, so this
    // script animates the skeleton by hand to give a proper walk and run.
    //
    // What it does:
    //   * The step cycle advances with the DISTANCE the player really moves, so
    //     the feet match the ground speed (no skating) at any speed.
    //   * It blends smoothly: standing -> walking -> running.
    //   * Legs swing, knees bend, ankles keep the feet level.
    //   * Hips sway and roll, the spine twists the opposite way, the head stays
    //     steady, and the body leans forward as speed increases.
    //   * Arms hang at the sides (no T-pose), swing opposite to the legs, and
    //     the elbows bend more when running.
    //   * Standing still: gentle breathing and a slow weight shift.
    //
    // Put this on the character MODEL (a child of the Player).
    public class ProceduralGait : MonoBehaviour
    {
        [Header("Speeds")]
        [SerializeField] private float runSpeed = 5f;

        [Header("Step length (metres per step)")]
        [SerializeField] private float walkStepLength = 0.8f;
        [SerializeField] private float runStepLength = 1.2f;

        [Header("Leg")]
        [SerializeField] private float legSwingWalk = 24f;
        [SerializeField] private float legSwingRun = 38f;
        [SerializeField] private float kneeBendWalk = 30f;
        [SerializeField] private float kneeBendRun = 65f;

        [Header("Arms")]
        [SerializeField] private float armHangDegrees = 72f;
        [SerializeField] private float armSwingWalk = 18f;
        [SerializeField] private float armSwingRun = 42f;
        [SerializeField] private float elbowWalk = 16f;
        [SerializeField] private float elbowRun = 80f;

        [Header("Body")]
        [SerializeField] private float hipYaw = 6f;
        [SerializeField] private float hipRoll = 3f;
        [SerializeField] private float spineTwist = 8f;
        [SerializeField] private float leanRun = 10f;

        private struct Bone
        {
            public Transform t;
            public Quaternion rest;
            public bool Valid { get { return t != null; } }
        }

        private Bone pelvis, spine1, spine2, spine3, neck, head;
        private Bone thighL, thighR, calfL, calfR, footL, footR;
        private Bone armL, armR, foreL, foreR;

        private float thighSignL, thighSignR, kneeSignL, kneeSignR, toeSignL, toeSignR;
        private float armSignL, armSignR, elbowSignL, elbowSignR, leanSign;
        private Quaternion hangL = Quaternion.identity, hangR = Quaternion.identity;

        private Transform frame;
        private Vector3 lastPosition;
        private Vector3 baseLocalPosition;
        private float legLength = 0.9f;
        private float speedSmooth;
        private float phase;
        private bool ready;

        private void Start()
        {
            // The Player (our parent) gives us the forward / right / up directions.
            frame = transform.parent != null ? transform.parent : transform;
            lastPosition = frame.position;
            baseLocalPosition = transform.localPosition;

            Dictionary<string, Transform> map = new Dictionary<string, Transform>();
            foreach (Transform t in GetComponentsInChildren<Transform>(true)) map[t.name] = t;

            thighL = Grab(map, "thigh_l"); thighR = Grab(map, "thigh_r");
            calfL = Grab(map, "calf_l"); calfR = Grab(map, "calf_r");
            footL = Grab(map, "foot_l"); footR = Grab(map, "foot_r");
            armL = Grab(map, "upperarm_l"); armR = Grab(map, "upperarm_r");
            foreL = Grab(map, "lowerarm_l"); foreR = Grab(map, "lowerarm_r");
            pelvis = Grab(map, "pelvis");
            spine1 = Grab(map, "spine_01"); spine2 = Grab(map, "spine_02"); spine3 = Grab(map, "spine_03");
            neck = Grab(map, "neck_01"); head = Grab(map, "head");

            Transform handL, handR, ballL, ballR;
            map.TryGetValue("hand_l", out handL);
            map.TryGetValue("hand_r", out handR);
            map.TryGetValue("ball_l", out ballL);
            map.TryGetValue("ball_r", out ballR);

            if (!thighL.Valid || !thighR.Valid || !calfL.Valid || !calfR.Valid || !footL.Valid || !footR.Valid ||
                !armL.Valid || !armR.Valid || handL == null || handR == null)
            {
                Debug.LogWarning("ProceduralGait: expected bones not found, so no walk animation will play.");
                enabled = false;
                return;
            }

            Vector3 right = frame.right;
            Vector3 forward = frame.forward;
            Vector3 up = frame.up;

            // Work out which way each rotation must turn (the bones' own axes are unknown).
            thighSignL = Sign(footL.t.position - thighL.t.position, right, forward);
            thighSignR = Sign(footR.t.position - thighR.t.position, right, forward);
            kneeSignL = Sign(footL.t.position - calfL.t.position, right, -forward);
            kneeSignR = Sign(footR.t.position - calfR.t.position, right, -forward);

            toeSignL = ballL != null ? Sign(ballL.position - footL.t.position, right, up) : 1f;
            toeSignR = ballR != null ? Sign(ballR.position - footR.t.position, right, up) : 1f;

            // Arms: bring them down from the T-pose, then find "forward" for swinging.
            Vector3 armVecL = handL.position - armL.t.position;
            Vector3 armVecR = handR.position - armR.t.position;
            hangL = Hang(armVecL);
            hangR = Hang(armVecR);
            armSignL = Sign(hangL * armVecL, right, forward);
            armSignR = Sign(hangR * armVecR, right, forward);

            if (foreL.Valid) elbowSignL = Sign(hangL * (handL.position - foreL.t.position), right, forward);
            if (foreR.Valid) elbowSignR = Sign(hangR * (handR.position - foreR.t.position), right, forward);

            if (spine1.Valid && head.Valid) leanSign = Sign(head.t.position - spine1.t.position, right, forward);
            else leanSign = 1f;

            legLength = Vector3.Distance(thighL.t.position, footL.t.position);
            ready = true;
        }

        private void LateUpdate()
        {
            if (!ready) return;

            float dt = Mathf.Max(Time.deltaTime, 0.0001f);

            // 1. Real ground speed of the player.
            Vector3 moved = frame.position - lastPosition;
            moved.y = 0f;
            lastPosition = frame.position;
            float speed = moved.magnitude / dt;
            speedSmooth = Mathf.Lerp(speedSmooth, speed, 1f - Mathf.Exp(-12f * dt));

            float walk = Mathf.InverseLerp(0.15f, 1.6f, speedSmooth);       // 0 = standing, 1 = walking
            float run = Mathf.InverseLerp(2.6f, runSpeed, speedSmooth);     // 0 = walk, 1 = full run

            // 2. Step cycle (pi per step, so a full cycle is two steps).
            float stepLength = Mathf.Lerp(walkStepLength, runStepLength, run);
            phase += (speedSmooth * dt / stepLength) * Mathf.PI;

            float s = Mathf.Sin(phase);
            float c = Mathf.Cos(phase);
            float time = Time.time;

            Vector3 right = frame.right;
            Vector3 up = frame.up;
            Vector3 forward = frame.forward;

            float legAmp = Mathf.Lerp(legSwingWalk, legSwingRun, run) * walk;
            float kneeAmp = Mathf.Lerp(kneeBendWalk, kneeBendRun, run) * walk;
            float armAmp = Mathf.Lerp(armSwingWalk, armSwingRun, run) * walk;
            float elbowAmp = Mathf.Lerp(elbowWalk, elbowRun, run);

            // 3. Hips, spine, head.
            float idleSway = Mathf.Sin(time * 0.6f) * 1.2f * (1f - walk);
            float breathe = Mathf.Sin(time * 1.7f) * 0.7f * (1f - walk * 0.7f);

            if (pelvis.Valid)
            {
                Apply(pelvis, Quaternion.AngleAxis(hipYaw * walk * s, up) *
                              Quaternion.AngleAxis(hipRoll * walk * c + idleSway, forward));
            }

            if (spine1.Valid) Apply(spine1, Quaternion.AngleAxis(leanSign * leanRun * run, right));
            if (spine2.Valid) Apply(spine2, Quaternion.AngleAxis(leanSign * breathe, right));
            if (spine3.Valid) Apply(spine3, Quaternion.AngleAxis(-spineTwist * walk * s, up));
            if (neck.Valid) Apply(neck, Quaternion.AngleAxis(spineTwist * 0.6f * walk * s, up) *
                                        Quaternion.AngleAxis(-leanSign * leanRun * run * 0.6f, right));

            // 4. Legs.
            float forwardL = legAmp * s;
            float forwardR = -legAmp * s;
            float flexL = kneeAmp * Mathf.Max(0f, c);
            float flexR = kneeAmp * Mathf.Max(0f, -c);

            Apply(thighL, Quaternion.AngleAxis(thighSignL * forwardL, right));
            Apply(thighR, Quaternion.AngleAxis(thighSignR * forwardR, right));
            Apply(calfL, Quaternion.AngleAxis(kneeSignL * flexL, right));
            Apply(calfR, Quaternion.AngleAxis(kneeSignR * flexR, right));

            // Ankles keep the feet roughly level.
            Apply(footL, Quaternion.AngleAxis(toeSignL * (-forwardL * 0.55f + flexL * 0.3f), right));
            Apply(footR, Quaternion.AngleAxis(toeSignR * (-forwardR * 0.55f + flexR * 0.3f), right));

            // 5. Arms: hang down, swing opposite to the legs, bend at the elbow.
            float swingL = -armAmp * s;
            float swingR = armAmp * s;
            Apply(armL, Quaternion.AngleAxis(armSignL * swingL, right) * hangL);
            Apply(armR, Quaternion.AngleAxis(armSignR * swingR, right) * hangR);

            if (foreL.Valid)
            {
                float bend = 10f + elbowAmp * walk * (0.45f + 0.55f * Mathf.Max(0f, -s));
                Apply(foreL, Quaternion.AngleAxis(elbowSignL * bend, right));
            }
            if (foreR.Valid)
            {
                float bend = 10f + elbowAmp * walk * (0.45f + 0.55f * Mathf.Max(0f, s));
                Apply(foreR, Quaternion.AngleAxis(elbowSignR * bend, right));
            }

            // 6. Lower the body a little as the legs spread, so the feet stay planted.
            float spread = legAmp * Mathf.Abs(s) * Mathf.Deg2Rad;
            float drop = 0.85f * legLength * (1f - Mathf.Cos(spread));
            transform.localPosition = baseLocalPosition + new Vector3(0f, -drop, 0f);
        }

        // Rotates a bone by "delta" (a world-space rotation) on top of its rest pose.
        private void Apply(Bone b, Quaternion delta)
        {
            if (!b.Valid) return;
            b.t.rotation = delta * (b.t.parent.rotation * b.rest);
        }

        private Bone Grab(Dictionary<string, Transform> map, string boneName)
        {
            Bone b = new Bone();
            Transform t;
            if (map.TryGetValue(boneName, out t))
            {
                b.t = t;
                b.rest = t.localRotation;
            }
            return b;
        }

        // Turns "limb" a little around "axis" and returns +1 if that moves it
        // toward "wanted", otherwise -1.
        private float Sign(Vector3 limb, Vector3 axis, Vector3 wanted)
        {
            Vector3 rotated = Quaternion.AngleAxis(10f, axis) * limb;
            return Vector3.Dot(rotated - limb, wanted) >= 0f ? 1f : -1f;
        }

        // The rotation that brings an arm from sticking out down to hanging by the body.
        private Quaternion Hang(Vector3 arm)
        {
            float droop = Mathf.Asin(Mathf.Clamp(Vector3.Dot(arm.normalized, -frame.up), -1f, 1f)) * Mathf.Rad2Deg;
            float amount = Mathf.Clamp(armHangDegrees - droop, 0f, 85f);

            Vector3 test = Quaternion.AngleAxis(10f, frame.forward) * arm;
            float sign = Vector3.Dot(test - arm, -frame.up) > 0f ? 1f : -1f;

            return Quaternion.AngleAxis(sign * amount, frame.forward);
        }
    }
}
