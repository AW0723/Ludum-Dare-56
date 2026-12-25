using RuntimeNodeEditor;

public class SignalNode : DropdownNode
{
    public SocketOutput outputSocket;

    public override void Setup()
    {
        RegisterOutput(outputSocket, SocketType.Color);
        SetHeader("color");
        SetupDropdown<BehaviorTypes.Signal>();
    }

    protected override int? Compute(FuzzySenses senses) => dropdown.value;
}
