using RuntimeNodeEditor;
using UnityEngine;
using UnityEngine.EventSystems;

public class BehaviorNodeEditor : NodeEditor
{
    private int level;
    private string savePath;
    private BehaviorOutputNode outputNode;

    public void StartEditor(NodeGraph graph, int level)
    {
        this.level = level;
        StartEditor(graph);
    }

    public override void StartEditor(NodeGraph graph)
    {
        base.StartEditor(graph);

        savePath = Application.dataPath + "/Resources/LevelGraphs/BehaviorGraph.json";
        string levelPath = "LevelGraphs/Level" + level.ToString();
        LoadGraphFromResources(levelPath);

        Events.OnGraphPointerClickEvent += OnGraphPointerClick;
        Events.OnNodePointerClickEvent += OnNodePointerClick;
        Events.OnConnectionPointerClickEvent += OnNodeConnectionPointerClick;
        FuzzyManager.instance.resetSimulation.AddListener(OnResetSimulation);
        FuzzyManager.instance.startSimulation.AddListener(OnStartSimulation);

        Graph.SetSize(Vector2.one * 5000);
    }

    private void OnResetSimulation()
    {
        Graph.ResetOutputs();
        EnableEditor();
    }

    private void OnStartSimulation(Fuzzy _f)
    {
        DisableEditor();
    }

    private void SaveGraph(string savePath)
    {
        CloseContextMenu();
        Graph.SaveFile(savePath);
    }

    private void LoadGraphFromPath(string savePath)
    {
        CloseContextMenu();
        Graph.Clear();
        Graph.LoadFileFromPath(savePath);
    }

    private void LoadGraphFromResources(string loadPath)
    {
        CloseContextMenu();
        Graph.Clear();
        Graph.LoadFileFromResources(loadPath);
    }

    private void OnGraphPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            CloseContextMenu();
        }
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            var ctx = GetLevelCreateNodeContextMenu(level);
            if (ctx != null)
            {
                SetContextMenu(ctx);
                DisplayContextMenu();
            }
        }
    }

    private void OnNodePointerClick(Node node, PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            var ctx = new ContextMenuBuilder()
                .Add("duplicate", () => DuplicateNode(node))
                .Add("clear connections", () => ClearConnections(node))
                .Add("delete", () => DeleteNode(node))
                .Build();

            SetContextMenu(ctx);
            DisplayContextMenu();
        }
    }

    private void OnNodeConnectionPointerClick(string connId, PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            var ctx = new ContextMenuBuilder()
            .Add("clear connection", () => DisconnectConnection(connId))
            .Build();

            SetContextMenu(ctx);
            DisplayContextMenu();
        }
    }

    private void DuplicateNode(Node node)
    {
        Graph.Duplicate(node);
        CloseContextMenu();
    }

    private void ClearConnections(Node node)
    {
        Graph.ClearConnectionsOf(node);
        CloseContextMenu();
    }

    private void AddNode(string prefabPath)
    {
        Node node = Graph.Create(prefabPath);
        // TODO: show warning when an output node already exists
        if(node.GetType() == typeof(BehaviorOutputNode))
        {
            outputNode = (BehaviorOutputNode)node;
        }
    }

    private void DeleteNode(Node node)
    {
        Graph.Delete(node);
        CloseContextMenu();
    }

    private void DisconnectConnection(string line_id)
    {
        Graph.Disconnect(line_id);
        CloseContextMenu();
    }

    private ContextItemData GetLevelCreateNodeContextMenu(int level)
    {
        // TODO: move this to somewhere else
        switch (level)
        {
            case 1:
            case 2:
            case 3:
                return new ContextMenuBuilder()
                    .Add("movement/move towards", () => AddNode("Nodes/MoveTowardsClosestNode"))
                    .Add("movement/move away", () => AddNode("Nodes/MoveAwayClosestNode"))
                    .Add("movement/idle", () => AddNode("Nodes/IdleNode"))
                    .Add("output/behavior", () => AddNode("Nodes/BehaviorOutputNode"))
                    .Build();
            case 4:
            case 5:
                return new ContextMenuBuilder()
                    .Add("movement/move away", () => AddNode("Nodes/MoveAwayClosestNode"))
                    .Add("movement/move towards", () => AddNode("Nodes/MoveTowardsClosestNode"))
                    .Add("movement/idle", () => AddNode("Nodes/IdleNode"))
                    .Add("detection/has fuzzy in radius", () => AddNode("Nodes/HasFriendInRadiusNode"))
                    .Add("operation/switch", () => AddNode("Nodes/SwitchNode"))
                    .Add("output/behavior", () => AddNode("Nodes/BehaviorOutputNode"))
                    .Build();
            case 6:
            case 7:
            case 8:
                return new ContextMenuBuilder()
                    .Add("movement/move away", () => AddNode("Nodes/MoveAwayClosestNode"))
                    .Add("movement/move towards", () => AddNode("Nodes/MoveTowardsClosestNode"))
                    .Add("movement/idle", () => AddNode("Nodes/IdleNode"))
                    .Add("color/current color", () => AddNode("Nodes/CurrentSignalNode"))
                    .Add("color/color is", () => AddNode("Nodes/SignalIsNode"))
                    .Add("detection/has fuzzy in radius", () => AddNode("Nodes/HasFriendInRadiusNode"))
                    .Add("operation/switch", () => AddNode("Nodes/SwitchNode"))
                    .Add("output/behavior", () => AddNode("Nodes/BehaviorOutputNode"))
                    .Build();
            case 9:
                return new ContextMenuBuilder()
                    .Add("movement/move away", () => AddNode("Nodes/MoveAwayClosestNode"))
                    .Add("movement/move towards", () => AddNode("Nodes/MoveTowardsClosestNode"))
                    .Add("movement/idle", () => AddNode("Nodes/IdleNode"))
                    .Add("color/current color", () => AddNode("Nodes/CurrentSignalNode"))
                    .Add("color/color", () => AddNode("Nodes/SignalNode"))
                    .Add("color/color is", () => AddNode("Nodes/SignalIsNode"))
                    .Add("detection/has fuzzy in radius", () => AddNode("Nodes/HasFriendInRadiusNode"))
                    .Add("operation/switch", () => AddNode("Nodes/SwitchNode"))
                    .Add("output/behavior", () => AddNode("Nodes/BehaviorOutputNode"))
                    .Build();
            default:
                return new ContextMenuBuilder()
                    //.Add("closest friend", () => AddNode("Nodes/ClosestFriendNode"))
                    .Add("movement/move away", () => AddNode("Nodes/MoveAwayClosestNode"))
                    .Add("movement/move towards", () => AddNode("Nodes/MoveTowardsClosestNode"))
                    .Add("movement/idle", () => AddNode("Nodes/IdleNode"))
                    .Add("color/current color", () => AddNode("Nodes/CurrentSignalNode"))
                    .Add("color/color", () => AddNode("Nodes/SignalNode"))
                    .Add("color/color is", () => AddNode("Nodes/SignalIsNode"))
                    .Add("detection/has fuzzy in radius", () => AddNode("Nodes/HasFriendInRadiusNode"))
                    .Add("operation/switch", () => AddNode("Nodes/SwitchNode"))
                    .Add("output/behavior", () => AddNode("Nodes/BehaviorOutputNode"))
                    .Add("graph/load", () => LoadGraphFromPath(savePath))
                    .Add("graph/save", () => SaveGraph(savePath))
                    .Build();
        }
    }
}
