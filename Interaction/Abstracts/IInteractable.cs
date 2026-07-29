using UnityEngine;

public interface IInteractable
{
    public string LookingAt(RaycastHit raycastHit, Interactor interactor);
    public void LookAway(Interactor interactor);
}