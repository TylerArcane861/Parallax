using UnityEditor;
using UnityEngine;
using ParallaxGame;

// ParallaxSceneBuilder (part 3: shared puzzle pieces + Room 1, "The Study")
public static partial class ParallaxSceneBuilder
{
    // ---------------------------------------------------------------------
    // Shared puzzle pieces
    // ---------------------------------------------------------------------

    // An empty object with a box collider (so visuals can be added as children).
    static GameObject Root(Transform p, string n, Vector3 pos, Vector3 colliderSize)
    {
        GameObject g = new GameObject(n);
        g.transform.SetParent(p, false);
        g.transform.position = pos;
        BoxCollider bc = g.AddComponent<BoxCollider>();
        bc.size = colliderSize;
        return g;
    }

    // A sliding gate: collider on the root, slab + bars as children.
    static GameObject GateRoot(Transform p, string n, float x, float z, float width, float depth, bool alongX)
    {
        Vector3 size = alongX ? new Vector3(width, 1.4f, depth) : new Vector3(depth, 1.4f, width);
        GameObject g = Root(p, n, new Vector3(x, 0.7f, z), size);
        Box(g.transform, "Slab", 0, 0, 0, size.x, size.y, size.z, M("metalPanel"), false);

        int bars = Mathf.Max(3, Mathf.RoundToInt(width / 0.55f));
        for (int i = 0; i < bars; i++)
        {
            float o = -width / 2f + 0.3f + i * ((width - 0.6f) / (bars - 1));
            Vector3 lp = alongX ? new Vector3(o, 0.45f, 0f) : new Vector3(0f, 0.45f, o);
            Cyl(g.transform, "Bar", lp.x, lp.y, lp.z, 0.12f, 1.8f, M("ironLight"), 0, 0, 0, false);
        }
        // Glowing warning strip on the front.
        Vector3 sp = alongX ? new Vector3(0f, 0.2f, -depth / 2f - 0.01f) : new Vector3(-depth / 2f - 0.01f, 0.2f, 0f);
        Vector3 ss = alongX ? new Vector3(width * 0.9f, 0.08f, 0.02f) : new Vector3(0.02f, 0.08f, width * 0.9f);
        Box(g.transform, "Strip", sp.x, sp.y, sp.z, ss.x, ss.y, ss.z, M("glowRedDim"), false);
        return g;
    }

    // A pressure plate on the floor. Returns the PressurePlate component.
    static PressurePlate PlateRoot(Transform p, string n, float x, float z, Renderer[] cables)
    {
        GameObject root = new GameObject(n);
        root.transform.SetParent(p, false);
        root.transform.position = new Vector3(x, 0f, z);

        // The plate is FLUSH with the floor (no raised edge), so crates slide straight onto it.
        Box(root.transform, "Base", 0, -0.046f, 0, 1.9f, 0.1f, 1.9f, M("stoneDark"), false);
        GameObject top = Box(root.transform, "Top", 0, -0.044f, 0, 1.5f, 0.1f, 1.5f, M("brass"), false);
        GameObject light = Box(top.transform, "Light", 0, 0.53f, 0, 0.55f, 0.15f, 0.55f, M("glowRedDim"), false);
        // Corner studs.
        for (int i = 0; i < 4; i++)
        {
            float sx = (i % 2 == 0 ? -1 : 1) * 0.86f, sz = (i < 2 ? -1 : 1) * 0.86f;
            Cyl(root.transform, "Stud", sx, -0.042f, sz, 0.14f, 0.1f, M("iron"), 0, 0, 0, false);
        }

        PressurePlate plate = root.AddComponent<PressurePlate>();
        SetVec3(plate, "halfExtents", new Vector3(0.85f, 0.25f, 0.85f));
        SetFloat(plate, "sinkDepth", 0.03f);
        SetObj(plate, "plateTop", top.transform);
        SetObj(plate, "indicator", light.GetComponent<Renderer>());
        SetObj(plate, "onMaterial", M("glowGreen"));
        SetObj(plate, "offMaterial", M("glowRedDim"));
        if (cables != null)
        {
            SetObjArray(plate, "cables", cables);
            SetObj(plate, "cableOn", M("cableOn"));
            SetObj(plate, "cableOff", M("cableOff"));
        }
        return plate;
    }

