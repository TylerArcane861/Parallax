using UnityEngine;

namespace ParallaxGame
{
    
    public class KillZone : MonoBehaviour
    {
        [SerializeField] private Vector3 size = new Vector3(4f, 2f, 4f);
        [SerializeField] private string message = "You fell!";

        private Transform player;

        private void Start()
        {
            PlayerMovement movement = FindFirstObjectByType<PlayerMovement>();
            if (movement != null) player = movement.transform;
        }

        private void Update()
        {
            if (player == null || GameFlow.Instance == null) return;

            if (new Bounds(transform.position, size).Contains(player.position))
            {
                GameFlow.Instance.KillPlayer(message);
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.1f, 0.1f, 0.5f);
            Gizmos.DrawWireCube(transform.position, size);
        }
    }
}
