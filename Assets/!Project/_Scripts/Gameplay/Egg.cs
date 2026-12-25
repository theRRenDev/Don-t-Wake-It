using UnityEngine;

// Holds the egg's active state and the values its states share.
public class Egg : MonoBehaviour
{
    private IEggState _currentState;

    public float Progress { get; private set; }
    public float Danger { get; private set; }
    public float RestDuration { get; private set; }
    public float CrackDuration { get; private set; }

    public void SetPacing(float restDuration, float crackDuration)
    {
        RestDuration = restDuration;
        CrackDuration = crackDuration;
    }

    public void SetTreatment(float progress, float danger)
    {
        Progress = Mathf.Clamp01(progress);
        Danger = Mathf.Clamp01(danger);
    }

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
