using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class FuzzyManager : MonoBehaviour
{
    public static FuzzyManager instance;

    public List<Fuzzy> allFuzzies = new List<Fuzzy>();
    public GameObject fuzziesParent;
    public GameObject startButton;
    public GameObject resetButton;

    public UnityEvent<Fuzzy> startSimulation;
    public UnityEvent resetSimulation;
    public UnityEvent<Fuzzy> simulationUpdate;

    private bool runningSimulation;
    private GameObject fuzziesSnapshot;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this);
            return;
        }
        else
        {
            instance = this;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        OnLevelLoad();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void FixedUpdate()
    {
        if (runningSimulation)
        {
            foreach (Fuzzy fuzzy in allFuzzies)
            {
                simulationUpdate.Invoke(fuzzy);
            }
        }
    }

    public void StartSimulation()
    {
        runningSimulation = true;
        RecordFuzzyState();

        EnableFuzzySimulation();
        foreach (Fuzzy fuzzy in allFuzzies)
        {
            startSimulation.Invoke(fuzzy);
        }

        startButton.SetActive(false);
        resetButton.SetActive(true);
    }

    public void ResetSimulation()
    {
        runningSimulation = false;
        RestoreFuzzyState();

        DisableFuzzySimulation();
        resetSimulation.Invoke();

        resetButton.SetActive(false);
        startButton.SetActive(true);
    }

    private void OnLevelLoad()
    {
        Fuzzy.movementSpeed = 1;
        UpdateFuzziesList(fuzziesParent.transform);
        DisableFuzzySimulation();
    }

    private void RecordFuzzyState()
    {
        if (fuzziesSnapshot != null)
        {
            Destroy(fuzziesSnapshot);
        }
        fuzziesSnapshot = Instantiate(fuzziesParent);
        fuzziesSnapshot.name = "Fuzzies Snapshot";
        fuzziesSnapshot.SetActive(false);
    }

    private void RestoreFuzzyState()
    {
        Destroy(fuzziesParent);
        fuzziesParent = Instantiate(fuzziesSnapshot);
        fuzziesParent.name = "Fuzzies";
        fuzziesParent.SetActive(true);
        UpdateFuzziesList(fuzziesParent.transform);
    }

    public void UpdateFuzziesList(Transform parent)
    {
        allFuzzies.Clear();
        parent.GetComponentsInChildren(allFuzzies);
    }

    public void DisableFuzzySimulation()
    {
        foreach (Fuzzy fuzzy in allFuzzies)
        {
            fuzzy.GetComponent<Fuzzy>().isSimulating = false;
        }
    }

    public void EnableFuzzySimulation()
    {
        foreach (Fuzzy fuzzy in allFuzzies)
        {
            fuzzy.GetComponent<Fuzzy>().isSimulating = true;
        }
    }
}
