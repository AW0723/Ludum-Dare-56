using RuntimeNodeEditor;

public class SignalIsNode : DropdownNode
{
    public SocketInput signalInput;
    public SocketOutput boolOutput;

    public override void Setup()
    {
        RegisterInput(signalInput, SocketType.Color);
        RegisterOutput(boolOutput, SocketType.Boolean);
        SetHeader("color is");
        SetupDropdown<BehaviorTypes.Signal>();
    }

    protected override int? Compute(FuzzySenses senses)
    {
        int? color = Read(signalInput, senses);
        return color == null ? null : ToValue(color == dropdown.value);
    }
}
