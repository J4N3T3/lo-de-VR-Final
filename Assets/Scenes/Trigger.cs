using System.Collections;
using UnityEngine;


public class Trigger : MonoBehaviour
{
    public FirstTextAppear FirstText;
    public WrongObjectText WrongObject;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        
        if (other.gameObject.tag == "FirstCorrect")
        {
            FirstText.StartMessage();
        }
        else
        {
            WrongObject.StartMessage();
            FirstText.WrongInside();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "FirstCorrect")
        {
            FirstText.EndMessage();
        }
        else
        {
            WrongObject.EndMessage();
            FirstText.WrongOutside();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
