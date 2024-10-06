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
            case SocketType.Signal:
                CalculateAndSetSwitchOutput<BehaviorTypes.Signal>();
                break;
            case SocketType.Boolean:
                CalculateAndSetSwitchOutput<bool>();
                break;
        }
    }

    private void CalculateAndSetSwitchOutput<T>()
    {
        Dictionary<Friend, bool> boolMap = booleanValue.GetValue<Dictionary<Friend, bool>>();
        Dictionary<Friend, T> trueMap = trueValue.GetValue<Dictionary<Friend, T>>();
        Dictionary<Friend, T> falseMap = falseValue.GetValue<Dictionary<Friend, T>>();

        if (boolMap == null || trueMap == null || falseMap == null)
        {
            return;
        }

        Dictionary<Friend, T> resultMap = new Dictionary<Friend, T>();
        foreach (KeyValuePair<Friend, bool> entry in boolMap)
        {
            resultMap[entry.Key] = entry.Value ? trueMap[entry.Key] : falseMap[entry.Key];
        }
        switchOutput.SetValue(resultMap);
    }
}
