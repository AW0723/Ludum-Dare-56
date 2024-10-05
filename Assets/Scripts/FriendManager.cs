using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class FriendManager : MonoBehaviour
{
    public static FriendManager instance;

    public List<Friend> allFriends = new List<Friend>();
    public Transform friendsParent;
    public UnityEvent startSimulation;
    public GameObject startButton;
    public GameObject resetButton;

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

    }

    public void StartSimulation()
    {
        EnableFriends();
        startSimulation.Invoke();
        startButton.SetActive(false);
        resetButton.SetActive(true);
    }

    public void ResetSimulation()
    {
        DisableFriends();
        resetButton.SetActive(false);
        startButton.SetActive(true);

        for(int i = 0; i < allFriends.Count; i++)
        {
            allFriends[i].transform.position = initialPos[i];
        }
    }

    private void OnLevelLoad()
    {
        Friend.movementSpeed = 1;
        AddFriendsToList();
        DisableFriends();

        foreach (Friend f in allFriends)
        {
            initialPos.Add(f.transform.position);
        }
    }

    public void AddFriendsToList()
    {
        friendsParent.GetComponentsInChildren(allFriends);
    }

    public void DisableFriends()
    {
        foreach (Friend friend in allFriends)
        {
            friend.GetComponent<Friend>().enabled = false;
        }
    }

    public void EnableFriends()
    {
        foreach (Friend friend in allFriends)
        {
            friend.GetComponent<Friend>().enabled = true;
        }
    }
}
