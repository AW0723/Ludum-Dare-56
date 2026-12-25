using RuntimeNodeEditor;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EditorResizer : MonoBehaviour, IDragHandler
{
    public RectTransform editorHolder;

    public void OnDrag(PointerEventData eventData)
    {
        float screenHeight = Camera.main.scaledPixelHeight;
        float yPos = Mathf.Clamp(eventData.position.y, 0, screenHeight);
        transform.position = new Vector2(transform.position.x, yPos);
        editorHolder.Top(screenHeight - yPos);
    }
}
