using UnityEngine;

public class StartButton : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    private void Awake() { if (gameManager == null) { Debug.LogError("The GameManager is missing!"); return; } }

    public void Press()
    {
        if (gameManager == null) return;
        gameManager.StartRound();
    }

}
