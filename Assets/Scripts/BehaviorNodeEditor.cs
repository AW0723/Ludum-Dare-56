using RuntimeNodeEditor;
using UnityEngine.EventSystems;

public class BehaviorNodeEditor : NodeEditor
{
    public override void StartEditor(NodeGraph graph)
    {
        base.StartEditor(graph);

        var ctx = new ContextMenuBuilder()
            .Add("closest friend", () => Graph.Create("Nodes/ClosestFriendNode"))
            //.Add("move away", ()=> Graph.Create("Nodes/MoveAwayNode"))
            .Add("combine position", () => Graph.Create("Nodes/CombineVectorNode"))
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
