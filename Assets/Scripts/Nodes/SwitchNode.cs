using RuntimeNodeEditor;

/// <summary>Passes on one of two values, depending on a true/false input.</summary>
public class SwitchNode : DropdownNode
{
    public SocketInput booleanInput;
    public SocketInput trueInput;
    public SocketInput falseInput;
    public SocketOutput switchOutput;

    public override void Setup()
    {
        RegisterInput(booleanInput, SocketType.Boolean);
        RegisterInput(trueInput, SocketType.Movement);
        RegisterInput(falseInput, SocketType.Movement);
        RegisterOutput(switchOutput, SocketType.Movement);
        SetHeader("switch");
        SetupDropdown<SocketType>();
        dropdown.onValueChanged.AddListener(OnTypeChanged);
    }

    protected override int? Compute(FuzzySenses senses)
    {
        int? condition = Read(booleanInput, senses);
        if (condition == null) { return null; }
        return Read(condition == 1 ? trueInput : falseInput, senses);
    }

    // Wires of the old type no longer fit, so they are removed.
    private void OnTypeChanged(int choice)
    {
        var type = (SocketType)choice;
        trueInput.SetSocketType(type);
        falseInput.SetSocketType(type);
        switchOutput.SetSocketType(type);

        var graph = GetComponentInParent<NodeGraph>();
        graph.Disconnect(trueInput);
        graph.Disconnect(falseInput);
        graph.Disconnect(switchOutput);
    }
}
