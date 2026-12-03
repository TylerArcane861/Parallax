using UnityEngine;
using ParallaxGame;

// ParallaxSceneBuilder (part 10: Level 4 - Room 7 "The Lecture Hall", Room 8 "The Professor's Office")
public static partial class ParallaxSceneBuilder
{
    // =====================================================================
    // ROOM 7: THE LECTURE HALL   (z from -6 to 36)
    // A cart carries you along a track under four stompers. The stompers are rewindable
    // and the cart is not: ride it while holding R to hold the stompers back.
    // =====================================================================
    static void BuildRoom7()
    {
        Transform room = Group(worldRoot, "Room7_LectureHall");
        Transform floors = Group(room, "Floors");
        Transform walls = Group(room, "Walls");
        Transform props = Group(room, "Props");
        Transform puzzle = Group(room, "Puzzle");
        Transform lights = Group(room, "Lights");

        // ---------------- floors ----------------
        Box(floors, "Floor_Hall", 0, -2f, 1f, 16f, 4f, 14f, Tiled("floorWood", 8f, 7f));           // z -6 .. 8
        Box(floors, "TrackBed", 0, -4.5f, 18f, 5f, 1f, 20f, M("void"));                           // z 8 .. 28 (a drop)
        Box(floors, "Floor_Far", 0, -2f, 32f, 16f, 4f, 8f, Tiled("floorWood", 8f, 4f));           // z 28 .. 36
        Box(props, "TrackRail_L", -1.6f, -3.9f, 18f, 0.12f, 0.1f, 20f, M("ironLight"), false);
        Box(props, "TrackRail_R", 1.6f, -3.9f, 18f, 0.12f, 0.1f, 20f, M("ironLight"), false);
        for (int i = 0; i < 10; i++)
        {
            Box(props, "TrackTie", 0, -3.95f, 9f + i * 2f, 3.6f, 0.06f, 0.25f, M("woodDark"), false);
        }

        // ---------------- walls ----------------
        Box(walls, "Wall_Left", -8.3f, 2.3f, 15f, 0.6f, 4.6f, 43f, Tiled("wallPlaster", 12f, 2f));
        Box(walls, "Wall_Right", 8.3f, 2.3f, 15f, 0.6f, 4.6f, 43f, Tiled("wallPlaster", 12f, 2f));
        LowWall(walls, "Wall_Back", 0f, -6.3f, 17.2f, 0.6f, 7f, 0.6f);

        // The track runs through a tunnel of dark panelling.
        Box(walls, "TrackBlock_L", -5.1f, 1.7f, 18f, 5.8f, 3.4f, 20f, Tiled("wallBrick", 3f, 3f));
        Box(walls, "TrackBlock_R", 5.1f, 1.7f, 18f, 5.8f, 3.4f, 20f, Tiled("wallBrick", 3f, 3f));
        for (int i = 0; i < 5; i++)
        {
            float tz = 10f + i * 4f;
            Box(props, "TunnelLight", -2.18f, 2.5f, tz, 0.05f, 0.35f, 0.9f, M("glowWarm"), false);
            Box(props, "TunnelLight", 2.18f, 2.5f, tz, 0.05f, 0.35f, 0.9f, M("glowWarm"), false);
        }

        // Wall and doorway at the far end.
        LowWall(walls, "FarWall_L", -5.1f, 36f, 5.8f, 0.6f, 2.3f, 0.6f);
        LowWall(walls, "FarWall_R", 5.1f, 36f, 5.8f, 0.6f, 2.3f, 0.6f);
        Box(walls, "FarPost_L", -2.3f, 1.9f, 36f, 0.6f, 3.8f, 0.6f, M("stone"));
        Box(walls, "FarPost_R", 2.3f, 1.9f, 36f, 0.6f, 3.8f, 0.6f, M("stone"));

        // ---------------- set dressing: the lecture hall ----------------
        for (int row = 0; row < 3; row++)
        {
            float bz = -1.2f + row * 2.6f;
            foreach (float side in new float[] { -1f, 1f })
            {
                float bx = side * 5.0f;
                Box(props, "BenchSeat", bx, 0.45f, bz, 5f, 0.12f, 0.7f, M("woodLight"));
                Box(props, "DeskTop", bx, 0.85f, bz + 0.75f, 5f, 0.1f, 0.5f, M("woodDark"));
                Box(props, "DeskEnd", bx - 2.4f, 0.45f, bz + 0.75f, 0.1f, 0.9f, 0.5f, M("trim"), false);
                Box(props, "DeskEnd", bx + 2.4f, 0.45f, bz + 0.75f, 0.1f, 0.9f, 0.5f, M("trim"), false);
            }
        }

        // A chalkboard on the left wall, with a diagram: a circle with an arrow running backward.
        Box(props, "Chalkboard", -7.95f, 2.2f, 2f, 0.1f, 2.6f, 7f, M("black"), false);
        Box(props, "ChalkboardFrame", -7.9f, 2.2f, 2f, 0.06f, 2.8f, 7.2f, M("trim"), false);
        for (int i = 0; i < 16; i++)
        {
            float a = i / 16f * Mathf.PI * 2f;
            Box(props, "ChalkRing", -7.88f, 2.3f + Mathf.Cos(a) * 0.8f, 2f + Mathf.Sin(a) * 0.8f, 0.02f, 0.12f, 0.12f, M("candle"), false);
        }
        BoxR(props, "ChalkArrow", -7.88f, 2.3f, 2f, 0.02f, 0.06f, 1.4f, M("candle"), 0, 0, 0, false);
        BoxR(props, "ChalkArrowHead", -7.88f, 2.3f, 2.75f, 0.02f, 0.06f, 0.4f, M("candle"), 35, 0, 0, false);
        BoxR(props, "ChalkArrowHead", -7.88f, 2.3f, 2.75f, 0.02f, 0.06f, 0.4f, M("candle"), -35, 0, 0, false);
        Box(props, "ChalkTray", -7.8f, 1.0f, 2f, 0.2f, 0.06f, 7f, M("trim"), false);

        Box(props, "TeachersDesk", 0f, 0.45f, 6.2f, 3f, 0.9f, 1.1f, M("woodDark"));
        Sph(props, "Globe", 0.8f, 1.15f, 6.2f, 0.45f, M("brass"));
        CageLamp(props, 0f, 4.3f, 2f);
        CageLamp(props, 0f, 4.3f, 14f);
        CageLamp(props, 0f, 4.3f, 24f);
        MiniClock(props, 7.9f, 3.6f, 3f, 0.9f, 90f);
        Bookshelf(props, 7.55f, 30f, -90f);
        Bookshelf(props, -7.55f, 30f, 90f);
        Lamp(lights, "FarHallLamp", new Vector3(0, 3.2f, 32f), new Color(1f, 0.78f, 0.5f), 3.2f, 11f);
        Dust(room, new Vector3(0, 2.5f, 15f), new Vector3(14f, 4f, 40f));

        // ---------------- PUZZLE ----------------
        // The cart. It has no RewindBody: time reversal does not move it.
        GameObject cart = Root(puzzle, "Cart", new Vector3(0f, -0.15f, 9.6f), new Vector3(4.2f, 0.3f, 3.2f));
        // The cart is ANCHORED IN TIME: steel instead of wood, pale ice-white glowing trim and a
        // floating padlock. Nothing else in the game looks like this, so it reads as "rewinding
        // does not work on me" (see TimeAnchor).
        Box(cart.transform, "Deck", 0, 0, 0, 4.2f, 0.3f, 3.2f, M("metalPanel"), false);
        Box(cart.transform, "Frame", 0, -0.2f, 0, 4.0f, 0.2f, 3.0f, M("iron"), false);
        Box(cart.transform, "AnchorTrim_Front", 0, 0.17f, 1.5f, 4.0f, 0.05f, 0.12f, M("glowAnchor"), false);
        Box(cart.transform, "AnchorTrim_Back", 0, 0.17f, -1.5f, 4.0f, 0.05f, 0.12f, M("glowAnchor"), false);
        Box(cart.transform, "AnchorTrim_Left", -1.95f, 0.17f, 0, 0.12f, 0.05f, 2.9f, M("glowAnchor"), false);
        Box(cart.transform, "AnchorTrim_Right", 1.95f, 0.17f, 0, 0.12f, 0.05f, 2.9f, M("glowAnchor"), false);
        Box(cart.transform, "AnchorStripe", 0, 0.17f, 0, 0.08f, 0.05f, 2.4f, M("glowAnchor"), false);
        for (int s = -1; s <= 1; s += 2)
        {
            Cyl(cart.transform, "Post", s * 1.9f, 0.9f, -1.4f, 0.1f, 1.4f, M("iron"), 0, 0, 0, false);
            Sph(cart.transform, "Bulb", s * 1.9f, 1.65f, -1.4f, 0.26f, M("glowAnchor"));
        }

        // A floating padlock above the cart.
        Cyl(cart.transform, "LockPost", 0, 0.8f, -1.45f, 0.05f, 1.3f, M("iron"), 0, 0, 0, false);
        Box(cart.transform, "Padlock_Body", 0, 1.75f, -1.45f, 0.6f, 0.46f, 0.16f, M("glowAnchor"), false);
        Box(cart.transform, "Padlock_ShackleL", -0.18f, 2.1f, -1.45f, 0.08f, 0.34f, 0.12f, M("glowAnchor"), false);
        Box(cart.transform, "Padlock_ShackleR", 0.18f, 2.1f, -1.45f, 0.08f, 0.34f, 0.12f, M("glowAnchor"), false);
        Box(cart.transform, "Padlock_ShackleTop", 0, 2.29f, -1.45f, 0.44f, 0.08f, 0.12f, M("glowAnchor"), false);
        Box(cart.transform, "Padlock_Keyhole", 0, 1.75f, -1.55f, 0.08f, 0.2f, 0.04f, M("black"), false);
        Lamp(cart.transform, "AnchorLight", new Vector3(0, 2f, -1.4f), new Color(0.7f, 0.88f, 1f), 2.6f, 7f);
        cart.AddComponent<TimeAnchor>();

        Rigidbody cartBody = cart.AddComponent<Rigidbody>();
        cartBody.mass = 400f;
        cartBody.isKinematic = true;
        cartBody.interpolation = RigidbodyInterpolation.Interpolate;
        MovingPlatform platform = cart.AddComponent<MovingPlatform>();
        SetVec3(platform, "pointA", new Vector3(0f, -0.15f, 9.6f));
        SetVec3(platform, "pointB", new Vector3(0f, -0.15f, 26.4f));
        SetFloat(platform, "travelSeconds", 11f);
        SetFloat(platform, "waitSeconds", 4f);
        SetFloat(platform, "startPhase", 1.0f);

        // Four stompers over the track. These DO rewind.
        float[] stompZ = { 13f, 16.5f, 20f, 23.5f };
        float[] stompOffset = { 0f, 1.3f, 2.6f, 0.8f };
        for (int i = 0; i < 4; i++)
        {
            GameObject st = Root(puzzle, "Stomper_" + (i + 1), new Vector3(0f, 3.4f, stompZ[i]), new Vector3(4.2f, 0.9f, 1.2f));
            Box(st.transform, "Slab", 0, 0, 0, 4.2f, 0.9f, 1.2f, M("metalPanel"), false);
            Box(st.transform, "GlowEdgeA", 0, -0.46f, -0.5f, 4.0f, 0.06f, 0.08f, M("glowRed"), false);
            Box(st.transform, "GlowEdgeB", 0, -0.46f, 0.5f, 4.0f, 0.06f, 0.08f, M("glowRed"), false);
            Cyl(st.transform, "Piston", 0, 2.4f, 0, 0.6f, 3.6f, M("ironLight"), 0, 0, 0, false);
            st.AddComponent<RewindBody>();
            Crusher cr = st.AddComponent<Crusher>();
            SetFloat(cr, "period", 3.5f);
            SetFloat(cr, "startOffset", stompOffset[i]);
            SetFloat(cr, "upY", 3.4f);
            SetFloat(cr, "downY", 0.45f);
        }

        KillBox(puzzle, "KillZone_Track", new Vector3(0, -2f, 18f), new Vector3(5f, 3f, 20f), "You fell off the track!");

        // The lever at the far end opens the way on.
        Lever lever = LeverRoot(puzzle, "Lever_Lecture", 0f, 31f, 0f, 0f, "Pull the lever");
        GameObject gate = GateRoot(puzzle, "Gate_Lecture", 0f, 36f, 4.4f, 0.45f, true);
        gate.AddComponent<RewindBody>();
        Door door = gate.AddComponent<Door>();
        SetObjArray(door, "levers", new Object[] { lever });
        SetStr(door, "openToastTitle", "The hall door opens");
        SetStr(door, "openToastBody", "Something is waiting in the next room.");
        SetStr(door, "objectiveWhenOpened", "Go through the door.");
        SetStr(door, "hintWhenOpened", "");

        // ---------------- room flow ----------------
        Transform spawn = MakeSpawn(room, "Spawn_R7", 0f, -2f);
        MakeRoomZone(room, 6, "THE LECTURE HALL", "Room 7",
            "Ride the cart across the track and pull the lever.",
            "The ice-white cart is anchored in time: it ignores rewinding. The stompers don't.",
            new string[]
            {
                "A lecture hall. Rows of empty seats, all facing a chalkboard that has been wiped almost clean.",
                "I know this room. Not this one... but one like it. Second row, by the window.",
                "And that handwriting on the board. I know that handwriting."
            },
            spawn, new Vector3(0, 3f, 15f), new Vector3(16f, 10f, 43f));
    }

