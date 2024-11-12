using RuntimeNodeEditor;
using System.Collections.Generic;
using TMPro;

public class HasFriendInRadiusNode : Node
{
    public TMP_InputField radiusField;
    public SocketOutput outputSocket;

    public override void Setup()
    {
        Register(outputSocket);
        SetHeader("has fuzzy in radius");

        radiusField.text = "1";
        radiusField.contentType = TMP_InputField.ContentType.IntegerNumber;

        FuzzyManager.instance.simulationUpdate.AddListener(SetupBoolean);
    }

    private void SetupBoolean(Fuzzy f)
    {
        int radius = int.Parse(radiusField.text);
        bool hasFuzzyWithinRadius = f.HasFuzzyWithinRadius(radius);
        outputSocket.SetValue(new FlowData<bool>(f, hasFuzzyWithinRadius));
    }
}
