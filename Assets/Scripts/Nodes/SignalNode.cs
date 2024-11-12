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

        SetHeader("color");

        dropdown.AddOptions(BehaviorTypes.GetDropdownOptions<BehaviorTypes.Signal>());

        FuzzyManager.instance.startSimulation.AddListener(SetupSignal);
    }

    private void SetupSignal(Fuzzy f)
    {
        BehaviorTypes.Signal selectedSignal = (BehaviorTypes.Signal)dropdown.value;
        FlowData<BehaviorTypes.Signal> flowData = new FlowData<BehaviorTypes.Signal>(f, selectedSignal);
        outputSocket.SetValue(flowData);
    }
}
