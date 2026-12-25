using RuntimeNodeEditor;

public class LogicNode : DropdownNode
{
    public enum Operation
    {
        And,
        Or,
    }

    public SocketInput firstInput;
    public SocketInput secondInput;
    public SocketOutput output;

    public override void Setup()
    {
        RegisterInput(firstInput, SocketType.Boolean);
        RegisterInput(secondInput, SocketType.Boolean);
        RegisterOutput(output, SocketType.Boolean);
        SetHeader("and / or");
        SetupDropdown<Operation>();
    }

    protected override int? Compute(FuzzySenses senses)
    {
        int? first = Read(firstInput, senses);
        int? second = Read(secondInput, senses);
        if (first == null || second == null) { return null; }
        return (Operation)dropdown.value == Operation.And ? first & second : first | second;
    }
}
