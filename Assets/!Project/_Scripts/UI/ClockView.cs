using UnityEngine;
using TMPro;

public class ClockView : MonoBehaviour
{

    [SerializeField] private GameManager gameManager;
    [SerializeField] private TMP_Text clockText;

    private void Awake()
    {
        if (gameManager == null || clockText == null)
        {
            Debug.LogError("GameManager or CLockText is missing!");
            enabled = false;
            return;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        int seconds = Mathf.CeilToInt(gameManager.RemainingTime);

        float minutes = seconds / 60;
        float remaingingSeconds = seconds % 60;

        clockText.SetText("{0:00}:{1:00}", minutes, remaingingSeconds);
    }
}
