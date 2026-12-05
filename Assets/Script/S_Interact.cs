using System;
using Script.OtherThing;
using TMPro;
using UnityEngine;

public class S_Interact : MonoBehaviour
{
    [SerializeField] public Camera playerCamera;
    
    [SerializeField] public TextMeshProUGUI interactionText;
    
    [SerializeField] public float castInteractionDistance = 5.0f;
    
    private I_Interact currentTargetedInteractable;
    
    
    // Update is called once per frame
    void Update()
    {
        UpdateCurrentInteractable();
        //UpdateInteractionText();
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
        print("aled");
        currentTargetedInteractable?.Interact();   
    }
    
}
