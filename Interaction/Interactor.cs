using UnityEngine;
using TMPro;

public class Interactor : MonoBehaviour
{
    [SerializeField] private GameObject interactPrompt;
    [SerializeField] private TextMeshProUGUI interactText;
    [SerializeField] private float maxRange = 100f;
    [SerializeField] private LayerMask ignoreRaycast;

    private IInteractable currentInteractable;

    private void Update()
    {
        string prompt = "";

        IInteractable newInteractable = GetInteractable(out RaycastHit hit);

        if (newInteractable != currentInteractable)
        {
            currentInteractable?.LookAway(this);
            currentInteractable = newInteractable;
        }

        if (currentInteractable != null)
            prompt = currentInteractable.LookingAt(hit, this);

        interactPrompt.SetActive(!string.IsNullOrWhiteSpace(prompt));

        if (interactPrompt.activeSelf)
            interactText.text = prompt;
    }

    private IInteractable GetInteractable(out RaycastHit hit)
    {
        if (Physics.Raycast(transform.position, transform.forward, out hit, maxRange, ~ignoreRaycast) &&
            hit.collider.TryGetComponent(out IInteractable interactable))
        {
            return interactable;
        }

        return null;
    }

}