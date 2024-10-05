using RuntimeNodeEditor;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CombineVectorNode : Node
{
    public TMP_Text resultText;

    public SocketInput xInput;
    public SocketInput yInput;

    private IOutput _xPos;
    private IOutput _yPos;

    public override void Setup()
    {
        xInput.connectionType = ConnectionType.Single;
        yInput.connectionType = ConnectionType.Single;

        Register(xInput);
        Register(yInput);

        SetHeader("combine vector");

        OnConnectionEvent += OnConnection;
        OnDisconnectEvent += OnDisconnect;
    }

    public void OnConnection(SocketInput input, IOutput output)
    {
        if (input == xInput) { _xPos = output; _xPos.ValueUpdated += CombineVector; }
        if (input == yInput) { _yPos = output; _yPos.ValueUpdated += CombineVector; }

        CombineVector();
    }

    public void OnDisconnect(SocketInput input, IOutput output)
    {
        if (input == xInput) { _xPos.ValueUpdated -= CombineVector; _xPos = null; }
        if (input == yInput) { _yPos.ValueUpdated -= CombineVector; _yPos = null; }

        CombineVector();
    }

    private void CombineVector()
    {

    }
}
