using RuntimeNodeEditor;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CurrentSignalNode : Node
{
    public SocketOutput outputSocket;

    public override void Setup()
    {
        Register(outputSocket);
        SetHeader("current signal");

        FriendManager.instance.simulationUpdate.AddListener(CreateSignalMap);
    }

    private void CreateSignalMap()
    {
        List<Friend> friends = FriendManager.instance.allFriends;
        Dictionary<Friend, BehaviorTypes.Signal> map = new Dictionary<Friend, BehaviorTypes.Signal>();
        foreach (Friend f in friends)
        {
            map.Add(f, f.signal);
        }
        outputSocket.SetValue(map);
    }
}
