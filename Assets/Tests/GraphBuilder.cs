using System;
using System.Collections.Generic;
using RuntimeNodeEditor;
using UnityEngine;
using static BehaviorTypes;

/// <summary>
/// Builds real node graphs from short text, for example "sw(near(3),away,toward)".
/// An underscore is an input left empty; repeated parts share one node. "swc" is a switch between
/// colors, for when both of its inputs are empty.
/// </summary>
public class GraphBuilder
{
    private readonly NodeGraph graph;
    private readonly List<NodeKind> allowed;
    private readonly Dictionary<string, SocketOutput> built = new Dictionary<string, SocketOutput>();

    public GraphBuilder(NodeGraph graph, List<NodeKind> allowed)
    {
        this.graph = graph;
        this.allowed = allowed;
    }

    public void Connect(string text, SocketInput input)
    {
        SocketOutput output = Build(text);
        if (output != null) { graph.Connect(input, output); }
    }

    private SocketOutput Build(string text)
    {
        if (text == "_") { return null; }
        if (built.TryGetValue(text, out SocketOutput existing)) { return existing; }

        SplitCall(text, out string name, out List<string> args);
        SocketOutput output = Create(name, args);
        built.Add(text, output);
        return output;
    }

    private SocketOutput Create(string name, List<string> args)
    {
        switch (name)
        {
            case "toward": return Make<MovementNode>(NodeKind.MoveTowards).outputSocket;
            case "away": return Make<MovementNode>(NodeKind.MoveAway).outputSocket;
            case "cw": return Make<MovementNode>(NodeKind.OrbitClockwise).outputSocket;
            case "ccw": return Make<MovementNode>(NodeKind.OrbitCounterClockwise).outputSocket;
            case "mine": return Make<CurrentSignalNode>(NodeKind.CurrentColor).outputSocket;
            case "closest": return Make<NeighbourSignalNode>(NodeKind.ClosestColor).outputSocket;
            case "near":
                var near = Make<HasFriendInRadiusNode>(NodeKind.HasFuzzyInRadius);
                near.radiusField.onEndEdit.Invoke(args[0]);
                return near.outputSocket;
            case "is":
                var colorIs = Make<SignalIsNode>(NodeKind.ColorIs);
                colorIs.dropdown.value = (int)Enum.Parse(typeof(Signal), args[1]);
                Connect(args[0], colorIs.signalInput);
                return colorIs.boolOutput;
            case "not":
                var not = Make<NotNode>(NodeKind.Not);
                Connect(args[0], not.input);
                return not.output;
            case "and":
            case "or":
                var logic = Make<LogicNode>(NodeKind.Logic);
                logic.dropdown.value = name == "and" ? 0 : 1;
                Connect(args[0], logic.firstInput);
                Connect(args[1], logic.secondInput);
                return logic.output;
            case "sw":
            case "swc":
                var sw = Make<SwitchNode>(NodeKind.Switch);
                SocketOutput whenTrue = Build(args[1]);
                SocketOutput whenFalse = Build(args[2]);
                SocketOutput either = whenTrue != null ? whenTrue : whenFalse;
                sw.dropdown.value = (int)(either != null ? either.socketType : name == "swc" ? SocketType.Color : SocketType.Movement);
                Connect(args[0], sw.booleanInput);
                Connect(args[1], sw.trueInput);
                Connect(args[2], sw.falseInput);
                return sw.switchOutput;
            default:
                var color = Make<SignalNode>(NodeKind.Color);
                color.dropdown.value = (int)Enum.Parse(typeof(Signal), name);
                return color.outputSocket;
        }
    }

    private T Make<T>(NodeKind kind) where T : Node
    {
        if (!allowed.Contains(kind)) { throw new InvalidOperationException(kind + " is not allowed in this level"); }
        return (T)graph.Create(NodeCatalog.Get(kind).prefabPath, Vector2.zero);
    }

    private static void SplitCall(string text, out string name, out List<string> args)
    {
        args = new List<string>();
        int open = text.IndexOf('(');
        name = open < 0 ? text : text.Substring(0, open);
        if (open < 0) { return; }

        int depth = 0;
        int start = open + 1;
        for (int i = open; i < text.Length; i++)
        {
            if (text[i] == '(') { depth++; }
            if (text[i] == ')') { depth--; }
            bool ends = depth == 0 || (depth == 1 && text[i] == ',');
            if (!ends) { continue; }
            args.Add(text.Substring(start, i - start));
            start = i + 1;
        }
    }
}
