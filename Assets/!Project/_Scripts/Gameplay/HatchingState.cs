using UnityEngine;

// Freezes the egg after the final crack.
public class HatchingState : IEggState
{
    public void Enter()
    {
        Debug.Log("The egg is hatching");
    }

    public void Tick(DeviceType heldDevice, float deltaTime) { }

    public void Exit() { }
}
