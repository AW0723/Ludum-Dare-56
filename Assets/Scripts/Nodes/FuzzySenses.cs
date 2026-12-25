using static BehaviorTypes;

/// <summary>What one fuzzy knows about itself and its closest neighbour at the start of a step.</summary>
public readonly struct FuzzySenses
{
    public readonly Signal ownColor;
    public readonly bool hasNeighbour;
    public readonly Signal neighbourColor;
    public readonly float neighbourDistance;

    public FuzzySenses(Fuzzy fuzzy, Fuzzy closest)
    {
        ownColor = fuzzy.signal;
        hasNeighbour = closest != null;
        neighbourColor = hasNeighbour ? closest.signal : ownColor;
        neighbourDistance = hasNeighbour ? (closest.Position - fuzzy.Position).magnitude : float.PositiveInfinity;
    }
}
