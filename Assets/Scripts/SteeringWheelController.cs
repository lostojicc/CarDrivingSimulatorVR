using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class SteeringWheelController : XRBaseInteractable {
	[Header("Wheel Settings")]
	[SerializeField] private Transform wheelTransform; 
	[SerializeField] private float maxAngle = 360f;  
	[SerializeField] private float recenterSpeed = 3f;

	private float currentAngle = 0f;
	private float lastInteractorAngle = 0f;
	private bool isGrabbed = false;
	public bool CanBeTurned { get; set; }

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
			if (!CanBeTurned)
				return;

			if (isGrabbed)
				RotateWithHand();
			else
				RecenterWheel();
		}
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
        Vector3 euler = wheelTransform.localEulerAngles;
        euler.z = currentAngle;
        wheelTransform.localEulerAngles = euler;
    }

	private void RecenterWheel() {
		currentAngle = Mathf.Lerp(currentAngle, 0f, recenterSpeed * Time.deltaTime);

		ApplyRotation();
	}

	private float GetInteractorAngle() {
		if (interactorsSelecting.Count == 0)
			return 0f;

		float total = 0f;
		foreach (IXRSelectInteractor interactor in interactorsSelecting) {
            Vector3 toHand = interactor.transform.position - transform.position;
            Vector3 projected = Vector3.ProjectOnPlane(toHand, transform.forward);
            float angle = Vector3.SignedAngle(transform.up, projected, transform.forward);
			total += angle;
        }
		return total / interactorsSelecting.Count;
	}

	public float GetSteerValue => -currentAngle / maxAngle;
}
