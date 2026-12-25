using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using static BehaviorTypes;

/// <summary>Plays the real game scene to prove that every level can be won with the nodes it offers.</summary>
public class LevelTests
{
    private const float TimeLimit = 40f;

    public class Solution
    {
        public readonly string level;
        public readonly string movement;
        public readonly string color;
        public readonly string startColors;

        public Solution(string level, string movement, string color, string startColors)
        {
            this.level = level;
            this.movement = movement;
            this.color = color;
            this.startColors = startColors;
        }

        public override string ToString() => level;
    }

    // Start colors are B(lack), G(reen) and R(ed), one letter per fuzzy.
    private static readonly Solution[] solutions =
    {
        new Solution("Getting Together", "toward", "_", "BB"),
        new Solution("Too Close", "away", "_", "BB"),
        new Solution("Group Hug", "toward", "_", "BBB"),
        new Solution("Just Passing By", "toward", "_", "BBB"),
        new Solution("Everybody Out", "away", "_", "BBB"),
        new Solution("Look First", "sw(near(4),_,toward)", "_", "BBB"),
        new Solution("Two Plans", "sw(near(4),away,toward)", "_", "BBB"),
        new Solution("Not That Close", "sw(near(3),_,toward)", "_", "BBB"),
        new Solution("All By Yourself", "sw(near(4),_,toward)", "_", "BBB"),
        new Solution("Safe Distance", "sw(near(5),away,_)", "_", "BBB"),
        new Solution("Awkward Party", "sw(near(6),away,toward)", "_", "BBBB"),
        new Solution("Odd One Out", "sw(near(5),toward,away)", "_", "BBBB"),
        new Solution("Elbow Room", "sw(near(7),away,toward)", "_", "BBBB"),
        new Solution("Dancing Partners", "ccw", "_", "BB"),
        new Solution("Three Is a Crowd", "cw", "_", "BBB"),
        new Solution("May I Have This Dance", "sw(near(5),cw,toward)", "_", "BBB"),
        new Solution("Paint Job", "sw(is(mine,Green),toward,_)", "_", "GGB"),
        new Solution("Different Plans", "sw(is(mine,Green),toward,away)", "_", "GGB"),
        new Solution("Stay Put", "sw(is(mine,Green),away,_)", "_", "BGBG"),
        new Solution("Follow Me", "sw(is(mine,Green),toward,away)", "_", "GB"),
        new Solution("Two Minds", "sw(is(mine,Green),toward,away)", "_", "BGGG"),
        new Solution("The Long Chase", "sw(is(mine,Green),toward,away)", "_", "GGB"),
        new Solution("Conga Line", "sw(is(mine,Green),away,toward)", "_", "BBBBG"),
        new Solution("Wallflower", "sw(is(mine,Green),cw,away)", "_", "BBG"),
        new Solution("Peer Pressure", "sw(is(closest,Red),away,toward)", "_", "RBRB"),
        new Solution("Popular Kid", "sw(is(closest,Red),toward,away)", "_", "RRBB"),
        new Solution("Red Flags", "sw(is(closest,Red),away,toward)", "_", "BRBR"),
        new Solution("Star Struck", "sw(is(closest,Red),cw,away)", "_", "RRBR"),
        new Solution("Green With Envy", "toward", "Green", "BB"),
        new Solution("First Blush", "toward", "sw(near(4),Green,_)", "BBBB"),
        new Solution("Blushing", "toward", "sw(near(3),Green,_)", "BBBB"),
        new Solution("It Is Catching", "toward", "sw(is(closest,Red),closest,_)", "BBBR"),
        new Solution("Hello, Goodbye", "sw(is(mine,Red),away,toward)", "sw(near(3),Red,_)", "BB"),
        new Solution("Tag, You Are It", "sw(is(mine,Red),away,toward)", "sw(near(3),Red,_)", "BBB"),
        new Solution("Bad Breakup", "sw(is(mine,Red),away,toward)", "sw(near(2),Red,_)", "BBBB"),
        new Solution("Back and Forth", "sw(is(mine,Red),away,toward)", "sw(near(3),Red,_)", "BB"),
        new Solution("Both at Once", "sw(and(near(3),is(mine,Green)),toward,away)", "_", "BGGB"),
        new Solution("Brave Little Fuzzy", "sw(and(near(5),is(mine,Green)),away,toward)", "_", "GGBB"),
        new Solution("Picky Dancers", "sw(and(near(4),is(closest,Red)),cw,toward)", "_", "RRRB"),
        new Solution("Now They Know", "sw(is(mine,Red),away,sw(near(4),ccw,toward))", "_", "RRRBB"),
    };

    private FuzzyManager fuzzyManager;
    private BehaviorNodeEditor editor;
    private LevelDefinition level;
    private readonly Dictionary<string, string> savedPrefs = new Dictionary<string, string>();

    private static IReadOnlyList<LevelDefinition> Levels => LevelManager.Catalog.Levels;

    [Test]
    public void EveryLevelHasASolution()
    {
        CollectionAssert.AreEqual(Levels.Select(l => l.title), solutions.Select(s => s.level));
    }

    [UnityTest]
    public IEnumerator LevelCanBeSolvedWithinPar([ValueSource(nameof(solutions))] Solution solution)
    {
        yield return Load(solution.level);
        Build(solution);

        float time = Simulate(solution.startColors);

        Assert.That(fuzzyManager.HasWon, "not won after " + TimeLimit + "s");
        Assert.That(editor.NodeCount, Is.LessThanOrEqualTo(level.par));
        Debug.Log($"SOLVED {solution.level} in {time:0.00}s with {editor.NodeCount} nodes");
    }

