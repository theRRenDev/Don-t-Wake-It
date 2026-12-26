using UnityEngine;

// Holds the balance values of a round.
[CreateAssetMenu(fileName = "data_game-config", menuName = "Game/Game Config")]
public class GameConfig : ScriptableObject
{
    [System.Serializable]
    private struct MinuteSettings
    {
        [Min(0.1f)] public float minRest;
        [Min(0.1f)] public float maxRest;
        [Min(0.1f)] public float crackDuration;
    }

    [Tooltip("One row per elapsed minute. The last row also covers any later time.")]
    [SerializeField] private MinuteSettings[] minutes =
    {
        new MinuteSettings { minRest = 8f, maxRest = 12f, crackDuration = 12f },
        new MinuteSettings { minRest = 6f, maxRest = 9f, crackDuration = 10f },
        new MinuteSettings { minRest = 4f, maxRest = 7f, crackDuration = 8f },
        new MinuteSettings { minRest = 3f, maxRest = 5f, crackDuration = 7f },
        new MinuteSettings { minRest = 2f, maxRest = 4f, crackDuration = 6f }
    };

    [Header("Treatment")]
    [SerializeField, Min(0.1f)] private float minTreatmentDuration = 2f;
    [SerializeField, Min(0.1f)] private float maxTreatmentDuration = 4f;
    [Tooltip("Seconds the player has to release the button after a symptom is gone.")]
    [SerializeField, Min(0f)] private float releaseDuration = 1f;

    public float ReleaseDuration => releaseDuration;

    public float GetRandomRestDuration(float elapsedTime)
    {
        MinuteSettings settings = GetSettings(elapsedTime);
        return Random.Range(settings.minRest, settings.maxRest);
    }

    public float GetCrackDuration(float elapsedTime)
    {
        return GetSettings(elapsedTime).crackDuration;
    }

    public float GetRandomTreatmentDuration()
    {
        return Random.Range(minTreatmentDuration, maxTreatmentDuration);
    }

    private MinuteSettings GetSettings(float elapsedTime)
    {
        int minute = Mathf.FloorToInt(elapsedTime / 60f);
        return minutes[Mathf.Min(minute, minutes.Length - 1)];
    }
}
