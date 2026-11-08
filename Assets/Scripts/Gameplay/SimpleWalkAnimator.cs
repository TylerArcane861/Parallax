using System.Collections.Generic;
using UnityEngine;

// SimpleWalkAnimator
// -----------------------------------------------------------------------------
// The imported protagonist model has no walk animation clip and no Animator,
// so this script makes a simple walk by hand. It does NOT replace any existing
// animation (there is none); it simply moves the model's bones.
//
// How it works:
//   1. Every frame it measures how fast the Player is moving.
//   2. When moving, the legs swing back and forth, the knees bend a little,
//      and the arms swing the opposite way to the legs.
//   3. When standing still, the swinging fades out smoothly (idle pose).
//   4. The arms always hang down by the sides instead of sticking out (T-pose).
//
// It measures speed from the Player's position (not from input), so the walk
// also plays while time rewinds and the Player is carried backward.
//
// Put this on the character MODEL object (a child of the Player).
public class SimpleWalkAnimator : MonoBehaviour
{
    // Speed that counts as "full speed walking" (the Player's move speed).
    [SerializeField] private float referenceSpeed = 5f;

    // How many full walk cycles (left step + right step) per second at full speed.
    [SerializeField] private float cyclesPerSecond = 1.8f;

    // How far the legs swing, in degrees.
    [SerializeField] private float legSwingDegrees = 30f;

    // How much the knees bend, in degrees.
    [SerializeField] private float kneeBendDegrees = 35f;

    // How far the arms swing, in degrees.
    [SerializeField] private float armSwingDegrees = 25f;

    // How far down the arms hang (0 = straight out, 90 = straight down).
    [SerializeField] private float armHangDegrees = 70f;

    // How quickly the walk fades in and out.
    [SerializeField] private float blendSpeed = 6f;

    // A bone and its original ("rest") rotation relative to its parent.
    private struct Bone
    {
        public Transform bone;
        public Quaternion restLocalRotation;
    }

    private Bone thighL, thighR, calfL, calfR, armL, armR;

    // Which direction (+1 or -1) each rotation must turn to move the limb forward.
    private float thighSignL, thighSignR, kneeSignL, kneeSignR, armSignL, armSignR;

    // The rotation that brings each arm from sticking out to hanging down.
    private Quaternion hangL, hangR;

    private Transform frame;          // The Player (gives us forward / right / up).
    private Vector3 lastPosition;
    private Vector3 baseLocalPosition;
    private float legLength;
    private float blend;              // 0 = idle, 1 = full walk.
    private float phase;              // Where we are in the walk cycle.
    private bool ready;

    private void Start()
    {
        // The Player is the parent of the model; its axes are our "forward" and "right".
        frame = transform.parent != null ? transform.parent : transform;
        lastPosition = frame.position;
        baseLocalPosition = transform.localPosition;

        // Find every bone by name.
        Dictionary<string, Transform> bones = new Dictionary<string, Transform>();

        foreach (Transform t in GetComponentsInChildren<Transform>(true))
        {
            bones[t.name] = t;
        }

        if (!Find(bones, "thigh_l", out thighL) || !Find(bones, "thigh_r", out thighR) ||
            !Find(bones, "calf_l", out calfL) || !Find(bones, "calf_r", out calfR) ||
            !Find(bones, "upperarm_l", out armL) || !Find(bones, "upperarm_r", out armR) ||
            !bones.ContainsKey("foot_l") || !bones.ContainsKey("foot_r") ||
            !bones.ContainsKey("hand_l") || !bones.ContainsKey("hand_r"))
        {
            Debug.LogWarning("SimpleWalkAnimator: could not find the expected bones, so no walk animation will play.");
            enabled = false;
            return;
        }

        Transform footL = bones["foot_l"];
        Transform footR = bones["foot_r"];
        Transform handL = bones["hand_l"];
        Transform handR = bones["hand_r"];

        Vector3 right = frame.right;
        Vector3 forward = frame.forward;

        // Work out which way each rotation must turn (the bones' axes are unknown).
        thighSignL = SwingSign(footL.position - thighL.bone.position, right, forward);
        thighSignR = SwingSign(footR.position - thighR.bone.position, right, forward);
        kneeSignL = SwingSign(footL.position - calfL.bone.position, right, -forward);
        kneeSignR = SwingSign(footR.position - calfR.bone.position, right, -forward);

        // Make the arms hang down, then work out which way "forward" is for them.
        hangL = HangRotation(handL.position - armL.bone.position);
        hangR = HangRotation(handR.position - armR.bone.position);
        armSignL = SwingSign(hangL * (handL.position - armL.bone.position), right, forward);
        armSignR = SwingSign(hangR * (handR.position - armR.bone.position), right, forward);

        legLength = Vector3.Distance(thighL.bone.position, footL.position);
        ready = true;
    }