    [UnityTest]
    public IEnumerator LevelIsNotSolvedByDoingNothing([ValueSource(nameof(solutions))] Solution solution)
    {
        yield return Load(solution.level);
        Simulate(solution.startColors);
        Assert.That(fuzzyManager.HasWon, Is.False);
    }

    [Test]
    public void EveryLevelHasAHintAndHelp()
    {
        foreach (LevelDefinition l in Levels)
        {
            Assert.That(l.hint, Is.Not.Empty, l.title);
            Assert.That(l.help, Is.Not.Empty, l.title);
        }
    }

    [UnityTest]
    public IEnumerator StartingGraphStillNeedsThePlayer([ValueSource(nameof(solutions))] Solution solution)
    {
        yield return Load(solution.level);
        if (level.startingGraph == null) { yield break; }

        editor.Open(level, "");
        yield return null;
        fuzzyManager.StartSimulation(editor.Brain);
        while (fuzzyManager.IsRunning && fuzzyManager.ElapsedTime < TimeLimit) { fuzzyManager.Step(); }
        Assert.That(fuzzyManager.HasWon, Is.False);
    }

    // The first level with a radius is about that number only, so several must work.
    [UnityTest]
    public IEnumerator FirstRadiusLevelIsWonWithThePlusButton()
    {
        yield return Load("Look First");
        editor.Open(level, "");
        yield return null;
        var sensor = editor.Graph.nodes.OfType<HasFriendInRadiusNode>().Single();
        int wins = 0;
        for (int i = 0; i < 6; i++)
        {
            sensor.moreButton.onClick.Invoke();
            Simulate("");
            if (fuzzyManager.HasWon) { wins++; }
        }
        Assert.That(wins, Is.GreaterThanOrEqualTo(3));
    }

    [UnityTest]
    public IEnumerator SavedGraphBehavesTheSame()
    {
        Solution solution = solutions.Last();
        yield return Load(solution.level);
        Build(solution);
        float time = Simulate(solution.startColors);
        string json = editor.Graph.ExportJson();

        editor.Open(level, json);
        yield return null;

        Assert.That(Simulate(solution.startColors), Is.EqualTo(time));
        Assert.That(fuzzyManager.HasWon);
    }

    [UnityTest]
    public IEnumerator LoopedSwitchesDoNotHang()
    {
        yield return Load("Not That Close");
        editor.Open(level, "{\"nodes\":[],\"connections\":[]}");
        var first = (SwitchNode)editor.Graph.Create("Nodes/SwitchNode", Vector2.zero);
        var second = (SwitchNode)editor.Graph.Create("Nodes/SwitchNode", Vector2.zero);
        var near = (HasFriendInRadiusNode)editor.Graph.Create("Nodes/HasFriendInRadiusNode", Vector2.zero);
        editor.Graph.Connect(first.booleanInput, near.outputSocket);
        editor.Graph.Connect(second.booleanInput, near.outputSocket);
        editor.Graph.Connect(first.falseInput, second.switchOutput);
        editor.Graph.Connect(second.falseInput, first.switchOutput);
        editor.Graph.Connect(((BehaviorOutputNode)editor.Brain).movementInput, first.switchOutput);

        Simulate("BBB");
        Assert.That(fuzzyManager.HasWon, Is.False);
    }

    private IEnumerator Load(string title)
    {
        int index = Levels.ToList().FindIndex(l => l.title == title);
        level = Levels[index];
        LevelManager.Play(index);
        yield return null;
        yield return null;
        fuzzyManager = Object.FindObjectOfType<FuzzyManager>();
        editor = Object.FindObjectOfType<BehaviorNodeEditor>();
        editor.Open(level, "{\"nodes\":[],\"connections\":[]}");
        yield return null;
    }

    private void Build(Solution solution)
    {
        var builder = new GraphBuilder(editor.Graph, AvailableNodes());
        var output = (BehaviorOutputNode)editor.Brain;
        builder.Connect(solution.movement, output.movementInput);
        builder.Connect(solution.color, output.signalInput);
    }

    // What the palette offers plus what already lies on the table.
    private List<NodeKind> AvailableNodes()
    {
        var kinds = new List<NodeKind>(level.allowedNodes);
        if (level.startingGraph == null) { return kinds; }
        foreach (NodeKind kind in System.Enum.GetValues(typeof(NodeKind)))
        {
            if (level.startingGraph.text.Contains(NodeCatalog.Get(kind).prefabPath + "\"")) { kinds.Add(kind); }
        }
        return kinds;
    }

    private float Simulate(string startColors)
    {
        if (level.canRecolor)
        {
            for (int i = 0; i < startColors.Length; i++)
            {
                fuzzyManager.SetStartColor(i, (Signal)"BGR".IndexOf(startColors[i]));
            }
        }
        fuzzyManager.StartSimulation(editor.Brain);
        while (fuzzyManager.IsRunning && fuzzyManager.ElapsedTime < TimeLimit) { fuzzyManager.Step(); }
        return fuzzyManager.ElapsedTime;
    }

    // Winning a level saves it, which must not touch the developer's own progress.
    [SetUp]
    public void RememberProgress()
    {
        savedPrefs.Clear();
        foreach (LevelDefinition l in Levels)
        {
            string key = "best/" + l.name;
            savedPrefs[key] = PlayerPrefs.HasKey(key) ? PlayerPrefs.GetInt(key).ToString() : null;
        }
    }

    [TearDown]
    public void RestoreProgress()
    {
        foreach (var pair in savedPrefs)
        {
            if (pair.Value == null) { PlayerPrefs.DeleteKey(pair.Key); }
            else { PlayerPrefs.SetInt(pair.Key, int.Parse(pair.Value)); }
        }
    }
}
