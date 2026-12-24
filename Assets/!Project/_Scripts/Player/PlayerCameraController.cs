using UnityEngine;

// Turns the seated player's camera within small yaw and pitch limits.
public class PlayerCameraController : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private Camera playerCamera;

    [Header("Look")]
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

    public void Look(Vector2 pointerPosition)
    {
        if (playerCamera == null) return;

        float ratioX = pointerPosition.x / playerCamera.pixelWidth;
        float offsetX = Mathf.Clamp(ratioX * 2f - 1f, -1f, 1f);
        _yaw = offsetX * maxYaw;

        float ratioY = pointerPosition.y / playerCamera.pixelHeight;
        float offsetY = Mathf.Clamp(ratioY * 2f - 1f, -1f, 1f);
        _pitch = offsetY * maxPitch;

        playerCamera.transform.localRotation = _initialRotation * Quaternion.Euler(-_pitch, _yaw, 0f);
    }
}
