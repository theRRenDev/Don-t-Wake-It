using UnityEngine;

public class Device : MonoBehaviour
{
    [SerializeField] private DeviceType type;
    public DeviceType Type => type;
}
