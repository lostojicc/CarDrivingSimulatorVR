using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class DoorController : XRBaseInteractable {
    [Header("Door Settings")]
    [SerializeField] private float maxAngle = 45f;
    [SerializeField] private float snapSpeed = 3f;

    private bool isOpened = false;
    private float currentAngle = 0f;
    private float lastInteractorAngle = 0f;
    private bool isGrabbed = false;

    protected override void OnSelectEntered(SelectEnterEventArgs args) {
        base.OnSelectEntered(args);
        isGrabbed = true;
        lastInteractorAngle = GetInteractorAngle();
    }

    protected override void OnSelectExited(SelectExitEventArgs args) {
        base.OnSelectExited(args);
        isGrabbed = false;
        lastInteractorAngle = 0f;
    }

    public override void ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase updatePhase) {
        base.ProcessInteractable(updatePhase);

        if (updatePhase == XRInteractionUpdateOrder.UpdatePhase.Dynamic) {
            if (isGrabbed)
                RotateWithHand();
            else
                SmoothSnapDoor();
        }
    }

    private void RotateWithHand() {
        float handAngle = GetInteractorAngle();

        float delta = Mathf.DeltaAngle(lastInteractorAngle, handAngle);

        currentAngle += delta;
        currentAngle = Mathf.Clamp(currentAngle, 0, maxAngle);

        ApplyRotation();

        lastInteractorAngle = handAngle;
    }

    private void ApplyRotation() {
        Vector3 euler = transform.localEulerAngles;
        euler.y = currentAngle;
        transform.localEulerAngles = euler;
    }

    private void SmoothSnapDoor() {
        float target = currentAngle >= maxAngle / 2 ? maxAngle : 0f;
        currentAngle = Mathf.Lerp(currentAngle, target, snapSpeed * Time.deltaTime);

        ApplyRotation();
        isOpened = currentAngle >= maxAngle / 2;
    }

    private float GetInteractorAngle() {
        if (interactorsSelecting.Count == 0) return 0f;    

        Vector3 toHand = interactorsSelecting[0].transform.position - transform.position;
        Vector3 projected = Vector3.ProjectOnPlane(toHand, transform.up);
        float angle = Vector3.SignedAngle(transform.forward, projected, transform.up);

        return angle;
    }

    public bool IsOpened => isOpened;
}
