using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject targetsParent;
    public List<Target> allTargets = new List<Target>();

    // Start is called before the first frame update
    void Start()
    {
        AddTargetsToList(targetsParent.transform);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public bool AllTargetsFilled()
    {
        foreach (var target in allTargets)
        {
            if (!target.IsFilled())
            {
                return false;
            }
        }
        return true;
    }

    private void AddTargetsToList(Transform parent)
    {
        parent.GetComponentsInChildren(allTargets);
    }
}
