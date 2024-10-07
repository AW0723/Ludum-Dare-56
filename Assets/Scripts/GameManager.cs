using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject targetsParent;
    public GameObject levelCompleteUI;

    private List<Target> allTargets = new List<Target>();

    // Start is called before the first frame update
    void Start()
    {
        AddTargetsToList(targetsParent.transform);
        levelCompleteUI.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if(AllTargetsFilled())
        {
            levelCompleteUI.SetActive(true);
        }
    }

    public void LoadNextLevel()
    {
        int nextScene = SceneManager.GetActiveScene().buildIndex + 1;
        if(SceneManager.sceneCount > nextScene )
        {
            SceneManager.LoadScene(nextScene);
        }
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
