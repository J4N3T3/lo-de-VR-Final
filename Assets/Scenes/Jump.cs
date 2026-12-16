using System.Collections;
using UnityEngine;

public class Jump : MonoBehaviour
{
    public GameObject speechBubble;
    bool isInside = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Hide();
    }

    void Hide()
    {
        speechBubble.SetActive(false);
    }

    void Show()
    {
        speechBubble.SetActive(true);
    }

    public void StartMessage()
    {
        Debug.Log("in");
        isInside = true;
        Show();
    }

    public void EndMessage()
    {
        Debug.Log("out");
        isInside = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (isInside==false)
        {
            Hide();
        }
        
    }
}
