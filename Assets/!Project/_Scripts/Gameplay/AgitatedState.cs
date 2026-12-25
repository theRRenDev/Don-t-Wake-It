// Represents an egg that needs the music box.
public class AgitatedState : SymptomState
{
    protected override DeviceType CorrectDevice => DeviceType.MusicBox;

    public AgitatedState(Egg egg) : base(egg) { }

    protected override IEggState CreateOvertreatedState()
    {
        return new AgitatedState(_egg);
    }
}
