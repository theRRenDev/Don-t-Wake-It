using UnityEngine;

public class PlayerCameraController : MonoBehaviour
{

    private Camera playerCamera;

    private float mouseX, mouseY;
    private float mouseSensitivity = 0.1f;
    private float mouseX_YAW = 0;
    private float mouseY_Pitch = 0;

    private float maxMouseX = 20;
    private float maxMouseY = 10;
    private Quaternion initialCameraRotation;

    void Start()
    {
        Initialize();
    }

    public void Look(Vector2 lookVector)
    {
        if (playerCamera == null) return;

        mouseX = lookVector.x * mouseSensitivity;
        mouseY = lookVector.y * mouseSensitivity;

        mouseX_YAW = Mathf.Clamp(mouseX_YAW + mouseX, -maxMouseX, maxMouseX);
        mouseY_Pitch = Mathf.Clamp(mouseY_Pitch + mouseY, -maxMouseY, maxMouseY);

        Quaternion lookRotation = Quaternion.Euler(-mouseY_Pitch, mouseX_YAW, 0f);
        playerCamera.transform.localRotation = initialCameraRotation * lookRotation;

    }

    public void Initialize()
    {
        playerCamera = Camera.main;
        if (playerCamera == null) { Debug.LogError("The camera is missing!"); return; }

        initialCameraRotation = playerCamera.transform.localRotation;
    }
}
