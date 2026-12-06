using System;
using Script.OtherThing;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class S_Interact : MonoBehaviour
{
    [SerializeField] public Camera playerCamera;
    
    [SerializeField] public TextMeshProUGUI interactionText;
    
    [SerializeField] public float castInteractionDistance = 5.0f;
    
    private I_Interact currentTargetedInteractable;
    
    
    
    void Update()
    {
        UpdateCurrentInteractable();
        UpdateInteractionText();
    }

    private void UpdateCurrentInteractable()
    {
        var ray = playerCamera.ViewportPointToRay(new Vector2(0.5f, 0.5f));
        
        Physics.Raycast(ray, out RaycastHit hit, castInteractionDistance);
        
        currentTargetedInteractable = hit.collider?.GetComponent<I_Interact>();
    }

    private void UpdateInteractionText()
    {
        if (currentTargetedInteractable == null)
        {
            interactionText.text = string.Empty;
            return;
        }
        interactionText.text = currentTargetedInteractable.InteractMessage;
    }

    public void Interact()
    {

        if (Keyboard.current.eKey.wasPressedThisFrame && currentTargetedInteractable != null)
        {
            print("aled");
            currentTargetedInteractable?.Interact();    
        }
    }
    
}
