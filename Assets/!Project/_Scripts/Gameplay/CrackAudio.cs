using UnityEngine;

// Plays the crack sound each time the egg cracks.
[RequireComponent(typeof(AudioSource))]
public class CrackAudio : MonoBehaviour
{
    [SerializeField] private CrackChannel crackChannel;
    [SerializeField] private AudioClip crackClip;

    private AudioSource _audioSource;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        if (crackChannel == null || crackClip == null)
        {
            Debug.LogError("Crack Channel or Crack Clip is not assigned.", this);
            return;
        }

        crackChannel.OnCracked += PlayCrack;
    }

    private void OnDisable()
    {
        if (crackChannel != null) crackChannel.OnCracked -= PlayCrack;
    }

    private void PlayCrack(int crackCount)
    {
        _audioSource.PlayOneShot(crackClip);
    }
}
