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
				RecenterWheel();
		}
	}

	private void RotateWithHand() {
		float handAngle = GetInteractorAngle();

		float delta = Mathf.DeltaAngle(lastInteractorAngle, handAngle);

		currentAngle += delta;
		currentAngle = Mathf.Clamp(currentAngle, -maxAngle, maxAngle);

		Vector3 euler = wheelTransform.localEulerAngles;
		euler.z = currentAngle;
		wheelTransform.localEulerAngles = euler;

		lastInteractorAngle = handAngle;
	}

	private void RecenterWheel() {
		currentAngle = Mathf.Lerp(currentAngle, 0f, recenterSpeed * Time.deltaTime);

		Vector3 euler = wheelTransform.localEulerAngles;
		euler.z = currentAngle;
		wheelTransform.localEulerAngles = euler;
	}

	private float GetInteractorAngle() {
		if (interactorsSelecting.Count == 0)
			return 0f;

		float total = 0f;
		foreach (IXRSelectInteractor interactor in interactorsSelecting) {
			Vector2 localDir = transform.InverseTransformPoint(interactor.transform.position).normalized;
			float angle = Mathf.Atan2(localDir.y, localDir.x) * Mathf.Rad2Deg - 90f;
			total += angle;
		}
		return total / interactorsSelecting.Count;
	}

	public float GetSteerValue => -currentAngle / maxAngle;
}
