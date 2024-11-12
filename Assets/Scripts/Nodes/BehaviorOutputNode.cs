using RuntimeNodeEditor;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static BehaviorTypes;

public class BehaviorOutputNode : Node
{
    public SocketInput movementInput;
    public SocketInput signalInput;

    private IOutput movementValue;
    private IOutput signalValue;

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
        if (input == movementInput) { movementValue = output; movementValue.ValueUpdated += UpdateFuzziesMovement; }
        if (input == signalInput) { signalValue = output; signalValue.ValueUpdated += UpdateFuzziesSignal; }
    }

    public void OnDisconnect(SocketInput input, IOutput output)
    {
        if (input == movementInput) { movementValue.ValueUpdated -= UpdateFuzziesMovement; movementValue = null; }
        if (input == signalInput) { signalValue.ValueUpdated -= UpdateFuzziesSignal; signalValue = null; }
    }

    private void UpdateFuzziesMovement()
    {
        if (movementValue == null) return;

        FlowData<MovementType> flowData = movementValue.GetValue<FlowData<MovementType>>();
        if (flowData == null) return;

        flowData.fuzzy.currentMovement = flowData.data;
    }

    private void UpdateFuzziesSignal()
    {
        if (signalValue == null) return;

        FlowData<Signal> flowData = signalValue.GetValue<FlowData<Signal>>();
        if (flowData == null) return;

        flowData.fuzzy.signal = flowData.data;
    }
}
