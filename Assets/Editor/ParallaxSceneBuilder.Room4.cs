using UnityEngine;
using ParallaxGame;

// ParallaxSceneBuilder (part 6: Room 4, "The Flooded Cellar")
// A ferry crosses black water. A crate must ride it to a plate on the far dock.
public static partial class ParallaxSceneBuilder
{
    static void BuildRoom4()
    {
        Transform room = Group(worldRoot, "Room4_FloodedCellar");
        Transform floors = Group(room, "Floors");
        Transform walls = Group(room, "Walls");
        Transform props = Group(room, "Props");
        Transform puzzle = Group(room, "Puzzle");
        Transform lights = Group(room, "Lights");

        // ---------------- docks, channel, water ----------------
        Box(floors, "Dock_A", 0, -2f, 89.5f, 16f, 4f, 7f, Tiled("floorWood", 8f, 3.5f));
        Box(floors, "Dock_B", 0, -2f, 111f, 16f, 4f, 8f, Tiled("floorWood", 8f, 4f));
        Box(floors, "ChannelFloor", 0, -4.5f, 100f, 16f, 1f, 14f, M("stoneDark"));
        Box(floors, "Water", 0, -0.55f, 100f, 16f, 0.06f, 14f, M("water"), false);

        Box(walls, "Wall_Left", -8.3f, 0.05f, 101f, 0.6f, 9.1f, 30f, Tiled("wallBrick", 12f, 3.6f));
        Box(walls, "Wall_Right", 8.3f, 0.05f, 101f, 0.6f, 9.1f, 30f, Tiled("wallBrick", 12f, 3.6f));

        // Wall and doorway to the next room.
        LowWall(walls, "CellarWall_L", -5.1f, 115.3f, 5.8f, 0.6f, 2.3f, 0.6f);
        LowWall(walls, "CellarWall_R", 5.1f, 115.3f, 5.8f, 0.6f, 2.3f, 0.6f);
        Box(walls, "CellarPost_L", -2.3f, 1.9f, 115.3f, 0.6f, 3.8f, 0.6f, M("stone"));
        Box(walls, "CellarPost_R", 2.3f, 1.9f, 115.3f, 0.6f, 3.8f, 0.6f, M("stone"));
        Box(walls, "CellarLintel", 0, 4.1f, 115.3f, 5.6f, 0.55f, 0.8f, M("stoneDark"), false);

        // ---------------- set dressing ----------------
        // Pier posts and rope along both docks (a gap in the middle for boarding).
        for (int i = 0; i < 8; i++)
        {
            float px = -7f + i * 2f;
            if (Mathf.Abs(px) < 2.6f) continue;
            Box(props, "PierPost", px, 0.6f, 92.75f, 0.16f, 1.2f, 0.16f, M("trim"), false);
            Box(props, "PierPost", px, 0.6f, 107.25f, 0.16f, 1.2f, 0.16f, M("trim"), false);
            if (i > 0 && Mathf.Abs(px - 1f) >= 2.6f)
            {
                Box(props, "PierRope", px - 1f, 1.0f, 92.75f, 2f, 0.03f, 0.03f, M("leather"), false);
                Box(props, "PierRope", px - 1f, 1.0f, 107.25f, 2f, 0.03f, 0.03f, M("leather"), false);
            }
        }

        // Pillars standing in the water.
        float[] pillarX = { -5.5f, 5.5f, -5.5f, 5.5f };
        float[] pillarZ = { 97.5f, 97.5f, 102.5f, 102.5f };
        for (int i = 0; i < 4; i++)
        {
            Cyl(props, "WaterPillar", pillarX[i], 0.3f, pillarZ[i], 1.0f, 8.6f, M("stone"));
            Cyl(props, "PillarBand", pillarX[i], 2.4f, pillarZ[i], 1.14f, 0.2f, M("stoneDark"), 0, 0, 0, false);
            Cyl(props, "PillarBand", pillarX[i], -0.2f, pillarZ[i], 1.14f, 0.2f, M("stoneDark"), 0, 0, 0, false);
        }

        // A wrecked boat half sunk by the wall, and a drowned bell.
        BoxR(props, "WreckHull", -6.7f, -0.45f, 100.5f, 1.5f, 0.8f, 4.4f, M("woodDark"), 0, 6, 8, false);
        BoxR(props, "WreckRib", -6.7f, 0.1f, 99f, 1.5f, 0.12f, 0.12f, M("woodDark"), 0, 6, 8, false);
        BoxR(props, "WreckRib", -6.6f, 0.1f, 101.5f, 1.5f, 0.12f, 0.12f, M("woodDark"), 0, 6, 8, false);
        Cyl(props, "WreckMast", -6.7f, 1.3f, 100.6f, 0.14f, 3.0f, M("trim"), 0, 0, 14, false);
        Sph(props, "DrownedBell", 4.6f, -0.45f, 106.2f, 0.9f, M("brass"));

        StaticCrate(props, -7.0f, 0.5f, 88.4f, 8f);
        StaticCrate(props, -6.9f, 1.5f, 88.5f, -5f, 0.9f);
        Barrel(props, 7.0f, 87.4f);
        Barrel(props, 6.9f, 88.8f, 0.95f);
        StaticCrate(props, 7.0f, 0.5f, 113.5f, 14f);
        Barrel(props, -7.0f, 113.6f);
        Lantern(props, -6.5f, 91.5f, new Color(1f, 0.75f, 0.45f));
        Lantern(props, 6.5f, 91.5f, new Color(1f, 0.75f, 0.45f));
        Lantern(props, -6.5f, 108.5f, new Color(1f, 0.75f, 0.45f));
        Lantern(props, 6.5f, 108.5f, new Color(1f, 0.75f, 0.45f));

        Lamp(lights, "WaterLightA", new Vector3(0, 2.8f, 97f), new Color(0.3f, 0.8f, 0.9f), 3.4f, 11f);
        Lamp(lights, "WaterLightB", new Vector3(0, 2.8f, 103f), new Color(0.3f, 0.8f, 0.9f), 3.4f, 11f);
        Lamp(lights, "Underwater", new Vector3(0, -2.5f, 100f), new Color(0.2f, 0.8f, 1f), 5f, 10f);
        Lamp(lights, "DockLampA", new Vector3(0, 3.2f, 89f), new Color(1f, 0.75f, 0.45f), 3f, 10f);
        Lamp(lights, "DockLampB", new Vector3(0, 3.2f, 111f), new Color(1f, 0.75f, 0.45f), 3f, 10f);
        Particles(room, "WaterMist", new Vector3(0, -0.2f, 100f), new Vector3(14f, 0.2f, 12f),
                  new Color(0.5f, 0.85f, 0.95f, 0.22f), 0.9f, 4f, 4f, new Vector3(0f, 0.3f, 0f));
        Dust(room, new Vector3(0, 2.5f, 100f), new Vector3(14f, 4f, 24f));

        // ---------------- PUZZLE: the ferry ----------------
        GameObject ferry = Root(puzzle, "Ferry", new Vector3(0f, -0.2f, 95f), new Vector3(5f, 0.4f, 4f));
        Box(ferry.transform, "Deck", 0, 0, 0, 5f, 0.4f, 4f, M("plank"), false);
        for (int s = -1; s <= 1; s += 2)
        {
            Box(ferry.transform, "Rail", s * 2.4f, 0.65f, 0, 0.2f, 0.9f, 4f, M("woodDark"));   // side rails keep crates aboard
            Cyl(ferry.transform, "LampPost", s * 2.4f, 1.5f, -1.8f, 0.12f, 1.4f, M("iron"), 0, 0, 0, false);
            Sph(ferry.transform, "LampBulb", s * 2.4f, 2.25f, -1.8f, 0.3f, M("glowWarm"));
        }
        Lamp(ferry.transform, "FerryLight", new Vector3(0, 2.3f, -1.8f), new Color(1f, 0.75f, 0.45f), 2.6f, 7f);
        Box(ferry.transform, "Prow", 0, 0.1f, 2.1f, 1.6f, 0.2f, 0.3f, M("woodDark"), false);

        Rigidbody ferryBody = ferry.AddComponent<Rigidbody>();
        ferryBody.mass = 300f;
        ferryBody.isKinematic = true;
        ferryBody.interpolation = RigidbodyInterpolation.Interpolate;
        ferry.AddComponent<RewindBody>();
        MovingPlatform platform = ferry.AddComponent<MovingPlatform>();
        SetVec3(platform, "pointA", new Vector3(0f, -0.2f, 95f));
        SetVec3(platform, "pointB", new Vector3(0f, -0.2f, 105f));
        SetFloat(platform, "travelSeconds", 7f);
        SetFloat(platform, "waitSeconds", 3.5f);
        SetFloat(platform, "startPhase", 1.5f);

        Crate(puzzle, "Crate_Ferry", new Vector3(0f, 0.5f, 90.6f), -3f);

        GameObject cable = Box(puzzle, "CableCellar", 0f, 0.02f, 112.75f, 0.14f, 0.04f, 4.5f, M("cableOff"), false);
        PressurePlate plate = PlateRoot(puzzle, "Plate_Cellar", 0f, 110.5f, new Renderer[] { cable.GetComponent<Renderer>() });

        GameObject gate = GateRoot(puzzle, "Gate_Cellar", 0f, 115.3f, 4.4f, 0.45f, true);
        gate.AddComponent<RewindBody>();
        Door door = gate.AddComponent<Door>();
        SetObjArray(door, "plates", new Object[] { plate });
        SetBool(door, "requireAll", true);
        SetStr(door, "openToastTitle", "The cellar gate lifts");
        SetStr(door, "openToastBody", "The crate's weight holds the plate down.");
        SetStr(door, "objectiveWhenOpened", "Go through the gate.");
        SetStr(door, "hintWhenOpened", "Keep the crate on the plate, or the gate closes.");

        KillBox(puzzle, "KillZone_Water", new Vector3(0, -2.3f, 100f), new Vector3(16f, 3.4f, 14f), "You fell into the dark water!");

        // ---------------- room flow ----------------
        Transform spawn = MakeSpawn(room, "Spawn_R4", 0f, 88f);
        MakeRoomZone(room, 3, "THE FLOODED CELLAR", "Room 4",
            "Get the crate across the water to the far plate.",
            "The ferry only waits a few seconds at each dock. Missed it? Hold R and time brings it back.",
            new string[]
            {
                "No. This isn't the way out. The doorway leads down.",
                "Cold air. The smell of a well. And the water... not a single ripple. Like the cellar is holding its breath.",
                "A ferry. Of course there's a ferry."
            },
            spawn, new Vector3(0, 3f, 101f), new Vector3(16f, 10f, 30f));
    }
}
