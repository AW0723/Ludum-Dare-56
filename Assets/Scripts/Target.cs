using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class Target : MonoBehaviour
{
    public TargetType targetType;
    public int targetCount;
    public TMP_Text targetText;

    private bool isFilled;
    private List<Friend> friends = new List<Friend>();

    // Start is called before the first frame update
    void Start()
    {
        targetText.text = targetCount.ToString();
        FriendManager.instance.resetSimulation.AddListener(ResetState);
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void ResetState()
    {
        isFilled = false;
        UpdateText();
    }

    public bool IsFilled()
    {
        if (targetType == TargetType.Once && isFilled)
        {
            return true;
        }
        else if (targetType == TargetType.Stay && friends.Count >= targetCount)
        {
            return true;
        }
        return false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent(out Friend f))
        {
            friends.Add(f);
            UpdateText();
            if (friends.Count >= targetCount)
            {
                isFilled = true;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent(out Friend f))
        {
            friends.Remove(f);
            UpdateText();
        }
    }

    private void UpdateText()
    {
        if (targetType == TargetType.Once && isFilled)
        {
            return;
        }
        targetText.text = Mathf.Max(0, targetCount - friends.Count).ToString();
    }

    public enum TargetType
    {
        Stay,
        Once,
    }
}
