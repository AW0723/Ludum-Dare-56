using RuntimeNodeEditor;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementNode : Node
{
    public BehaviorTypes.MovementType movementType;
    public SocketOutput outputSocket;

    public override void Setup()
    {
        Register(outputSocket);

        FriendManager.instance.startSimulation.AddListener(CreateMovementMap);
    }

    private void CreateMovementMap()
    {
        List<Friend> friends = FriendManager.instance.allFriends;
        Dictionary<Friend, BehaviorTypes.MovementType> map = new Dictionary<Friend, BehaviorTypes.MovementType>();
        foreach (Friend f in friends)
        {
            map.Add(f, movementType);
        }
        outputSocket.SetValue(map);
    }
}
