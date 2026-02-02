using System.Collections.Generic;
using UnityEngine;

public class Node {
	public int Id { get; set; }
	public Vector2 Coordinates { get; set; }
	public Dictionary<int, float> Neighbours { get; set; }
}
