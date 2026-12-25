using RuntimeNodeEditor;

public class MovementNode : BehaviorNode
{
    public BehaviorTypes.MovementType movementType;
    public SocketOutput outputSocket;

    public override void Setup()
    {
        RegisterOutput(outputSocket, SocketType.Movement);
    }

    protected override int? Compute(FuzzySenses senses) => (int)movementType;
}
