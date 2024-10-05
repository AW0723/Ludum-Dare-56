using RuntimeNodeEditor;
using UnityEngine.EventSystems;

public class BehaviorNodeEditor : NodeEditor
{
    public override void StartEditor(NodeGraph graph)
    {
        base.StartEditor(graph);

        var ctx = new ContextMenuBuilder()
            //.Add("closest friend", () => Graph.Create("Nodes/ClosestFriendNode"))
            .Add("movement/move away", () => Graph.Create("Nodes/MoveAwayClosestNode"))
            .Add("movement/move towards", () => Graph.Create("Nodes/MoveTowardsClosestNode"))
            .Add("movement/idle", () => Graph.Create("Nodes/IdleNode"))
            .Add("detection/has friend in radius", ()=>Graph.Create("Nodes/HasFriendInRadiusNode"))
            .Add("operation/switch", ()=>Graph.Create("Nodes/SwitchNode"))
            .Add("output/behavior", () => Graph.Create("Nodes/BehaviorOutputNode"))
            .Build();

        SetContextMenu(ctx);

        Events.OnGraphPointerClickEvent += OnClick;
    }

    private void OnClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            CloseContextMenu();
        }
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            DisplayContextMenu();
        }
    }
}
