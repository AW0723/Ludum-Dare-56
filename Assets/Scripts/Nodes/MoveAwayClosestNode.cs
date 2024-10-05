using RuntimeNodeEditor;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveAwayClosestNode : Node
{
    public SocketOutput outputSocket;

    public override void Setup()
    {
        Register(outputSocket);
        SetHeader("move away from closest friend");

        FriendManager.instance.startSimulation.AddListener(CreateMovementMap);
    }

    private void CreateMovementMap()
    {
        List<Friend> friends = FriendManager.instance.allFriends;
        Dictionary<Friend, Friend.MovementType> map = new Dictionary<Friend, Friend.MovementType>();
        foreach (Friend f in friends)
        {
            map.Add(f, Friend.MovementType.AwayClosest);
        }
        outputSocket.SetValue(map);
    }
}
