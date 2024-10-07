using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static BehaviorTypes;

public class Friend : MonoBehaviour
{
    public static float movementSpeed;

    public MovementType currentMovement;
    public Signal signal
    {
        get => _signal;
        set => SetSignal(value);
    }
    public bool isSimulating;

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
        Color color = Color.white;
        switch (signal)
        {
            case Signal.White: color = Color.white; break;
            case Signal.Green: color = Color.green; break;
            //case Signal.Blue: color = Color.blue; break;
            case Signal.Red: color = Color.red; break;
                //case Signal.Yellow: color = Color.yellow; break;
        }
        spriteRenderer.color = color;
    }

    private Friend GetClosestFriend()
    {
        float closestDist = float.MaxValue;
        Friend closestFriend = null;

        foreach (Friend f in FriendManager.instance.allFriends)
        {
            if (f == this) { continue; }
            float dist = Vector2.Distance(transform.position, f.transform.position);
            if (dist < closestDist)
            {
                closestDist = dist;
                closestFriend = f;
            }
        }
        return closestFriend;
    }

    public bool HasFriendWithinRadius(int radius)
    {
        return GetClosestFriendVec().magnitude < radius;
    }

    private void MoveTowardsClosest()
    {
        stepVector = GetClosestFriendDir() * movementSpeed;
    }

    private void MoveAwayClosest()
    {
        stepVector = -GetClosestFriendDir() * movementSpeed;
    }

    private Vector2 GetClosestFriendDir()
    {
        return GetClosestFriendVec().normalized;
    }

    private Vector2 GetClosestFriendVec()
    {
        Friend closestFriend = GetClosestFriend();
        return closestFriend.transform.position - transform.position;
    }

    public void CopyFrom(Friend f)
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
