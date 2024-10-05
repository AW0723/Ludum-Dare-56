using RuntimeNodeEditor;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveTowardsClosestNode : Node
{
    public SocketOutput outputSocket;

    public override void Setup()
    {
        Register(outputSocket);
        SetHeader("move towards closest friend");

        FriendManager.instance.startSimulation.AddListener(CreateMovementMap);
    }

    private void CreateMovementMap()
    {
        List<Friend> friends = FriendManager.instance.allFriends;
        Dictionary<Friend, Friend.MovementType> map = new Dictionary<Friend, Friend.MovementType>();
        foreach (Friend f in friends)
        {
            map.Add(f, Friend.MovementType.TowardsClosest);
        }
        outputSocket.SetValue(map);
    }
}
