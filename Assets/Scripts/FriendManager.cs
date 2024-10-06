using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class FriendManager : MonoBehaviour
{
    public static FriendManager instance;

    public List<Friend> allFriends = new List<Friend>();
    public Transform friendsParent;
    public GameObject startButton;
    public GameObject resetButton;

    public UnityEvent startSimulation;
    public UnityEvent simulationUpdate;

    private bool runningSimulation;
    private List<Vector2> initialPos = new List<Vector2>();

    // Start is called before the first frame update
    void Start()
    {
        if (instance != null && instance != this)
        {
            Destroy(this);
            return;
        }
        else
        {
            instance = this;
        }

        OnLevelLoad();
    }

    // Update is called once per frame
    void Update()
    {
        if (runningSimulation)
        {
            simulationUpdate.Invoke();
        }
    }

    public void StartSimulation()
    {
        runningSimulation = true;

        EnableFriendSimulation();
        startSimulation.Invoke();
        startButton.SetActive(false);
        resetButton.SetActive(true);
    }

    public void ResetSimulation()
    {
        runningSimulation = false;

        DisableFriendSimulation();
        resetButton.SetActive(false);
        startButton.SetActive(true);

        for (int i = 0; i < allFriends.Count; i++)
        {
            allFriends[i].transform.position = initialPos[i];
        }
    }

    private void OnLevelLoad()
    {
        Friend.movementSpeed = 1;
        AddFriendsToList();
        DisableFriendSimulation();

        foreach (Friend f in allFriends)
        {
            initialPos.Add(f.transform.position);
        }
    }

    public void AddFriendsToList()
    {
        friendsParent.GetComponentsInChildren(allFriends);
    }

    public void DisableFriendSimulation()
    {
        foreach (Friend friend in allFriends)
        {
            friend.GetComponent<Friend>().isSimulating = false;
        }
    }

    public void EnableFriendSimulation()
    {
        foreach (Friend friend in allFriends)
        {
            friend.GetComponent<Friend>().isSimulating = true;
        }
    }
}
