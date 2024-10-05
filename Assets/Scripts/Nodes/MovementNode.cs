using RuntimeNodeEditor;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementNode : Node
{
    public Friend.MovementType movementType;
    public SocketOutput outputSocket;

    public override void Setup()
    {
        Register(outputSocket);

        FriendManager.instance.startSimulation.AddListener(CreateMovementMap);
    }

    private void CreateMovementMap()
    {
        List<Friend> friends = FriendManager.instance.allFriends;
        Dictionary<Friend, Friend.MovementType> map = new Dictionary<Friend, Friend.MovementType>();
        foreach (Friend f in friends)
        {
            map.Add(f, movementType);
        }
        outputSocket.SetValue(map);
    }
}
