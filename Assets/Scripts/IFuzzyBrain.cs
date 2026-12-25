using static BehaviorTypes;

/// <summary>What a fuzzy will do during the next simulation step.</summary>
public struct FuzzyDecision
{
    public MovementType movement;
    public Signal color;
}

/// <summary>Decides what every fuzzy does. The node graph is the brain the player builds.</summary>
public interface IFuzzyBrain
{
    FuzzyDecision Decide(FuzzySenses senses);
}
