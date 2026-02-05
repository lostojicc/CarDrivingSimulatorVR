using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Locomotion;

public class PlayerController : Singleton<PlayerController>
{
	[Header("Controls")]
	[SerializeField] private InputActionProperty carInteractionInput;
	[SerializeField] private LocomotionProvider[] locomotionProviders;

	[Header("Car")]
	[SerializeField] private CarController car;
	
	public PlayerLocation Location { get; private set; } = PlayerLocation.None;
	private CharacterController characterController;

	protected override void Awake() {
		base.Awake();
		characterController = GetComponent<CharacterController>();
	}

	private void Update() {
		if (carInteractionInput.action.WasPressedThisFrame())
			TryToggleCarState();
	}

    private void TryToggleCarState() {
		if (Location == PlayerLocation.None)
			TryEnterCar();
		else
			TryExitCar();
    }

    private void TryExitCar() {
		if (car.door.DoorState != DoorState.Open)
			return;

		ExitCar();
    }

    private void ExitCar() {
        Location = PlayerLocation.None;
		EnableMovement();
		transform.SetParent(null);
        Vector3 exitPosition =
            car.door.transform.position -
            car.door.transform.right * 0.8f;
		transform.position = exitPosition;
    }

    private void TryEnterCar() {
		if (car.door.DoorState != DoorState.Open)
			return;

		float distance = Vector3.Distance(car.transform.position, transform.position);

		if (distance > 2f)
			return;

		EnterCar();
    }

    private void EnterCar() {
		Location = PlayerLocation.Car;
		DisableMovement();
		transform.SetParent(car.transform);
		transform.SetLocalPositionAndRotation(car.driverSeat.localPosition, car.driverSeat.localRotation);
    }

    private void DisableMovement() {
        characterController.enabled = false;
		foreach (var provider in locomotionProviders)
			provider.enabled = false;
    }

	private void EnableMovement() {
        characterController.enabled = true;
        foreach (var provider in locomotionProviders)
            provider.enabled = true;
    }
}
