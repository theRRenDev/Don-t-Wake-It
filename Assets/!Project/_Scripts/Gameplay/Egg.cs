using UnityEngine;

public class Egg : MonoBehaviour
{
    private IEggState _currentState;

    public void ChangeState(IEggState newState)
    {
        if (_currentState != null) _currentState.Exit();
        _currentState = newState;
        _currentState.Enter();
    }

    public void Tick(DeviceType heldDevice, float deltaTime)
    {
        if (_currentState == null) return;
        _currentState.Tick(heldDevice, deltaTime);
    }
}
