using System.Collections.Generic;
using UnityEngine;

// Level assets store these numbers, so only ever add to the end.
public enum NodeKind
{
    MoveTowards,
    MoveAway,
    Idle,
    HasFuzzyInRadius,
    Switch,
    CurrentColor,
    ColorIs,
    Color,
    OrbitClockwise,
    OrbitCounterClockwise,
    ClosestColor,
    Not,
    Logic,
}

public class NodeInfo
{
    public readonly string prefabPath;
    public readonly string category;
    public readonly string label;
    public readonly Color tint;

    public NodeInfo(string prefab, string category, string label, Color tint)
    {
        prefabPath = "Nodes/" + prefab;
        this.category = category;
        this.label = label;
        this.tint = tint;
    }
}

/// <summary>Where each node's prefab lives and how it is shown in the palette and the right click menu.</summary>
public static class NodeCatalog
{
    public const string OutputPath = "Nodes/BehaviorOutputNode";

    // The same hues as the sockets, so the palette hints at what plugs in where.
    private static readonly Color Movement = new Color32(0x80, 0xE0, 0x2F, 0xFF);
    private static readonly Color Colors = new Color32(0xFF, 0xD6, 0x00, 0xFF);
    private static readonly Color Boolean = new Color32(0xFF, 0x79, 0xB9, 0xFF);
    private static readonly Color Neutral = new Color32(0xC8, 0xD4, 0xDE, 0xFF);

    private static readonly Dictionary<NodeKind, NodeInfo> infos = new Dictionary<NodeKind, NodeInfo>
    {
        { NodeKind.MoveTowards, new NodeInfo("MoveTowardsClosestNode", "movement", "move towards", Movement) },
        { NodeKind.MoveAway, new NodeInfo("MoveAwayClosestNode", "movement", "move away", Movement) },
        { NodeKind.Idle, new NodeInfo("IdleNode", "movement", "idle", Movement) },
        { NodeKind.OrbitClockwise, new NodeInfo("OrbitClockwiseNode", "movement", "orbit clockwise", Movement) },
        { NodeKind.OrbitCounterClockwise, new NodeInfo("OrbitCounterClockwiseNode", "movement", "orbit counter", Movement) },
        { NodeKind.HasFuzzyInRadius, new NodeInfo("HasFriendInRadiusNode", "detection", "has fuzzy in radius", Boolean) },
        { NodeKind.ColorIs, new NodeInfo("SignalIsNode", "detection", "color is", Boolean) },
        { NodeKind.Not, new NodeInfo("NotNode", "detection", "not", Boolean) },
        { NodeKind.Logic, new NodeInfo("LogicNode", "detection", "and / or", Boolean) },
        { NodeKind.CurrentColor, new NodeInfo("CurrentSignalNode", "color", "my color", Colors) },
        { NodeKind.ClosestColor, new NodeInfo("NeighbourSignalNode", "color", "closest color", Colors) },
        { NodeKind.Color, new NodeInfo("SignalNode", "color", "color", Colors) },
        { NodeKind.Switch, new NodeInfo("SwitchNode", "operation", "switch", Neutral) },
    };

    public static NodeInfo Get(NodeKind kind) => infos[kind];
}
