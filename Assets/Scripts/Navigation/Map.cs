using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Map {
	public HashSet<Node> Nodes { get; set; }

	public Node GetNodeById(int id) {
		return Nodes.FirstOrDefault(node => node.Id == id);
	}
}
