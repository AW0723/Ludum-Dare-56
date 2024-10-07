using RuntimeNodeEditor;
using UnityEngine;

public class BehaviorEditorStarter : MonoBehaviour
{
    public RectTransform editorHolderHolder;
    public RectTransform editorHolder;
    public BehaviorNodeEditor behaviorEditor;
    public int level;

    // Start is called before the first frame update
    void Start()
    {
        editorHolderHolder.Top(Camera.main.pixelHeight / 5 * 3);
        NodeGraph graph = behaviorEditor.CreateGraph<NodeGraph>(editorHolder, Color.gray, Color.yellow);
        behaviorEditor.StartEditor(graph, level);
    }
}
