using UnityEngine;

// Runs the round: start, countdown, cracks and result.
public class GameManager : MonoBehaviour
{
    [Header("Round")]
    [SerializeField, Min(1f)] private float roundDuration = 300f;
    [SerializeField] private GameConfig config;
    [SerializeField] private EndingDirector endingDirector;

    [Header("Egg")]
    [SerializeField] private Egg egg;
    [SerializeField] private PlayerController player;
    [SerializeField] private CrackChannel crackChannel;

    private const int MaxCracks = 3;
    private int _crackCount;

    public float RemainingTime { get; private set; }

    public GameState State { get; private set; }

    private void Awake()
    {
        RemainingTime = roundDuration;

        if (config == null || endingDirector == null || egg == null || player == null || crackChannel == null)
        {
            Debug.LogError("A required reference is not assigned.", this);
            enabled = false;
        }
    }

    [ContextMenu("Start Round")]
    public void StartRound()
    {
        if (!enabled) return;
        if (State != GameState.WaitingToStart) return;
        State = GameState.Playing;
        egg.Initialize(config);
        egg.ChangeState(new SleepingState(egg));

        Debug.Log("Game is started!");
    }

    private void Update()
    {
        if (State != GameState.Playing) return;

        RemainingTime = Mathf.Max(0f, RemainingTime - Time.deltaTime);
        egg.Tick(player.HeldDevice, Time.deltaTime);

        if (egg.Danger >= 1f) AddCrack();
        if (State == GameState.Lost) return;
        if (RemainingTime > 0f) return;

        State = GameState.Won;
        egg.ChangeState(new SleepingState(egg));
        endingDirector.PlayWon();
        Debug.Log("Round Won");
    }

    private void AddCrack()
    {
        _crackCount++;
        crackChannel.Raise(_crackCount);
        Debug.Log($"Crack {_crackCount}");

        if (_crackCount < MaxCracks)
        {
            egg.ChangeState(new SleepingState(egg));
            return;
        }

        egg.ChangeState(new HatchingState());
        State = GameState.Lost;
        endingDirector.PlayLost();
        Debug.Log("Round Lost");
    }
}
