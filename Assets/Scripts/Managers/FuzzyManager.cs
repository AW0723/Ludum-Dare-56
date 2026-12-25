using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using static BehaviorTypes;

/// <summary>
/// Spawns a level's fuzzies and targets and runs the simulation. Physics is stepped by hand, so the
/// same graph always gives the same result, whatever the frame rate or simulation speed.
/// </summary>
public class FuzzyManager : MonoBehaviour
{
    public const float StepTime = 0.02f;

    [SerializeField] private Fuzzy fuzzyPrefab;
    [SerializeField] private Target stayTargetPrefab;
    [SerializeField] private Target onceTargetPrefab;

    private readonly List<Fuzzy> fuzzies = new List<Fuzzy>();
    private readonly List<Target> targets = new List<Target>();
    private readonly List<FuzzyDecision> decisions = new List<FuzzyDecision>();
    private readonly List<Signal> startColors = new List<Signal>();
    private LevelDefinition level;
    private IFuzzyBrain brain;

    public event Action Won;
    public event Action<Fuzzy> Recolored;

    public IReadOnlyList<Fuzzy> Fuzzies => fuzzies;
    public IReadOnlyList<Signal> StartColors => startColors;
    public bool IsRunning { get; private set; }
    public bool HasWon { get; private set; }
    public float ElapsedTime { get; private set; }

    /// <summary>Simulation steps per fixed update: 1 is normal speed.</summary>
    public int Speed { get; set; } = 1;

    private void Awake()
    {
        Physics2D.simulationMode = SimulationMode2D.Script;
    }

    private void Update()
    {
        if (level == null || !level.canRecolor || IsRunning || HasWon) { return; }
        if (!Input.GetMouseButtonDown(0)) { return; }
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) { return; }

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        foreach (Collider2D hit in Physics2D.OverlapPointAll(mousePos))
        {
            if (hit.TryGetComponent(out Fuzzy fuzzy))
            {
                SetStartColor(fuzzies.IndexOf(fuzzy), fuzzy.signal.Next());
                Recolored?.Invoke(fuzzy);
                return;
            }
        }
    }

    private void FixedUpdate()
    {
        for (int i = 0; i < Speed && IsRunning; i++) { Step(); }
    }

    public void LoadLevel(LevelDefinition definition)
    {
        Clear();
        level = definition;
        foreach (FuzzySpawn spawn in level.fuzzies)
        {
            fuzzies.Add(Instantiate(fuzzyPrefab, transform));
            startColors.Add(spawn.color);
        }
        foreach (TargetSpawn spawn in level.targets)
        {
            Target prefab = spawn.type == Target.TargetType.Once ? onceTargetPrefab : stayTargetPrefab;
            Target target = Instantiate(prefab, transform);
            target.Setup(spawn);
            targets.Add(target);
        }
        ResetSimulation();
    }

    public Fuzzy FindClosest(Fuzzy fuzzy) => fuzzy.FindClosest(fuzzies);

    public void SetStartColor(int index, Signal color)
    {
        startColors[index] = color;
        fuzzies[index].signal = color;
    }

    public void StartSimulation(IFuzzyBrain fuzzyBrain)
    {
        ResetSimulation();
        brain = fuzzyBrain;
        IsRunning = true;
    }

    public void ResetSimulation()
    {
        IsRunning = false;
        HasWon = false;
        ElapsedTime = 0f;
        for (int i = 0; i < fuzzies.Count; i++)
        {
            fuzzies[i].Place(level.fuzzies[i].position, startColors[i]);
        }
        Physics2D.SyncTransforms();
        foreach (Target target in targets) { target.ResetState(); }
    }

    /// <summary>Advances the simulation by one step.</summary>
    public void Step()
    {
        // Every fuzzy decides from the same snapshot, so the result does not depend on their order.
        decisions.Clear();
        foreach (Fuzzy fuzzy in fuzzies)
        {
            var senses = new FuzzySenses(fuzzy, fuzzy.FindClosest(fuzzies));
            decisions.Add(brain.Decide(senses));
        }
        for (int i = 0; i < fuzzies.Count; i++) { fuzzies[i].Apply(decisions[i]); }
        foreach (Fuzzy fuzzy in fuzzies) { fuzzy.UpdateVelocity(fuzzies, StepTime); }

        Physics2D.Simulate(StepTime);
        ElapsedTime += StepTime;

        bool allFilled = targets.Count > 0;
        foreach (Target target in targets)
        {
            target.Evaluate();
            allFilled &= target.IsFilled;
        }
        if (allFilled) { Win(); }
    }

    private void Win()
    {
        IsRunning = false;
        HasWon = true;
        foreach (Fuzzy fuzzy in fuzzies)
        {
            fuzzy.Stop();
            fuzzy.Celebrate(3f);
        }
        Won?.Invoke();
    }

    private void Clear()
    {
        IsRunning = false;
        foreach (Fuzzy fuzzy in fuzzies) { Remove(fuzzy.gameObject); }
        foreach (Target target in targets) { Remove(target.gameObject); }
        fuzzies.Clear();
        targets.Clear();
        startColors.Clear();
    }

    // Destroy waits until the end of the frame; switching off first takes the collider out at once.
    private static void Remove(GameObject item)
    {
        item.SetActive(false);
        Destroy(item);
    }
}