    // A lever on a stone pedestal. latch = 0 for a toggle, or seconds for a timed lever.
    static Lever LeverRoot(Transform p, string n, float x, float z, float yaw, float latch, string prompt)
    {
        GameObject root = new GameObject(n);
        root.transform.SetParent(p, false);
        root.transform.position = new Vector3(x, 0f, z);
        root.transform.eulerAngles = new Vector3(0f, yaw, 0f);

        Box(root.transform, "Pedestal", 0, 0.5f, 0, 0.9f, 1.0f, 0.9f, M("stoneDark"));
        Box(root.transform, "Cap", 0, 1.03f, 0, 1.05f, 0.08f, 1.05f, M("iron"));
        GameObject indicator = Box(root.transform, "Indicator", 0, 0.7f, -0.46f, 0.5f, 0.14f, 0.04f, M("glowRed"), false);

        GameObject pivot = new GameObject("Handle");
        pivot.transform.SetParent(root.transform, false);
        pivot.transform.localPosition = new Vector3(0f, 1.1f, 0f);
        Cyl(pivot.transform, "Rod", 0, 0.45f, 0, 0.09f, 0.9f, M("brass"), 0, 0, 0, false);
        Sph(pivot.transform, "Knob", 0, 0.92f, 0, 0.24f, M("leather"));

        // Time bar for timed levers: a frame with a glowing bar that shrinks.
        GameObject bar = null;
        if (latch > 0f)
        {
            Box(root.transform, "BarFrame", 0.8f, 0.75f, 0.12f, 0.24f, 1.3f, 0.06f, M("iron"), false);
            bar = Box(root.transform, "TimerBar", 0.8f, 0.75f, 0f, 0.12f, 1.2f, 0.1f, M("glowCyan"), false);
        }

        Lever lever = root.AddComponent<Lever>();
        SetFloat(lever, "latchSeconds", latch);
        SetStr(lever, "prompt", prompt);
        SetObj(lever, "handle", pivot.transform);
        if (bar != null) SetObj(lever, "timerBar", bar.transform);
        SetObj(lever, "indicator", indicator.GetComponent<Renderer>());
        SetObj(lever, "onMaterial", M("glowGreen"));
        SetObj(lever, "offMaterial", M("glowRed"));
        root.AddComponent<RewindBody>();
        return lever;
    }

    static GameObject KillBox(Transform p, string n, Vector3 center, Vector3 size, string message)
    {
        GameObject g = new GameObject(n);
        g.transform.SetParent(p, false);
        g.transform.position = center;
        KillZone k = g.AddComponent<KillZone>();
        SetVec3(k, "size", size);
        SetStr(k, "message", message);
        return g;
    }

    // Wall segment helper: low wall with a wooden cap.
    static void LowWall(Transform p, string n, float x, float z, float sx, float sz, float tx, float tz)
    {
        Box(p, n, x, 0.7f, z, sx, 1.4f, sz, Tiled("wallPlaster", tx, tz));
        Box(p, n + "_Cap", x, 1.46f, z, sx + 0.1f, 0.12f, sz + 0.1f, M("trim"), false);
    }

