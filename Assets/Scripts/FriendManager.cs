using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class FriendManager : MonoBehaviour
{
    public static FriendManager instance;

    public List<Friend> allFriends = new List<Friend>();
    public GameObject friendsParent;
    public GameObject startButton;
    public GameObject resetButton;

    public UnityEvent startSimulation;
    public UnityEvent resetSimulation;
    public UnityEvent simulationUpdate;

    private bool runningSimulation;
    private GameObject friendsSnapshot;

    private void Awake()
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
    }

    // Start is called before the first frame update
    void Start()
    {
        OnLevelLoad();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        if (runningSimulation)
        {
            simulationUpdate.Invoke();
        }
    }

    public void StartSimulation()
    {
        runningSimulation = true;
        RecordFriendState();

        EnableFriendSimulation();
        startSimulation.Invoke();

        startButton.SetActive(false);
        resetButton.SetActive(true);
    }

    public void ResetSimulation()
    {
        runningSimulation = false;
        RestoreFriendState();

        DisableFriendSimulation();
        resetSimulation.Invoke();

        resetButton.SetActive(false);
        startButton.SetActive(true);
    }

    private void OnLevelLoad()
    {
        Friend.movementSpeed = 1;
        UpdateFriendsList(friendsParent.transform);
        DisableFriendSimulation();
    }

    private void RecordFriendState()
    {
        if (friendsSnapshot != null)
        {
            Destroy(friendsSnapshot);
        }
        friendsSnapshot = Instantiate(friendsParent);
        friendsSnapshot.name = "Friends Snapshot";
        friendsSnapshot.SetActive(false);
    }

    private void RestoreFriendState()
    {
        Destroy(friendsParent);
        friendsParent = Instantiate(friendsSnapshot);
        friendsParent.name = "Friends";
        friendsParent.SetActive(true);
        UpdateFriendsList(friendsParent.transform);
    }

    public void UpdateFriendsList(Transform parent)
    {
        allFriends.Clear();
        parent.GetComponentsInChildren(allFriends);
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
