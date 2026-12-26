using UnityEngine;

// Shows one more crack on the shell each time the egg cracks.
public class ShellDamageView : MonoBehaviour
{
    [SerializeField] private CrackChannel crackChannel;
    [Tooltip("Crack visuals in the order they appear.")]
    [SerializeField] private GameObject[] cracks;

    private void Awake()
    {
        ShowCracks(0);
    }

    private void OnEnable()
    {
        if (crackChannel == null)
        {
            Debug.LogError("Crack Channel is not assigned.", this);
            return;
        }

        crackChannel.OnCracked += ShowCracks;
    }

    private void OnDisable()
    {
        if (crackChannel != null) crackChannel.OnCracked -= ShowCracks;
    }

    private void ShowCracks(int crackCount)
    {
        for (int i = 0; i < cracks.Length; i++)
            cracks[i].SetActive(i < crackCount);
    }
}
