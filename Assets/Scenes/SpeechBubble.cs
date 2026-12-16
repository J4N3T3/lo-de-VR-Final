using UnityEngine;
using TMPro;
using System;

public class SpeechBubble : MonoBehaviour
{
    public Transform cameraTransform;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cameraTransform = Camera.main.transform;
    }
    

    void FaceCamera()
    {
        transform.LookAt(cameraTransform.position);
    }

    // Update is called once per frame
    void Update()
    {
        FaceCamera();
    }


}
