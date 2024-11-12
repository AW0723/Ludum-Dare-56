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

        FuzzyManager.instance.startSimulation.AddListener(SetupMovement);
    }

    private void SetupMovement(Fuzzy f)
    {
        outputSocket.SetValue(new FlowData<BehaviorTypes.MovementType>(f, movementType));
    }
}
