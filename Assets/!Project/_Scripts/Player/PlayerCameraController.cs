using UnityEngine;

// Turns the seated player's camera within small yaw and pitch limits.
public class PlayerCameraController : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private Camera playerCamera;

    [Header("Look")]
    [Tooltip("Degrees turned per pixel of mouse movement.")]
    [SerializeField, Min(0f)] private float mouseSensitivity = 0.1f;
    [Tooltip("Largest turn to the left or right, in degrees.")]
    [SerializeField, Range(0f, 90f)] private float maxYaw = 20f;
    [Tooltip("Largest tilt up or down, in degrees.")]
    [SerializeField, Range(0f, 90f)] private float maxPitch = 10f;

    private Quaternion _initialRotation;
    private float _yaw;
    private float _pitch;

    private void Awake()
    {
        if (playerCamera == null)
        {
            Debug.LogError("Player Camera is not assigned.", this);
            enabled = false;
            return;
        }

        _initialRotation = playerCamera.transform.localRotation;
    }

    public void Look(Vector2 lookDelta)
    {
        if (playerCamera == null) return;

        _yaw = Mathf.Clamp(_yaw + lookDelta.x * mouseSensitivity, -maxYaw, maxYaw);
        _pitch = Mathf.Clamp(_pitch + lookDelta.y * mouseSensitivity, -maxPitch, maxPitch);

        playerCamera.transform.localRotation = _initialRotation * Quaternion.Euler(-_pitch, _yaw, 0f);
    }
}
