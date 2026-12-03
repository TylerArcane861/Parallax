using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using ParallaxGame;

// ParallaxSceneBuilder (part 9: LEVELS)
// -----------------------------------------------------------------------------
// The game is split into four levels, each its own scene:
//
//   Level 1  THE HOUSE            Room 1 The Study, Room 2 The Engine Gallery
//   Level 2  THE TOWER            Room 3 The Clock Tower, Room 4 The Flooded Cellar
//   Level 3  THE ARCHIVE          Room 5 The Archive of Hours, Room 6 The Threshold
//   Level 4  THE LECTURE HALL     Room 7 The Lecture Hall, Room 8 The Professor's Office
//
// Reaching the end of a level's last room loads the next level. Level 4 ends with the Professor.
//
// To build a level: open its scene (Assets/Scenes/Testing/Parallax_Level1..4.unity) and
// use the menu  Parallax > Levels > Build Level N.
public static partial class ParallaxSceneBuilder
{
    // Room numbers restart at 0 in every level.
    static int firstRoomIndex;

    // The Professor starts hidden, and Unity's Find cannot see hidden objects, so remember him here.
    static GameObject professorObject;

    static string LevelPath(int n)
    {
        return "Assets/Scenes/Testing/Parallax_Level" + n + ".unity";
    }

    [MenuItem("Parallax/Levels/Build Level 1 (open Parallax_Level1 first)")]
    public static void BuildLevel1() { BuildLevel(1); }

    [MenuItem("Parallax/Levels/Build Level 2 (open Parallax_Level2 first)")]
    public static void BuildLevel2() { BuildLevel(2); }

    [MenuItem("Parallax/Levels/Build Level 3 (open Parallax_Level3 first)")]
    public static void BuildLevel3() { BuildLevel(3); }

    [MenuItem("Parallax/Levels/Build Level 4 (open Parallax_Level4 first)")]
    public static void BuildLevel4() { BuildLevel(4); }

