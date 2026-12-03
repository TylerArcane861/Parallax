using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace ParallaxGame
{
    // GameFlow
    // -------------------------------------------------------------------------
    // Runs the story and the rules of ONE LEVEL of the game. The game has four
    // levels, each its own scene with a few rooms:
    //
    //   * Level 1 starts with the opening dialogue (he barely escaped... by reversing time?)
    //   * Levels 2-4 start with a level title card.
    //   * Reaching a level's exit fades out and loads the NEXT level's scene.
    //   * The last level ends with the Professor, the blinding light, and the end screen.
    //
    // It also reacts to the collapsing beam and bridge, keeps track of the current room
    // and its checkpoint, respawns the player when they fall or get crushed, and restarts
    // the current room (Backspace / Select) or the whole game (F5).
    //
    // The player is NEVER rewound. Only the world is.
    public class GameFlow : MonoBehaviour
    {
        public static GameFlow Instance { get; private set; }

        // These survive loading a scene, so "Restart Room" returns to the same room,
        // and the final statistics add up across all four levels.
        public static int SavedRoom;
        private static bool skipIntro;
        private static float runStartTime;
        private static int carriedRewinds;
        private static int carriedFalls;

        // Every time the game starts, begin from the beginning. Without this, memory
        // from an earlier play session could carry over.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            SavedRoom = 0;
            skipIntro = false;
            runStartTime = 0f;
            carriedRewinds = 0;
            carriedFalls = 0;
        }

        [SerializeField] private Transform player;
        [SerializeField] private RoomZone[] rooms;
        [SerializeField] private float fallDeathY = -14f;

        [Header("This level")]
        [SerializeField] private int levelNumber = 1;
        [SerializeField] private string levelTitle = "THE HOUSE";
        [Tooltip("Scene loaded when the level exit is reached (empty = this is the last level).")]
        [SerializeField] private string nextScene = "";
        [SerializeField] private string nextLevelTitle = "";
        [SerializeField] private string firstScene = "Parallax_Level1";
        [SerializeField] private bool finalLevel = false;

        [Tooltip("The Professor (only on the final level). Hidden until the ending.")]
        [SerializeField] private GameObject professor;

        [Header("Story text")]
        [SerializeField] private string[] introLines = new string[]
        {
            "I'm alive.",
            "I shouldn't be. The ceiling came down. I felt it hit me... and then it didn't.",
            "Dust climbing back into the plaster. The beam lifting off my chest, like the whole room was breathing in.",
            "I didn't do that. Did I?",
            "Luck. Shock. Anything but the other explanation.",
            "The house is still groaning. If that was me, I can't count on it twice. Move."
        };

        [SerializeField] private string[] beamLines = new string[]
        {
            "The same sound. The same falling dust.",
            "Last time, something pulled. A hand on my collar, dragging the world backward.",
            "I never asked it to. So what happens if I ask?",
            "Reach for it. Hold on."
        };

        [SerializeField] private string[] restoredLines = new string[]
        {
            "It came back up. The beam went back up.",
            "And I never moved. The room rewound. I didn't.",
            "So it's real. The world remembers where it was, and I can make it remember louder.",
            "Not far, though. Only what's close, and only the last few seconds. Careful."
        };

        // The ending. Lines written as "Name|text" are spoken by that person.
        [SerializeField] private string[] beforeProfessorLines = new string[]
        {
            "Daylight. Real, cold, ordinary daylight.",
            "...Someone is standing in it."
        };

        [SerializeField] private string[] professorLines = new string[]
        {
            "You|Professor Hale?",
            "Professor Hale|There you are. I knew you would make it to the end. You always did finish what you started.",
            "You|The house. The ceiling. This thing I can do. That was you.",
            "Professor Hale|Let us say I opened a door. Whether you walked through it was always up to you.",
            "You|You nearly killed me.",
            "Professor Hale|And yet here you stand, holding something no one else in the world can hold. You should be grateful for the gift.",
            "You|A gift? What did you do to me?",
            "Professor Hale|What I have always done. I taught you. Everything you can reverse, you owe to me.",
            "You|Why me?",
            "Professor Hale|Not yet. You are not ready for the rest. But you will be.",
            "Professor Hale|Remember what you have learned. Time is generous... but only to those who use it well."
        };

        [SerializeField] private string[] afterProfessorLines = new string[]
        {
            "Gone. No door, no footsteps. Just light, and the smell of chalk dust.",
            "Grateful. He wants me to be grateful.",
            "...I'm going to find out exactly what he did to me."
        };

        private ParallaxHUD hud;
        private RewindController rewind;
        private Transform spawn;
        private int currentRoom;
        private bool dying;
        private bool won;
        private bool beamStoryPlayed;
        private bool restoredStoryPlayed;
        private bool bridgeRestored;
        private bool beamDialogueStarted;
        private bool beamRestoredEarly;
        private int deaths;

        private void Awake()
        {
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            CollapseTrap.Fired -= OnTrapFired;
            CollapseTrap.Restored -= OnTrapRestored;
        }

        private void Start()
        {
            hud = ParallaxHUD.Instance;
            rewind = RewindController.Instance;

            if (player == null)
            {
                PlayerMovement movement = FindFirstObjectByType<PlayerMovement>();
                if (movement != null) player = movement.transform;
            }

            CollapseTrap.Fired += OnTrapFired;
            CollapseTrap.Restored += OnTrapRestored;

            bool freshGame = levelNumber == 1 && SavedRoom == 0 && !skipIntro;

            if (freshGame)
            {
                // A new game always begins at the Level 1 checkpoint, with the opening dialogue.
                Teleport(rooms[0].Spawn);
                StartCoroutine(Intro());
            }
            else if (SavedRoom > 0 && SavedRoom < rooms.Length)
            {
                // Restarting a later room: skip the intro and start there.
                Teleport(rooms[SavedRoom].Spawn);
                EnterRoom(rooms[SavedRoom], false);
                if (hud != null) hud.Fade(0f, 1.5f);
            }
            else if (skipIntro)
            {
                Teleport(rooms[0].Spawn);
                EnterRoom(rooms[0], false);
                if (hud != null) hud.Fade(0f, 1.5f);
            }
            else
            {
                // Arriving on a later level.
                Teleport(rooms[0].Spawn);
                StartCoroutine(LevelArrival());
            }

            skipIntro = false;
        }

        private void Update()
        {
            // Restart the current room.
            bool restartRoom =
                (Keyboard.current != null && Keyboard.current.backspaceKey.wasPressedThisFrame) ||
                (Gamepad.current != null && Gamepad.current.selectButton.wasPressedThisFrame);
            if (restartRoom) RestartRoom();

            // Restart the whole game from Level 1.
            if (Keyboard.current != null && Keyboard.current.f5Key.wasPressedThisFrame)
            {
                RestartGame();
            }

            // Safety net: falling forever.
            if (player != null && player.position.y < fallDeathY)
            {
                KillPlayer("You fell!");
            }
        }

        // ---------------------------------------------------------------------
        // Story
        // ---------------------------------------------------------------------
        private IEnumerator Intro()
        {
            PlayerMovement.InputLocked = true;
            yield return null;

            if (hud != null) hud.Fade(0f, 0.5f);
            yield return new WaitForSeconds(1.8f);

            yield return StartCoroutine(Say(introLines));

            runStartTime = Time.time;
            EnterRoom(rooms[0], false);
        }

        // The title card and first room of Levels 2, 3 and 4.
        private IEnumerator LevelArrival()
        {
            PlayerMovement.InputLocked = true;
            yield return null;

            if (hud != null)
            {
                hud.Fade(0f, 0.8f);
                hud.Banner("LEVEL " + levelNumber, levelTitle);
            }

            yield return new WaitForSeconds(2.2f);

            EnterRoom(rooms[0], true);

            if (hud == null || !hud.DialogueOpen) PlayerMovement.InputLocked = false;
        }

        // Shows lines in the dialogue box and waits until the player has closed them.
        private IEnumerator Say(string[] lines)
        {
            if (hud == null || lines == null || lines.Length == 0) yield break;

            bool done = false;
            hud.ShowDialogue("", lines, () => done = true);
            while (!done) yield return null;
        }

        private void OnTrapFired(CollapseTrap trap)
        {
            if (trap.TrapId == "R1Beam" && !beamStoryPlayed)
            {
                beamStoryPlayed = true;
                StartCoroutine(BeamStory());
            }
            else if (trap.TrapId == "R3Bridge" && hud != null)
            {
                bridgeRestored = false;
                StartCoroutine(BridgeLateHint());
                hud.Toast("The bridge is collapsing!", "Hold R to put it back.", 4f);
                hud.SetHint("Hold R (or A) to rewind the bridge, then cross.");
            }
        }

        private void OnTrapRestored(CollapseTrap trap)
        {
            if (trap.TrapId == "R1Beam" && beamStoryPlayed && !restoredStoryPlayed)
            {
                restoredStoryPlayed = true;
                if (!beamDialogueStarted) beamRestoredEarly = true;
                StartCoroutine(RestoredStory());
            }
            else if (trap.TrapId == "R3Bridge" && hud != null)
            {
                bridgeRestored = true;
                hud.Toast("Bridge restored", "It holds. Cross now.", 3f);
                hud.SetHint("Cross to the far side, then find the three levers.");
            }
        }

        // Time can only be rewound for about 8 seconds. If the player misses that window,
        // explain what happens next instead of leaving them guessing.
        private IEnumerator BridgeLateHint()
        {
            yield return new WaitForSeconds(9f);

            if (!bridgeRestored && hud != null)
            {
                hud.Toast("Too late to rewind", "The bridge will rebuild itself shortly. Or press Backspace to restart the room.", 6f);
            }
        }

        private IEnumerator BeamStory()
        {
            yield return new WaitForSeconds(1.5f);

            // Already rewound it before the thoughts began? Then skip "maybe I can choose it".
            if (beamRestoredEarly) yield break;
            beamDialogueStarted = true;

            yield return StartCoroutine(Say(beamLines));

            if (hud != null)
            {
                hud.SetObjective("Reverse time to lift the beam.");
                hud.SetHint("Hold R (keyboard) or the South button (controller). You stay put; the world rewinds.");
            }
        }

        private IEnumerator RestoredStory()
        {
            // Wait until the player lets go of the rewind button.
            while (RewindController.IsRewinding) yield return null;
            yield return new WaitForSeconds(0.6f);

            yield return StartCoroutine(Say(restoredLines));

            if (hud != null)
            {
                hud.SetObjective("Find a way out of the study.");
                hud.SetHint("Crates and gates remember their past too.");
            }
        }

        // ---------------------------------------------------------------------
        // Rooms, checkpoints, respawning
        // ---------------------------------------------------------------------
        public void EnterRoom(RoomZone zone, bool withLines)
        {
            currentRoom = zone.RoomIndex;
            SavedRoom = zone.RoomIndex;
            spawn = zone.Spawn;

            if (hud == null) return;

            hud.Banner(zone.Title, zone.Subtitle);
            hud.SetObjective(zone.Objective);
            hud.SetHint(zone.Hint);

            if (withLines && zone.EnterLines != null && zone.EnterLines.Length > 0)
            {
                hud.ShowDialogue("", zone.EnterLines, null);
            }
        }

        public void KillPlayer(string reason)
        {
            if (dying || won || player == null) return;
            StartCoroutine(Respawn(reason));
        }

        private IEnumerator Respawn(string reason)
        {
            dying = true;
            deaths++;
            PlayerMovement.InputLocked = true;

            if (hud != null) hud.Fade(1f, 6f);
            yield return new WaitForSeconds(0.3f);

            Transform target = spawn != null ? spawn : rooms[currentRoom].Spawn;
            Teleport(target);

            if (hud != null)
            {
                hud.Toast(reason, "Back to the last checkpoint.", 2.5f);
                hud.Fade(0f, 3f);
            }

            yield return new WaitForSeconds(0.3f);

            if (hud == null || !hud.DialogueOpen) PlayerMovement.InputLocked = false;
            dying = false;
        }

        private void Teleport(Transform target)
        {
            if (player == null || target == null) return;

            CharacterController controller = player.GetComponent<CharacterController>();
            if (controller != null) controller.enabled = false;

            player.position = target.position;
            player.rotation = Quaternion.Euler(0f, target.eulerAngles.y, 0f);

            if (controller != null) controller.enabled = true;
        }

        private void RestartRoom()
        {
            if (won) return;
            SavedRoom = currentRoom;
            skipIntro = currentRoom == 0;
            Reload();
        }

        private void RestartGame()
        {
            SavedRoom = 0;
            skipIntro = false;
            carriedRewinds = 0;
            carriedFalls = 0;
            Time.timeScale = 1f;
            PlayerMovement.InputLocked = false;

            if (!string.IsNullOrEmpty(firstScene) && Application.CanStreamedLevelBeLoaded(firstScene))
            {
                SceneManager.LoadScene(firstScene);
            }
            else
            {
                Reload();
            }
        }

        private void Reload()
        {
            Time.timeScale = 1f;
            PlayerMovement.InputLocked = false;
            int index = SceneManager.GetActiveScene().buildIndex;

            if (index < 0)
            {
                Debug.LogWarning("GameFlow: add this scene to the Build Settings so restarting can reload it.");
                return;
            }

            SceneManager.LoadScene(index);
        }

        // ---------------------------------------------------------------------
        // Level exit and the ending
        // ---------------------------------------------------------------------

        // Called by the exit zone at the end of a level.
        public void Win()
        {
            if (won) return;
            won = true;
            if (rewind != null) rewind.Locked = true;

            if (finalLevel) StartCoroutine(ProfessorEnding());
            else StartCoroutine(LevelComplete());
        }

        private IEnumerator LevelComplete()
        {
            PlayerMovement.InputLocked = true;

            carriedRewinds += rewind != null ? rewind.TimesUsed : 0;
            carriedFalls += deaths;

            if (hud != null)
            {
                hud.Toast("LEVEL " + levelNumber + " COMPLETE",
                          string.IsNullOrEmpty(nextLevelTitle) ? "" : "Next: " + nextLevelTitle, 4f);
                hud.Fade(1f, 0.9f);
            }

            yield return new WaitForSecondsRealtime(1.6f);

            // The next level starts from its first room.
            SavedRoom = 0;
            skipIntro = false;

            if (!string.IsNullOrEmpty(nextScene))
            {
                SceneManager.LoadScene(nextScene);
            }
            else
            {
                Debug.LogWarning("GameFlow: no next scene is set for this level.");
            }
        }

        // The Professor appears, is vague, and vanishes in a blinding light.
        private IEnumerator ProfessorEnding()
        {
            PlayerMovement.InputLocked = true;

            yield return StartCoroutine(Say(beforeProfessorLines));

            // He appears.
            if (professor != null)
            {
                Vector3 toPlayer = player.position - professor.transform.position;
                toPlayer.y = 0f;
                if (toPlayer.sqrMagnitude > 0.01f) professor.transform.rotation = Quaternion.LookRotation(toPlayer);

                if (hud != null) hud.SetWhite(0.55f, 8f);
                professor.SetActive(true);
                if (rewind != null) rewind.Burst(professor.transform.position + Vector3.up, 90);

                yield return new WaitForSeconds(0.25f);
                if (hud != null) hud.SetWhite(0f, 2.5f);
                yield return new WaitForSeconds(1.2f);
            }

            yield return StartCoroutine(Say(professorLines));

            // The blinding light: it swells, fills the screen, and he is gone.
            if (hud != null)
            {
                hud.PlaySwell();
                hud.SetWhite(1f, 0.6f);
            }
            yield return new WaitForSeconds(2.4f);

            if (professor != null) professor.SetActive(false);
            yield return new WaitForSeconds(1.0f);

            if (hud != null) hud.SetWhite(0f, 0.3f);
            yield return new WaitForSeconds(2.8f);

            yield return StartCoroutine(Say(afterProfessorLines));

            if (hud != null)
            {
                hud.Fade(1f, 1.0f);
                yield return new WaitForSeconds(1.2f);

                float seconds = Time.time - runStartTime;
                int minutes = Mathf.FloorToInt(seconds / 60f);
                int rest = Mathf.FloorToInt(seconds % 60f);
                int used = carriedRewinds + (rewind != null ? rewind.TimesUsed : 0);
                int falls = carriedFalls + deaths;

                string stats = "Time: " + minutes + ":" + rest.ToString("00") +
                               "     Rewinds: " + used +
                               "     Falls and crushes: " + falls;

                hud.ShowEnding("THE END... FOR NOW",
                               "You escaped the house. The gift is still yours, and so is the question of why.",
                               stats);
                hud.Fade(0f, 1f);
            }
        }
    }
}
