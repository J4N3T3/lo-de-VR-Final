using System.Collections;
using UnityEngine;

public class SecondTextAppear : MonoBehaviour
{
    public GameObject speechBubbleSecond;
    
    bool nextText = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    void Hide()
    {
        speechBubbleSecond.SetActive(false);
    }

    void Show()
    {
        speechBubbleSecond.SetActive(true);
    }

    public void NextText()
    {
        nextText = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (nextText == true)
        {
            Show();
        }

    }
}
