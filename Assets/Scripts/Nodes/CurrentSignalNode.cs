using RuntimeNodeEditor;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static BehaviorTypes;

public class CurrentSignalNode : Node
{
    public SocketOutput outputSocket;

    public override void Setup()
    {
        Register(outputSocket);
        SetHeader("current color");

        FuzzyManager.instance.simulationUpdate.AddListener(SetupSignal);
    }

    private void SetupSignal(Fuzzy f)
    {
        outputSocket.SetValue(new FlowData<Signal>(f, f.signal));
    }
}
