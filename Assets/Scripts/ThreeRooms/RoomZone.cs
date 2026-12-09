using UnityEngine;

namespace ParallaxGame
{
    // RoomZone
  
    public class RoomZone : MonoBehaviour
    {
        [SerializeField] private int roomIndex = 0;
        [SerializeField] private string title = "";
        [SerializeField] private string subtitle = "";
        [SerializeField] private string objective = "";
        [SerializeField] private string hint = "";
        [SerializeField] private string[] enterLines;
        [SerializeField] private Transform spawn;
        [SerializeField] private Vector3 size = new Vector3(16f, 6f, 20f);
        [SerializeField] private bool isVictory = false;
        [SerializeField] private bool manual = false;

        public int RoomIndex { get { return roomIndex; } }
        public string Title { get { return title; } }
        public string Subtitle { get { return subtitle; } }
        public string Objective { get { return objective; } }
        public string Hint { get { return hint; } }
        public string[] EnterLines { get { return enterLines; } }
        public Transform Spawn { get { return spawn; } }
        public bool IsVictory { get { return isVictory; } }

        private Transform player;
        private bool wasInside;

        private void Start()
        {
            PlayerMovement movement = FindFirstObjectByType<PlayerMovement>();
            if (movement != null) player = movement.transform;
        }

        private void Update()
        {
            if (player == null || manual || GameFlow.Instance == null) return;

            bool inside = new Bounds(transform.position, size).Contains(player.position);

            if (inside && !wasInside)
            {
                if (isVictory) GameFlow.Instance.Win();
                else GameFlow.Instance.EnterRoom(this, true);
            }

            wasInside = inside;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = isVictory ? new Color(0.3f, 1f, 0.4f, 0.5f) : new Color(0.4f, 0.7f, 1f, 0.35f);
            Gizmos.DrawWireCube(transform.position, size);
        }
    }
}
