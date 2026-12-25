using System;
using System.Collections.Generic;
using RuntimeNodeEditor;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>The panel where the player wires up the fuzzies' behavior.</summary>
public class BehaviorNodeEditor : NodeEditor
{
    private static readonly Color BackgroundColor = new Color32(0x4A, 0x53, 0x60, 0xFF);
    private static readonly Vector2 OutputPosition = new Vector2(330f, 20f);

    [SerializeField] private RectTransform graphHolder;
    [SerializeField] private CanvasGroup palette;
    [SerializeField] private Button paletteButton;

    private LevelDefinition level;
    private BehaviorOutputNode outputNode;
    private Node selected;
    private int created;

    public event Action Changed;

    public IFuzzyBrain Brain => outputNode;
    public bool OutputIsConnected => outputNode.movementInput.HasConnection() || outputNode.signalInput.HasConnection();

    /// <summary>Nodes the player used, not counting the behavior output.</summary>
    public int NodeCount => Graph.nodes.Count - 1;

    /// <summary>Adds the radius of every "has fuzzy in radius" node to the list, each value once.</summary>
    public void GetRadii(List<int> radii)
    {
        foreach (Node node in Graph.nodes)
        {
            if (node is HasFriendInRadiusNode sensor && !radii.Contains(sensor.Radius)) { radii.Add(sensor.Radius); }
        }
    }

    public bool IsTyping
    {
        get
        {
            GameObject focus = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            return focus != null && focus.TryGetComponent(out TMP_InputField field) && field.isFocused;
        }
    }

    private void Update()
    {
        bool delete = Input.GetKeyDown(KeyCode.Delete) || Input.GetKeyDown(KeyCode.Backspace);
        if (delete && palette.interactable && selected != null && !IsTyping) { DeleteNode(selected); }
    }

    /// <summary>Shows a level's graph: the saved one if there is any, otherwise the level's own start.</summary>
    public void Open(LevelDefinition definition, string savedGraph)
    {
        level = definition;
        if (Graph == null)
        {
            StartEditor(CreateGraph<NodeGraph>(graphHolder, BackgroundColor, Color.white));
            BuildPalette();
        }

        CloseContextMenu();
        Graph.Clear();
        selected = null;
        if (!string.IsNullOrEmpty(savedGraph)) { Graph.LoadFileFromJsonContent(savedGraph); }
        else if (level.startingGraph != null) { Graph.LoadFileFromJsonContent(level.startingGraph.text); }

        outputNode = Graph.nodes.Find(node => node is BehaviorOutputNode) as BehaviorOutputNode;
        if (outputNode == null) { outputNode = (BehaviorOutputNode)Graph.Create(NodeCatalog.OutputPath, OutputPosition); }
    }

    public override void StartEditor(NodeGraph graph)
    {
        base.StartEditor(graph);
        Events.OnGraphPointerClickEvent += OnGraphPointerClick;
        Events.OnNodePointerDownEvent += (node, _) => selected = node;
        Events.OnNodePointerClickEvent += OnNodePointerClick;
        Events.OnConnectionPointerClickEvent += OnConnectionPointerClick;
        Events.OnSocketConnect += (_, __) => Sound.Play("click");
        Graph.SetSize(Vector2.one * 5000);
    }

    public void SetLocked(bool locked)
    {
        CloseContextMenu();
        palette.interactable = !locked;
        if (locked) { DisableEditor(); }
        else { EnableEditor(); }
    }

    private void BuildPalette()
    {
        foreach (NodeKind kind in level.allowedNodes)
        {
            NodeInfo info = NodeCatalog.Get(kind);
            Button button = Instantiate(paletteButton, paletteButton.transform.parent);
            button.GetComponentInChildren<TMP_Text>().text = info.label;
            button.image.color = info.tint;
            button.onClick.AddListener(() => AddFromPalette(info));
            button.gameObject.SetActive(true);
        }
    }

    // New nodes appear in the middle of what is visible, laid out in a small grid so they do not cover each other.
    private void AddFromPalette(NodeInfo info)
    {
        Vector2 center = RectTransformUtility.WorldToScreenPoint(null, graphHolder.TransformPoint(graphHolder.rect.center));
        Vector2 position = RuntimeNodeEditor.Utility.GetLocalPointIn(Graph.nodeContainer, center);
        int step = created++ % 6;
        AddNode(info, position + new Vector2(-330f + 190f * (step / 3), 110f - 110f * (step % 3)));
    }

    private void AddNode(NodeInfo info, Vector2 position)
    {
        selected = Graph.Create(info.prefabPath, position);
        Sound.Play("click");
        Changed?.Invoke();
    }

    private void OnGraphPointerClick(PointerEventData eventData)
    {
        selected = null;
        CloseContextMenu();
        if (eventData.button != PointerEventData.InputButton.Right) { return; }

        Vector2 position = RuntimeNodeEditor.Utility.GetLocalPointIn(Graph.nodeContainer, eventData.position);
        var menu = new ContextMenuBuilder();
        foreach (NodeKind kind in level.allowedNodes)
        {
            NodeInfo info = NodeCatalog.Get(kind);
            menu.Add(info.category + "/" + info.label, () => AddNode(info, position));
        }
#if UNITY_EDITOR
        // For making a level's starting graph: save it, rename the file and assign it to the level.
        menu.Add("graph/save", () => Graph.SaveFile(Application.dataPath + "/Resources/LevelGraphs/BehaviorGraph.json"));
#endif
        Show(menu);
    }

    private void OnNodePointerClick(Node node, PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Right) { return; }

        var menu = new ContextMenuBuilder();
        if (node != outputNode) { menu.Add("duplicate", () => DuplicateNode(node)); }
        menu.Add("clear connections", () => Graph.ClearConnectionsOf(node));
        if (node != outputNode) { menu.Add("delete", () => DeleteNode(node)); }
        Show(menu);
    }

    private void OnConnectionPointerClick(string connectionId, PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Right) { return; }
        Show(new ContextMenuBuilder().Add("clear connection", () => Graph.Disconnect(connectionId)));
    }

    private void Show(ContextMenuBuilder menu)
    {
        CloseContextMenu();
        SetContextMenu(menu.Build());
        DisplayContextMenu();
    }

    private void DuplicateNode(Node node)
    {
        Graph.Duplicate(node);
        Changed?.Invoke();
    }

    private void DeleteNode(Node node)
    {
        if (node == outputNode) { return; }
        Graph.Delete(node);
        selected = null;
        Changed?.Invoke();
    }
}
