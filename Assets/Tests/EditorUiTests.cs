using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using RuntimeNodeEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

/// <summary>Uses the node editor the way a player does: through what is under the pointer.</summary>
public class EditorUiTests
{
    private const string EmptyGraph = "{\"nodes\":[],\"connections\":[]}";

    private BehaviorNodeEditor editor;

    [UnitySetUp]
    public IEnumerator OpenFirstLevel()
    {
        LevelManager.Play(0);
        yield return null;
        yield return null;
        editor = Object.FindObjectOfType<BehaviorNodeEditor>();
        editor.Open(LevelManager.Current, EmptyGraph);
        yield return null;
    }

    [UnityTest]
    public IEnumerator PaletteNodeCanBeWiredToTheBehaviorAndRun()
    {
        PaletteButton("move towards").onClick.Invoke();
        yield return null;

        var node = editor.Graph.nodes.OfType<MovementNode>().Single();
        var output = (BehaviorOutputNode)editor.Brain;
        DragWire(node.outputSocket, output.movementInput);
        Assert.That(editor.OutputIsConnected);

        var manager = Object.FindObjectOfType<FuzzyManager>();
        manager.StartSimulation(editor.Brain);
        while (manager.IsRunning && manager.ElapsedTime < 10f) { manager.Step(); }
        Assert.That(manager.HasWon);
        LevelProgress.ClearAttempt(LevelManager.Current);
    }

    [UnityTest]
    public IEnumerator WireCanBeDraggedFromTheInputToo()
    {
        var output = (BehaviorOutputNode)editor.Brain;
        var move = (MovementNode)editor.Graph.Create("Nodes/MoveTowardsClosestNode", new Vector2(-200f, 0f));
        yield return null;
        DragWire(output.movementInput, move.outputSocket);
        Assert.That(output.movementInput.Connections.Single().output, Is.EqualTo(move.outputSocket));
    }

    [UnityTest]
    public IEnumerator HelpButtonShowsTheClearerHint()
    {
        Button help = Object.FindObjectsOfType<Button>().Single(b => b.name == "Help Button");
        help.onClick.Invoke();
        yield return null;
        Assert.That(Object.FindObjectsOfType<TMPro.TMP_Text>().Any(t => t.text == LevelManager.Current.help));
    }

    [UnityTest]
    public IEnumerator WireOfTheWrongTypeIsRefusedAndKeepsTheOldOne()
    {
        var output = (BehaviorOutputNode)editor.Brain;
        var move = (MovementNode)editor.Graph.Create("Nodes/MoveTowardsClosestNode", new Vector2(-200f, 0f));
        var color = (CurrentSignalNode)editor.Graph.Create("Nodes/CurrentSignalNode", new Vector2(-200f, 120f));
        yield return null;
        DragWire(move.outputSocket, output.movementInput);
        DragWire(color.outputSocket, output.movementInput);

        Assert.That(output.movementInput.Connections.Single().output, Is.EqualTo(move.outputSocket));
    }

    [UnityTest]
    public IEnumerator MenuListsEveryLevel()
    {
        LevelManager.OpenMenu();
        yield return null;
        yield return null;
        int buttons = Resources.FindObjectsOfTypeAll<Button>()
            .Count(b => b.gameObject.scene == SceneManager.GetActiveScene() && b.name == "Level Button(Clone)");
        Assert.That(buttons, Is.EqualTo(LevelManager.Catalog.Levels.Count));
    }

    private static Button PaletteButton(string label)
    {
        return Object.FindObjectsOfType<Button>()
            .Single(b => b.GetComponentInChildren<TMPro.TMP_Text>().text == label);
    }

    private static void DragWire(Socket from, Socket to)
    {
        GameObject start = ObjectUnderPointer(from.handleImage.transform.position);
        Assert.That(start.GetComponentInParent<Socket>(), Is.EqualTo(from), "covered by " + start.name);
        GameObject end = ObjectUnderPointer(to.handleImage.transform.position);
        Assert.That(end.GetComponentInParent<Socket>(), Is.EqualTo(to), "covered by " + end.name);

        var data = new PointerEventData(EventSystem.current)
        {
            button = PointerEventData.InputButton.Left,
            position = to.handleImage.transform.position,
        };
        ExecuteEvents.ExecuteHierarchy(start, data, ExecuteEvents.dragHandler);
        for (Transform t = end.transform; t != null; t = t.parent) { data.hovered.Add(t.gameObject); }
        ExecuteEvents.ExecuteHierarchy(start, data, ExecuteEvents.endDragHandler);
    }

    private static GameObject ObjectUnderPointer(Vector2 position)
    {
        var hits = new List<RaycastResult>();
        EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = position }, hits);
        Assert.That(hits, Is.Not.Empty);
        return hits[0].gameObject;
    }
}
