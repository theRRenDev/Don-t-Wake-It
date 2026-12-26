using System.Collections;
using TMPro;
using UnityEngine;

// Plays the lost and won endings.
public class EndingDirector : MonoBehaviour
{
    [Header("Screen")]
    [SerializeField] private CanvasGroup blackScreen;
    [SerializeField] private TMP_Text resultText;

    [Header("Room")]
    [Tooltip("Sources that go silent when the round ends.")]
    [SerializeField] private AudioSource[] roomSources;

    [Header("Lost")]
    [SerializeField] private AudioSource endingSource;
    [SerializeField] private AudioClip shellBreakClip;
    [SerializeField] private AudioClip screamClip;
    [Tooltip("Seconds of silence before the lights go out.")]
    [SerializeField, Min(0f)] private float silenceDuration = 2f;

    [Header("Won")]
    [Tooltip("Placed behind the player.")]
    [SerializeField] private AudioSource doorSource;
    [SerializeField] private AudioClip doorUnlockClip;
    [SerializeField] private Light extractionLight;
    [Tooltip("Seconds the green light shows before the fade.")]
    [SerializeField, Min(0f)] private float greenLightDuration = 2.5f;
    [SerializeField, Min(0.1f)] private float fadeDuration = 2f;

    private void Awake()
    {
        if (blackScreen == null || resultText == null || endingSource == null || doorSource == null
            || shellBreakClip == null || screamClip == null || doorUnlockClip == null || extractionLight == null)
        {
            Debug.LogError("A required reference is not assigned.", this);
            enabled = false;
            return;
        }

        blackScreen.alpha = 0f;
        resultText.text = "";
        extractionLight.enabled = false;
    }

    public void PlayLost()
    {
        if (!enabled) return;

        SilenceRoom();
        StartCoroutine(LostSequence());
    }

    public void PlayWon()
    {
        if (!enabled) return;

        SilenceRoom();
        StartCoroutine(WonSequence());
    }

    private IEnumerator LostSequence()
    {
        yield return new WaitForSecondsRealtime(silenceDuration);

        blackScreen.alpha = 1f;
        endingSource.PlayOneShot(shellBreakClip);
        yield return new WaitForSecondsRealtime(shellBreakClip.length);

        endingSource.PlayOneShot(screamClip);
        yield return new WaitForSecondsRealtime(screamClip.length);

        resultText.text = "CONTAINMENT FAILED.";
    }

    private IEnumerator WonSequence()
    {
        doorSource.PlayOneShot(doorUnlockClip);
        yield return new WaitForSecondsRealtime(doorUnlockClip.length);

        extractionLight.enabled = true;
        yield return new WaitForSecondsRealtime(greenLightDuration);

        while (blackScreen.alpha < 1f)
        {
            blackScreen.alpha += Time.unscaledDeltaTime / fadeDuration;
            yield return null;
        }

        resultText.text = "CONTAINMENT SUCCESSFUL.";
    }

    private void SilenceRoom()
    {
        foreach (AudioSource source in roomSources) source.Stop();
    }
}
