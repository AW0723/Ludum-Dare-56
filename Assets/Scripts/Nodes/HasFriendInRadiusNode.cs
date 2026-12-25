using RuntimeNodeEditor;
using TMPro;
using UnityEngine;

public class HasFriendInRadiusNode : BehaviorNode
{
    private const string RadiusKey = "radius";

    public TMP_InputField radiusField;
    public SocketOutput outputSocket;

    private int radius = 1;

    public override void Setup()
    {
        RegisterOutput(outputSocket, SocketType.Boolean);
        SetHeader("has fuzzy in radius");

        radiusField.contentType = TMP_InputField.ContentType.IntegerNumber;
        radiusField.characterLimit = 2;
        radiusField.onEndEdit.AddListener(SetRadius);
        SetRadius("1");
    }

    public override void OnSerialize(Serializer serializer) => serializer.Add(RadiusKey, radius.ToString());

    public override void OnDeserialize(Serializer serializer) => SetRadius(serializer.Get(RadiusKey));

    protected override int? Compute(FuzzySenses senses) => ToValue(senses.neighbourDistance < radius);

    // Anything that is not a sensible number falls back to the last good one.
    private void SetRadius(string text)
    {
        if (int.TryParse(text, out int value)) { radius = Mathf.Clamp(value, 1, 30); }
        radiusField.SetTextWithoutNotify(radius.ToString());
    }
}
