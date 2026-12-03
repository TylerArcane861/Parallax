using UnityEngine;

namespace ParallaxGame
{
    // PlayerPusher
    // -------------------------------------------------------------------------
    // A CharacterController (the player's collider) does not push physics
    // objects on its own. This script lets the player shove crates, barrels and
    // other Rigidbodies by walking into them.
    //
    // Put it on the Player.
    public class PlayerPusher : MonoBehaviour
    {
        [Tooltip("How fast (metres per second) the player can shove an object.")]
        [SerializeField] private float pushSpeed = 2.4f;

        [Tooltip("Anything heavier than this (kg) cannot be pushed: fallen beams, bridge planks, and so on.")]
        [SerializeField] private float maxPushMass = 20f;

        // Unity calls this whenever the CharacterController bumps into something.
        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            Rigidbody target = hit.collider.attachedRigidbody;

            // Ignore things that cannot be pushed.
            if (target == null || target.isKinematic) return;

            // Too heavy to shove (a fallen beam must stay where it lands).
            if (target.mass > maxPushMass) return;

            // Ignore bumps from above (standing on something).
            if (hit.moveDirection.y < -0.3f) return;

            // Push in the direction the player is moving, flat along the floor.
            Vector3 direction = new Vector3(hit.moveDirection.x, 0f, hit.moveDirection.z);
            if (direction.sqrMagnitude < 0.0001f) return;
            direction.Normalize();

            Vector3 velocity = target.linearVelocity;
            velocity.x = direction.x * pushSpeed;
            velocity.z = direction.z * pushSpeed;
            target.linearVelocity = velocity;
        }
    }
}