    static void SetIntArray(Object target, string field, int[] values)
    {
        var so = new SerializedObject(target); var p = Prop(target, so, field);
        if (p == null) return;
        p.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).intValue = values[i];
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void BuildLevel(int level)
    {
        var scene = EditorSceneManager.GetActiveScene();
        string expected = LevelPath(level);
        if (scene.path != expected)
        {
            Debug.LogError("ParallaxSceneBuilder: the active scene is '" + scene.path + "'. Open " + expected + " first. Nothing was changed.");
            return;
        }

        EnsureFolders();
        BuildMaterials();

        foreach (string n in new string[] { "ThreeRooms_World", "ThreeRooms_Systems" })
        {
            GameObject old = GameObject.Find(n);
            if (old != null) Object.DestroyImmediate(old);
        }

        roomZones.Clear();
        professorObject = null;
        RemoveStarterProps();

        worldRoot = new GameObject("ThreeRooms_World").transform;
        SetupLighting();
        playerObject = SetupPlayer();
        BuildSystems(playerObject.transform);

        float shiftZ = 0f;
        string title = "", next = "", nextTitle = "";
        bool final = false;

        switch (level)
        {
            case 1:
                firstRoomIndex = 0;
                BuildRoom1();
                BuildRoom2();
                ExitPassage("Level1_ExitPassage", 47.0f);
                title = "THE HOUSE"; next = "Parallax_Level2"; nextTitle = "THE TOWER";
                break;

            case 2:
                firstRoomIndex = 2;
                BuildRoom3();
                BuildRoom4();
                BackWall("Level2_BackWall", 46.8f);
                ExitPassage("Level2_ExitPassage", 115.5f);
                shiftZ = -51f;        // puts the first checkpoint at z = -2
                title = "THE TOWER"; next = "Parallax_Level3"; nextTitle = "THE ARCHIVE";
                break;

            case 3:
                firstRoomIndex = 4;
                BuildRoom5();
                BuildRoom6();
                BackWall("Level3_BackWall", 115.0f);
                shiftZ = -120f;
                title = "THE ARCHIVE"; next = "Parallax_Level4"; nextTitle = "THE LECTURE HALL";
                break;

            case 4:
                firstRoomIndex = 6;
                BuildRoom7();
                BuildRoom8();
                title = "THE LECTURE HALL"; final = true;
                break;
        }

        RemoveArchLintels();

        // Slide the whole level so that its first checkpoint sits at z = -2, like Level 1.
        if (shiftZ != 0f)
        {
            worldRoot.position = new Vector3(0f, 0f, shiftZ);

            // The ferry/cart stores its two end points as world positions: shift them too.
            foreach (MovingPlatform mp in Object.FindObjectsByType<MovingPlatform>(FindObjectsSortMode.None))
            {
                var so = new SerializedObject(mp);
                var a = so.FindProperty("pointA");
                var b = so.FindProperty("pointB");
                a.vector3Value = a.vector3Value + new Vector3(0f, 0f, shiftZ);
                b.vector3Value = b.vector3Value + new Vector3(0f, 0f, shiftZ);
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        WireFlow();

        GameFlow flow = Object.FindFirstObjectByType<GameFlow>();
        SetInt(flow, "levelNumber", level);
        SetStr(flow, "levelTitle", title);
        SetStr(flow, "nextScene", next);
        SetStr(flow, "nextLevelTitle", nextTitle);
        SetBool(flow, "finalLevel", final);

        if (professorObject != null) SetObj(flow, "professor", professorObject);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        EnsureLevelsInBuildSettings();
        AssetDatabase.SaveAssets();

        ParallaxAnimatorSetup.Setup();

        Debug.Log("ParallaxSceneBuilder: LEVEL " + level + " (" + title + ") finished. Objects: " +
                  worldRoot.GetComponentsInChildren<Transform>().Length);
    }

    // All four level scenes go at the front of the Build Settings, in order.
    static void EnsureLevelsInBuildSettings()
    {
        List<EditorBuildSettingsScene> list = new List<EditorBuildSettingsScene>();
        for (int n = 1; n <= 4; n++)
        {
            list.Add(new EditorBuildSettingsScene(LevelPath(n), true));
        }

        foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes)
        {
            bool isLevel = false;
            for (int n = 1; n <= 4; n++)
            {
                if (s.path == LevelPath(n)) isLevel = true;
            }
            if (!isLevel) list.Add(s);
        }

        EditorBuildSettings.scenes = list.ToArray();
    }

    // A low wall closing off the back of a level's first room.
    static void BackWall(string wallName, float z)
    {
        Transform t = Group(worldRoot, wallName);
        LowWall(t, "Wall", 0f, z, 17.2f, 0.6f, 7f, 0.6f);
    }

    // A short passage after a level's last gate, ending in a glowing doorway.
    // Walking into the glow completes the level.
    static void ExitPassage(string passageName, float zStart)
    {
        Transform ep = Group(worldRoot, passageName);
        float length = 7f;
        float zCenter = zStart + length / 2f;

        Box(ep, "Floor", 0f, -2f, zCenter, 6f, 4f, length, Tiled("floorTile", 3f, length / 2f));
        Box(ep, "Wall_L", -3.15f, 1.7f, zCenter, 0.6f, 3.4f, length, M("stoneDark"));
        Box(ep, "Wall_R", 3.15f, 1.7f, zCenter, 0.6f, 3.4f, length, M("stoneDark"));
        Box(ep, "EndWall", 0f, 1.7f, zStart + length + 0.3f, 6.6f, 3.4f, 0.6f, M("stoneDark"));
        Box(ep, "ExitGlow", 0f, 1.7f, zStart + length - 0.1f, 3.2f, 2.8f, 0.1f, M("glowViolet"), false);

        Lamp(ep, "ExitLight", new Vector3(0f, 2.2f, zStart + length - 1.8f), new Color(0.65f, 0.5f, 1f), 6f, 10f);
        Lamp(ep, "PassageLamp", new Vector3(0f, 3f, zStart + 2.2f), new Color(1f, 0.8f, 0.55f), 2.6f, 8f, true);
        Dust(ep, new Vector3(0f, 1.5f, zCenter), new Vector3(4f, 2.5f, length - 1f));

        // Stepping into the glow completes the level.
        MakeRoomZone(ep, 99, "", "", "", "", null, null,
            new Vector3(0f, 2f, zStart + length - 1.5f), new Vector3(4.6f, 5f, 1.6f), true, false);
    }

    // A small pedestal with a readable page (used for story clues).
    static void NoteObject(Transform p, string noteName, float x, float z, string prompt, string[] lines)
    {
        GameObject root = new GameObject(noteName);
        root.transform.SetParent(p, false);
        root.transform.position = new Vector3(x, 0f, z);

        Box(root.transform, "Stand", 0, 0.45f, 0, 0.7f, 0.9f, 0.7f, M("trim"));
        BoxR(root.transform, "Page", 0, 0.95f, 0, 0.5f, 0.02f, 0.38f, M("glowWarm"), 0, 12, 0, false);
        Lamp(root.transform, "PageLight", new Vector3(0, 1.7f, 0), new Color(1f, 0.8f, 0.5f), 1.6f, 4f);

        NoteInteractable note = root.AddComponent<NoteInteractable>();
        SetStr(note, "prompt", prompt);
        SetStr(note, "speaker", "");
        SetStrArray(note, "lines", lines);
    }
}
