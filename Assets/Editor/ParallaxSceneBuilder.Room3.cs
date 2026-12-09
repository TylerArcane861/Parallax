using UnityEngine;
using ParallaxGame;

// ParallaxSceneBuilder (part 5: Room 3, "The Clock Tower", and the ending)
public static partial class ParallaxSceneBuilder
{
    static void Lantern(Transform p, float x, float z, Color color)
    {
        Transform t = Group(p, "Lantern"); t.localPosition = new Vector3(x, 0, z);
        Cyl(t, "Post", 0, 0.9f, 0, 0.14f, 1.8f, M("iron"), 0, 0, 0, false);
        Box(t, "Cage", 0, 1.95f, 0, 0.34f, 0.4f, 0.34f, M("ironLight"), false);
        Sph(t, "Flame", 0, 1.95f, 0, 0.22f, M("glowWarm"));
        Lamp(t, "Light", new Vector3(0, 2.1f, 0), color, 3.2f, 9f, true);
    }

    static void RuneCircle(Transform p, float x, float z, float diameter)
    {
        Cyl(p, "RuneDisc", x, 0.012f, z, diameter, 0.02f, M("glowViolet"), 0, 0, 0, false);
        Cyl(p, "RuneInner", x, 0.02f, z, diameter * 0.82f, 0.02f, M("stoneDark"), 0, 0, 0, false);
        for (int i = 0; i < 12; i++)
        {
            float a = i / 12f * Mathf.PI * 2f;
            Box(p, "RuneMark", x + Mathf.Cos(a) * diameter * 0.36f, 0.03f, z + Mathf.Sin(a) * diameter * 0.36f,
                0.12f, 0.02f, 0.12f, M("glowViolet"), false);
        }
    }

    static void ClockFace(Transform p, float x, float y, float z, float diameter)
    {
        Transform t = Group(p, "GiantClock"); t.localPosition = new Vector3(x, y, z);
        Cyl(t, "Rim", 0, 0, 0.1f, diameter + 0.8f, 0.5f, M("brass"), 90, 0, 0, false);
        Cyl(t, "Face", 0, 0, 0, diameter, 0.6f, M("stoneDark"), 90, 0, 0, false);
        for (int i = 0; i < 12; i++)
        {
            float a = i / 12f * Mathf.PI * 2f;
            float r = diameter * 0.42f;
            float size = (i % 3 == 0) ? 0.5f : 0.28f;
            BoxR(t, "Mark", Mathf.Sin(a) * r, Mathf.Cos(a) * r, -0.35f, 0.16f, size, 0.08f, M("glowWarm"), 0, 0, -a * Mathf.Rad2Deg, false);
        }

        // Hands that turn BACKWARD.
        Transform minute = Group(t, "MinuteHand"); minute.localPosition = new Vector3(0, 0, -0.42f);
        Box(minute, "Blade", 0, diameter * 0.19f, 0, 0.2f, diameter * 0.38f, 0.1f, M("brass"), false);
        SpinDecor ms = minute.gameObject.AddComponent<SpinDecor>();
        SetVec3(ms, "axis", Vector3.forward); SetFloat(ms, "degreesPerSecond", 30f);

        Transform hour = Group(t, "HourHand"); hour.localPosition = new Vector3(0, 0, -0.5f);
        Box(hour, "Blade", 0, diameter * 0.13f, 0, 0.3f, diameter * 0.26f, 0.1f, M("brass"), false);
        SpinDecor hs = hour.gameObject.AddComponent<SpinDecor>();
        SetVec3(hs, "axis", Vector3.forward); SetFloat(hs, "degreesPerSecond", 2.5f);

        Sph(t, "Pin", 0, 0, -0.55f, 0.5f, M("brass"));
        Lamp(t, "ClockGlow", new Vector3(0, 0, -3f), new Color(1f, 0.75f, 0.4f), 3f, 12f);
    }

