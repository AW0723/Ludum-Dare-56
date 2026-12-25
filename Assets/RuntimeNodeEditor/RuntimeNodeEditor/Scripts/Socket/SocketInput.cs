using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace RuntimeNodeEditor
{
    public class SocketInput : Socket, IPointerClickHandler, IDragHandler, IEndDragHandler
    {
        public List<Connection> Connections { get; private set; }

        public override void Setup()
        {
            Connections = new List<Connection>();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            Events.InvokeInputSocketClick(this, eventData);
        }

        //  a wire can be started from either end
        public void OnDrag(PointerEventData eventData)
        {
            Events.InvokeSocketDragFrom(this);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            foreach (var item in eventData.hovered)
            {
                var output = item.GetComponent<SocketOutput>();
                if (output != null)
                {
                    Events.InvokeInputSocketDragDropTo(output);
                    return;
                }
            }

            Events.InvokeInputSocketDragDropTo(null);
        }

        public void Connect(Connection conn)
        {
            Connections.Add(conn);
        }

        public void Disconnect(Connection conn)
        {
            Connections.Remove(conn);
        }

        public override bool HasConnection()
        {
            return Connections.Count > 0;
        }
    }
}