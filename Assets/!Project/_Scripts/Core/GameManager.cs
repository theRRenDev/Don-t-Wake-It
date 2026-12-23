using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class GameManager : MonoBehaviour
{
    [Header("Round")]
    [SerializeField, Min(1f)] private float roundDuraiton = 300f;
    public float RemeiningTime { get; private set; }

    public GameState State;

    private void Awake()
    {
        RemeiningTime = roundDuraiton;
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

        RemeiningTime = Mathf.Max(0f, RemeiningTime - Time.deltaTime);
        if (RemeiningTime > 0f) return;

        State = GameState.Won;
        Debug.Log("Round Won");
    }
}
