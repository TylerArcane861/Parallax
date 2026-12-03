using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using ParallaxGame;

// ParallaxAnimatorSetup
// -----------------------------------------------------------------------------
// An EDITOR script (menu: Parallax > Set Up Character Animation) that gives the
// protagonist a working Idle <-> Walking animation in the Parallax_ThreeRooms scene.
//
// The project only contains one clip (Mixamo "Walking"), and the original
// ProtagonistAnimator controller has a single state that loops it forever. So this:
//   1. builds an IDLE clip from the Walking clip (the average pose of the walk cycle
//      is a relaxed standing pose, plus a gentle breathing movement);
//   2. makes a COPY of ProtagonistAnimator (the original is not touched) with
//      Idle and Walking states and a "Speed" parameter that switches between them;
//   3. assigns that copy to the character in this scene and adds the driver script.
public static class ParallaxAnimatorSetup
{
    const string ScenePath = "Assets/Scenes/Testing/Parallax_ThreeRooms.unity";
    const string WalkFbx = "Assets/Art/Characters/Protagonist/Animations/Y Bot@Walking.fbx";
    const string SourceController = "Assets/Art/Characters/Protagonist/Animations/ProtagonistAnimator.controller";
    const string AnimDir = "Assets/Art/ThreeRooms/Animations";
    const string IdleClipPath = AnimDir + "/ProtagonistIdle_FromWalk.anim";
    const string NewControllerPath = AnimDir + "/ProtagonistAnimator_ThreeRooms.controller";