    private void LateUpdate()
    {
        if (!ready)
        {
            return;
        }

        // 1. How fast is the Player moving (ignoring up and down)?
        Vector3 moved = frame.position - lastPosition;
        moved.y = 0f;
        lastPosition = frame.position;

        float speed = Time.deltaTime > 0f ? moved.magnitude / Time.deltaTime : 0f;
        float targetBlend = Mathf.Clamp01(speed / referenceSpeed);

        // 2. Smoothly switch between idle and walking.
        blend = Mathf.MoveTowards(blend, targetBlend, blendSpeed * Time.deltaTime);
        phase += blend * cyclesPerSecond * Mathf.PI * 2f * Time.deltaTime;

        float s = Mathf.Sin(phase);
        float c = Mathf.Cos(phase);
        Vector3 right = frame.right;

        // 3. Swing the legs. Left and right swing in opposite directions.
        float legL = legSwingDegrees * blend * s;
        Apply(thighL, Quaternion.AngleAxis(thighSignL * legL, right));
        Apply(thighR, Quaternion.AngleAxis(thighSignR * -legL, right));

        // Knees bend while a leg swings forward.
        Apply(calfL, Quaternion.AngleAxis(kneeSignL * kneeBendDegrees * blend * Mathf.Max(0f, c), right));
        Apply(calfR, Quaternion.AngleAxis(kneeSignR * kneeBendDegrees * blend * Mathf.Max(0f, -c), right));

        // 4. Arms hang down and swing opposite to the legs.
        float armAngleL = -armSwingDegrees * blend * s;
        Apply(armL, Quaternion.AngleAxis(armSignL * armAngleL, right) * hangL);
        Apply(armR, Quaternion.AngleAxis(armSignR * -armAngleL, right) * hangR);

        // 5. Lower the body slightly when the legs are spread so the feet stay on the floor.
        float angle = legSwingDegrees * blend * Mathf.Abs(s) * Mathf.Deg2Rad;
        float drop = 0.9f * legLength * (1f - Mathf.Cos(angle));
        transform.localPosition = baseLocalPosition + new Vector3(0f, -drop, 0f);
    }

    // Rotates a bone by "delta" (a rotation in world space) on top of its rest pose.
    private void Apply(Bone b, Quaternion delta)
    {
        b.bone.rotation = delta * (b.bone.parent.rotation * b.restLocalRotation);
    }

    // Finds a bone by name and remembers its rest rotation.
    private bool Find(Dictionary<string, Transform> bones, string boneName, out Bone result)
    {
        result = new Bone();

        if (!bones.TryGetValue(boneName, out Transform t))
        {
            return false;
        }

        result.bone = t;
        result.restLocalRotation = t.localRotation;
        return true;
    }

    // Tests a small rotation around "axis" and returns +1 if it moves the
    // limb toward "wantedDirection", otherwise -1.
    private float SwingSign(Vector3 limb, Vector3 axis, Vector3 wantedDirection)
    {
        Vector3 rotated = Quaternion.AngleAxis(10f, axis) * limb;
        return Vector3.Dot(rotated - limb, wantedDirection) >= 0f ? 1f : -1f;
    }

    // Works out the rotation that makes an arm hang down by the body.
    private Quaternion HangRotation(Vector3 arm)
    {
        // How far below horizontal the arm points right now.
        float droop = Mathf.Asin(Mathf.Clamp(Vector3.Dot(arm.normalized, -frame.up), -1f, 1f)) * Mathf.Rad2Deg;
        float amount = Mathf.Clamp(armHangDegrees - droop, 0f, 85f);

        // Test which way to rotate around the forward axis to lower the arm.
        Vector3 test = Quaternion.AngleAxis(10f, frame.forward) * arm;
        float sign = Vector3.Dot(test - arm, -frame.up) > 0f ? 1f : -1f;

        return Quaternion.AngleAxis(sign * amount, frame.forward);
    }
}
