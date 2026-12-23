using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Round")]
    [SerializeField, Min(1f)] private float roundDuration = 300f;
    public float RemainingTime { get; private set; }

    public GameState State { get; private set; }

    private void Awake()
    {
        RemainingTime = roundDuration;
    }

    [ContextMenu("Start Round")]
    public void StartRound()
    {
        if (State != GameState.WaitingToStart) return;
        State = GameState.Playing;

        Debug.Log("Game is started!");
    }

    private void Update()
    {
        if (State != GameState.Playing) return;

        RemainingTime = Mathf.Max(0f, RemainingTime - Time.deltaTime);
        if (RemainingTime > 0f) return;

        State = GameState.Won;
        Debug.Log("Round Won");
    }
}
