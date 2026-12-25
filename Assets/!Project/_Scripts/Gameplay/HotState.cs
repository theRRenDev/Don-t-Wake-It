// Represents an egg that needs the fan.
public class HotState : SymptomState
{
    protected override DeviceType CorrectDevice => DeviceType.Fan;

    public HotState(Egg egg) : base(egg) { }

    protected override IEggState CreateOvertreatedState()
    {
        return new ColdState(_egg);
    }
}
