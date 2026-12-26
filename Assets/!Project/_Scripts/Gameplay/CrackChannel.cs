using System;
using UnityEngine;

// Announces egg cracks to any listener.
[CreateAssetMenu(fileName = "data_crack-channel", menuName = "Game/Crack Channel")]
public class CrackChannel : ScriptableObject
{
    public event Action<int> OnCracked;

    public void Raise(int crackCount)
    {
        OnCracked?.Invoke(crackCount);
    }
}
