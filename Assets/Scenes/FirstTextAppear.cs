using System.Collections;
using UnityEngine;

public class FirstTextAppear : MonoBehaviour
{
    public GameObject speechBubbleFirst;
    public SecondTextAppear nextText;

    bool isInside = false;
    bool wrongInside = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }


    void Hide()
    {
        speechBubbleFirst.SetActive(false);
    }

    void Show()
    {
        speechBubbleFirst.SetActive(true);
    }

    public void WrongInside()
    {
        Debug.Log("wrong in");
        wrongInside = true;
    }

    public void WrongOutside()
    {
        Debug.Log("wrong out");
        wrongInside = false;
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
        if (isInside==true && wrongInside == false)
        {
            nextText.NextText();
            Hide();
        }
        else if (wrongInside==true)
        {
            Hide();
        }
        else if (wrongInside==false && isInside == false && speechBubbleFirst.activeSelf == false && nextText.isActiveAndEnabled==false)
        {
            Show();
        }

    }
}
