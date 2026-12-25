using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Round")]
    [SerializeField, Min(1f)] private float roundDuration = 300f;

    [Header("Egg")]
    [SerializeField] private Egg egg;
    [SerializeField] private PlayerController player;
    [SerializeField, Min(0.1f)] private float restDuration = 3f;
    [SerializeField, Min(0.1f)] private float crackDuration = 12f;

    public float RemainingTime { get; private set; }

    public GameState State { get; private set; }

    private void Awake()
    {
        RemainingTime = roundDuration;

        if (egg == null || player == null)
        {
            Debug.LogError("Egg or player is not assigned.", this);
            enabled = false;
        }
    }

    [ContextMenu("Start Round")]
    public void StartRound()
    {
        if (!enabled) return;
        if (State != GameState.WaitingToStart) return;
        State = GameState.Playing;
        egg.SetPacing(restDuration, crackDuration);
        egg.ChangeState(new SleepingState(egg));

        Debug.Log("Game is started!");
    }

    private void Update()
    {
        if (State != GameState.Playing) return;

        RemainingTime = Mathf.Max(0f, RemainingTime - Time.deltaTime);
        egg.Tick(player.HeldDevice, Time.deltaTime);
        if (RemainingTime > 0f) return;

        State = GameState.Won;
        Debug.Log("Round Won");
    }
}
