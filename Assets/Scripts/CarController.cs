using System;
using UnityEngine;

public class CarController : MonoBehaviour
{
	[SerializeField] private Wheel[] wheels;
	[SerializeField] private SteeringWheelController steeringWheel;

	private float steer;

	void Update()
	{
		AnimateWheels();
	}

	private void AnimateWheels() {
		foreach (var wheel in wheels) {
            wheel.collider.GetWorldPose(out _, out Quaternion rot);
            wheel.model.transform.rotation = rot;
        }
	}

	private void FixedUpdate() {
		Steer();
	}

	private void Steer() {
		steer = steeringWheel.GetSteerValue;
		foreach (var wheel in wheels) {
			if (wheel.axel == WheelAxel.Rear) continue;
			float steerAngle = steer * 35f;
            wheel.collider.steerAngle = Mathf.Lerp(wheel.collider.steerAngle, steerAngle, 0.6f);
		}
	}
}
