using UnityEngine;

namespace ParallaxGame
{
    // SpinDecor
    // -------------------------------------------------------------------------
    // Slowly rotates an object (gears, clock hands). A negative speed spins the
    // other way. Purely decorative.
    public class SpinDecor : MonoBehaviour
    {
        [SerializeField] private Vector3 axis = Vector3.up;
        [SerializeField] private float degreesPerSecond = 20f;

        private void Update()
        {
            transform.Rotate(axis, degreesPerSecond * Time.deltaTime, Space.Self);
        }
    }
}
