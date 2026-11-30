using System.Collections;
using UnityEngine;


public class Trigger : MonoBehaviour
{
    public Jump jumpObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    private void OnTriggerStay(Collider other)
    {
        
        if (other.gameObject.tag == "CubeTrigger")
        {
            jumpObject.StartJump();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
