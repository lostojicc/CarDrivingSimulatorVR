using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class CarController : MonoBehaviour
{
	[Header("Car elements")]
	[SerializeField] private Wheel[] wheels;
	[SerializeField] private SteeringWheelController steeringWheel;
	[SerializeField] private Gearbox gearbox;
	public Transform driverSeat;
	public DoorController door;

	[Header("SFX")]
	[SerializeField] private AudioSource throttleAudio;
	[SerializeField] private float minPitch = 1f;
	[SerializeField] private float maxPitch = 1.7f;
	[SerializeField] private float minVolume = 0.2f;
	[SerializeField] private float maxVolume = 0.5f;

	[Header("Car settings")]
	[SerializeField] private InputActionProperty throttleInput;
	[SerializeField] private InputActionProperty brakeInput;

	private float steer;

    void Update()
	{
        float throttle = throttleInput.action.ReadValue<float>();
        throttleAudio.pitch = Mathf.Lerp(throttleAudio.pitch, throttle * (maxPitch - minPitch) + minPitch, Time.deltaTime);
        throttleAudio.volume = Mathf.Lerp(throttleAudio.volume, throttle * (maxVolume - minVolume) + minVolume, Time.deltaTime);

        AnimateWheels();
	}

	private void AnimateWheels() {
		foreach (var wheel in wheels) {
			wheel.collider.GetWorldPose(out _, out Quaternion rot);
			wheel.model.transform.rotation = rot;
		}
	}

	private void FixedUpdate() {
		if (PlayerController.Instance.Location == PlayerLocation.None)
			return;

		Brake();
		ApplyThrottle();
		Steer();
	}

    private void Brake() {
		foreach (var wheel in wheels)
			wheel.collider.brakeTorque = brakeInput.action.ReadValue<float>() * 150f;
    }

    private void Steer() {
		
		foreach (var wheel in wheels) {
			if (wheel.axel == WheelAxel.Rear) continue;
	
			steer = steeringWheel.GetSteerValue;
			float steerAngle = steer * 35f;

			wheel.collider.steerAngle = Mathf.Lerp(wheel.collider.steerAngle, steerAngle, 0.6f);
		}
	}

	private void ApplyThrottle() {
        foreach (var wheel in wheels) 
			wheel.collider.motorTorque = throttleInput.action.ReadValue<float>() * (float)gearbox.CurrentGear * 300f;
	}
}