    [MenuItem("Parallax/Set Up Character Animation")]
    public static void Setup()
    {
        var scene = EditorSceneManager.GetActiveScene();
        if (!scene.path.StartsWith("Assets/Scenes/Testing/Parallax_"))
        {
            Debug.LogError("ParallaxAnimatorSetup: open one of the Parallax scenes first. Nothing was changed.");
            return;
        }

        if (!AssetDatabase.IsValidFolder("Assets/Art")) AssetDatabase.CreateFolder("Assets", "Art");
        if (!AssetDatabase.IsValidFolder("Assets/Art/ThreeRooms")) AssetDatabase.CreateFolder("Assets/Art", "ThreeRooms");
        if (!AssetDatabase.IsValidFolder(AnimDir)) AssetDatabase.CreateFolder("Assets/Art/ThreeRooms", "Animations");

        AnimationClip walk = LoadWalkClip();
        if (walk == null) { Debug.LogError("ParallaxAnimatorSetup: Walking clip not found."); return; }

        AnimationClip idle = BuildIdleClip(walk);
        AnimatorController controller = BuildController(walk, idle);

        GameObject player = GameObject.Find("Player");
        if (player == null) { Debug.LogError("ParallaxAnimatorSetup: no Player in the scene."); return; }

        int assigned = 0;
        foreach (Animator animator in player.GetComponentsInChildren<Animator>(true))
        {
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

            if (animator.GetComponent<CharacterAnimatorDriver>() == null)
            {
                animator.gameObject.AddComponent<CharacterAnimatorDriver>();
            }

            EditorUtility.SetDirty(animator);
            assigned++;
        }

        // My earlier procedural walker is not used any more (the model it was on is switched off).
        foreach (ProceduralGait old in player.GetComponentsInChildren<ProceduralGait>(true))
        {
            Object.DestroyImmediate(old);
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        Debug.Log("ParallaxAnimatorSetup: assigned the new controller to " + assigned + " animator(s). Idle clip: " + IdleClipPath);
    }

    static AnimationClip LoadWalkClip()
    {
        foreach (Object o in AssetDatabase.LoadAllAssetsAtPath(WalkFbx))
        {
            AnimationClip c = o as AnimationClip;
            if (c != null && c.name == "Walking") return c;
        }
        return null;
    }

    // Names of curves that are not plain muscle values (root and IK goals): skip them.
    static readonly Regex SkipCurves = new Regex(@"^(Root|Motion|LeftFoot|RightFoot|LeftHand|RightHand)(T|Q)\.[xyzw]$");

    static AnimationClip BuildIdleClip(AnimationClip walk)
    {
        AnimationClip idle = AssetDatabase.LoadAssetAtPath<AnimationClip>(IdleClipPath);
        if (idle == null)
        {
            idle = new AnimationClip();
            idle.name = "ProtagonistIdle_FromWalk";
            idle.frameRate = 30f;
            AssetDatabase.CreateAsset(idle, IdleClipPath);
        }

        const float length = 3.2f;          // one slow breath
        const int samples = 60;
        int used = 0;

        foreach (EditorCurveBinding binding in AnimationUtility.GetCurveBindings(walk))
        {
            string prop = binding.propertyName;
            if (SkipCurves.IsMatch(prop) && prop != "RootT.y") continue;

            AnimationCurve source = AnimationUtility.GetEditorCurve(walk, binding);
            if (source == null || source.length == 0) continue;

            // The average of the walk cycle = a relaxed standing pose.
            float sum = 0f;
            for (int i = 0; i < samples; i++) sum += source.Evaluate(walk.length * i / samples);
            float mean = sum / samples;

            AnimationCurve curve;
            bool breathes = prop == "Chest Front-Back" || prop == "UpperChest Front-Back" || prop == "Spine Front-Back";
            if (breathes)
            {
                Keyframe[] keys = new Keyframe[9];
                for (int k = 0; k < keys.Length; k++)
                {
                    float t = length * k / (keys.Length - 1);
                    keys[k] = new Keyframe(t, mean + 0.03f * Mathf.Sin(2f * Mathf.PI * t / length));
                }
                curve = new AnimationCurve(keys);
                for (int k = 0; k < keys.Length; k++) curve.SmoothTangents(k, 0f);
            }
            else
            {
                curve = new AnimationCurve(new Keyframe(0f, mean), new Keyframe(length, mean));
            }

            AnimationUtility.SetEditorCurve(idle, binding, curve);
            used++;
        }

        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(idle);
        settings.loopTime = true;
        settings.loopBlendOrientation = true;
        settings.loopBlendPositionY = true;
        settings.loopBlendPositionXZ = true;
        AnimationUtility.SetAnimationClipSettings(idle, settings);

        EditorUtility.SetDirty(idle);
        AssetDatabase.SaveAssets();
        Debug.Log("ParallaxAnimatorSetup: idle clip built from " + used + " curves.");
        return idle;
    }

    static bool HasParameter(AnimatorController c, string parameterName)
    {
        foreach (AnimatorControllerParameter p in c.parameters)
        {
            if (p.name == parameterName) return true;
        }
        return false;
    }

    static AnimatorController BuildController(AnimationClip walk, AnimationClip idle)
    {
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(NewControllerPath);
        if (controller == null)
        {
            // Copy the user's controller; the original asset stays as it was.
            AssetDatabase.CopyAsset(SourceController, NewControllerPath);
            controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(NewControllerPath);
        }

        if (!HasParameter(controller, "Speed")) controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        if (!HasParameter(controller, "WalkSpeed")) controller.AddParameter("WalkSpeed", AnimatorControllerParameterType.Float);

        AnimatorControllerParameter[] parameters = controller.parameters;
        for (int i = 0; i < parameters.Length; i++)
        {
            if (parameters[i].name == "WalkSpeed") parameters[i].defaultFloat = 1f;
        }
        controller.parameters = parameters;

        AnimatorStateMachine machine = controller.layers[0].stateMachine;

        AnimatorState walking = null, idleState = null;
        foreach (ChildAnimatorState cs in machine.states)
        {
            if (cs.state.name == "Walking") walking = cs.state;
            if (cs.state.name == "Idle") idleState = cs.state;
        }
        if (walking == null) walking = machine.AddState("Walking");
        if (idleState == null) idleState = machine.AddState("Idle");

        walking.motion = walk;
        walking.speedParameterActive = true;
        walking.speedParameter = "WalkSpeed";
        idleState.motion = idle;
        machine.defaultState = idleState;

        // Rebuild the two transitions so running this again never duplicates them.
        foreach (AnimatorStateTransition t in idleState.transitions) idleState.RemoveTransition(t);
        foreach (AnimatorStateTransition t in walking.transitions) walking.RemoveTransition(t);

        AnimatorStateTransition toWalk = idleState.AddTransition(walking);
        toWalk.hasExitTime = false;
        toWalk.duration = 0.15f;
        toWalk.AddCondition(AnimatorConditionMode.Greater, 0.25f, "Speed");

        AnimatorStateTransition toIdle = walking.AddTransition(idleState);
        toIdle.hasExitTime = false;
        toIdle.duration = 0.2f;
        toIdle.AddCondition(AnimatorConditionMode.Less, 0.15f, "Speed");

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        return controller;
    }
}
