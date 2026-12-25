using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Chapter
{
    public string title;
    public List<LevelDefinition> levels = new List<LevelDefinition>();
}

/// <summary>The levels in play order, grouped into chapters.</summary>
[CreateAssetMenu(fileName = "Level Catalog", menuName = "Fuzzies/Level Catalog")]
public class LevelCatalog : ScriptableObject
{
    public List<Chapter> chapters = new List<Chapter>();

    private List<LevelDefinition> all;

    public IReadOnlyList<LevelDefinition> Levels
    {
        get
        {
            if (all == null)
            {
                all = new List<LevelDefinition>();
                foreach (Chapter chapter in chapters) { all.AddRange(chapter.levels); }
            }
            return all;
        }
    }

    public static LevelCatalog Load() => Resources.Load<LevelCatalog>("Level Catalog");

    private void OnValidate() => all = null;
}
