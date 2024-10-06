using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class Target : MonoBehaviour
{
    public int targetCount;
    public TMP_Text targetText;

    private List<Friend> friends = new List<Friend>();

    // Start is called before the first frame update
    void Start()
    {
        targetText.text = targetCount.ToString();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public bool IsFilled()
    {
        return friends.Count == targetCount;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent(out Friend f))
        {
            friends.Add(f);
            UpdateText();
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
        targetText.text = (targetCount - friends.Count).ToString();
    }
}
