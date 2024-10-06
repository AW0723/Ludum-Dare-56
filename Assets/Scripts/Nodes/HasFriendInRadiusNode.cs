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
        SetHeader("has friend in radius");

        radiusField.text = "1";
        radiusField.contentType = TMP_InputField.ContentType.IntegerNumber;

        FriendManager.instance.simulationUpdate.AddListener(CreateBooleanMap);
    }

    private void CreateBooleanMap()
    {
        List<Friend> friends = FriendManager.instance.allFriends;
        Dictionary<Friend, bool> map = new Dictionary<Friend, bool>();
        foreach (Friend f in friends)
        {
            map.Add(f, f.HasFriendWithinRadius(int.Parse(radiusField.text)));
        }
        outputSocket.SetValue(map);
    }
}
