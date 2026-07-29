using UnityEngine;

public class CustomInteractableExample : Interactable
{ 
    protected override void OnInteract(RaycastHit hit, Interactor interactor)
    {
        Debug.Log("Interacted");
    }

    protected override void OnInteractFail(RaycastHit hit, Interactor interactor)
    {
        Debug.Log("Interaction failed");
    }

    protected override void OnLookAt(RaycastHit hit, Interactor interactor)
    {
        Debug.Log("Looked at");
    }

    protected override void OnLookAtInRange(RaycastHit hit, Interactor interactor)
    {
        Debug.Log("Looked at in range");
    }

    protected override void OnLookAway(Interactor interactor)
    {
        Debug.Log("Looked away");
    }
    
    protected override void OnLookAwayInRange(Interactor interactor)
    {
        Debug.Log("Looked away in range");
    }
}
