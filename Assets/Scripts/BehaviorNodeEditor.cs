using RuntimeNodeEditor;
using UnityEngine;
using UnityEngine.EventSystems;

public class BehaviorNodeEditor : NodeEditor
{
    private int level;
    private string _savePath;

    public void StartEditor(NodeGraph graph, int level)
    {
        this.level = level;
        StartEditor(graph);
    }

    public override void StartEditor(NodeGraph graph)
    {
        base.StartEditor(graph);

        _savePath = Application.dataPath + "/Resources/LevelGraphs/BehaviorGraph.json";
        string levelPath = "LevelGraphs/Level" + level.ToString();
        LoadGraphFromResources(levelPath);

        Events.OnGraphPointerClickEvent += OnGraphPointerClick;
        Events.OnNodePointerClickEvent += OnNodePointerClick;
        Events.OnConnectionPointerClickEvent += OnNodeConnectionPointerClick;
        FriendManager.instance.resetSimulation.AddListener(OnResetSimulation);
        FriendManager.instance.startSimulation.AddListener(OnStartSimulation);

        Graph.SetSize(Vector2.one * 5000);
    }

    private void OnResetSimulation()
    {
        Graph.ResetOutputs();
        EnableEditor();
    }

    private void OnStartSimulation()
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

    private ContextItemData GetLevelCreateNodeContextMenu(int level)
    {
        switch (level)
        {
            case 1:
            case 2:
            case 3:
                return new ContextMenuBuilder()
                    .Add("movement/move towards", () => Graph.Create("Nodes/MoveTowardsClosestNode"))
                    .Add("movement/move away", () => Graph.Create("Nodes/MoveAwayClosestNode"))
                    .Add("movement/idle", () => Graph.Create("Nodes/IdleNode"))
                    .Add("output/behavior", () => Graph.Create("Nodes/BehaviorOutputNode"))
                    .Build();
            case 4:
            case 5:
                return new ContextMenuBuilder()
                    .Add("movement/move away", () => Graph.Create("Nodes/MoveAwayClosestNode"))
                    .Add("movement/move towards", () => Graph.Create("Nodes/MoveTowardsClosestNode"))
                    .Add("movement/idle", () => Graph.Create("Nodes/IdleNode"))
                    .Add("detection/has friend in radius", () => Graph.Create("Nodes/HasFriendInRadiusNode"))
                    .Add("operation/switch", () => Graph.Create("Nodes/SwitchNode"))
                    .Add("output/behavior", () => Graph.Create("Nodes/BehaviorOutputNode"))
                    .Build();
            case 6:
            case 7:
            case 8:
                return new ContextMenuBuilder()
                    .Add("movement/move away", () => Graph.Create("Nodes/MoveAwayClosestNode"))
                    .Add("movement/move towards", () => Graph.Create("Nodes/MoveTowardsClosestNode"))
                    .Add("movement/idle", () => Graph.Create("Nodes/IdleNode"))
                    .Add("color/current color", () => Graph.Create("Nodes/CurrentSignalNode"))
                    .Add("color/color is", () => Graph.Create("Nodes/SignalIsNode"))
                    .Add("detection/has friend in radius", () => Graph.Create("Nodes/HasFriendInRadiusNode"))
                    .Add("operation/switch", () => Graph.Create("Nodes/SwitchNode"))
                    .Add("output/behavior", () => Graph.Create("Nodes/BehaviorOutputNode"))
                    .Build();
            case 9:
                return new ContextMenuBuilder()
                    .Add("movement/move away", () => Graph.Create("Nodes/MoveAwayClosestNode"))
                    .Add("movement/move towards", () => Graph.Create("Nodes/MoveTowardsClosestNode"))
                    .Add("movement/idle", () => Graph.Create("Nodes/IdleNode"))
                    .Add("color/current color", () => Graph.Create("Nodes/CurrentSignalNode"))
                    .Add("color/color", () => Graph.Create("Nodes/SignalNode"))
                    .Add("color/color is", () => Graph.Create("Nodes/SignalIsNode"))
                    .Add("detection/has friend in radius", () => Graph.Create("Nodes/HasFriendInRadiusNode"))
                    .Add("operation/switch", () => Graph.Create("Nodes/SwitchNode"))
                    .Add("output/behavior", () => Graph.Create("Nodes/BehaviorOutputNode"))
                    .Build();
            default:
                return new ContextMenuBuilder()
                    //.Add("closest friend", () => Graph.Create("Nodes/ClosestFriendNode"))
                    .Add("movement/move away", () => Graph.Create("Nodes/MoveAwayClosestNode"))
                    .Add("movement/move towards", () => Graph.Create("Nodes/MoveTowardsClosestNode"))
                    .Add("movement/idle", () => Graph.Create("Nodes/IdleNode"))
                    .Add("color/current color", () => Graph.Create("Nodes/CurrentSignalNode"))
                    .Add("color/color", () => Graph.Create("Nodes/SignalNode"))
                    .Add("color/color is", () => Graph.Create("Nodes/SignalIsNode"))
                    .Add("detection/has friend in radius", () => Graph.Create("Nodes/HasFriendInRadiusNode"))
                    .Add("operation/switch", () => Graph.Create("Nodes/SwitchNode"))
                    .Add("output/behavior", () => Graph.Create("Nodes/BehaviorOutputNode"))
                    .Add("graph/load", () => LoadGraphFromPath(_savePath))
                    .Add("graph/save", () => SaveGraph(_savePath))
                    .Build();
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
}
