using RuntimeNodeEditor;
using static BehaviorTypes;

/// <summary>The end of the graph: whatever reaches it is what the fuzzies do.</summary>
public class BehaviorOutputNode : BehaviorNode, IFuzzyBrain
{
    public SocketInput movementInput;
    public SocketInput signalInput;

    public override void Setup()
    {
        RegisterInput(movementInput, SocketType.Movement);
        RegisterInput(signalInput, SocketType.Color);
        SetHeader("behavior");
    }

    // With nothing connected a fuzzy stands still and keeps its color.
    public FuzzyDecision Decide(FuzzySenses senses)
    {
        return new FuzzyDecision
        {
            movement = (MovementType)(Read(movementInput, senses) ?? (int)MovementType.Idle),
            color = (Signal)(Read(signalInput, senses) ?? (int)senses.ownColor),
        };
    }

    protected override int? Compute(FuzzySenses senses) => null;
}
