using System;
using System.Collections.Generic;
using UnityEngine;
using static BehaviorTypes;

[Serializable]
public class FuzzySpawn
{
    public Vector2 position;
    public Signal color;
}

[Serializable]
public class TargetSpawn
{
    public Target.TargetType type;
    [Min(1)] public int count = 1;
    public Vector2 position;
    public float scale = 1.2f;
    [Tooltip("When ticked, only fuzzies of this color count.")]
    public bool needsColor;
    public Signal color;
}

/// <summary>Everything that makes a level. Create more with Assets > Create > Fuzzies > Level and add them to the Level Catalog.</summary>
[CreateAssetMenu(fileName = "Level", menuName = "Fuzzies/Level")]
public class LevelDefinition : ScriptableObject
{
    public string title;
    [TextArea(2, 6)] public string hint;
    [Tooltip("Shown when the player asks for help. It may give the solution away.")]
    [TextArea(2, 6)] public string help;
    public List<FuzzySpawn> fuzzies = new List<FuzzySpawn>();
    public List<TargetSpawn> targets = new List<TargetSpawn>();
    [Tooltip("Nodes the player may add. The behavior output is always there.")]
    public List<NodeKind> allowedNodes = new List<NodeKind>();
    [Tooltip("Lets the player click fuzzies to pick their starting color.")]
    public bool canRecolor;
    [Tooltip("Number of nodes, not counting the behavior output, in a tidy solution.")]
    public int par = 1;
    [Tooltip("Optional graph the level starts with.")]
    public TextAsset startingGraph;
}
