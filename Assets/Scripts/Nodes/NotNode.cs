using RuntimeNodeEditor;

public class NotNode : BehaviorNode
{
    public SocketInput input;
    public SocketOutput output;

    public override void Setup()
    {
        RegisterInput(input, SocketType.Boolean);
        RegisterOutput(output, SocketType.Boolean);
        SetHeader("not");
    }

    protected override int? Compute(FuzzySenses senses)
    {
        int? value = Read(input, senses);
        return value == null ? null : ToValue(value == 0);
    }
}
