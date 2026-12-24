using UnityEngine;
using UnityEngine.InputSystem;

// Reads the player's input and passes it to the player's components.
[RequireComponent(typeof(PlayerCameraController))]
public class PlayerController : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference pressAction;
    [SerializeField] private InputActionReference pointAction;
    [SerializeField] private Camera playerCamera;

    private PlayerCameraController _cameraController;

    private void Awake()
    {
        _cameraController = GetComponent<PlayerCameraController>();

        if (pressAction == null || pointAction == null || playerCamera == null)
        {
            Debug.LogError("A required reference is not assigned.", this);
            enabled = false;
        }
    }

    private void Update()
    {
        _cameraController.Look(pointAction.action.ReadValue<Vector2>());

        if (pressAction.action.WasPressedThisFrame())
            PressButton();
    }

    private void PressButton()
    {
        Vector2 pointer = pointAction.action.ReadValue<Vector2>();
        Ray ray = playerCamera.ScreenPointToRay(pointer);

        if (!Physics.Raycast(ray, out RaycastHit hit)) return;
        if (hit.collider.TryGetComponent(out StartButton startButton)) startButton.Press();
    }
}
