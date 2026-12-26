using UnityEngine;

// Plays the symptom sound and a heartbeat that follows the danger.
public class EggAudio : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private Egg egg;
    [Tooltip("Looping source for the symptom sounds.")]
    [SerializeField] private AudioSource symptomSource;
    [SerializeField] private AudioSource heartbeatSource;

    [Header("Clips")]
    [SerializeField] private AudioClip coldClip;
    [SerializeField] private AudioClip hotClip;
    [SerializeField] private AudioClip agitatedClip;
    [SerializeField] private AudioClip heartbeatClip;

    [Header("Heartbeat")]
    [Tooltip("Seconds between beats when there is no danger.")]
    [SerializeField, Min(0.1f)] private float slowestBeat = 1.2f;
    [Tooltip("Seconds between beats just before a crack.")]
    [SerializeField, Min(0.1f)] private float fastestBeat = 0.4f;

    private float _timeSinceBeat;

    private void Awake()
    {
        if (egg == null || symptomSource == null || heartbeatSource == null)
        {
            Debug.LogError("A required reference is not assigned.", this);
            enabled = false;
        }
    }

    private void LateUpdate()
    {
        AudioClip clip = GetSymptomClip();
        PlaySymptom(clip);

        if (clip == null) _timeSinceBeat = 0f;
        else PlayHeartbeat();
    }

    private AudioClip GetSymptomClip()
    {
        // Silence tells the player that the treatment is complete.
        if (egg.Progress >= 1f) return null;

        IEggState state = egg.CurrentState;
        if (state is ColdState) return coldClip;
        if (state is HotState) return hotClip;
        if (state is AgitatedState) return agitatedClip;
        return null;
    }

    private void PlaySymptom(AudioClip clip)
    {
        float strength = (0.4f + 0.6f * egg.Danger) * (1f - egg.Progress);
        symptomSource.volume = Mathf.Max(0.1f, strength);

        if (symptomSource.clip == clip) return;

        symptomSource.Stop();
        symptomSource.clip = clip;
        if (clip != null) symptomSource.Play();
    }

    private void PlayHeartbeat()
    {
        _timeSinceBeat += Time.deltaTime;
        if (_timeSinceBeat < Mathf.Lerp(slowestBeat, fastestBeat, egg.Danger)) return;

        _timeSinceBeat = 0f;
        heartbeatSource.PlayOneShot(heartbeatClip, Mathf.Lerp(0.3f, 1f, egg.Danger));
    }
}
