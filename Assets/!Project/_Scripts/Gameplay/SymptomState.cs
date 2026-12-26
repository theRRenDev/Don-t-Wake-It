using UnityEngine;

// Shares the treatment, danger and release rules of every symptom.
public abstract class SymptomState : IEggState
{
    protected readonly Egg _egg;

    private float _treatmentDuration;
    private float _crackDuration;
    private float _releaseTime;
    private bool _isTreated;
    private bool _mustReleaseFirst;

    protected abstract DeviceType CorrectDevice { get; }

    protected SymptomState(Egg egg)
    {
        _egg = egg;
    }

    protected abstract IEggState CreateOvertreatedState();

    public void Enter()
    {
        _treatmentDuration = _egg.Config.GetRandomTreatmentDuration();
        _crackDuration = _egg.Config.GetCrackDuration(_egg.ElapsedTime);
        _mustReleaseFirst = true;
        _egg.SetTreatment(0f, 0f);
        Debug.Log($"{GetType().Name} started");
    }

    public void Tick(DeviceType heldDevice, float deltaTime)
    {
        // A device held since before this symptom must not treat it.
        if (heldDevice == DeviceType.None) _mustReleaseFirst = false;
        if (_mustReleaseFirst) heldDevice = DeviceType.None;

        if (_isTreated)
        {
            WaitForRelease(heldDevice, deltaTime);
            return;
        }

        float progress = _egg.Progress;
        float danger = _egg.Danger;

        if (heldDevice == CorrectDevice)
        {
            progress += deltaTime / _treatmentDuration;
            danger -= deltaTime / _treatmentDuration;
        }
        else
        {
            float speed = heldDevice == DeviceType.None ? 1f : 2f;
            progress -= 0.5f * deltaTime;
            danger += speed * deltaTime / _crackDuration;
        }

        _egg.SetTreatment(progress, danger);

        if (_egg.Progress < 1f) return;

        _isTreated = true;
        Debug.Log("Symptom is gone, release the button");
    }

    public void Exit() { }

    private void WaitForRelease(DeviceType heldDevice, float deltaTime)
    {
        if (heldDevice != CorrectDevice)
        {
            _egg.ChangeState(new SleepingState(_egg));
            return;
        }

        _releaseTime += deltaTime;
        if (_releaseTime > _egg.Config.ReleaseDuration) _egg.ChangeState(CreateOvertreatedState());
    }
}
