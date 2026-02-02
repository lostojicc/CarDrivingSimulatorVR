using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Navigation {
	private float Heuristic(Node current, Node destination) {
		return Mathf.Abs(current.Coordinates.x - destination.Coordinates.x)
			+ Mathf.Abs(current.Coordinates.y - destination.Coordinates.y);
	}

	public void BeginRide() {

	}

	private List<Node> AStar(Node start, Node destination, Map map) {
		var open = new List<Node> { start };
		var closed = new HashSet<Node>();

		var gScore = new Dictionary<int, float> { [start.Id] = 0 };
		var hScore = new Dictionary<int, float> { [start.Id] = Heuristic(start, destination) };
		var parentMap = new Dictionary<int, Node>();

		while (open.Count > 0) {
			var current = open.OrderBy(node => gScore[node.Id] + hScore[node.Id]).First();

			if (current.Id == destination.Id)
				return ReconstructPath(parentMap, current);

			open.Remove(current);
			closed.Add(current);

			foreach (var neighbourId in current.Neighbours.Keys) { 
				var neighbour = map.GetNodeById(neighbourId);
				if (neighbour == null || closed.Contains(neighbour)) continue;

				float tentativeGScore = gScore[current.Id] + current.Neighbours[neighbourId];

				if (!gScore.ContainsKey(neighbour.Id) || tentativeGScore < gScore[neighbour.Id]) {
					gScore[neighbour.Id] = tentativeGScore;
					hScore[neighbour.Id] = Heuristic(neighbour, destination);

					parentMap[neighbour.Id] = current;

					if (!open.Contains(neighbour)) 
						open.Add(neighbour);
				}
			}
		}

		return null;
	}

    private List<Node> ReconstructPath(Dictionary<int, Node> parentMap, Node current) {
        var path = new List<Node>() { current };

		while (parentMap.ContainsKey(current.Id)) {
			current = parentMap[current.Id];
			path.Add(current);
		}

		path.Reverse();
		return path;
    }
}
