// Represents an egg that needs the heater.
public class ColdState : SymptomState
{
    protected override DeviceType CorrectDevice => DeviceType.Heater;

    public ColdState(Egg egg) : base(egg) { }

    protected override IEggState CreateOvertreatedState()
    {
        return new HotState(_egg);
    }
}
