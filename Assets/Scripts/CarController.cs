using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;

public class CarController : MonoBehaviour {
	[Header("Car Elements")]
	[SerializeField] private Wheel[] wheels;
	[SerializeField] private SteeringWheelController steeringWheel;
	[SerializeField] private Gearbox gearbox;
	public Transform driverSeat;
	public DoorController door;

	[Header("Car Settings")]
	[SerializeField] private float engineBrakeTorque = 500f;
	[SerializeField] private float minEngineBrakeSpeed = 1f;
	[SerializeField] private float maxTorque = 1500f;
	[SerializeField] private float torqueResponse = 3f;

	[Header("Engine Audio Settings")]
	[SerializeField] private AudioSource engineAudio;
	[SerializeField] private float minPitch = 0.2f;
	[SerializeField] private float maxPitch = 1.2f;
	[SerializeField] private float minVolume = 0.2f;
	[SerializeField] private float maxVolume = 0.5f;

	[Header("SFX Settings")]
	[SerializeField] private AudioSource SFXAudio;
	[SerializeField] private AudioClip doorOpened;
	[SerializeField] private AudioClip doorShut;
	[SerializeField] private AudioClip gearChanged;
	[SerializeField] private AudioClip crash;

	[Header("Input Settings")]
	[SerializeField] private InputActionProperty throttleInput;
	[SerializeField] private InputActionProperty brakeInput;

	private float steer;
	private bool carOn = false;

	private void Start() {
		gearbox.OnGearChanged += HandleGearChanged;
		door.OnDoorOpened += HandleDoorOpened;
		door.OnDoorShut += HandleDoorShut;
	}

	void Update() {
		AnimateWheels();

		if (PlayerController.Instance.Location != PlayerLocation.Car || !carOn)
			return;

		float throttle = throttleInput.action.ReadValue<float>();
		engineAudio.pitch = Mathf.Lerp(engineAudio.pitch, throttle * (maxPitch - minPitch) + minPitch, Time.deltaTime * 2f);
		engineAudio.volume = Mathf.Lerp(engineAudio.volume, throttle * (maxVolume - minVolume) + minVolume, Time.deltaTime);
	}

	private void AnimateWheels() {
		foreach (var wheel in wheels) {
			wheel.collider.GetWorldPose(out _, out Quaternion rot);
			wheel.model.transform.rotation = rot;
		}
	}

	public void StartStopEngine() {
		carOn = !carOn;

		if (carOn) {
            engineAudio.Play();
            for (float t = 0; t < 1.0f; t += Time.deltaTime)
                engineAudio.volume = Mathf.Lerp(engineAudio.volume, 0.2f, t);
            steeringWheel.CanBeTurned = true;
			return;
        }

		for (float t = 0; t < 1.0f; t += Time.deltaTime)
			engineAudio.volume = Mathf.Lerp(engineAudio.volume, 0, t);
		engineAudio.Stop();
		steeringWheel.CanBeTurned = false;
	}

	private void FixedUpdate() {
		Steer();

		if (PlayerController.Instance.Location == PlayerLocation.None)
			return;

		Brake();

		if (!carOn)
			return;

		ApplyThrottle();
	}

    private void Brake() {
        float brakeInputValue = brakeInput.action.ReadValue<float>();
        float throttle = throttleInput.action.ReadValue<float>();

        foreach (var wheel in wheels) {
            if (brakeInputValue > 0.05f) {
                wheel.collider.brakeTorque = brakeInputValue * 4000f;
                continue;
            }

            if (Mathf.Abs(throttle) < 0.05f &&
                wheel.collider.attachedRigidbody.linearVelocity.magnitude > minEngineBrakeSpeed) {
                wheel.collider.brakeTorque =
                    engineBrakeTorque * Mathf.Abs((float)gearbox.CurrentGear);
            }
            else {
                wheel.collider.brakeTorque = 0f;
            }
        }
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
		float throttle = throttleInput.action.ReadValue<float>();
		float targetTorque = throttle * (float)gearbox.CurrentGear * maxTorque;

        foreach (var wheel in wheels) 
			wheel.collider.motorTorque = Mathf.Lerp(wheel.collider.motorTorque, targetTorque, torqueResponse * Time.fixedDeltaTime);
	}

	private void HandleDoorOpened() {
		SFXAudio.PlayOneShot(doorOpened);
	}
	
	private void HandleDoorShut() {
        SFXAudio.PlayOneShot(doorShut);
    }
	
	private void HandleGearChanged() {
        SFXAudio.PlayOneShot(gearChanged);
    }

    private void OnCollisionEnter(Collision collision) {
        float impactForce = collision.relativeVelocity.magnitude;

		if (impactForce > 3f) {
            SFXAudio.PlayOneShot(crash, Mathf.Clamp((impactForce - 3) / 22f, 0.2f, 1f));
            TriggerHapticFeedback(impactForce);
        }
    }

    private void TriggerHapticFeedback(float amplitude) {
		HapticsUtility.SendHapticImpulse(Mathf.Clamp((amplitude - 3) / 22f, 0.1f, 1f), 
											Mathf.Clamp((amplitude - 3) / 22f, 0.1f, 0.3f), HapticsUtility.Controller.Both);
    }
}