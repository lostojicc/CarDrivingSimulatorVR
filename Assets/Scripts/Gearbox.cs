using System;
using UnityEngine;

public class Gearbox : MonoBehaviour {
	// Start is called once before the first execution of Update after the MonoBehaviour is created
	public Gear CurrentGear { get; private set; } = Gear.Neutral;

    public event Action OnGearChanged;

    public void SetDrive() {
		SetGear(Gear.Drive);
	}
    public void SetNeutral() {
        SetGear(Gear.Neutral);
    }
    public void SetReverse() {
        SetGear(Gear.Reverse);
    }

    private void SetGear(Gear gear) {
		if (CurrentGear == gear) return;
		CurrentGear = gear;
        OnGearChanged?.Invoke();
	}
}