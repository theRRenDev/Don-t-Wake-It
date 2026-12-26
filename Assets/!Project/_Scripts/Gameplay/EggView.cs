using UnityEngine;

// Shows the egg's symptom through the shell's movement and steam.
public class EggView : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private Egg egg;
    [Tooltip("Moving part of the egg. Its pivot must be at the base.")]
    [SerializeField] private Transform shell;
    [SerializeField] private ParticleSystem steam;

    [Header("Cold")]
    [Tooltip("Largest sideways shake, in meters.")]
    [SerializeField, Min(0f)] private float shiverDistance = 0.03f;
    [SerializeField, Min(0f)] private float shiversPerSecond = 6f;

    [Header("Hot")]
    [Tooltip("Largest change in height. 0.03 means 3 percent.")]
    [SerializeField, Min(0f)] private float pulseAmount = 0.03f;
    [SerializeField, Min(0f)] private float pulsesPerSecond = 1f;

    [Header("Agitated")]
    [Tooltip("Largest tilt to each side, in degrees.")]
    [SerializeField, Min(0f)] private float rockAngle = 12f;
    [SerializeField, Min(0f)] private float rocksPerSecond = 2f;

    [Header("Strength")]
    [Tooltip("Weakest movement while the symptom is not fully treated.")]
    [SerializeField, Range(0f, 1f)] private float minStrength = 0.15f;

    private Vector3 _restPosition;
    private Quaternion _restRotation;
    private Vector3 _restScale;

    private void Awake()
    {
        if (egg == null || shell == null || steam == null)
        {
            Debug.LogError("A required reference is not assigned.", this);
            enabled = false;
            return;
        }

        _restPosition = shell.localPosition;
        _restRotation = shell.localRotation;
        _restScale = shell.localScale;
    }

    private void LateUpdate()
    {
        IEggState state = egg.CurrentState;
        SetSteam(state is HotState && egg.Progress < 1f);

        // After the last crack the shell stays frozen in its current pose.
        if (state is HatchingState) return;

        shell.localPosition = _restPosition;
        shell.localRotation = _restRotation;
        shell.localScale = _restScale;

        if (state is ColdState) Shiver();
        if (state is HotState) Pulse();
        if (state is AgitatedState) Rock();
    }

    private void Shiver()
    {
        shell.localPosition += Vector3.forward * (shiverDistance * GetWave(shiversPerSecond));
    }

    private void Pulse()
    {
        float height = 1f + pulseAmount * GetWave(pulsesPerSecond);
        shell.localScale = Vector3.Scale(_restScale, new Vector3(1f, height, 1f));
    }

    private void Rock()
    {
        shell.localRotation = _restRotation * Quaternion.Euler(rockAngle * GetWave(rocksPerSecond), 0f, 0f);
    }

    private float GetWave(float cyclesPerSecond)
    {
        return GetStrength() * Mathf.Sin(2f * Mathf.PI * cyclesPerSecond * Time.time);
    }

    private float GetStrength()
    {
        if (egg.Progress >= 1f) return 0f;

        float strength = (0.4f + 0.6f * egg.Danger) * (1f - egg.Progress);
        return Mathf.Max(minStrength, strength);
    }

    private void SetSteam(bool isOn)
    {
        if (isOn == steam.isEmitting) return;

        if (isOn) steam.Play();
        else steam.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }
}
