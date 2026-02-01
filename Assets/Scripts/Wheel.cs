using System;
using UnityEngine;

[Serializable]
public struct Wheel {
	public GameObject model;
	public WheelCollider collider;
	public WheelAxel axel;
}
