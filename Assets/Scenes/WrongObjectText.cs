using UnityEngine;

public class WrongObjectText : MonoBehaviour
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
        Debug.Log("aparece");
        isInside = true;
    }

    public void EndMessage()
    {
        Debug.Log("desaparece");
        isInside=false;
    }
    // Update is called once per frame
    void Update()
    {
        if (isInside == true)
        {
            Show();
        }
        else
        {
            Hide();
        }
    }
}
