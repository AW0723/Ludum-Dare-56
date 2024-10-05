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
    }

    private void OnLevelLoad()
    {
        Friend.movementSpeed = 5;
        AddFriendsToList();
        DisableFriends();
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
