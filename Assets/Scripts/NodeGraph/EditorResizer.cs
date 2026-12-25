using RuntimeNodeEditor;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Grip on the editor's top edge: drag to trade space between the fuzzies and the graph.</summary>
public class EditorResizer : MonoBehaviour, IDragHandler
{
    private const float MinShare = 0.12f;
    private const float MaxShare = 0.85f;
    private const float StartShare = 0.4f;

    public RectTransform editorHolder;

    private RectTransform canvas;

    private void Start()
    {
        canvas = (RectTransform)GetComponentInParent<Canvas>().rootCanvas.transform;
        SetShare(StartShare);
    }

    public void OnDrag(PointerEventData eventData) => SetShare(eventData.position.y / Screen.height);

    // The grip is a child of the holder's top edge, so it follows by itself.
    private void SetShare(float share)
    {
        editorHolder.Top(canvas.rect.height * (1f - Mathf.Clamp(share, MinShare, MaxShare)));
    }
}
