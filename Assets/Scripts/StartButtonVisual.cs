using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class StartButtonVisual : MonoBehaviour
{
	[SerializeField] private Transform target;
	[SerializeField] private Vector3 localAxis;
	[SerializeField] private float resetSpeed = 15f;
	[SerializeField] private float followAngleThreshold = 45f;

	private Vector3 initialLocalPos;
	private Vector3 offset;
	private Transform pokeAttach;
	private XRBaseInteractable interactable;
	private bool isFollowing = false, isFreezed = false;

	void Start()
	{
		initialLocalPos = target.localPosition;
		interactable = GetComponent<XRBaseInteractable>();
		interactable.hoverEntered.AddListener(Visual);
		interactable.hoverExited.AddListener(Resett);
		interactable.selectEntered.AddListener(Freeze);
	}

	private void Visual(BaseInteractionEventArgs hover) {
        if (hover.interactorObject is XRPokeInteractor interactor) {
            pokeAttach = interactor.attachTransform;
            offset = target.position - pokeAttach.position;

			float pokeAngle = Vector3.Angle(offset, target.TransformDirection(localAxis));

			if (pokeAngle < followAngleThreshold) {
                isFollowing = true;
                isFreezed = false;
            }
        }
    }


	void Update() {
		if (isFreezed)
			return;

		if (isFollowing) {
			Vector3 localTargetPosition = target.InverseTransformPoint(pokeAttach.position + offset);
			Vector3 constrainedLocal = Vector3.Project(localTargetPosition, localAxis);
            target.position = target.TransformPoint(constrainedLocal);
			return;
        }		

		target.localPosition = Vector3.Lerp(target.localPosition, initialLocalPos, Time.deltaTime * resetSpeed);
	}

    private void Resett(BaseInteractionEventArgs hover) {
		if (hover.interactorObject is XRPokeInteractor interactor) {
            isFollowing = false;
			isFreezed = false;
        }
			
    }
	
	private void Freeze(BaseInteractionEventArgs hover) {
		if (hover.interactorObject is XRPokeInteractor interactor)
			isFreezed = true;
    }
}