    // =====================================================================
    // ROOM 1: THE STUDY    (z from -6 to 19)
    // =====================================================================
    static void BuildRoom1()
    {
        Transform room = Group(worldRoot, "Room1_Study");
        Transform floors = Group(room, "Floors");
        Transform walls = Group(room, "Walls");
        Transform props = Group(room, "Props");
        Transform puzzle = Group(room, "Puzzle");
        Transform lights = Group(room, "Lights");

        // ---------------- floors (slabs 4 m deep so the pit has real walls) --------------
        Box(floors, "Floor_Main", 0, -2f, 3f, 16f, 4f, 18f, Tiled("floorWood", 8f, 9f));
        Box(floors, "Ledge", 3.25f, -2f, 14.5f, 1.8f, 4f, 5f, Tiled("floorWood", 1f, 2.5f));
        Box(floors, "Floor_Far", 0, -2f, 18f, 16f, 4f, 2f, Tiled("floorWood", 8f, 1f));
        Box(floors, "PitFloor", 0, -4.5f, 14.5f, 16f, 1f, 5f, M("stoneDark"));

        // ---------------- walls ----------------
        Box(walls, "Wall_Left", -8.3f, 0.05f, 6.5f, 0.6f, 9.1f, 25.6f, Tiled("wallPlaster", 10f, 3.6f));
        Box(walls, "Wall_Right", 8.3f, 0.05f, 6.5f, 0.6f, 9.1f, 25.6f, Tiled("wallPlaster", 10f, 3.6f));
        LowWall(walls, "Wall_Back", 0, -6.3f, 17.2f, 0.6f, 7f, 0.6f);

        // Cross wall with the doorway that the beam will block.
        LowWall(walls, "CrossWall_L", -5.15f, 9f, 5.7f, 0.6f, 2.3f, 0.6f);
        LowWall(walls, "CrossWall_R", 5.15f, 9f, 5.7f, 0.6f, 2.3f, 0.6f);
        Box(walls, "Post_L", -2.3f, 1.9f, 9f, 0.6f, 3.8f, 0.6f, M("stone"));
        Box(walls, "Post_R", 2.3f, 1.9f, 9f, 0.6f, 3.8f, 0.6f, M("stone"));
        Box(props, "Bracket_L", -1.9f, 2.95f, 9f, 0.3f, 0.12f, 0.5f, M("iron"), false);
        Box(props, "Bracket_R", 1.9f, 2.95f, 9f, 0.3f, 0.12f, 0.5f, M("iron"), false);

        // Exit wall + arch.
        LowWall(walls, "ExitWall_L", -5.1f, 19.3f, 5.8f, 0.6f, 2.3f, 0.6f);
        LowWall(walls, "ExitWall_R", 5.1f, 19.3f, 5.8f, 0.6f, 2.3f, 0.6f);
        Box(walls, "ExitPost_L", -2.3f, 1.9f, 19.3f, 0.6f, 3.8f, 0.6f, M("stone"));
        Box(walls, "ExitPost_R", 2.3f, 1.9f, 19.3f, 0.6f, 3.8f, 0.6f, M("stone"));
        Box(walls, "ExitLintel", 0, 4.2f, 19.3f, 5.6f, 0.55f, 0.8f, M("stoneDark"), false);

        // ---------------- start area: the aftermath of the collapse ----------------
        Box(props, "Rug", 0, 0.03f, 2.5f, 5.5f, 0.06f, 7.5f, M("rug"), false);

        // Fallen ceiling rubble where the player woke up.
        float[,] rubble = { { -3.0f, -4.2f, 0.9f }, { -2.2f, -3.6f, 0.6f }, { -3.8f, -3.5f, 0.7f }, { -1.6f, -4.6f, 0.5f },
                            { -4.4f, -4.6f, 0.8f }, { -2.7f, -5.2f, 0.7f }, { -3.4f, -2.9f, 0.45f } };
        for (int i = 0; i < rubble.GetLength(0); i++)
        {
            float s = rubble[i, 2];
            BoxR(props, "Rubble", rubble[i, 0], s * 0.35f, rubble[i, 1], s, s * 0.7f, s * 0.9f, M("stone"), Hash(i, 1f) * 40f, Hash(i, 2f) * 180f, Hash(i, 3f) * 30f);
        }
        BoxR(props, "FallenBeam", -2.0f, 0.3f, -5.0f, 3.2f, 0.5f, 0.5f, M("woodDark"), 0, 28, 6);
        BoxR(props, "FallenBeam2", -4.6f, 0.35f, -3.4f, 2.6f, 0.45f, 0.45f, M("woodDark"), 0, -35, 10);

        Desk(props, -5.5f, 1.0f, 90f);
        Chair(props, -4.1f, 1.0f, -90f);
        NoteObject(props, "DeskNote", -3.6f, 2.6f, "Read the page", new string[]
        {
            "A page of lecture notes in hurried handwriting: \"If an event can be undone, was it ever truly final?\"",
            "Signed with a single letter: H."
        });

        // Fireplace on the left wall.
        Transform fp = Group(props, "Fireplace"); fp.localPosition = new Vector3(-7.65f, 0f, 6.5f);
        Box(fp, "Surround", 0, 1.5f, 0, 0.9f, 3.0f, 3.4f, M("stoneDark"));
        Box(fp, "Opening", 0.3f, 0.7f, 0, 0.4f, 1.4f, 2.0f, M("black"), false);
        Box(fp, "Embers", 0.38f, 0.28f, 0, 0.2f, 0.4f, 1.6f, M("glowFire"), false);
        Box(fp, "Mantle", 0.2f, 1.55f, 0, 1.2f, 0.14f, 3.7f, M("trim"));
        Candle(fp, 0.2f, 1.62f, -1.2f, 1.2f);
        Candle(fp, 0.2f, 1.62f, 1.2f, 1.2f);
        Lamp(fp, "FireLight", new Vector3(1.2f, 1.0f, 0), new Color(1f, 0.55f, 0.2f), 4f, 10f, true);
        Embers(fp, new Vector3(0.5f, 0.5f, 0), new Vector3(0.1f, 0.1f, 1.4f));

        Armchair(props, -4.6f, 6.6f, -90f);
        Box(props, "SideTable", -4.6f, 0.45f, 8.0f, 0.7f, 0.9f, 0.7f, M("trim"));
        Candle(props, -4.6f, 0.9f, 8.0f, 1.4f);

        // Bookshelves.
        float[] rightZ = { -4.0f, -0.5f, 3.0f, 6.5f };
        foreach (float z in rightZ) Bookshelf(props, 7.55f, z, -90f);
        Bookshelf(props, -7.55f, -4.0f, 90f);
        Bookshelf(props, -7.55f, -0.5f, 90f);

        // Moonlit window on the left wall.
        Box(props, "WindowFrame", -8.0f, 2.3f, 3.5f, 0.12f, 2.2f, 1.4f, M("trim"), false);
        Box(props, "WindowGlass", -7.97f, 2.3f, 3.5f, 0.06f, 2.0f, 1.2f, M("glowMoon"), false);
        Box(props, "WindowBar", -7.94f, 2.3f, 3.5f, 0.05f, 2.0f, 0.06f, M("trim"), false);
        Box(props, "WindowBarH", -7.94f, 2.3f, 3.5f, 0.05f, 0.06f, 1.2f, M("trim"), false);
        Lamp(lights, "MoonLight", new Vector3(-6.2f, 2.5f, 3.5f), new Color(0.55f, 0.7f, 1f), 3.2f, 9f);

        Chandelier(props, 0f, 4.2f, 2.5f, 1.0f);
        Lamp(lights, "StartFill", new Vector3(0, 2.5f, -3f), new Color(1f, 0.8f, 0.6f), 1.6f, 9f);

        // ---------------- area 1B: the pit and the ledge ----------------
        StaticCrate(props, -6.5f, 0.5f, 10.6f, 8f);
        StaticCrate(props, -6.4f, 1.5f, 10.7f, -6f);
        StaticCrate(props, -5.3f, 0.5f, 10.9f, 20f, 0.9f);
        Barrel(props, -7.2f, 11.3f);
        Barrel(props, -7.0f, 9.9f, 0.95f);
        Brazier(props, -3.2f, 11.0f);
        Brazier(props, 6.6f, 11.0f);

        Pillar(props, -6f, 18f, 3.6f, 0.9f, true);
        Pillar(props, 6.2f, 18f, 3.6f, 0.9f, false);
        Barrel(props, -7.1f, 17.6f);
        StaticCrate(props, 7.0f, 0.5f, 17.5f, 15f);

        // Posts and rope along the pit edge on the near side.
        for (int i = 0; i < 6; i++)
        {
            float px = -7f + i * 1.8f;
            if (px > 1.9f) break;
            Box(props, "RopePost", px, 0.45f, 11.8f, 0.1f, 0.9f, 0.1f, M("trim"), false);
            if (i > 0) Box(props, "Rope", px - 0.9f, 0.8f, 11.8f, 1.8f, 0.03f, 0.03f, M("leather"), false);
        }

        Lamp(lights, "PitGlow", new Vector3(0, -2.5f, 14.5f), new Color(1f, 0.3f, 0.15f), 5f, 9f, true);
        Lamp(lights, "FarLamp", new Vector3(0, 3.4f, 16f), new Color(1f, 0.8f, 0.55f), 3.2f, 11f);
        Dust(room, new Vector3(0, 2.5f, 2f), new Vector3(15f, 4f, 14f));
        Dust(room, new Vector3(-3f, 1.5f, -4f), new Vector3(4f, 2f, 3f));
        Mist(room, new Vector3(0, -3.5f, 14.5f), new Vector3(14f, 0.5f, 4f));

        // ---------------- PUZZLE 1: the collapsing lintel beam ----------------
        GameObject beam = Root(puzzle, "CollapseBeam", new Vector3(0, 3.4f, 9f), new Vector3(3.8f, 0.6f, 0.6f));
        Box(beam.transform, "Timber", 0, 0, 0, 3.8f, 0.6f, 0.6f, M("woodDark"), false);
        Box(beam.transform, "StrapA", -1.3f, 0, 0, 0.14f, 0.66f, 0.66f, M("iron"), false);
        Box(beam.transform, "StrapB", 1.3f, 0, 0, 0.14f, 0.66f, 0.66f, M("iron"), false);
        Box(beam.transform, "Carving", 0, 0, -0.31f, 2.4f, 0.12f, 0.02f, M("brass"), false);
        Rigidbody beamBody = beam.AddComponent<Rigidbody>();
        beamBody.mass = 30f; beamBody.linearDamping = 0.1f; beamBody.angularDamping = 0.3f;
        beamBody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        beamBody.constraints = RigidbodyConstraints.FreezeRotation;   // lands flat across the doorway, never on its end
        RewindBody beamRewind = beam.AddComponent<RewindBody>();
        SetFloat(beamRewind, "historySeconds", 25f);   // long memory: the beam can still be lifted after a long dialogue
        CollapsingPlank beamPlank = beam.AddComponent<CollapsingPlank>();
        SetFloat(beamPlank, "tumble", 0f);

        GameObject beamTrap = new GameObject("BeamTrap");
        beamTrap.transform.SetParent(puzzle, false);
        beamTrap.transform.position = new Vector3(0, 1.5f, 3.0f);   // far enough back that the beam lands AHEAD of a running player
        RewindBody trapRewind = beamTrap.AddComponent<RewindBody>();
        SetFloat(trapRewind, "historySeconds", 25f);
        CollapseTrap trap = beamTrap.AddComponent<CollapseTrap>();
        SetStr(trap, "trapId", "R1Beam");
        SetObjArray(trap, "parts", new Object[] { beamPlank });
        SetFloatArray(trap, "delays", new float[] { 0f });
        SetVec3(trap, "zoneSize", new Vector3(6f, 3f, 1.6f));

        // ---------------- PUZZLE 2: crate, ledge, plate, gate ----------------
        GameObject crate = Crate(puzzle, "Crate_R1", new Vector3(3.25f, 0.5f, 11.3f), -3f);
        SetFloat(crate.GetComponent<RewindBody>(), "respawnDelay", 14f);

        // Cables from plate to gate.
        GameObject cableA = Box(puzzle, "CableA", 1.6f, 0.02f, 18.2f, 3.3f, 0.04f, 0.14f, M("cableOff"), false);
        GameObject cableB = Box(puzzle, "CableB", 0f, 0.02f, 18.75f, 0.14f, 0.04f, 1.2f, M("cableOff"), false);
        PressurePlate plate1 = PlateRoot(puzzle, "Plate_R1", 3.25f, 18.2f,
            new Renderer[] { cableA.GetComponent<Renderer>(), cableB.GetComponent<Renderer>() });

        GameObject gate = GateRoot(puzzle, "Gate_R1", 0f, 19.3f, 4f, 0.45f, true);
        gate.AddComponent<RewindBody>();
        Door door = gate.AddComponent<Door>();
        SetObjArray(door, "plates", new Object[] { plate1 });
        SetBool(door, "requireAll", true);
        SetStr(door, "openToastTitle", "The gate is open");
        SetStr(door, "openToastBody", "The crate's weight holds the plate down.");
        SetStr(door, "objectiveWhenOpened", "Go through the gate.");
        SetStr(door, "hintWhenOpened", "Keep the crate on the plate, or the gate closes.");
        Lamp(lights, "GateLight", new Vector3(0, 2.6f, 18.4f), new Color(0.4f, 0.8f, 1f), 2.4f, 8f);

        // Falling into the pit sends the player back to the room's checkpoint.
        KillBox(puzzle, "KillZone_Pit", new Vector3(0, -2.5f, 14.5f), new Vector3(16f, 3f, 5f), "You fell into the pit!");

        // Checkpoint + zone.
        Transform spawn = MakeSpawn(room, "Spawn_R1", 0f, -2f);
        MakeRoomZone(room, 0, "THE STUDY", "Room 1",
            "Find a way out of the study.",
            "Move with WASD / Left Stick. Press E (X on controller) near objects.",
            new string[0], spawn, new Vector3(0, 3f, 6.5f), new Vector3(16f, 10f, 26f), false, true);
    }
}