    static void BuildRoom3()
    {
        Transform room = Group(worldRoot, "Room3_ClockTower");
        Transform floors = Group(room, "Floors");
        Transform walls = Group(room, "Walls");
        Transform props = Group(room, "Props");
        Transform puzzle = Group(room, "Puzzle");
        Transform lights = Group(room, "Lights");

        // ---------------- floors: entry platform, abyss, far platform ----------------
        Box(floors, "Floor_Entry", 0, -4.75f, 49.5f, 16f, 9.5f, 5f, Tiled("floorTile", 4f, 2.5f));
        Box(floors, "Floor_Far", 0, -4.75f, 75f, 16f, 9.5f, 22f, Tiled("floorTile", 8f, 11f));
        Box(floors, "AbyssFloor", 0, -9.75f, 58f, 16f, 1f, 12f, M("void"));

        Box(walls, "Wall_Left", -8.3f, -2.2f, 66.3f, 0.6f, 13.6f, 39.6f, Tiled("wallBrick", 14f, 4.8f));
        Box(walls, "Wall_Right", 8.3f, -2.2f, 66.3f, 0.6f, 13.6f, 39.6f, Tiled("wallBrick", 14f, 4.8f));

        // Gate wall (final gate) at z = 80 and the end wall at z = 86.3 with the doorway to daylight.
        LowWall(walls, "GateWall_L", -5.1f, 80f, 5.8f, 0.6f, 2.3f, 0.6f);
        LowWall(walls, "GateWall_R", 5.1f, 80f, 5.8f, 0.6f, 2.3f, 0.6f);
        Box(walls, "GatePost_L", -2.3f, 1.9f, 80f, 0.6f, 3.8f, 0.6f, M("stone"));
        Box(walls, "GatePost_R", 2.3f, 1.9f, 80f, 0.6f, 3.8f, 0.6f, M("stone"));
        Box(walls, "GateLintel", 0, 4.1f, 80f, 5.6f, 0.55f, 0.8f, M("stoneDark"), false);

        LowWall(walls, "EndWall_L", -5.1f, 86.3f, 5.8f, 0.6f, 2.3f, 0.6f);
        LowWall(walls, "EndWall_R", 5.1f, 86.3f, 5.8f, 0.6f, 2.3f, 0.6f);
        Box(walls, "EndPost_L", -2.3f, 2.1f, 86.3f, 0.6f, 4.2f, 0.7f, M("stone"));
        Box(walls, "EndPost_R", 2.3f, 2.1f, 86.3f, 0.6f, 4.2f, 0.7f, M("stone"));
        Box(walls, "EndLintel", 0, 4.5f, 86.3f, 5.6f, 0.6f, 0.9f, M("stoneDark"), false);

        // A cold draft and a faint glow from the passage that leads further down.
        Lamp(lights, "PassageLight", new Vector3(0, 2.2f, 86.5f), new Color(0.4f, 0.8f, 0.9f), 3.5f, 10f);

        // ---------------- the bridge ----------------
        float[] plankZ = { 53f, 55f, 57f, 59f, 61f, 63f };
        CollapsingPlank[] collapsing = new CollapsingPlank[3];
        for (int i = 0; i < plankZ.Length; i++)
        {
            GameObject plank = Box(puzzle, "BridgePlank_" + (i + 1), 0f, -0.15f, plankZ[i], 4.0f, 0.3f, 1.9f, M("plank"));
            // Nail heads for detail.
            Box(plank.transform, "Nails", 0, 0.52f, 0, 0.85f, 0.05f, 0.05f, M("iron"), false);

            if (i >= 3)
            {
                Rigidbody rb = plank.AddComponent<Rigidbody>();
                rb.mass = 10f; rb.linearDamping = 0.1f; rb.angularDamping = 0.2f;
                rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

                RewindBody rw = plank.AddComponent<RewindBody>();
                SetBool(rw, "respawnWhenFallen", true);
                SetFloat(rw, "fallY", -6f);
                SetFloat(rw, "respawnDelay", 12f);
                collapsing[i - 3] = plank.AddComponent<CollapsingPlank>();
            }
        }

        // Rope rails and posts (they stay when the planks fall).
        for (int s = -1; s <= 1; s += 2)
        {
            Box(props, "RopeRail", s * 2.15f, 1.0f, 58f, 0.05f, 0.05f, 12f, M("leather"), false);
            for (int i = 0; i <= 6; i++)
                Box(props, "RailPost", s * 2.15f, 0.5f, 52.2f + i * 1.93f, 0.1f, 1.0f, 0.1f, M("trim"), false);
        }

        GameObject bridgeTrap = new GameObject("BridgeTrap");
        bridgeTrap.transform.SetParent(puzzle, false);
        bridgeTrap.transform.position = new Vector3(0, 1.5f, 57.6f);
        bridgeTrap.AddComponent<RewindBody>();
        CollapseTrap trap = bridgeTrap.AddComponent<CollapseTrap>();
        SetStr(trap, "trapId", "R3Bridge");
        SetObjArray(trap, "parts", new Object[] { collapsing[0], collapsing[1], collapsing[2] });
        SetFloatArray(trap, "delays", new float[] { 0f, 0.35f, 0.7f });
        SetVec3(trap, "zoneSize", new Vector3(4.2f, 3f, 1.0f));

        KillBox(puzzle, "KillZone_Abyss", new Vector3(0, -4f, 58f), new Vector3(16f, 6f, 12f), "You fell into the abyss!");

        // ---------------- abyss dressing ----------------
        Gear(props, "AbyssGear_A", -3f, -7.4f, 58f, 7f, 0, 0, 0, 12f, M("rust"), 16);
        Gear(props, "AbyssGear_B", 4f, -6.8f, 56f, 5f, 0, 0, 0, -18f, M("iron"), 12);
        Gear(props, "AbyssGear_C", 0.5f, -8.2f, 61.5f, 8f, 0, 0, 0, 8f, M("ironLight"), 18);
        Lamp(lights, "AbyssGlowA", new Vector3(0, -6f, 58f), new Color(0.6f, 0.35f, 1f), 9f, 16f);
        Lamp(lights, "AbyssGlowB", new Vector3(0, -3f, 54f), new Color(0.5f, 0.4f, 1f), 5f, 10f);
        Lamp(lights, "AbyssGlowC", new Vector3(0, -3f, 62f), new Color(0.5f, 0.4f, 1f), 5f, 10f);
        Mist(room, new Vector3(0, -8f, 58f), new Vector3(14f, 0.5f, 10f));
        Mist(room, new Vector3(0, -4f, 58f), new Vector3(12f, 0.5f, 8f));

        // ---------------- entry platform ----------------
        RuneCircle(props, 0f, 49.6f, 3.6f);
        Lantern(props, -6.5f, 48.5f, new Color(1f, 0.75f, 0.45f));
        Lantern(props, 6.5f, 48.5f, new Color(1f, 0.75f, 0.45f));
        NoteObject(props, "LogBook", -4.5f, 48.2f, "Read the logbook", new string[]
        {
            "A logbook entry: \"Subject has crossed the threshold. Still unaware. Continue to observe.\"",
            "Subject. Observe. Who wrote this? ...Who is the subject?"
        });
        Pillar(props, -6.6f, 51f, 3.8f, 0.9f, true);
        Pillar(props, 6.6f, 51f, 3.8f, 0.9f, false);
        StaticCrate(props, -7.0f, 0.5f, 49.5f, 10f);
        Barrel(props, 7.1f, 49.6f);
        Box(props, "BannerL", -8.0f, 2.8f, 50f, 0.06f, 2.4f, 1.3f, M("clothBlue"), false);
        Box(props, "BannerR", 8.0f, 2.8f, 50f, 0.06f, 2.4f, 1.3f, M("cloth"), false);
        Lamp(lights, "EntryCool", new Vector3(0, 3.5f, 49.5f), new Color(0.55f, 0.7f, 1f), 3.4f, 11f);
        Brazier(props, -3.0f, 51.4f);
        Brazier(props, 3.0f, 51.4f);

        // ---------------- far side: the lever hall ----------------
        Brazier(props, -3.0f, 64.6f);
        Brazier(props, 3.0f, 64.6f);
        Pillar(props, -7.0f, 66f, 4.0f, 0.9f, false);
        Pillar(props, 7.0f, 66f, 4.0f, 0.9f, true);
        Pillar(props, -7.0f, 83f, 4.0f, 0.9f, false);
        Pillar(props, 7.0f, 83f, 4.0f, 0.9f, false);
        Lantern(props, -6.5f, 75f, new Color(0.6f, 0.75f, 1f));
        Lantern(props, 6.5f, 75f, new Color(0.6f, 0.75f, 1f));

        RuneCircle(props, -6f, 68f, 2.8f);
        RuneCircle(props, 6f, 72.5f, 2.8f);
        RuneCircle(props, -6f, 77f, 2.8f);

        // Glowing floor lines leading to the final gate.
        Box(props, "InlayMain", 0, 0.012f, 74f, 0.16f, 0.02f, 12f, M("glowViolet"), false);
        Box(props, "InlayA", -3f, 0.012f, 68f, 6f, 0.02f, 0.12f, M("glowViolet"), false);
        Box(props, "InlayB", 3f, 0.012f, 72.5f, 6f, 0.02f, 0.12f, M("glowViolet"), false);
        Box(props, "InlayC", -3f, 0.012f, 77f, 6f, 0.02f, 0.12f, M("glowViolet"), false);

        Lamp(lights, "HallLamp1", new Vector3(0, 3.6f, 70f), new Color(0.6f, 0.65f, 1f), 3.2f, 12f);
        Lamp(lights, "HallLamp2", new Vector3(0, 3.6f, 78f), new Color(0.7f, 0.7f, 1f), 3.2f, 12f);
        Dust(room, new Vector3(0, 2.5f, 72f), new Vector3(14f, 4f, 16f));

        ClockFace(props, 0f, 7.2f, 90.5f, 9f);

        // ---------------- PUZZLE: three timed levers, one gate ----------------
        Lever l1 = LeverRoot(puzzle, "Lever_1", -6f, 68f, 0f, 4f, "Pull lever 1");
        Lever l2 = LeverRoot(puzzle, "Lever_2", 6f, 72.5f, 0f, 4f, "Pull lever 2");
        Lever l3 = LeverRoot(puzzle, "Lever_3", -6f, 77f, 0f, 4f, "Pull lever 3");

        GameObject finalGate = GateRoot(puzzle, "Gate_Final", 0f, 80f, 4.4f, 0.45f, true);
        finalGate.AddComponent<RewindBody>();
        Door finalDoor = finalGate.AddComponent<Door>();
        SetObjArray(finalDoor, "levers", new Object[] { l1, l2, l3 });
        SetBool(finalDoor, "requireAll", true);
        SetFloat(finalDoor, "holdSeconds", 7f);
        SetStr(finalDoor, "openToastTitle", "The final gate opens!");
        SetStr(finalDoor, "openToastBody", "Hurry. It will not stay open long.");
        SetStr(finalDoor, "objectiveWhenOpened", "Go through the doorway.");
        SetStr(finalDoor, "hintWhenOpened", "");

        // ---------------- room flow and ending ----------------
        Transform spawn = MakeSpawn(room, "Spawn_R3", 0f, 49f);
        MakeRoomZone(room, 2, "THE CLOCK TOWER", "Room 3",
            "Cross the chasm, then unlock the final gate.",
            "Everything here is coming apart.",
            new string[]
            {
                "A clock tower inside a house. Every face stopped at the same minute.",
                "The minute the ceiling fell, I'd guess. Maybe that's why it listens to me. It wants to run backward."
            },
            spawn, new Vector3(0, 3f, 66.5f), new Vector3(16f, 10f, 39f));

        // (The ending now lies beyond Room 6.)

        // The three levers must be pulled in time: tell the player how it works.
        // (The text is shown by the room zone hint above; lever bars show remaining time.)
    }
}
