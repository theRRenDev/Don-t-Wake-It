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

    public DeviceType HeldDevice { get; private set; }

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
        if (HeldDevice == DeviceType.None)
            _cameraController.Look(pointAction.action.ReadValue<Vector2>());

        if (pressAction.action.WasPressedThisFrame())
            PressButton();

        if (pressAction.action.WasReleasedThisFrame())
            HeldDevice = DeviceType.None;
    }

    private void PressButton()
    {
        Vector2 pointer = pointAction.action.ReadValue<Vector2>();
        Ray ray = playerCamera.ScreenPointToRay(pointer);

        if (!Physics.Raycast(ray, out RaycastHit hit)) return;
        if (hit.collider.TryGetComponent(out StartButton startButton)) startButton.Press();

        if (hit.collider.TryGetComponent(out Device device)) HeldDevice = device.Type;
    }
}
