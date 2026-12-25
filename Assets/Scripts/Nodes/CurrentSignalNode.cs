using RuntimeNodeEditor;

public class CurrentSignalNode : BehaviorNode
{
    public SocketOutput outputSocket;

    public override void Setup()
    {
        RegisterOutput(outputSocket, SocketType.Color);
        SetHeader("my color");
    }

    protected override int? Compute(FuzzySenses senses) => (int)senses.ownColor;
}
