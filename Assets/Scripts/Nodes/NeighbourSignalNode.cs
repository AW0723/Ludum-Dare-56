using RuntimeNodeEditor;

public class NeighbourSignalNode : BehaviorNode
{
    public SocketOutput outputSocket;

    public override void Setup()
    {
        RegisterOutput(outputSocket, SocketType.Color);
        SetHeader("closest color");
    }

    protected override int? Compute(FuzzySenses senses) => (int)senses.neighbourColor;
}
