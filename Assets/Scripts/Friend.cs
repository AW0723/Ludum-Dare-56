using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Friend : MonoBehaviour
{
    public static float movementSpeed;

    public MovementType currentMovement;

    private Vector2 stepVector;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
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

    public enum MovementType
    {
        Idle,
        TowardsClosest,
        AwayClosest,
        ClockwiseClosest,
        CounterClockwiseClosest,
    }
}
