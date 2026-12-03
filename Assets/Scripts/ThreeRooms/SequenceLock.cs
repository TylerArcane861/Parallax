using UnityEngine;

namespace ParallaxGame
{
    // SequenceLock
    // -------------------------------------------------------------------------
    // A combination lock made of levers ("bells"). The levers must be pulled in
    // one particular ORDER.
    //
    //  * Levers are numbered by their position in the list (1st lever = bell 1).
    //  * "Solution" is the order of bell numbers that opens the lock, e.g. 1,3,4,2.
    //  * A correct pull is accepted and the lock waits for the next one.
    //  * A wrong pull silences every bell: all levers switch off and the player
    //    must start again.
    //  * When the whole order has been rung, Solved becomes true (a Door can
    //    listen to that).
    //
    // The lock's progress is saved in the rewind history, so reversing time can
    // undo a mistake: the bells ring again and the progress comes back.
    // Put a RewindBody on the same object.
    public class SequenceLock : MonoBehaviour, IRewindState
    {
        [SerializeField] private Lever[] levers;
        [SerializeField] private int[] solution = new int[] { 1, 3, 4, 2 };

        // True once the correct order has been rung.
        public bool Solved { get; private set; }

        private int step;
        private bool[] previous;
        private RewindBody body;

        private void Awake()
        {
            body = GetComponent<RewindBody>();
            previous = new bool[levers != null ? levers.Length : 0];
        }

        private void Update()
        {
            // While rewinding, the history controls the levers; just keep up with them.
            if (body != null && body.RewindingNow)
            {
                Sync();
                return;
            }

            for (int i = 0; i < levers.Length; i++)
            {
                if (levers[i] == null) continue;

                bool on = levers[i].IsOn;
                if (on && !previous[i])
                {
                    Pressed(i);
                }
                previous[i] = levers[i].IsOn;
            }
        }

        private void Pressed(int index)
        {
            if (Solved) return;

            int bell = index + 1;
            ParallaxHUD hud = ParallaxHUD.Instance;

            if (bell == solution[step])
            {
                step++;

                if (step >= solution.Length)
                {
                    Solved = true;
                    if (hud != null) hud.Toast("The bells ring in harmony", "Something heavy shifts behind the wall.", 4f);
                }
                else if (hud != null)
                {
                    hud.Toast("Chime " + step + " of " + solution.Length, "The bell holds its note.", 2.2f);
                }
            }
            else
            {
                step = 0;
                for (int i = 0; i < levers.Length; i++)
                {
                    if (levers[i] != null) levers[i].SetOn(false);
                }
                Sync();

                if (hud != null) hud.Toast("A discordant clang", "The bells fall silent. Start again, or rewind the mistake.", 4f);
            }
        }

        private void Sync()
        {
            for (int i = 0; i < levers.Length; i++)
            {
                previous[i] = levers[i] != null && levers[i].IsOn;
            }
        }

        // --- Rewind support ---
        public void CaptureRewindState(out int id, out float value)
        {
            id = step;
            value = Solved ? 1f : 0f;
        }

        public void ApplyRewindState(int id, float value)
        {
            step = id;
            Solved = value > 0.5f;
        }
    }
}
