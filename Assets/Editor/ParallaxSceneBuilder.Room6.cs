using UnityEngine;
using ParallaxGame;

// ParallaxSceneBuilder (part 8: Room 6, "The Threshold", and the ending)
// Three gates, each open only for a short time after you leave its plate. The run is
// longer than the door allows, so you must RUN WHILE HOLDING R: the door waits, you don't.
public static partial class ParallaxSceneBuilder
{
    static void BuildRoom6()
    {
        Transform room = Group(worldRoot, "Room6_Threshold");
        Transform floors = Group(room, "Floors");
        Transform walls = Group(room, "Walls");
        Transform props = Group(room, "Props");
        Transform puzzle = Group(room, "Puzzle");
        Transform lights = Group(room, "Lights");

        float z0 = 141.3f, zEnd = 185f;
        float mid = (z0 + zEnd) / 2f;
        float length = zEnd - z0;

        Box(floors, "Floor", 0, -2f, mid, 16f, 4f, length, Tiled("floorTile", 8f, length / 2f));
        Box(walls, "Wall_Left", -8.3f, 2.3f, mid + 0.3f, 0.6f, 4.6f, length + 1f, Tiled("wallPlaster", 12f, 2f));
        Box(walls, "Wall_Right", 8.3f, 2.3f, mid + 0.3f, 0.6f, 4.6f, length + 1f, Tiled("wallPlaster", 12f, 2f));

        // ---------------- three chambers: plate, detour, gate ----------------
        float[] gateZ = { 153.3f, 165.3f, 177.3f };
        float[] plateX = { -5.5f, 5.5f, -5.5f };
        float[] plateZ = { 143.1f, 155.1f, 167.1f };
        Color[] gateLight = { new Color(0.6f, 0.75f, 1f), new Color(0.9f, 0.85f, 0.8f), new Color(1f, 0.8f, 0.5f) };
        string[] toastTitle = { "The door won't wait", "Same trick", "The last gate" };
        string[] toastBody =
        {
            "It shuts soon after you leave the plate. If it starts to close, hold R: the door waits, you don't.",
            "Run, and rewind while you run.",
            "A long run. Rewind as long as you need to."
        };
        string[] objective = { "Reach the gate before it shuts.", "Reach the gate before it shuts.", "Reach the last gate." };

        for (int i = 0; i < 3; i++)
        {
            float gz = gateZ[i];

            // Wall, posts and lintel around the gate.
            LowWall(walls, "GateWall" + (i + 1) + "_L", -5.1f, gz, 5.8f, 0.6f, 2.3f, 0.6f);
            LowWall(walls, "GateWall" + (i + 1) + "_R", 5.1f, gz, 5.8f, 0.6f, 2.3f, 0.6f);
            Box(walls, "GatePost" + (i + 1) + "_L", -2.3f, 1.9f, gz, 0.6f, 3.8f, 0.6f, M("stone"));
            Box(walls, "GatePost" + (i + 1) + "_R", 2.3f, 1.9f, gz, 0.6f, 3.8f, 0.6f, M("stone"));
            Box(walls, "GateLintel" + (i + 1), 0, 4.1f, gz, 5.6f, 0.55f, 0.8f, M("stoneDark"), false);

            // Cable from the plate to the gate.
            float px = plateX[i], pz = plateZ[i];
            float runLength = gz - 0.5f - pz;
            GameObject cableA = Box(puzzle, "CableA" + (i + 1), px / 2f, 0.02f, pz, Mathf.Abs(px), 0.04f, 0.14f, M("cableOff"), false);
            GameObject cableB = Box(puzzle, "CableB" + (i + 1), 0f, 0.02f, pz + runLength / 2f, 0.14f, 0.04f, runLength, M("cableOff"), false);

            PressurePlate plate = PlateRoot(puzzle, "Plate_T" + (i + 1), px, pz,
                new Renderer[] { cableA.GetComponent<Renderer>(), cableB.GetComponent<Renderer>() });

            GameObject gate = GateRoot(puzzle, "Gate_T" + (i + 1), 0f, gz, 4.4f, 0.45f, true);
            gate.AddComponent<RewindBody>();
            Door door = gate.AddComponent<Door>();
            SetObjArray(door, "plates", new Object[] { plate });
            SetBool(door, "requireAll", true);
            SetFloat(door, "holdSeconds", 2.4f);      // stays open this long AFTER you leave the plate
            SetFloat(door, "speed", 5f);
            SetStr(door, "openToastTitle", toastTitle[i]);
            SetStr(door, "openToastBody", toastBody[i]);
            SetStr(door, "objectiveWhenOpened", objective[i]);
            SetStr(door, "hintWhenOpened", "Run, and hold R while you run.");

            Lamp(lights, "GateLamp" + (i + 1), new Vector3(0, 2.8f, gz - 1f), gateLight[i], 3.2f, 9f);
            Lamp(lights, "ChamberLamp" + (i + 1), new Vector3(0, 3.6f, gz - 6f), gateLight[i], 3f, 11f);
        }

        // Low shelves that lengthen the run (the gap alternates sides).
        Box(props, "Baffle_1", -2.5f, 0.55f, 147.3f, 11f, 1.1f, 0.6f, M("woodDark"));
        Box(props, "Baffle_2", 2.5f, 0.55f, 159.3f, 11f, 1.1f, 0.6f, M("woodDark"));
        Box(props, "Baffle_3A", -2.5f, 0.55f, 169.3f, 11f, 1.1f, 0.6f, M("woodDark"));
        Box(props, "Baffle_3B", 2.5f, 0.55f, 173.3f, 11f, 1.1f, 0.6f, M("woodDark"));
        Box(props, "Baffle_1_Cap", -2.5f, 1.13f, 147.3f, 11.1f, 0.1f, 0.7f, M("trim"), false);
        Box(props, "Baffle_2_Cap", 2.5f, 1.13f, 159.3f, 11.1f, 0.1f, 0.7f, M("trim"), false);
        Box(props, "Baffle_3A_Cap", -2.5f, 1.13f, 169.3f, 11.1f, 0.1f, 0.7f, M("trim"), false);
        Box(props, "Baffle_3B_Cap", 2.5f, 1.13f, 173.3f, 11.1f, 0.1f, 0.7f, M("trim"), false);

        // ---------------- set dressing ----------------
        float[] leftGearZ = { 146f, 158f, 170f };
        float[] rightGearZ = { 152f, 164f, 176f };
        for (int g = 0; g < 3; g++)
        {
            Gear(props, "Gear_L" + g, -8.05f, 3.3f, leftGearZ[g], 2.6f, 0, 0, 90f, 14f, M("ironLight"), 12);
            Gear(props, "Gear_R" + g, 8.05f, 3.3f, rightGearZ[g], 2.2f, 0, 0, 90f, -19f, M("brass"), 10);
            Lantern(props, -6.8f, leftGearZ[g] - 2f, gateLight[g]);
            Lantern(props, 6.8f, rightGearZ[g] - 2f, gateLight[g]);
        }
        Dust(room, new Vector3(0, 2.5f, 163f), new Vector3(14f, 4f, 40f));

        // ---------------- the way out ----------------
        Box(props, "Rug", 0, 0.03f, 181.2f, 5f, 0.06f, 6f, M("rug"), false);
        Pillar(props, -6f, 181.5f, 4f, 0.9f, false);
        Pillar(props, 6f, 181.5f, 4f, 0.9f, false);
        NoteObject(props, "LastPage", 3.6f, 179.4f, "Read the torn page", new string[]
        {
            "A torn page, left on a stand: \"He will want to thank me. They always do.\"",
            "Thank who? Thank him for what?"
        });
        Lamp(lights, "FinalHallLamp", new Vector3(0, 3.4f, 181f), new Color(1f, 0.85f, 0.6f), 5f, 12f);

        LowWall(walls, "EndWall_L", -5.1f, 185.3f, 5.8f, 0.6f, 2.3f, 0.6f);
        LowWall(walls, "EndWall_R", 5.1f, 185.3f, 5.8f, 0.6f, 2.3f, 0.6f);
        Box(walls, "EndPost_L", -2.3f, 2.1f, 185.3f, 0.6f, 4.2f, 0.7f, M("stone"));
        Box(walls, "EndPost_R", 2.3f, 2.1f, 185.3f, 0.6f, 4.2f, 0.7f, M("stone"));
        Box(walls, "EndLintel", 0, 4.5f, 185.3f, 5.6f, 0.6f, 0.9f, M("stoneDark"), false);

        // A humming doorway of pale light that leads on to the next level.
        Box(props, "ExitGlow", 0, 2.4f, 187f, 4.2f, 4.8f, 0.2f, M("glowViolet"), false);
        Lamp(lights, "ExitGlowLight", new Vector3(0, 2.4f, 184f), new Color(0.65f, 0.5f, 1f), 6f, 13f);

        // ---------------- room flow ----------------
        Transform spawn = MakeSpawn(room, "Spawn_R6", 0f, 143f);
        MakeRoomZone(room, 5, "THE THRESHOLD", "Room 6",
            "Get through the three gates.",
            "Step off the plate and run. Hold R while you run: the door waits, you don't.",
            new string[]
            {
                "The last stretch. I can feel the draft from outside.",
                "Every door here runs on a timer, and I'm slower than a timer.",
                "But I'm not slower than the world. Not if I make the world wait."
            },
            spawn, new Vector3(0, 3f, 163.2f), new Vector3(16f, 10f, 44f));

        // Walking into the daylight wins the game.
        MakeRoomZone(room, 6, "", "", "", "", null, spawn, new Vector3(0, 2f, 182.8f), new Vector3(6f, 5f, 3f), true, false);
    }
}
