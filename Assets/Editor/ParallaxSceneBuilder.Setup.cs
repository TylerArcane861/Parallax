using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using ParallaxGame;

// ParallaxSceneBuilder (part 2: build entry point, lighting, player, systems)
public static partial class ParallaxSceneBuilder
{
    static readonly List<RoomZone> roomZones = new List<RoomZone>();
    static GameObject playerObject;
    static Transform systemsRoot;

    [MenuItem("Parallax/Build Three Rooms Scene")]
    public static void Build()
    {
        var scene = EditorSceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            Debug.LogError("ParallaxSceneBuilder: the active scene is '" + scene.path + "'. Open " + ScenePath + " first. Nothing was changed.");
            return;
        }

        EnsureFolders();
        BuildMaterials();

        // Remove anything an earlier run of this builder created (only these two roots).
        foreach (string n in new string[] { "ThreeRooms_World", "ThreeRooms_Systems" })
        {
            GameObject old = GameObject.Find(n);
            if (old != null) Object.DestroyImmediate(old);
        }

        roomZones.Clear();
        firstRoomIndex = 0;
        RemoveStarterProps();

        worldRoot = new GameObject("ThreeRooms_World").transform;

        SetupLighting();
        playerObject = SetupPlayer();
        BuildSystems(playerObject.transform);

        BuildRoom1();
        BuildRoom2();
        BuildRoom3();
        BuildRoom4();
        BuildRoom5();
        BuildRoom6();
        RemoveArchLintels();

        WireFlow();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AddToBuildSettings();
        AssetDatabase.SaveAssets();

        // Idle <-> Walking animation for the protagonist (also saves the scene).
        ParallaxAnimatorSetup.Setup();

