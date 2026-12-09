using UnityEngine;

namespace ParallaxGame
{
    // SequenceLock
    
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
