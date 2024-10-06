using RuntimeNodeEditor;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SignalNode : Node
{
    public TMP_Dropdown dropdown;
    public SocketOutput outputSocket;

    public override void Setup()
    {
        Register(outputSocket);

        SetHeader("signal");

        dropdown.AddOptions(BehaviorTypes.GetDropdownOptions<BehaviorTypes.Signal>());

        FriendManager.instance.startSimulation.AddListener(CreateSignalMap);
    }

    private void CreateSignalMap()
    {
        List<Friend> friends = FriendManager.instance.allFriends;
        Dictionary<Friend, BehaviorTypes.Signal> map = new Dictionary<Friend, BehaviorTypes.Signal>();
        foreach (Friend f in friends)
        {
            map.Add(f, (BehaviorTypes.Signal)dropdown.value);
        }
        outputSocket.SetValue(map);
    }
}
