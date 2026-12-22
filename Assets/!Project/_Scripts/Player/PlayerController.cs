using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerCameraController))]
public class PlayerController : MonoBehaviour
{

    [SerializeField] private InputActionReference lookAction;
    private PlayerCameraController cameraController;
    private InputAction lookInput;


    void Awake()
    {
        cameraController = GetComponent<PlayerCameraController>();

        if (lookAction == null || lookAction.action == null)
        {
            Debug.LogError("The lookAction is missing!");
            enabled = false;
            return;
        }

        lookInput = lookAction.action;
    }

    void Update()
    {
        Vector2 lookDelta = lookInput.ReadValue<Vector2>();
        cameraController.Look(lookDelta);
    }
}
