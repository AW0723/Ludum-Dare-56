using RuntimeNodeEditor;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClosestFriendNode : Node
{
    public GameObject individual;
    public SocketOutput outputSocket;

    public override void Setup()
    {
        Register(outputSocket);
        SetHeader("closest friend");
    }
}
