using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class GearShifterController : XRBaseInteractable {
	// Start is called once before the first execution of Update after the MonoBehaviour is created
	[Header("Shifter")]
	[SerializeField] private Transform cylinder;
	[SerializeField] private float maxAngle = 25f;
	[SerializeField] private float snapSpeed = 8f;

	[Header("Gearbox")]
	[SerializeField] private Gearbox gearbox;

	private float currentAngle = 0f;
	private float lastInteractorAngle = 0f;
	private bool isGrabbed = false;
    private Quaternion initialRotation;

    private void Start() {
        initialRotation = transform.rotation;
    }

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
                SnapToGear();
        }
    }

    private void SnapToGear() {
        float target = GetTargetAngle();
        currentAngle = Mathf.Lerp(currentAngle, target, snapSpeed * Time.deltaTime);
        ApplyRotation();
        SetGearByAngle();
    }

    private void SetGearByAngle() {
        if (Mathf.Abs(currentAngle - maxAngle) < 1f)
            gearbox.SetDrive();
        else if (Mathf.Abs(currentAngle + maxAngle) < 1f)
            gearbox.SetReverse();
        else
            gearbox.SetNeutral();
    }

    private float GetTargetAngle() {
        if (currentAngle >= maxAngle / 2) return maxAngle;
        if (currentAngle <= -maxAngle / 2) return -maxAngle;
        return 0f;
    }

    private void RotateWithHand() {
        float handAngle = GetInteractorAngle();

        float delta = Mathf.DeltaAngle(lastInteractorAngle, handAngle);

        currentAngle += delta;
        currentAngle = Mathf.Clamp(currentAngle, -maxAngle, maxAngle);

        ApplyRotation();

        lastInteractorAngle = handAngle;
    }

    private void ApplyRotation() {
        transform.rotation = initialRotation;
        transform.RotateAround(cylinder.position, cylinder.forward, currentAngle);
    }

    private float GetInteractorAngle() {
        if (interactorsSelecting.Count == 0) return 0f;

        Vector3 toHand = interactorsSelecting[0].transform.position - cylinder.position;
        Vector3 projected = Vector3.ProjectOnPlane(toHand, cylinder.forward);
        float angle = Vector3.SignedAngle(cylinder.right, projected, cylinder.forward);

        return angle;
    }
}
