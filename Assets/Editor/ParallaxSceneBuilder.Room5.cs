using UnityEngine;
using ParallaxGame;

// ParallaxSceneBuilder (part 7: Room 5, "The Archive of Hours")
// Four bells, four ledger pages. Deduce the order they must ring in.
public static partial class ParallaxSceneBuilder
{
    // A small wall clock whose hands turn backward.
    static void MiniClock(Transform p, float x, float y, float z, float diameter, float yaw)
    {
        Transform t = Group(p, "WallClock");
        t.localPosition = new Vector3(x, y, z);
        t.localEulerAngles = new Vector3(0f, yaw, 0f);

        Cyl(t, "Rim", 0, 0, 0.03f, diameter + 0.12f, 0.08f, M("brass"), 90, 0, 0, false);
        Cyl(t, "Face", 0, 0, 0, diameter, 0.1f, M("candle"), 90, 0, 0, false);
        for (int i = 0; i < 12; i++)
        {
            float a = i / 12f * Mathf.PI * 2f;
            float r = diameter * 0.42f;
            BoxR(t, "Mark", Mathf.Sin(a) * r, Mathf.Cos(a) * r, -0.06f, 0.025f, diameter * 0.08f, 0.02f, M("black"), 0, 0, -a * Mathf.Rad2Deg, false);
        }

        Transform minute = Group(t, "Minute"); minute.localPosition = new Vector3(0, 0, -0.07f);
        Box(minute, "Blade", 0, diameter * 0.19f, 0, 0.03f, diameter * 0.38f, 0.015f, M("black"), false);
        SpinDecor ms = minute.gameObject.AddComponent<SpinDecor>();
        SetVec3(ms, "axis", Vector3.forward); SetFloat(ms, "degreesPerSecond", 40f);

        Transform hour = Group(t, "Hour"); hour.localPosition = new Vector3(0, 0, -0.08f);
        Box(hour, "Blade", 0, diameter * 0.12f, 0, 0.04f, diameter * 0.24f, 0.015f, M("black"), false);
        SpinDecor hs = hour.gameObject.AddComponent<SpinDecor>();
        SetVec3(hs, "axis", Vector3.forward); SetFloat(hs, "degreesPerSecond", 3.3f);
    }

    // A lectern holding a readable ledger page.
    static void Lectern(Transform p, string n, float x, float z, float yaw, string prompt, string[] lines)
    {
        GameObject root = new GameObject(n);
        root.transform.SetParent(p, false);
        root.transform.position = new Vector3(x, 0f, z);
        root.transform.eulerAngles = new Vector3(0f, yaw, 0f);

        Box(root.transform, "Stand", 0, 0.5f, 0, 0.8f, 1.0f, 0.6f, M("trim"));
        BoxR(root.transform, "Slope", 0, 1.07f, 0, 0.95f, 0.07f, 0.7f, M("woodLight"), -18, 0, 0, false);
        BoxR(root.transform, "Page", 0, 1.12f, 0, 0.6f, 0.02f, 0.45f, M("glowWarm"), -18, 0, 0, false);
        Lamp(root.transform, "PageLight", new Vector3(0, 1.8f, -0.3f), new Color(1f, 0.8f, 0.5f), 1.8f, 4.5f);

        NoteInteractable note = root.AddComponent<NoteInteractable>();
        SetStr(note, "prompt", prompt);
        SetStr(note, "speaker", "");
        SetStrArray(note, "lines", lines);
    }

