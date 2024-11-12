using RuntimeNodeEditor;
using TMPro;
using static BehaviorTypes;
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

        SetHeader("color is");

        dropdown.AddOptions(GetDropdownOptions<Signal>());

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
        CalculateBoolValue((Signal)dropdown.value);
    }

    private void CalculateBoolValue(Signal selectedSignal)
    {
        FlowData<Signal> flowData = signalValue.GetValue<FlowData<Signal>>();
        bool isSignal = flowData.data == selectedSignal;
        boolOutput.SetValue(new FlowData<bool>(flowData.fuzzy, isSignal));
    }
}
