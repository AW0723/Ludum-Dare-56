using UnityEngine;
using UnityEngine.UI;

namespace RuntimeNodeEditor
{
    public abstract class Socket : MonoBehaviour
    {
        public Node             OwnerNode { get { return _ownerNode; } }
        public ISocketEvents    Events    { get { return _socketEvents; } }
        
        public string           socketId;
        public SocketHandle     handle;
        public ConnectionType   connectionType;
        public SocketType       socketType;
        public Image handleImage;
        private Node            _ownerNode;
        private ISocketEvents   _socketEvents;

        public void SetOwner(Node owner, ISocketEvents events)
        {
            _ownerNode = owner;
            _socketEvents = events;
            Setup();
        }

        public void SetSocketType(SocketType socketType)
        {
            this.socketType = socketType;
            handleImage.color = GetColor(socketType);
        }

        public static Color GetColor(SocketType socketType)
        {
            string colorHex = "#FFFFFF";
            switch(socketType)
            {
                case SocketType.Movement: colorHex = "#80E02F"; break;
                case SocketType.Color: colorHex = "#FFD600"; break;
                case SocketType.Boolean: colorHex = "#FF79B9"; break;
            }
            ColorUtility.TryParseHtmlString(colorHex, out Color color);
            return color;
        }

        public virtual void Setup() { }
        public abstract bool HasConnection();

    }
}