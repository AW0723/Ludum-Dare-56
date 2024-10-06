using RuntimeNodeEditor;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BehaviorOutputNode : Node
{
    public SocketInput movementInput;

    private IOutput movementMap;

    public override void Setup()
    {
        movementInput.connectionType = ConnectionType.Single;

        Register(movementInput);

        SetHeader("behavior");

        OnConnectionEvent += OnConnection;
        OnDisconnectEvent += OnDisconnect;
    }

    public void OnConnection(SocketInput input, IOutput output)
    {
        movementMap = output;
        movementMap.ValueUpdated += UpdateFriendsMovement;
    }

    public void OnDisconnect(SocketInput input, IOutput output)
    {
        movementMap.ValueUpdated -= UpdateFriendsMovement;
        movementMap = null;
    }

    private void UpdateFriendsMovement()
    {
        if(movementMap == null) return;
        
        Dictionary<Friend, Friend.MovementType> map;
        map = movementMap.GetValue<Dictionary<Friend, Friend.MovementType>>();

        foreach(Friend f in FriendManager.instance.allFriends)
        {
            f.currentMovement = map[f];
        }
    }
}
