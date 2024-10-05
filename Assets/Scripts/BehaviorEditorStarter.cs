using RuntimeNodeEditor;
using RuntimeNodeEditor.Examples;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BehaviorEditorStarter : MonoBehaviour
{
    public RectTransform editorHolder;
    public BehaviorNodeEditor behaviorEditor;

    // Start is called before the first frame update
    void Start()
    {
        NodeGraph graph = behaviorEditor.CreateGraph<NodeGraph>(editorHolder, Color.gray, Color.yellow);
        behaviorEditor.StartEditor(graph);
    }
}
