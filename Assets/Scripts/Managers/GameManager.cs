using UnityEngine;
using static BehaviorTypes;

/// <summary>Runs one level: connects the node editor, the simulation and the HUD.</summary>
public class GameManager : MonoBehaviour
{
    [SerializeField] private FuzzyManager fuzzyManager;
    [SerializeField] private BehaviorNodeEditor nodeEditor;
    [SerializeField] private GameHud hud;

    private LevelDefinition level;

    private void Start()
    {
        level = LevelManager.Current;
        fuzzyManager.LoadLevel(level);
        Signal[] savedColors = LevelProgress.GetColors(level);
        for (int i = 0; savedColors != null && i < savedColors.Length; i++)
        {
            fuzzyManager.SetStartColor(i, savedColors[i]);
        }

        nodeEditor.Open(level, LevelProgress.GetGraph(level));
        nodeEditor.Changed += OnGraphChanged;
        fuzzyManager.Won += OnWon;
        fuzzyManager.Recolored += OnRecolored;

        hud.RunClicked += ToggleRun;
        hud.SpeedClicked += CycleSpeed;
        hud.ClearClicked += ClearGraph;
        hud.MenuClicked += Leave;
        hud.SkipClicked += Skip;
        hud.NextClicked += LevelManager.PlayNext;
        hud.KeepPlayingClicked += ResetSimulation;
        hud.ShowLevel(LevelManager.CurrentIndex, level, LevelManager.CanSkip);
        OnGraphChanged();
    }

    private void Update()
    {
        hud.ShowTime(fuzzyManager.ElapsedTime);
        if (nodeEditor.IsTyping) { return; }
        if (Input.GetKeyDown(KeyCode.Space)) { ToggleRun(); }
        if (Input.GetKeyDown(KeyCode.Escape)) { Leave(); }
    }

    private void ToggleRun()
    {
        if (fuzzyManager.HasWon) { return; }
        if (fuzzyManager.IsRunning) { ResetSimulation(); }
        else { StartSimulation(); }
    }

    private void StartSimulation()
    {
        if (!nodeEditor.OutputIsConnected)
        {
            hud.ShowMessage("Drag a wire from a node into the behavior box first!");
            return;
        }
        SaveAttempt();
        nodeEditor.SetLocked(true);
        fuzzyManager.StartSimulation(nodeEditor.Brain);
        hud.ShowRunning(true);
        Sound.Play("run");
    }

    private void ResetSimulation()
    {
        fuzzyManager.ResetSimulation();
        nodeEditor.SetLocked(false);
        hud.ShowRunning(false);
        Sound.Play("reset");
    }

    private void CycleSpeed()
    {
        fuzzyManager.Speed = fuzzyManager.Speed >= 4 ? 1 : fuzzyManager.Speed * 2;
        hud.ShowSpeed(fuzzyManager.Speed);
    }

    private void ClearGraph()
    {
        if (fuzzyManager.IsRunning) { return; }
        LevelProgress.ClearAttempt(level);
        nodeEditor.Open(level, "");
        OnGraphChanged();
    }

    private void Leave()
    {
        SaveAttempt();
        LevelManager.OpenMenu();
    }

    private void Skip()
    {
        SaveAttempt();
        LevelManager.PlayNext();
    }

    private void OnWon()
    {
        int nodes = nodeEditor.NodeCount;
        LevelProgress.SetSolved(level, nodes);
        hud.ShowComplete(level, nodes, fuzzyManager.ElapsedTime, LevelManager.HasNext);
        Sound.Play("win");
    }

    private void OnGraphChanged() => hud.ShowNodeCount(nodeEditor.NodeCount, level.par);

    private void OnRecolored(Fuzzy fuzzy) => Sound.Play("pop");

    private void SaveAttempt() => LevelProgress.SaveAttempt(level, nodeEditor.Graph.ExportJson(), fuzzyManager.StartColors);
}
