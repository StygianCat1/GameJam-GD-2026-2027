using System;
using Script.OtherThing;
using UnityEngine;
using UnityEngine.InputSystem;

public class S_ChangeCamera : MonoBehaviour, I_Interact
{
    
    [SerializeField] string interactMessage;
    [SerializeField] GameObject camComputer;

    [SerializeField] Camera[] cameras;
    [SerializeField] private int currentCameraIndex;

    public void Start()
    {
        for (int i = 0; i < cameras.Length; i++)
        {
            cameras[i].gameObject.SetActive(i == 0);
        }
        currentCameraIndex = 0; 
    }

    public void SwitchCamera()
    {
        cameras[currentCameraIndex].gameObject.SetActive(false);
        
        currentCameraIndex = (currentCameraIndex + 1) % cameras.Length;
        
        cameras[currentCameraIndex].gameObject.SetActive(true);
    }
    
    
    
    

    public string InteractMessage => interactMessage;
    public void Interact()
    {
        camComputer.SetActive(true);
    }

    public void ChangeCamera()
    {
        if (Keyboard.current.oKey.wasPressedThisFrame)
        {
            print("oskour");
            SwitchCamera();
        }
    }
}

