using UnityEngine.SceneManagement;

/// <summary>Knows which level is being played and which ones are open, and moves between scenes.</summary>
public static class LevelManager
{
    public const string MenuScene = "Main Menu";
    public const string GameScene = "Game";

    // A player who is stuck can leave this many levels unsolved and still move on.
    private const int SkipsAllowed = 3;

    private static LevelCatalog catalog;

    public static LevelCatalog Catalog => catalog != null ? catalog : catalog = LevelCatalog.Load();
    public static int CurrentIndex { get; private set; }
    public static LevelDefinition Current => Catalog.Levels[CurrentIndex];
    public static bool HasNext => CurrentIndex < Catalog.Levels.Count - 1;

    public static bool CanSkip => HasNext && IsUnlocked(CurrentIndex + 1);

    public static bool IsUnlocked(int index)
    {
        int unsolvedBefore = 0;
        for (int i = 0; i < index; i++)
        {
            if (!LevelProgress.IsSolved(Catalog.Levels[i])) { unsolvedBefore++; }
        }
        return unsolvedBefore <= SkipsAllowed;
    }

    /// <summary>The first level that is not solved yet, or the last level when everything is.</summary>
    public static int FirstUnsolved()
    {
        for (int i = 0; i < Catalog.Levels.Count; i++)
        {
            if (!LevelProgress.IsSolved(Catalog.Levels[i])) { return i; }
        }
        return Catalog.Levels.Count - 1;
    }

    public static int CountSolved()
    {
        int solved = 0;
        foreach (LevelDefinition level in Catalog.Levels)
        {
            if (LevelProgress.IsSolved(level)) { solved++; }
        }
        return solved;
    }

    public static void Play(int index)
    {
        CurrentIndex = index;
        SceneManager.LoadScene(GameScene);
    }

    public static void PlayNext()
    {
        if (HasNext) { Play(CurrentIndex + 1); }
        else { OpenMenu(); }
    }

    public static void OpenMenu() => SceneManager.LoadScene(MenuScene);
}