    // =====================================================================
    // ROOM 8: THE PROFESSOR'S OFFICE   (z from 36 to 74)  + the final hall
    // Three handouts give the order of three bells. Beyond the door waits the Professor.
    // =====================================================================
    static GameObject BuildProfessor(Transform parent, Vector3 pos)
    {
        GameObject player = GameObject.Find("Player");
        Animator source = null;
        foreach (Animator a in player.GetComponentsInChildren<Animator>(false)) source = a;
        if (source == null)
        {
            Debug.LogError("Builder: no animated character found to copy for the Professor.");
            return null;
        }

        GameObject clone = Object.Instantiate(source.gameObject);
        clone.name = "Professor_Hale";
        clone.transform.SetParent(parent, false);
        clone.transform.position = new Vector3(pos.x, 0.13f, pos.z);   // 0.13 puts the soles on the floor in the idle pose
        clone.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        clone.transform.localScale = source.transform.localScale;

        // The Professor stands still; he does not use the player's movement driver.
        foreach (CharacterAnimatorDriver d in clone.GetComponentsInChildren<CharacterAnimatorDriver>(true))
        {
            Object.DestroyImmediate(d);
        }

        // An older man: grey hair, a brown tweed jacket.
        Material skin = Mat("profSkin", new Color(0.62f, 0.45f, 0.34f), null, 0.35f);
        Material hair = Mat("profHair", new Color(0.72f, 0.72f, 0.75f), null, 0.25f);
        Material suit = Mat("profSuit", new Color(0.30f, 0.20f, 0.13f), null, 0.15f);
        Material shoes = Mat("profShoes", new Color(0.08f, 0.06f, 0.05f), null, 0.3f);

        foreach (SkinnedMeshRenderer smr in clone.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            Material[] ms = smr.sharedMaterials;
            for (int i = 0; i < ms.Length; i++)
            {
                string n = ms[i] != null ? ms[i].name : "";
                if (n.Contains("body")) ms[i] = skin;
                else if (n.Contains("afro")) ms[i] = hair;
                else if (n.Contains("casualsuit")) ms[i] = suit;
                else if (n.Contains("shoes")) ms[i] = shoes;
            }
            smr.sharedMaterials = ms;
        }

        // Light from behind him, so he is a figure standing in the daylight.
        Lamp(clone.transform, "BackLight", new Vector3(0f, 2.2f, -2.5f), new Color(1f, 0.95f, 0.85f), 6f, 9f);

        clone.SetActive(false);
        professorObject = clone;
        return clone;
    }