        Debug.Log("ParallaxSceneBuilder: finished. Objects in world: " + worldRoot.GetComponentsInChildren<Transform>().Length);
    }

    // The tops of the arches sit between the camera and the player for a few seconds after every
    // doorway, hiding the character. So the arches keep their posts but lose the top beam.
    static void RemoveArchLintels()
    {
        List<GameObject> found = new List<GameObject>();
        foreach (Transform t in worldRoot.GetComponentsInChildren<Transform>(true))
        {
            if (t.name.Contains("Lintel")) found.Add(t.gameObject);
        }
        foreach (GameObject g in found)
        {
            if (g != null) Object.DestroyImmediate(g);
        }
    }

    // The scene was copied from TylerPrototype. Remove its starter props from THIS copy.
    static void RemoveStarterProps()
    {
        foreach (string n in new string[] { "Ground", "TimeReversalObject", "EvidenceNote", "NPC_Archivist" })
        {
            GameObject g = GameObject.Find(n);
            if (g != null) Object.DestroyImmediate(g);
        }
    }

    static void SetupLighting()
    {
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.17f, 0.19f, 0.30f);
        RenderSettings.ambientEquatorColor = new Color(0.12f, 0.12f, 0.19f);
        RenderSettings.ambientGroundColor = new Color(0.07f, 0.06f, 0.09f);

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = 0.011f;
        RenderSettings.fogColor = new Color(0.05f, 0.05f, 0.09f);

        // A dark night sky (a scene setting; the camera itself is not touched).
        string path = MatDir + "/skyNight.mat";
        Material sky = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (sky == null)
        {
            sky = new Material(Shader.Find("Skybox/Procedural"));
            AssetDatabase.CreateAsset(sky, path);
        }
        sky.SetFloat("_SunSize", 0f);
        sky.SetColor("_SkyTint", new Color(0.08f, 0.1f, 0.2f));
        sky.SetColor("_GroundColor", new Color(0.02f, 0.02f, 0.04f));
        sky.SetFloat("_AtmosphereThickness", 0.4f);
        sky.SetFloat("_Exposure", 0.4f);
        EditorUtility.SetDirty(sky);
        RenderSettings.skybox = sky;

        foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
        {
            if (l.type == LightType.Directional)
            {
                l.intensity = 0.45f;
                l.color = new Color(0.55f, 0.62f, 0.95f);
                l.transform.rotation = Quaternion.Euler(52f, -28f, 0f);
                l.shadows = LightShadows.Soft;
            }
        }

        DynamicGI.UpdateEnvironment();
    }

    static T AddIfMissing<T>(GameObject g) where T : Component
    {
        T c = g.GetComponent<T>();
        if (c == null) c = g.AddComponent<T>();
        return c;
    }

    static GameObject SetupPlayer()
    {
        GameObject player = GameObject.Find("Player");
        if (player == null) { Debug.LogError("Builder: no Player object in this scene."); return null; }

        player.transform.position = new Vector3(0f, 1.05f, -2f);
        player.transform.rotation = Quaternion.identity;

        // The old interaction script only logs notes to the Console; the new
        // Interactor handles levers and prompts. Disable (do not remove) the old one here.
        // Looked up by name so the builder still compiles when that old script is absent.
        Behaviour old = player.GetComponent("PlayerInteraction") as Behaviour;
        if (old != null) old.enabled = false;

        AddIfMissing<PlayerPusher>(player);
        AddIfMissing<Interactor>(player);

        // The character's walking / idle animation is set up by ParallaxAnimatorSetup (run at the end of Build).

        // Post-processing must be on for the rewind distortion to show.
        Camera cam = Camera.main;
        if (cam != null)
        {
            UniversalAdditionalCameraData data = cam.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true;
        }

        return player;
    }

    static T Ov<T>(VolumeProfile profile) where T : VolumeComponent
    {
        T comp;
        if (!profile.TryGet(out comp))
        {
            comp = profile.Add<T>(true);
            AssetDatabase.AddObjectToAsset(comp, profile);
        }
        return comp;
    }

    static VolumeProfile Profile(string profileName)
    {
        string path = ProfDir + "/" + profileName + ".asset";
        VolumeProfile p = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
        if (p == null)
        {
            p = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(p, path);
        }
        return p;
    }

    static Volume MakeVolume(Transform parent, string volumeName, VolumeProfile profile, float weight, float priority)
    {
        GameObject go = new GameObject(volumeName);
        go.transform.SetParent(parent, false);
        Volume v = go.AddComponent<Volume>();
        v.isGlobal = true;
        v.sharedProfile = profile;
        v.weight = weight;
        v.priority = priority;
        return v;
    }

    static void BuildSystems(Transform player)
    {
        systemsRoot = new GameObject("ThreeRooms_Systems").transform;

        // --- Always-on mood: gentle bloom, vignette, contrast ---
        VolumeProfile baseProfile = Profile("ThreeRooms_Mood");
        var bloom = Ov<Bloom>(baseProfile);
        bloom.threshold.Override(0.95f); bloom.intensity.Override(0.55f); bloom.scatter.Override(0.65f);
        var vig = Ov<Vignette>(baseProfile);
        vig.intensity.Override(0.28f); vig.smoothness.Override(0.5f);
        var grade = Ov<ColorAdjustments>(baseProfile);
        grade.contrast.Override(10f); grade.postExposure.Override(0.1f);
        EditorUtility.SetDirty(baseProfile);
        MakeVolume(systemsRoot, "Mood Volume", baseProfile, 1f, 0f);

        // --- Rewind distortion: fades in while time is reversing ---
        VolumeProfile rewindProfile = Profile("ThreeRooms_Rewind");
        var ca = Ov<ChromaticAberration>(rewindProfile);
        ca.intensity.Override(1f);
        var lens = Ov<LensDistortion>(rewindProfile);
        lens.intensity.Override(-0.35f); lens.scale.Override(0.95f);
        var rvig = Ov<Vignette>(rewindProfile);
        rvig.intensity.Override(0.5f); rvig.smoothness.Override(0.6f); rvig.color.Override(new Color(0.3f, 0.15f, 0.6f));
        var rgrade = Ov<ColorAdjustments>(rewindProfile);
        rgrade.saturation.Override(-45f); rgrade.colorFilter.Override(new Color(0.85f, 0.8f, 1.1f)); rgrade.contrast.Override(18f);
        var rbloom = Ov<Bloom>(rewindProfile);
        rbloom.intensity.Override(1.2f); rbloom.threshold.Override(0.8f);
        EditorUtility.SetDirty(rewindProfile);
        Volume rewindVolume = MakeVolume(systemsRoot, "Rewind Volume", rewindProfile, 0f, 10f);

        // --- Rewind controller (the time power) ---
        GameObject rc = new GameObject("Rewind Controller");
        rc.transform.SetParent(systemsRoot, false);
        RewindController controller = rc.AddComponent<RewindController>();
        SetObj(controller, "player", player);
        SetObj(controller, "particleMaterial", M("fxParticle"));
        SetObj(controller, "lineMaterial", M("fxLine"));
        SetObj(controller, "rewindVolume", rewindVolume);

        // --- HUD ---
        GameObject hud = new GameObject("HUD");
        hud.transform.SetParent(systemsRoot, false);
        hud.AddComponent<ParallaxHUD>();

        // --- Story / flow (rooms are wired in WireFlow once they exist) ---
        GameObject gf = new GameObject("Game Flow");
        gf.transform.SetParent(systemsRoot, false);
        GameFlow flow = gf.AddComponent<GameFlow>();
        SetObj(flow, "player", player);
    }

    // A checkpoint marker for a room.
    static Transform MakeSpawn(Transform parent, string spawnName, float x, float z)
    {
        GameObject g = new GameObject(spawnName);
        g.transform.SetParent(parent, false);
        g.transform.position = new Vector3(x, 1.05f, z);
        return g.transform;
    }

    static RoomZone MakeRoomZone(Transform parent, int index, string title, string subtitle, string objective,
                                 string hint, string[] lines, Transform spawn, Vector3 center, Vector3 size,
                                 bool victory = false, bool manual = false)
    {
        int local = index - firstRoomIndex;
        if (!victory && local == 0) manual = true;

        GameObject g = new GameObject("RoomZone_" + index);
        g.transform.SetParent(parent, false);
        g.transform.position = center;
        RoomZone z = g.AddComponent<RoomZone>();
        SetInt(z, "roomIndex", local);
        SetStr(z, "title", title);
        SetStr(z, "subtitle", subtitle);
        SetStr(z, "objective", objective);
        SetStr(z, "hint", hint);
        SetStrArray(z, "enterLines", lines ?? new string[0]);
        SetObj(z, "spawn", spawn);
        SetVec3(z, "size", size);
        SetBool(z, "isVictory", victory);
        SetBool(z, "manual", manual);
        roomZones.Add(z);
        return z;
    }

    static void WireFlow()
    {
        GameFlow flow = Object.FindFirstObjectByType<GameFlow>();
        // Rooms must be listed in index order; victory zone is kept out of the list.
        List<RoomZone> ordered = new List<RoomZone>();
        for (int i = 0; i < 6; i++)
        {
            foreach (RoomZone z in roomZones)
            {
                if (z.RoomIndex == i && !z.IsVictory) { ordered.Add(z); break; }
            }
        }
        SetObjArray(flow, "rooms", ordered.ToArray());
    }

    static void AddToBuildSettings()
    {
        List<EditorBuildSettingsScene> list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        foreach (EditorBuildSettingsScene s in list)
        {
            if (s.path == ScenePath) return;
        }
        list.Add(new EditorBuildSettingsScene(ScenePath, true));
        EditorBuildSettings.scenes = list.ToArray();
    }
}
