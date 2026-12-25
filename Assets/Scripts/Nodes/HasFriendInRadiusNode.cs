using RuntimeNodeEditor;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HasFriendInRadiusNode : BehaviorNode
{
    private const string RadiusKey = "radius";
    private const int StartRadius = 3;
    private const int MaxRadius = 30;

    public TMP_InputField radiusField;
    public SocketOutput outputSocket;
    public Button lessButton;
    public Button moreButton;

    public int Radius { get; private set; } = StartRadius;

    public override void Setup()
    {
        RegisterOutput(outputSocket, SocketType.Boolean);
        SetHeader("has fuzzy in radius");

        radiusField.contentType = TMP_InputField.ContentType.IntegerNumber;
        radiusField.characterLimit = 2;
        radiusField.onValueChanged.AddListener(PreviewRadius);
        radiusField.onEndEdit.AddListener(SetRadius);
        lessButton.onClick.AddListener(() => SetRadius(Radius - 1));
        moreButton.onClick.AddListener(() => SetRadius(Radius + 1));
        SetRadius(StartRadius);
    }

    public override void OnSerialize(Serializer serializer) => serializer.Add(RadiusKey, Radius.ToString());

    public override void OnDeserialize(Serializer serializer) => SetRadius(serializer.Get(RadiusKey));

    protected override int? Compute(FuzzySenses senses) => ToValue(senses.neighbourDistance < Radius);

    // Anything that is not a sensible number falls back to the last good one.
    private void SetRadius(string text)
    {
        SetRadius(int.TryParse(text, out int value) ? value : Radius);
    }

    private void SetRadius(int value)
    {
        Radius = Mathf.Clamp(value, 1, MaxRadius);
        radiusField.SetTextWithoutNotify(Radius.ToString());
    }

    // While typing, the circles follow but the text is left alone.
    private void PreviewRadius(string text)
    {
        if (int.TryParse(text, out int value)) { Radius = Mathf.Clamp(value, 1, MaxRadius); }
    }
}
