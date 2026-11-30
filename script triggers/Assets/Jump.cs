using System.Collections;
using UnityEngine;

public class Jump : MonoBehaviour
{
    public GameObject speechBubble;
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

    public void StartJump()
    {
        Debug.Log("cachau");
        Show();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
