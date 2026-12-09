using UnityEngine;
using ParallaxGame;

// ParallaxSceneBuilder (part 4: Room 2, "The Engine Gallery")
public static partial class ParallaxSceneBuilder
{
    static void Boiler(Transform p, float x, float y, float z, float diameter, float length)
    {
        Transform t = Group(p, "Boiler"); t.localPosition = new Vector3(x, y, z);
        Cyl(t, "Tank", 0, 0, 0, diameter, length, M("copper"), 90, 0, 0);
        for (int i = 0; i < 4; i++)
        {
            float o = -length / 2f + 0.6f + i * ((length - 1.2f) / 3f);
            Cyl(t, "Band", 0, 0, o, diameter * 1.06f, 0.14f, M("iron"), 90, 0, 0, false);
        }
        Sph(t, "DomeA", 0, 0, -length / 2f, diameter, M("copper"));
        Sph(t, "DomeB", 0, 0, length / 2f, diameter, M("copper"));
        Cyl(t, "GaugeRim", 0, diameter * 0.2f, -length / 2f - diameter * 0.45f, 0.7f, 0.12f, M("brass"), 90, 0, 0, false);
        Cyl(t, "GaugeFace", 0, diameter * 0.2f, -length / 2f - diameter * 0.45f - 0.04f, 0.56f, 0.1f, M("glowWarm"), 90, 0, 0, false);
        Cyl(t, "Chimney", 0, diameter * 0.5f + 0.5f, length * 0.2f, 0.4f, 1.0f, M("iron"), 0, 0, 0, false);
    }

    static void CageLamp(Transform p, float x, float y, float z)
    {
        Transform t = Group(p, "CageLamp"); t.localPosition = new Vector3(x, y, z);
        Cyl(t, "Cable", 0, 0.7f, 0, 0.04f, 1.4f, M("black"), 0, 0, 0, false);
        Sph(t, "Bulb", 0, 0, 0, 0.35f, M("glowWarm"));
        Cyl(t, "CageTop", 0, 0.22f, 0, 0.45f, 0.08f, M("iron"), 0, 0, 0, false);
        Lamp(t, "Light", new Vector3(0, -0.2f, 0), new Color(1f, 0.78f, 0.5f), 3.4f, 12f, true);
    }

