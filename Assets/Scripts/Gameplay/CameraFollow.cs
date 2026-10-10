using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // The object the camera follows.
    [SerializeField] private Transform target;

    // The camera's position compared to the Player.
    [SerializeField] private Vector3 offset = new Vector3(0f, 5f, -8f);

    // Controls how quickly the camera catches up in smooth mode.
    [SerializeField] private float smoothSpeed = 3f;

    // True = Fancy Pants-style lag.
    // False = camera immediately stays on the Player.
    [SerializeField] private bool smoothFollow = true;

    private void LateUpdate()
    {
        // Stop if no Player has been assigned.
        if (target == null)
        {
            return;
        }

        // Calculate where the camera should be.
        Vector3 desiredPosition = target.position + offset;

        if (smoothFollow)
        {
            // Smooth mode: the camera follows with a slight delay.
            transform.position = Vector3.Lerp(
                transform.position,
                desiredPosition,
                smoothSpeed * Time.deltaTime
            );
        }
        else
        {
            // Regular mode: the camera immediately stays with the Player.
            transform.position = desiredPosition;
        }

        // Keep the camera pointed at the Player.
        transform.LookAt(target);
    }

    // This method can later be connected to a settings menu.
    public void SetSmoothFollow(bool enabled)
    {
        smoothFollow = enabled;
    }
}
