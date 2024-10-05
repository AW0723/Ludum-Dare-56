using RuntimeNodeEditor;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HasFriendInRadiusNode : Node
{
    public SocketOutput outputSocket;

    public override void Setup()
    {
        Register(outputSocket);
        SetHeader("has friend in radius");

        FriendManager.instance.simulationUpdate.AddListener(CreateBooleanMap);
    }

    private void CreateBooleanMap()
    {
        List<Friend> friends = FriendManager.instance.allFriends;
        Dictionary<Friend, bool> map = new Dictionary<Friend, bool>();
        foreach (Friend f in friends)
        {
            map.Add(f, f.HasFriendWithinRadius(3));
        }
        outputSocket.SetValue(map);
    }
}
