using RuntimeNodeEditor;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BehaviorOutputNode : Node
{
    public SocketInput movementInput;
    public SocketInput signalInput;

    private IOutput movementMap;
    private IOutput signalMap;

    public override void Setup()
    {
        movementInput.connectionType = ConnectionType.Single;
        signalInput.connectionType = ConnectionType.Single;

        Register(movementInput);
        Register(signalInput);

        SetHeader("behavior");

        OnConnectionEvent += OnConnection;
        OnDisconnectEvent += OnDisconnect;
    }

    public void OnConnection(SocketInput input, IOutput output)
    {
        if (input == movementInput) { movementMap = output; movementMap.ValueUpdated += UpdateFriendsMovement; }
        if (input == signalInput) { signalMap = output; signalMap.ValueUpdated += UpdateFriendsSignal; }
    }

    public void OnDisconnect(SocketInput input, IOutput output)
    {
        if (input == movementInput) { movementMap.ValueUpdated -= UpdateFriendsMovement; movementMap = null; }
        if (input == signalInput) { signalMap.ValueUpdated -= UpdateFriendsSignal; signalMap = null; }
    }

    private void UpdateFriendsMovement()
    {
        if (movementMap == null) return;

        Dictionary<Friend, BehaviorTypes.MovementType> map;
        map = movementMap.GetValue<Dictionary<Friend, BehaviorTypes.MovementType>>();
        if (map == null) return;

        foreach (Friend f in FriendManager.instance.allFriends)
        {
            f.currentMovement = map[f];
        }
    }

    private void UpdateFriendsSignal()
    {
        if (signalMap == null) return;

        Dictionary<Friend, BehaviorTypes.Signal> map;
        map = signalMap.GetValue<Dictionary<Friend, BehaviorTypes.Signal>>();
        if (map == null) return;

        foreach (Friend f in FriendManager.instance.allFriends)
        {
            f.signal = map[f];
        }
    }
}
