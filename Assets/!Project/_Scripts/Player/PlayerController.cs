using UnityEngine;
using UnityEngine.InputSystem;

// Reads the player's input and passes it to the player's components.
[RequireComponent(typeof(PlayerCameraController))]
public class PlayerController : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference lookAction;

    private PlayerCameraController _cameraController;

    private void Awake()
    {
        _cameraController = GetComponent<PlayerCameraController>();

        if (lookAction == null || lookAction.action == null)
        {
            Debug.LogError("Look Action is not assigned.", this);
            enabled = false;
        }
    }

    private void Update()
    {
        _cameraController.Look(lookAction.action.ReadValue<Vector2>());
    }
}
