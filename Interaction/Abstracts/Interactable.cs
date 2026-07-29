using UnityEngine;
using UnityEngine.InputSystem;

public abstract class Interactable : MonoBehaviour, IInteractable
{ 
    [field: SerializeField] public InputActionReference Input { get; set; }
    [field: SerializeField] public float InteractRange { get; set; } = 2f;

    [field: SerializeField] public string InteractText { get; set; } = "{input} Interact";
    [field: SerializeField] public string CantInteractText { get; set; }
    [field: SerializeField] public string CooldownText { get; set; } = "{time}";

    [field: SerializeField] public bool CanInteract { get; set; } = true;
    [field: SerializeField] public bool Continuous { get; set; }
    [field: SerializeField] public bool FailContinuous { get; set; }

    [field: SerializeField] public float Cooldown { get; set; }

    public float CooldownProgress => Mathf.Clamp((Time.time - lastInteractionTime) / Cooldown, 0f , 1f);

    private float lastInteractionTime = Mathf.NegativeInfinity;

    private bool wasLookingAt;
    private bool wasLookingAtInRange;


    public string LookingAt(RaycastHit hit, Interactor interactor)
    {
        if (!enabled)
            return "";

        bool inRange = hit.distance <= InteractRange;

        HandleLookState(hit, interactor, inRange);

        if (!inRange)
            return "";

        bool pressed = Input.action.IsPressed();
        bool pressedThisFrame = Input.action.WasPressedThisFrame();

        bool failInteract = FailContinuous ? pressed : pressedThisFrame;

        if (!CanInteract)
        {
            if (failInteract)
                OnInteractFail(hit, interactor);

            return InteractTextFormatter.FormatInteractText(CantInteractText, Input);
        }

        float remainingCooldown = Cooldown - (Time.time - lastInteractionTime);

        if (remainingCooldown > 0)
        {
            if (failInteract)
                OnInteractFail(hit, interactor);

            return InteractTextFormatter.FormatInteractText(CooldownText, Input, remainingCooldown);
        }

        bool interact = Continuous ? pressed : pressedThisFrame;

        if (interact)
        {
            lastInteractionTime = Time.time;
            OnInteract(hit, interactor);
        }

        return InteractTextFormatter.FormatInteractText(InteractText, Input);
    }


    void HandleLookState(RaycastHit hit, Interactor interactor, bool inRange)
    {
        if (!wasLookingAt)
        {
            wasLookingAt = true;
            OnLookAt(hit, interactor);
        }

        OnLookAtUpdate(hit, interactor);

        if (inRange)
        {
            if (!wasLookingAtInRange)
            {
                wasLookingAtInRange = true;
                OnLookAtInRange(hit, interactor);
            }

            OnLookAtInRangeUpdate(hit, interactor);
        }
        else if (wasLookingAtInRange)
        {
            wasLookingAtInRange = false;
            OnLookAwayInRange(interactor);
        }
    }


    // Called by Interactor when ray no longer hits this object
    public void LookAway(Interactor interactor)
    {
         if (!wasLookingAt)
            return;

        if (wasLookingAtInRange)
        {
            wasLookingAtInRange = false;
            OnLookAwayInRange(interactor);
        }

        wasLookingAt = false;
        OnLookAway(interactor);
    }


    protected virtual void OnInteract(RaycastHit hit, Interactor interactor) { }
    protected virtual void OnInteractFail(RaycastHit hit, Interactor interactor) { }

    protected virtual void OnLookAt(RaycastHit hit, Interactor interactor) { }
    protected virtual void OnLookAtUpdate(RaycastHit hit, Interactor interactor) { }
    protected virtual void OnLookAway(Interactor interactor) { }

    protected virtual void OnLookAtInRange(RaycastHit hit, Interactor interactor) { }
    protected virtual void OnLookAtInRangeUpdate(RaycastHit hit, Interactor interactor) { }
    protected virtual void OnLookAwayInRange(Interactor interactor) { }
}