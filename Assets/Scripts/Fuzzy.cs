using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static BehaviorTypes;

public class Fuzzy : MonoBehaviour
{
    public static float movementSpeed;

    public MovementType currentMovement;
    public Signal signal
    {
        get => _signal;
        set => SetSignal(value);
    }
    public bool isSimulating;
    // TODO: maybe this should be somewhere else?
    public List<Sprite> fuzzySprites = new List<Sprite>();

    [SerializeField] private Signal _signal;
    private Vector2 stepVector;
    private SpriteRenderer spriteRenderer;

    // Start is called before the first frame update
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isSimulating)
        {
            SimulationUpdate();
        }

        if (Input.GetMouseButtonDown(0) && !isSimulating)
        {
            var mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);
            if (hit && hit.collider.gameObject == gameObject)
            {
                RotateSignal();
            }
        }
    }

    private void SimulationUpdate()
    {
        switch (currentMovement)
        {
            case MovementType.Idle:
                stepVector = Vector2.zero; break;
            case MovementType.TowardsClosest:
                MoveTowardsClosest(); break;
            case MovementType.AwayClosest:
                MoveAwayClosest(); break;
        }
        transform.position = (Vector2)transform.position + (stepVector * Time.deltaTime);
    }

    private void RotateSignal()
    {
        SetSignal(GetNextEnum(_signal));
    }

    private void SetSignal(Signal signal)
    {
        _signal = signal;
        Signal[] signalArr = (Signal[])Enum.GetValues(typeof(Signal));
        int index = Array.IndexOf(signalArr, signal);
        Sprite sprite = fuzzySprites[index];
        spriteRenderer.sprite = sprite;
    }

    private Fuzzy GetClosestFuzzy()
    {
        float closestDist = float.MaxValue;
        Fuzzy closestFuzzy = null;

        foreach (Fuzzy f in FuzzyManager.instance.allFuzzies)
        {
            if (f == this) { continue; }
            float dist = Vector2.Distance(transform.position, f.transform.position);
            if (dist < closestDist)
            {
                closestDist = dist;
                closestFuzzy = f;
            }
        }
        return closestFuzzy;
    }

    public bool HasFuzzyWithinRadius(int radius)
    {
        return GetClosestFuzzyVec().magnitude < radius;
    }

    private void MoveTowardsClosest()
    {
        stepVector = GetClosestFuzzyDir() * movementSpeed;
    }

    private void MoveAwayClosest()
    {
        stepVector = -GetClosestFuzzyDir() * movementSpeed;
    }

    private Vector2 GetClosestFuzzyDir()
    {
        return GetClosestFuzzyVec().normalized;
    }

    private Vector2 GetClosestFuzzyVec()
    {
        Fuzzy closestFuzzy = GetClosestFuzzy();
        return closestFuzzy.transform.position - transform.position;
    }

    public void CopyFrom(Fuzzy f)
    {
        SetSignal(f.signal);
    }

    public T GetNextEnum<T>(T val) where T : Enum
    {
        T[] arr = (T[])Enum.GetValues(val.GetType());
        int i = Array.IndexOf(arr, val);
        int next = (i + 1) % arr.Length;
        return arr[next];
    }
}
