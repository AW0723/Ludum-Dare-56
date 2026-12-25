using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject targetsParent;
    public GameObject levelCompleteContainer;
    public GameObject nextLevelButton;

    private List<Target> allTargets = new List<Target>();

    // Start is called before the first frame update
    void Start()
    {
        AddTargetsToList(targetsParent.transform);
        levelCompleteContainer.SetActive(false);
        nextLevelButton.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (AllTargetsFilled())
        {
            if (HasNextScene())
            {
                levelCompleteContainer.SetActive(true);
                nextLevelButton.SetActive(true);
            }
            else
            {
                levelCompleteContainer.SetActive(true);
                nextLevelButton.SetActive(false);
            }
        }
    }

    public void LoadNextLevel()
    {
        int nextScene = SceneManager.GetActiveScene().buildIndex + 1;
        if (HasNextScene())
        {
            SceneManager.LoadScene(nextScene);
        }
    }

    private bool HasNextScene()
    {
        return SceneManager.GetActiveScene().buildIndex < SceneManager.sceneCountInBuildSettings - 1;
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