    static void BuildRoom8()
    {
        Transform room = Group(worldRoot, "Room8_ProfessorsOffice");
        Transform floors = Group(room, "Floors");
        Transform walls = Group(room, "Walls");
        Transform props = Group(room, "Props");
        Transform puzzle = Group(room, "Puzzle");
        Transform lights = Group(room, "Lights");

        // ---------------- floors and walls ----------------
        Box(floors, "Floor_Office", 0, -2f, 47.15f, 16f, 4f, 21.7f, Tiled("floorWood", 8f, 10.85f));   // z 36.3 .. 58
        Box(floors, "Floor_FinalHall", 0, -2f, 66f, 16f, 4f, 16f, Tiled("floorTile", 8f, 8f));          // z 58 .. 74
        Box(walls, "Wall_Left", -8.3f, 2.3f, 55.5f, 0.6f, 4.6f, 38.6f, Tiled("wallPlaster", 14f, 2f));
        Box(walls, "Wall_Right", 8.3f, 2.3f, 55.5f, 0.6f, 4.6f, 38.6f, Tiled("wallPlaster", 14f, 2f));

        // The wall between the office and the final hall.
        LowWall(walls, "OfficeWall_L", -5.1f, 58f, 5.8f, 0.6f, 2.3f, 0.6f);
        LowWall(walls, "OfficeWall_R", 5.1f, 58f, 5.8f, 0.6f, 2.3f, 0.6f);
        Box(walls, "OfficePost_L", -2.3f, 1.9f, 58f, 0.6f, 3.8f, 0.6f, M("stone"));
        Box(walls, "OfficePost_R", 2.3f, 1.9f, 58f, 0.6f, 3.8f, 0.6f, M("stone"));

        // The end of the final hall: a wide doorway full of daylight.
        LowWall(walls, "EndWall_L", -5.1f, 74.3f, 5.8f, 0.6f, 2.3f, 0.6f);
        LowWall(walls, "EndWall_R", 5.1f, 74.3f, 5.8f, 0.6f, 2.3f, 0.6f);
        Box(walls, "EndPost_L", -2.3f, 2.1f, 74.3f, 0.6f, 4.2f, 0.7f, M("stone"));
        Box(walls, "EndPost_R", 2.3f, 2.1f, 74.3f, 0.6f, 4.2f, 0.7f, M("stone"));
        Box(props, "DaylightPanel", 0, 2.4f, 76f, 4.2f, 4.8f, 0.2f, M("glowDay"), false);
        Lamp(lights, "DaylightLight", new Vector3(0, 2.4f, 72.5f), new Color(1f, 0.96f, 0.85f), 7f, 14f);

        // ---------------- the office ----------------
        Box(props, "Rug", 0, 0.03f, 47f, 6.5f, 0.06f, 15f, M("rug"), false);

        float[] shelfZ = { 40f, 43.5f, 47f, 50.5f };
        foreach (float z in shelfZ) Bookshelf(props, 7.55f, z, -90f);
        Bookshelf(props, -7.55f, 40f, 90f);
        Bookshelf(props, -7.55f, 43.5f, 90f);

        Desk(props, -5.8f, 54f, 90f);
        Chair(props, -4.4f, 54f, -90f);
        Sph(props, "Globe", -5.8f, 1.15f, 53.2f, 0.45f, M("brass"));
        Box(props, "NamePlate", -5.8f, 0.92f, 55.0f, 0.35f, 0.08f, 0.1f, M("brass"), false);
        Armchair(props, 5.4f, 54.5f, -90f);
        Box(props, "SideTable", 5.4f, 0.45f, 56.3f, 0.7f, 0.9f, 0.7f, M("trim"));
        Candle(props, 5.4f, 0.9f, 56.3f, 1.4f);

        MiniClock(props, -7.9f, 3.5f, 54f, 0.9f, -90f);
        MiniClock(props, 7.9f, 3.9f, 40f, 0.9f, 90f);
        Chandelier(props, 0f, 4.2f, 42f, 1.0f);
        Chandelier(props, 0f, 4.2f, 52f, 1.0f);
        Lamp(lights, "OfficeLamp1", new Vector3(0, 3.4f, 40f), new Color(1f, 0.78f, 0.5f), 3.2f, 11f);
        Lamp(lights, "OfficeLamp2", new Vector3(0, 3.4f, 50f), new Color(1f, 0.78f, 0.5f), 3.2f, 11f);
        Dust(room, new Vector3(0, 2.5f, 48f), new Vector3(14f, 4f, 20f));

        // ---------------- the three handouts (clues + story) ----------------
        Lectern(props, "Handout_1", -6.2f, 42f, 90f, "Read the seminar handout (1)", new string[]
        {
            "Seminar handout, Reversible Systems: \"The lesson always opens with the third bell.\" It is signed A. Hale.",
            "Professor Hale's seminar. I took it two years ago. Sat in the second row."
        });
        Lectern(props, "Handout_2", 6.2f, 46f, -90f, "Read the seminar handout (2)", new string[]
        {
            "Handout, continued: \"The first bell is never the last to ring.\"",
            "He used to say that about the first student out the door. Usually me."
        });
        Lectern(props, "Handout_3", -6.2f, 49.5f, 90f, "Read the handwritten note", new string[]
        {
            "A handwritten note on cream paper: \"To my best student. If you are reading this, the experiment worked. H.\"",
            "Experiment. ...Me?"
        });

        // ---------------- the three bells ----------------
        string[] ordinal = { "first", "second", "third" };
        float[] bellX = { 3.0f, -3.0f, 0.0f };      // bell 1, 2, 3 (jumbled on purpose)
        Lever[] bells = new Lever[3];
        for (int b = 0; b < 3; b++)
        {
            Lever lever = LeverRoot(puzzle, "Bell_" + (b + 1), bellX[b], 54.5f, 0f, 0f, "Ring the " + ordinal[b] + " bell");
            bells[b] = lever;

            Transform rt = lever.transform;
            for (int d = 0; d <= b; d++)
            {
                Sph(rt, "Dot", (d - b * 0.5f) * 0.32f, 1.95f, 0f, 0.17f, M("glowWarm"));
            }
            Sph(rt, "BellBody", 0f, 2.6f, 0f, 0.55f, M("brass"));
            Cyl(rt, "BellChain", 0f, 3.15f, 0f, 0.04f, 0.6f, M("iron"), 0, 0, 0, false);
        }

        GameObject lockObject = new GameObject("OfficeLock");
        lockObject.transform.SetParent(puzzle, false);
        lockObject.transform.position = new Vector3(0f, 1f, 53f);
        lockObject.AddComponent<RewindBody>();
        SequenceLock sequence = lockObject.AddComponent<SequenceLock>();
        SetObjArray(sequence, "levers", new Object[] { bells[0], bells[1], bells[2] });
        SetIntArray(sequence, "solution", new int[] { 3, 1, 2 });

        GameObject gate = GateRoot(puzzle, "Gate_Office", 0f, 58f, 4.4f, 0.45f, true);
        gate.AddComponent<RewindBody>();
        Door door = gate.AddComponent<Door>();
        SetObj(door, "sequence", sequence);
        SetStr(door, "openToastTitle", "The office door opens");
        SetStr(door, "openToastBody", "Light spills in from the hall beyond.");
        SetStr(door, "objectiveWhenOpened", "Go toward the light.");
        SetStr(door, "hintWhenOpened", "");

        // ---------------- the final hall ----------------
        Box(props, "HallRug", 0, 0.03f, 66f, 4.5f, 0.06f, 12f, M("rug"), false);
        Pillar(props, -6f, 62f, 4f, 0.9f, false);
        Pillar(props, 6f, 62f, 4f, 0.9f, false);
        Pillar(props, -6f, 70f, 4f, 0.9f, false);
        Pillar(props, 6f, 70f, 4f, 0.9f, false);
        Lamp(lights, "HallLamp", new Vector3(0, 3.6f, 64f), new Color(1f, 0.92f, 0.8f), 4f, 12f);

        // The Professor waits at the far end, hidden until the ending.
        BuildProfessor(room, new Vector3(0f, 0f, 69f));

        // Walking into the hall starts the ending.
        MakeRoomZone(room, 99, "", "", "", "", null, null,
            new Vector3(0f, 2f, 62.5f), new Vector3(8f, 5f, 3f), true, false);

        // ---------------- room flow ----------------
        Transform spawn = MakeSpawn(room, "Spawn_R8", 0f, 38.5f);
        MakeRoomZone(room, 7, "THE PROFESSOR'S OFFICE", "Room 8",
            "Ring the three bells in the right order.",
            "Read the handouts. A wrong bell silences them all, but rewinding undoes a mistake.",
            new string[]
            {
                "An office. Books to the ceiling, a brass nameplate on the desk.",
                "A. HALE. Professor Hale. The man who taught me everything I know about time.",
                "So what is his office doing at the bottom of a collapsing house?"
            },
            spawn, new Vector3(0, 3f, 47f), new Vector3(16f, 10f, 22f));
    }
}