    static void BuildRoom5()
    {
        Transform room = Group(worldRoot, "Room5_ArchiveOfHours");
        Transform floors = Group(room, "Floors");
        Transform walls = Group(room, "Walls");
        Transform props = Group(room, "Props");
        Transform puzzle = Group(room, "Puzzle");
        Transform lights = Group(room, "Lights");

        // ---------------- floor and walls ----------------
        Box(floors, "Floor", 0, -2f, 128.15f, 16f, 4f, 25.7f, Tiled("floorTile", 8f, 12.85f));
        Box(walls, "Wall_Left", -8.3f, 2.3f, 128.15f, 0.6f, 4.6f, 26.3f, Tiled("wallPlaster", 10f, 2f));
        Box(walls, "Wall_Right", 8.3f, 2.3f, 128.15f, 0.6f, 4.6f, 26.3f, Tiled("wallPlaster", 10f, 2f));

        LowWall(walls, "ArchiveWall_L", -5.1f, 141.3f, 5.8f, 0.6f, 2.3f, 0.6f);
        LowWall(walls, "ArchiveWall_R", 5.1f, 141.3f, 5.8f, 0.6f, 2.3f, 0.6f);
        Box(walls, "ArchivePost_L", -2.3f, 1.9f, 141.3f, 0.6f, 3.8f, 0.6f, M("stone"));
        Box(walls, "ArchivePost_R", 2.3f, 1.9f, 141.3f, 0.6f, 3.8f, 0.6f, M("stone"));
        Box(walls, "ArchiveLintel", 0, 4.1f, 141.3f, 5.6f, 0.55f, 0.8f, M("stoneDark"), false);

        // ---------------- set dressing: a library of clocks ----------------
        Box(props, "Rug", 0, 0.03f, 127f, 6f, 0.06f, 14f, M("rug"), false);

        float[] shelfZ = { 118.5f, 122f, 125.5f, 129f };
        foreach (float z in shelfZ)
        {
            Bookshelf(props, 7.55f, z, -90f);
            Bookshelf(props, -7.55f, z, 90f);
            MiniClock(props, 7.9f, 3.95f, z, 0.8f, 90f);
            MiniClock(props, -7.9f, 3.95f, z, 0.8f, -90f);
        }
        MiniClock(props, 7.9f, 2.3f, 137f, 1.4f, 90f);
        MiniClock(props, -7.9f, 2.3f, 137f, 1.4f, -90f);

        Chandelier(props, 0f, 4.2f, 121f, 1.0f);
        Chandelier(props, 0f, 4.2f, 131f, 1.0f);

        // A grandfather clock by the exit, stopped.
        Transform gf = Group(props, "GrandfatherClock"); gf.localPosition = new Vector3(-6.6f, 0f, 139.2f);
        Box(gf, "Body", 0, 1.4f, 0, 0.9f, 2.8f, 0.6f, M("woodDark"));
        Box(gf, "Head", 0, 2.95f, 0, 1.1f, 0.5f, 0.7f, M("trim"));
        Cyl(gf, "Face", 0, 2.95f, -0.36f, 0.4f, 0.05f, M("candle"), 90, 0, 0, false);
        Box(gf, "Glass", 0, 1.5f, -0.31f, 0.5f, 1.5f, 0.02f, M("glowMoon"), false);
        Sph(gf, "Pendulum", 0, 0.9f, -0.33f, 0.28f, M("brass"));

        Lamp(lights, "ArchiveLamp1", new Vector3(0, 3.4f, 120f), new Color(1f, 0.78f, 0.5f), 3.2f, 11f);
        Lamp(lights, "ArchiveLamp2", new Vector3(0, 3.4f, 127f), new Color(1f, 0.78f, 0.5f), 3.2f, 11f);
        Lamp(lights, "ArchiveLamp3", new Vector3(0, 3.4f, 136f), new Color(0.75f, 0.8f, 1f), 3.4f, 11f);
        Dust(room, new Vector3(0, 2.5f, 128f), new Vector3(14f, 4f, 22f));

        // ---------------- the four ledger pages (clues) ----------------
        Lectern(props, "LedgerPage_1", -6.2f, 119.5f, 90f, "Read ledger page one", new string[]
        {
            "Ledger of Hours, page one: \"The fourth bell is never the last to ring.\"",
            "So four rings earlier than the end. Noted."
        });
        Lectern(props, "LedgerPage_2", 6.2f, 123f, -90f, "Read ledger page two", new string[]
        {
            "Page two: \"The second bell follows the fourth, always. An echo.\"",
            "Four, then two. Right behind each other."
        });
        Lectern(props, "LedgerPage_3", -6.2f, 126.5f, 90f, "Read ledger page three", new string[]
        {
            "Page three: \"The first bell rings before the third. The first one is shy.\"",
            "One comes before three."
        });
        Lectern(props, "LedgerPage_4", 6.2f, 130f, -90f, "Read ledger page four", new string[]
        {
            "Page four: \"The third bell is neither first nor last. It prefers the middle.\"",
            "That's all four pages. Time to work it out."
        });

        // ---------------- the four bells ----------------
        // Bell n has n glowing dots. They are placed in a jumbled order on purpose.
        string[] ordinal = { "first", "second", "third", "fourth" };
        float[] bellX = { -1.8f, 5.4f, -5.4f, 1.8f };      // bell 1..4
        Lever[] bells = new Lever[4];
        for (int b = 0; b < 4; b++)
        {
            Lever lever = LeverRoot(puzzle, "Bell_" + (b + 1), bellX[b], 134f, 0f, 0f, "Ring the " + ordinal[b] + " bell");
            bells[b] = lever;

            Transform rt = lever.transform;
            for (int d = 0; d <= b; d++)
            {
                Sph(rt, "Dot", (d - b * 0.5f) * 0.32f, 1.95f, 0f, 0.17f, M("glowWarm"));
            }
            Sph(rt, "BellBody", 0f, 2.6f, 0f, 0.55f, M("brass"));
            Cyl(rt, "BellChain", 0f, 3.15f, 0f, 0.04f, 0.6f, M("iron"), 0, 0, 0, false);
        }

        GameObject lockObject = new GameObject("ChimeLock");
        lockObject.transform.SetParent(puzzle, false);
        lockObject.transform.position = new Vector3(0f, 1f, 133f);
        lockObject.AddComponent<RewindBody>();
        SequenceLock sequence = lockObject.AddComponent<SequenceLock>();
        SetObjArray(sequence, "levers", new Object[] { bells[0], bells[1], bells[2], bells[3] });

        GameObject gate = GateRoot(puzzle, "Gate_Archive", 0f, 141.3f, 4.4f, 0.45f, true);
        gate.AddComponent<RewindBody>();
        Door door = gate.AddComponent<Door>();
        SetObj(door, "sequence", sequence);
        SetStr(door, "openToastTitle", "The wall opens");
        SetStr(door, "openToastBody", "The bells have spoken.");
        SetStr(door, "objectiveWhenOpened", "Go through the passage.");
        SetStr(door, "hintWhenOpened", "");

        // ---------------- room flow ----------------
        Transform spawn = MakeSpawn(room, "Spawn_R5", 0f, 118f);
        MakeRoomZone(room, 4, "THE ARCHIVE OF HOURS", "Room 5",
            "Ring the four bells in the right order.",
            "Read all four ledger pages. A wrong bell silences them all, but rewinding undoes a mistake.",
            new string[]
            {
                "Shelves of clocks. Not books. Someone catalogued every hour this house ever lived.",
                "Four bells on the far side. Four ledger pages scattered around. Whoever built this wanted a visitor patient enough to listen."
            },
            spawn, new Vector3(0, 3f, 128.3f), new Vector3(16f, 10f, 26f));
    }
}
