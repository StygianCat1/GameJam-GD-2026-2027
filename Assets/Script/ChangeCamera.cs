using System;
using Script.OtherThing;
using UnityEngine;
using UnityEngine.InputSystem;

public class ChangeCamera : MonoBehaviour, I_Interact
{
    
    [SerializeField] string interactMessage;
    [SerializeField] GameObject camComputer;
    [SerializeField] GameObject cameraHall;
    [SerializeField] GameObject cameraAlien1;
    [SerializeField] GameObject cameraAlien2;
    [SerializeField] GameObject cameraCorridor1;
    [SerializeField] GameObject cameraCorridor2;
    [SerializeField] GameObject cameraAnimal1;
    [SerializeField] GameObject cameraAnimal2;
    

    public string InteractMessage => interactMessage;
    public void Interact()
    {
        camComputer.SetActive(true);
        throw new NotImplementedException();
    }
    
    public void CameraManager()
    {
        if (Keyboard.current.oKey.wasPressedThisFrame)
        {
            print("oskour");
        }
    }
    
    
}