    static void BuildRoom2()
    {
        Transform room = Group(worldRoot, "Room2_EngineGallery");
        Transform floors = Group(room, "Floors");
        Transform walls = Group(room, "Walls");
        Transform props = Group(room, "Props");
        Transform puzzle = Group(room, "Puzzle");
        Transform lights = Group(room, "Lights");

        // ---------------- floors and walls ----------------
        Box(floors, "Floor_Hall", 0, -0.5f, 28.75f, 16f, 1f, 19.5f, Tiled("floorGrate", 8f, 9.75f));
        Box(floors, "Floor_Corridor", 0, -0.5f, 42.75f, 4.4f, 1f, 8.5f, Tiled("floorGrate", 2.2f, 4.25f));

        Box(walls, "Wall_Left", -8.3f, 1.8f, 33.3f, 0.6f, 5.6f, 28f, Tiled("wallBrick", 10f, 2f));
        Box(walls, "Wall_Right", 8.3f, 1.8f, 33.3f, 0.6f, 5.6f, 28f, Tiled("wallBrick", 10f, 2f));

        // Cross wall in front of the crusher corridor.
        LowWall(walls, "CrossWall_L", -5.1f, 38.5f, 5.8f, 0.6f, 2.3f, 0.6f);
        LowWall(walls, "CrossWall_R", 5.1f, 38.5f, 5.8f, 0.6f, 2.3f, 0.6f);
        Box(walls, "Machine_L", -5.1f, 1.7f, 42.9f, 5.8f, 3.4f, 8.2f, Tiled("metalPanel", 3f, 3f));
        Box(walls, "Machine_R", 5.1f, 1.7f, 42.9f, 5.8f, 3.4f, 8.2f, Tiled("metalPanel", 3f, 3f));

        // Arch at the far end of the corridor.
        Box(walls, "ExitPost_L", -2.55f, 2.1f, 47.3f, 0.6f, 4.2f, 0.7f, M("stone"));
        Box(walls, "ExitPost_R", 2.55f, 2.1f, 47.3f, 0.6f, 4.2f, 0.7f, M("stone"));
        Box(walls, "ExitLintel", 0, 4.5f, 47.3f, 5.7f, 0.6f, 0.9f, M("stoneDark"), false);

        // Alcove (a pen on the west side) with a gate in its east wall.
        LowWall(walls, "Alcove_N", -6.4f, 36.5f, 3.2f, 0.6f, 1.3f, 0.6f);
        LowWall(walls, "Alcove_S", -6.4f, 30.5f, 3.2f, 0.6f, 1.3f, 0.6f);
        Box(walls, "AlcoveLine_A", -4.8f, 0.7f, 30.78f, 0.6f, 1.4f, 1.05f, M("stoneDark"));
        Box(walls, "AlcoveLine_B", -4.8f, 0.7f, 36.22f, 0.6f, 1.4f, 1.05f, M("stoneDark"));

        // ---------------- set dressing ----------------
        Boiler(props, -5.1f, 4.7f, 42.9f, 2.6f, 7.4f);
        Boiler(props, 5.1f, 4.4f, 42.9f, 2.2f, 7.0f);

        Pipe(props, new Vector3(-7.7f, 3.9f, 19.8f), new Vector3(-7.7f, 3.9f, 38.2f), 0.36f, M("copper"));
        Pipe(props, new Vector3(7.7f, 3.9f, 19.8f), new Vector3(7.7f, 3.9f, 38.2f), 0.36f, M("copper"));
        Pipe(props, new Vector3(-7.7f, 3.9f, 26f), new Vector3(-7.7f, 0.4f, 26f), 0.26f, M("iron"));
        Pipe(props, new Vector3(7.7f, 3.9f, 31f), new Vector3(7.7f, 0.4f, 31f), 0.26f, M("iron"));
        Pipe(props, new Vector3(-7.7f, 3.3f, 20.5f), new Vector3(-6.6f, 3.3f, 20.5f), 0.22f, M("ironLight"));
        Steam(props, new Vector3(-7.5f, 3.8f, 30f));
        Steam(props, new Vector3(7.4f, 3.8f, 24.5f));
        Steam(props, new Vector3(-6.5f, 0.2f, 24f));
        Steam(props, new Vector3(6.6f, 0.2f, 35.5f));

        Gear(props, "Gear_L", -5.1f, 2.9f, 38.55f, 2.4f, 90f, 0f, 0f, 22f, M("ironLight"), 12);
        Gear(props, "Gear_R", 5.1f, 2.9f, 38.55f, 1.9f, 90f, 0f, 0f, -29f, M("brass"), 10);
        Gear(props, "Gear_Wall", -8.05f, 3.2f, 24f, 2.8f, 0f, 0f, 90f, 14f, M("rust"), 14);

        // Furnace on the east wall.
        Transform fur = Group(props, "Furnace"); fur.localPosition = new Vector3(7.5f, 0f, 24f);
        Box(fur, "Body", 0, 1.1f, 0, 1.4f, 2.2f, 2.4f, M("ironLight"));
        Box(fur, "Door", -0.72f, 0.8f, 0, 0.08f, 1.1f, 1.5f, M("black"), false);
        Box(fur, "Glow", -0.77f, 0.8f, 0, 0.04f, 0.9f, 1.3f, M("glowFire"), false);
        Cyl(fur, "Flue", 0.1f, 3.2f, 0, 0.5f, 2.2f, M("iron"), 0, 0, 0, false);
        Lamp(fur, "FurnaceLight", new Vector3(-1.5f, 1.0f, 0), new Color(1f, 0.5f, 0.15f), 4.5f, 10f, true);
        Embers(fur, new Vector3(-1.0f, 0.9f, 0), new Vector3(0.2f, 0.2f, 1.2f));

        CageLamp(props, 0f, 4.3f, 24f);
        CageLamp(props, 0f, 4.3f, 32f);
        CageLamp(props, 0f, 4.3f, 37f);

        StaticCrate(props, -7.1f, 0.5f, 21f, 6f);
        StaticCrate(props, -7.1f, 1.5f, 21.1f, -4f);
        StaticCrate(props, -6.0f, 0.5f, 21.3f, 15f, 0.9f);
        Barrel(props, 7.0f, 20.8f);
        Barrel(props, 7.2f, 22.0f, 0.95f);
        Barrel(props, 7.1f, 37f);
        StaticCrate(props, 7.0f, 0.5f, 36.2f, 12f);

        // Warning stripes at the corridor gate.
        for (int i = 0; i < 8; i++)
        {
            float sx = -3.5f + i * 1.0f;
            BoxR(props, "Stripe", sx, 0.012f, 37.2f, 0.45f, 0.01f, 1.0f, M(i % 2 == 0 ? "hazard" : "black"), 0, 35, 0, false);
        }
        Box(props, "HazardSign", 0, 3.2f, 38.2f, 2.6f, 0.5f, 0.06f, M("hazard"), false);
        Box(props, "HazardSignInner", 0, 3.2f, 38.17f, 2.4f, 0.3f, 0.04f, M("black"), false);

        Lamp(lights, "GateRed", new Vector3(0, 2.6f, 37f), new Color(1f, 0.3f, 0.2f), 2.6f, 8f);
        Lamp(lights, "CorridorLight1", new Vector3(0, 3.0f, 42f), new Color(1f, 0.6f, 0.3f), 3f, 8f, true);
        Lamp(lights, "CorridorLight2", new Vector3(0, 3.0f, 46f), new Color(1f, 0.6f, 0.3f), 3f, 8f, true);
        Dust(room, new Vector3(0, 2.5f, 30f), new Vector3(14f, 4f, 16f));

        // ---------------- PUZZLE: two plates, two crates, a timed gate ----------------
        Crate(puzzle, "Crate_A", new Vector3(1.0f, 0.5f, 23.8f), -3f);
        Crate(puzzle, "Crate_B", new Vector3(-1.8f, 0.5f, 33.5f), -3f);

        // Cables (plate 1 -> gate, plate 2 -> gate).
        GameObject c1a = Box(puzzle, "Cable1A", 5.6f, 0.02f, 33.8f, 0.14f, 0.04f, 7.2f, M("cableOff"), false);
        GameObject c1b = Box(puzzle, "Cable1B", 2.8f, 0.02f, 37.4f, 5.6f, 0.04f, 0.14f, M("cableOff"), false);
        GameObject c1c = Box(puzzle, "Cable1C", 0f, 0.02f, 37.95f, 0.14f, 0.04f, 1.0f, M("cableOff"), false);
        GameObject c2a = Box(puzzle, "Cable2A", -3.8f, 0.02f, 33.5f, 5.6f, 0.04f, 0.14f, M("cableOff"), false);
        GameObject c2b = Box(puzzle, "Cable2B", -1.0f, 0.02f, 35.45f, 0.14f, 0.04f, 3.9f, M("cableOff"), false);
        GameObject c2c = Box(puzzle, "Cable2C", -0.5f, 0.02f, 37.4f, 1.0f, 0.04f, 0.14f, M("cableOff"), false);

        PressurePlate plate1 = PlateRoot(puzzle, "Plate_P1", 5.6f, 29.2f,
            new Renderer[] { c1a.GetComponent<Renderer>(), c1b.GetComponent<Renderer>(), c1c.GetComponent<Renderer>() });
        PressurePlate plate2 = PlateRoot(puzzle, "Plate_P2", -6.6f, 33.5f,
            new Renderer[] { c2a.GetComponent<Renderer>(), c2b.GetComponent<Renderer>(), c2c.GetComponent<Renderer>() });

        // Timed lever + the alcove gate it controls.
        Lever lever = LeverRoot(puzzle, "Lever_Alcove", 6.2f, 22.4f, 0f, 8f, "Pull the lever");
        GameObject alcoveGate = GateRoot(puzzle, "Gate_Alcove", -4.8f, 33.5f, 4.4f, 0.45f, false);
        alcoveGate.AddComponent<RewindBody>();
        Door alcoveDoor = alcoveGate.AddComponent<Door>();
        SetObjArray(alcoveDoor, "levers", new Object[] { lever });
        SetFloat(alcoveDoor, "speed", 4.5f);

        // The gate to the crusher corridor needs BOTH plates held.
        GameObject corridorGate = GateRoot(puzzle, "Gate_Corridor", 0f, 38.5f, 4.4f, 0.45f, true);
        corridorGate.AddComponent<RewindBody>();
        Door corridorDoor = corridorGate.AddComponent<Door>();
        SetObjArray(corridorDoor, "plates", new Object[] { plate1, plate2 });
        SetBool(corridorDoor, "requireAll", true);
        SetStr(corridorDoor, "openToastTitle", "Gate unlocked");
        SetStr(corridorDoor, "openToastBody", "Both plates are held down.");
        SetStr(corridorDoor, "objectiveWhenOpened", "Cross the crusher corridor.");
        SetStr(corridorDoor, "hintWhenOpened", "Time rewinds for the stompers, not for you. Use that.");

        // ---------------- crushers ----------------
        float[] stompZ = { 40.8f, 43.4f, 46.0f };
        float[] stompOffset = { 0f, 1.0f, 2.0f };
        for (int i = 0; i < 3; i++)
        {
            GameObject st = Root(puzzle, "Stomper_" + (i + 1), new Vector3(0f, 3.4f, stompZ[i]), new Vector3(4.2f, 0.9f, 1.2f));
            Box(st.transform, "Slab", 0, 0, 0, 4.2f, 0.9f, 1.2f, M("metalPanel"), false);
            Box(st.transform, "GlowEdgeA", 0, -0.46f, -0.5f, 4.0f, 0.06f, 0.08f, M("glowRed"), false);
            Box(st.transform, "GlowEdgeB", 0, -0.46f, 0.5f, 4.0f, 0.06f, 0.08f, M("glowRed"), false);
            Cyl(st.transform, "Piston", 0, 2.4f, 0, 0.6f, 3.6f, M("ironLight"), 0, 0, 0, false);
            Cyl(st.transform, "PistonCollar", 0, 0.8f, 0, 0.9f, 0.3f, M("iron"), 0, 0, 0, false);
            st.AddComponent<RewindBody>();
            Crusher cr = st.AddComponent<Crusher>();
            SetFloat(cr, "period", 3f);
            SetFloat(cr, "startOffset", stompOffset[i]);
            SetFloat(cr, "upY", 3.4f);
            SetFloat(cr, "downY", 0.45f);

            // Warning stripes on the floor under each stomper.
            for (int s = 0; s < 6; s++)
            {
                float sx = -1.9f + s * 0.76f;
                BoxR(props, "StompStripe", sx, 0.012f, stompZ[i], 0.38f, 0.01f, 1.5f, M(s % 2 == 0 ? "hazard" : "black"), 0, 30, 0, false);
            }
        }

        // ---------------- room flow ----------------
        Transform spawn = MakeSpawn(room, "Spawn_R2", 0f, 21.5f);
        MakeRoomZone(room, 1, "THE ENGINE GALLERY", "Room 2",
            "Open the gate to the crusher corridor.",
            "Hold down both plates. Crates are heavy: push them. Stuck? Hold R to rewind, or press Backspace to restart the room.",
            new string[]
            {
                "The pipes are still warm. Something in here is still running.",
                "If I can lift a beam, maybe I can take back a machine's mistake."
            },
            spawn, new Vector3(0, 3f, 33f), new Vector3(16f, 10f, 28f));
    }
}
