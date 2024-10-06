using RuntimeNodeEditor;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
public class SignalIsNode : Node
{
    public TMP_Dropdown dropdown;
    public SocketInput signalInput;
    public SocketOutput boolOutput;

    private IOutput signalValue;

    public override void Setup()
    {
        signalInput.connectionType = ConnectionType.Single;

        Register(signalInput);
        Register(boolOutput);

        SetHeader("signal is");

        dropdown.AddOptions(new List<TMP_Dropdown.OptionData>
        {
            new TMP_Dropdown.OptionData(Friend.Signal.White.ToString()),
            new TMP_Dropdown.OptionData(Friend.Signal.Green.ToString()),
            new TMP_Dropdown.OptionData(Friend.Signal.Red.ToString()),
        });

        OnConnectionEvent += OnConnection;
        OnDisconnectEvent += OnDisconnect;
    }

    public void OnConnection(SocketInput input, IOutput output)
    {
        signalValue = output;
        signalValue.ValueUpdated += OnConnectedValueUpdated; 
    }

    public void OnDisconnect(SocketInput input, IOutput output)
    {
        signalValue.ValueUpdated -= OnConnectedValueUpdated; 
        signalValue = null; 
    }

    private void OnConnectedValueUpdated()
    {
        CalculateBoolMap((Friend.Signal)dropdown.value);
    }

    private void CalculateBoolMap(Friend.Signal signal)
    {
        Dictionary<Friend, bool> boolMap = new Dictionary<Friend, bool>();
        Dictionary<Friend, Friend.Signal> signalMap = signalValue.GetValue<Dictionary<Friend, Friend.Signal>>();
        foreach (var keyVal in signalMap)
        {
            boolMap[keyVal.Key] = keyVal.Value == signal;
        }
        boolOutput.SetValue(boolMap);
    }
}
