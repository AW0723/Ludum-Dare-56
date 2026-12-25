using System.Collections.Generic;
using UnityEngine;
using static BehaviorTypes;

/// <summary>Saves what the player solved and built, per level. Levels are identified by asset name.</summary>
public static class LevelProgress
{
    private static string BestKey(LevelDefinition level) => "best/" + level.name;
    private static string GraphKey(LevelDefinition level) => "graph/" + level.name;
    private static string ColorsKey(LevelDefinition level) => "colors/" + level.name;

    public static bool IsSolved(LevelDefinition level) => PlayerPrefs.HasKey(BestKey(level));

    /// <summary>Fewest nodes the player solved the level with, or 0 when unsolved.</summary>
    public static int GetBest(LevelDefinition level) => PlayerPrefs.GetInt(BestKey(level), 0);

    public static bool ReachedPar(LevelDefinition level) => IsSolved(level) && GetBest(level) <= level.par;

    public static void SetSolved(LevelDefinition level, int nodeCount)
    {
        if (IsSolved(level) && GetBest(level) <= nodeCount) { return; }
        PlayerPrefs.SetInt(BestKey(level), nodeCount);
        PlayerPrefs.Save();
    }

    public static string GetGraph(LevelDefinition level) => PlayerPrefs.GetString(GraphKey(level), "");

    public static void SaveAttempt(LevelDefinition level, string graphJson, IReadOnlyList<Signal> colors)
    {
        PlayerPrefs.SetString(GraphKey(level), graphJson);
        var text = new System.Text.StringBuilder();
        foreach (Signal color in colors) { text.Append((int)color); }
        PlayerPrefs.SetString(ColorsKey(level), text.ToString());
        PlayerPrefs.Save();
    }

    /// <summary>The starting colors the player last picked, or null when there are none that fit.</summary>
    public static Signal[] GetColors(LevelDefinition level)
    {
        string text = PlayerPrefs.GetString(ColorsKey(level), "");
        if (!level.canRecolor || text.Length != level.fuzzies.Count) { return null; }

        var colors = new Signal[text.Length];
        for (int i = 0; i < text.Length; i++) { colors[i] = (Signal)(text[i] - '0'); }
        return colors;
    }

    public static void ClearAttempt(LevelDefinition level)
    {
        PlayerPrefs.DeleteKey(GraphKey(level));
        PlayerPrefs.DeleteKey(ColorsKey(level));
    }

    public static void ClearAll()
    {
        foreach (LevelDefinition level in LevelManager.Catalog.Levels)
        {
            ClearAttempt(level);
            PlayerPrefs.DeleteKey(BestKey(level));
        }
        PlayerPrefs.Save();
    }
}
