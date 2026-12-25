using RuntimeNodeEditor;
using UnityEngine;

/// <summary>
/// Base class for every node a player can place. A node is asked for its value, for one fuzzy at a
/// time, and asks the nodes connected to its inputs in turn. Values are movements, colors or booleans
/// passed as ints; null means "not connected, no answer".
/// </summary>
public abstract class BehaviorNode : Node
{
    // The socket squares are small, so their clickable area reaches a bit further.
    private static readonly Vector4 SocketPadding = Vector4.one * -8f;

    private bool isEvaluating;

    public int? Evaluate(FuzzySenses senses)
    {
        // A loop of switches would otherwise ask itself forever.
        if (isEvaluating) { return null; }

        isEvaluating = true;
        int? value = Compute(senses);
        isEvaluating = false;
        return value;
    }

    protected abstract int? Compute(FuzzySenses senses);

    protected static int? Read(SocketInput input, FuzzySenses senses)
    {
        if (!input.HasConnection()) { return null; }
        var source = input.Connections[0].output.OwnerNode as BehaviorNode;
        return source == null ? null : source.Evaluate(senses);
    }

    protected static int? ToValue(bool value) => value ? 1 : 0;

    protected void RegisterInput(SocketInput input, SocketType type)
    {
        input.connectionType = ConnectionType.Single;
        input.SetSocketType(type);
        input.handleImage.raycastPadding = SocketPadding;
        Register(input);
    }

    protected void RegisterOutput(SocketOutput output, SocketType type)
    {
        output.connectionType = ConnectionType.Multiple;
        output.SetSocketType(type);
        output.handleImage.raycastPadding = SocketPadding;
        Register(output);
    }
}
