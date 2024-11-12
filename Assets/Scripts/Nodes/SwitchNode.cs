using RuntimeNodeEditor;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class SwitchNode : Node
{
    public TMP_Dropdown dropdown;
    public SocketInput booleanInput;
    public SocketInput trueInput;
    public SocketInput falseInput;
    public SocketOutput switchOutput;

    private IOutput booleanValue;
    private IOutput trueValue;
    private IOutput falseValue;
    private NodeGraph nodeGraph;

    public override void Setup()
    {
        // TODO: node shouldn't be referencing node graph? since node should be lower level
        nodeGraph = GameObject.Find("NodeGraph").GetComponentInChildren<NodeGraph>();

        booleanInput.connectionType = ConnectionType.Single;
        trueInput.connectionType = ConnectionType.Single;
        falseInput.connectionType = ConnectionType.Single;

        Register(booleanInput);
        Register(trueInput);
        Register(falseInput);
        Register(switchOutput);

        SetHeader("switch");

        dropdown.AddOptions(BehaviorTypes.GetDropdownOptions<SocketType>());

        dropdown.onValueChanged.AddListener(selected =>
        {
            OnConnectedValueUpdated();
            UpdateSocketType();
        });

        OnConnectionEvent += OnConnection;
        OnDisconnectEvent += OnDisconnect;
    }

    public void OnConnection(SocketInput input, IOutput output)
    {
        if (input == booleanInput) { booleanValue = output; booleanValue.ValueUpdated += OnConnectedValueUpdated; }
        if (input == trueInput) { trueValue = output; trueValue.ValueUpdated += OnConnectedValueUpdated; }
        if (input == falseInput) { falseValue = output; falseValue.ValueUpdated += OnConnectedValueUpdated; }
    }

    public void OnDisconnect(SocketInput input, IOutput output)
    {
        if (input == booleanInput) { booleanValue.ValueUpdated -= OnConnectedValueUpdated; booleanValue = null; }
        if (input == trueInput) { trueValue.ValueUpdated -= OnConnectedValueUpdated; trueValue = null; }
        if (input == falseInput) { falseValue.ValueUpdated -= OnConnectedValueUpdated; falseValue = null; }
    }

    private void UpdateSocketType()
    {
        trueInput.SetSocketType((SocketType)dropdown.value);
        falseInput.SetSocketType((SocketType)dropdown.value);
        switchOutput.SetSocketType((SocketType)dropdown.value);

        if (trueInput != null) nodeGraph.Disconnect(trueInput);
        if (falseInput != null) nodeGraph.Disconnect(falseInput);
        if (switchOutput != null && switchOutput.connection != null) nodeGraph.Disconnect(switchOutput.connection);
    }

    private void OnConnectedValueUpdated()
    {
        if (booleanValue == null || trueValue == null || falseValue == null)
        {
            return;
        }

        CalculateSwitch();
    }

    private void CalculateSwitch()
    {
        var socketType = (SocketType)dropdown.value;
        switch (socketType)
        {
            case SocketType.Movement:
                CalculateAndSetSwitchOutput<BehaviorTypes.MovementType>();
                break;
            case SocketType.Color:
                CalculateAndSetSwitchOutput<BehaviorTypes.Signal>();
                break;
            case SocketType.Boolean:
                CalculateAndSetSwitchOutput<bool>();
                break;
        }
    }

    private void CalculateAndSetSwitchOutput<T>()
    {
        // TODO: create a class instead?
        FlowData<bool> boolFlowData = booleanValue.GetValue<FlowData<bool>>();
        FlowData<T> trueFlowData = trueValue.GetValue<FlowData<T>>();
        FlowData<T> falseFlowData = falseValue.GetValue<FlowData<T>>();

        if (boolFlowData == null || trueFlowData == null || falseFlowData == null)
        {
            return;
        }

        // TODO: check fuzzies are the same?
        T switchValue = boolFlowData.data ? trueFlowData.data : falseFlowData.data;
        switchOutput.SetValue(new FlowData<T>(boolFlowData.fuzzy, switchValue));
    }
}
