using UnityEngine;

public class Door : Interactable
{
    [Header("Door")]
    [SerializeField] Transform hinge;
    [SerializeField] float openAngle = 90f;
    [SerializeField] float openSpeed = 180f; // Degrees per second
    [SerializeField] bool isOpen;
    [SerializeField] bool isTwoWay;
    [SerializeField] bool allowReverseWhileMoving = true;

    [SerializeField] string openText = "{input} Open";
    [SerializeField] string closeText = "{input} Close";

    Quaternion closedRotation;
    Quaternion openRotation;
    Quaternion targetRotation;

    float currentOpenAngle;

    bool isMoving;

    void Awake()
    {
        closedRotation = hinge.localRotation;

        if (string.IsNullOrWhiteSpace(openText) || string.IsNullOrWhiteSpace(closeText))
        {
            openText = base.InteractText;
            closeText = base.InteractText;
        }

        if (isOpen)
        {
            openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);
            hinge.localRotation = openRotation;
            targetRotation = openRotation;
        }
        else
        {
            hinge.localRotation = closedRotation;
            targetRotation = closedRotation;
        }

        base.InteractText = isOpen ? closeText : openText;
    }

    void Update()
    {
        if (!isMoving)
            return;

        hinge.localRotation = Quaternion.RotateTowards(
            hinge.localRotation,
            targetRotation,
            openSpeed * Time.deltaTime);

        if (hinge.localRotation == targetRotation)
        {
            hinge.localRotation = targetRotation;
            isMoving = false;

            isOpen = targetRotation != closedRotation;           
        }
    }

    protected override void OnInteract(RaycastHit hit, Interactor interactor)
    {
        if (isMoving && !allowReverseWhileMoving)
            return;

        if (isMoving)
        {
            if (targetRotation == closedRotation)
            {
                SetOpenTarget(interactor);
            }
            else
            {
                SetClosedTarget();
            }

            return;
        }

        if (isOpen)
            SetClosedTarget();
        else
            SetOpenTarget(interactor);
    }

    void SetClosedTarget()
    {
        targetRotation = closedRotation;
        isMoving = true;

        base.InteractText = openText;
    }

    void SetOpenTarget(Interactor interactor)
    {
        if (!isMoving && !isOpen)
        {
            currentOpenAngle = openAngle;

            if (isTwoWay)
            {
                Vector3 directionToPlayer = interactor.transform.position - hinge.position;

                if (Vector3.Dot(hinge.forward, directionToPlayer) < 0f)
                    currentOpenAngle = -currentOpenAngle;
            }
        }

        openRotation = closedRotation * Quaternion.Euler(0f, currentOpenAngle, 0f);

        targetRotation = openRotation;
        isMoving = true;

        base.InteractText = closeText;
    }
}