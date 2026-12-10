using System;
using System.Collections.Generic;
using System.Numerics;

namespace Tilings {
	// One tile of the board - a Penrose rhombus or a hat - identified by a stable Id (its
	// index in the board's tile list), not a lattice coordinate, since neither tiling sits on a
	// simple 2-integer grid the way hex cells do.
	public sealed class BoardTile {
		public int Id;
		public bool IsThin;                                   // Penrose only: thin (36/144) vs thick (72/108) rhombus
		public bool IsMirrored;                               // Hat only: a reflected hat - about 1 in 8, and never two side by side
		public HatLabel HatLabel;                             // Hat only: which metatile placed it - the paper's colour key (see HatGenerator)
		public Vector2 Center;
		public Vector2[] Corners;                             // world-space vertices, boundary order, positive winding: 4 for a rhombus, 14 for a hat
		public List<int> EdgeNeighborIds = new List<int>();   // tiles sharing at least one full edge (fewer at the patch rim)
		public List<int> VertexIds = new List<int>();         // which BoardVertex ids this tile touches
		public int[] CornerVertexIds = new int[4];            // CornerVertexIds[i] is the vertex id of Corners[i] - lets Validate() walk a specific corner's two edges precisely
		public bool[] CornerColorA = new bool[4];             // Penrose only: CornerColorA[i] mirrors Corners[i]'s vertex's ColorA - see BoardVertex.ColorA
		public int OpenEdgeCount;                             // edges no other tile shares - nonzero exactly along the patch rim
	}

	// One vertex of the tiling - the "hub" a vertex-cluster merge recipe builds
	// around (the game's merge recipes). Unlike a hex grid, where every vertex
	// is surrounded by exactly 3 cells, a P3 vertex can have anywhere from 3 to 7
	// tiles around it depending on local configuration, and a hat vertex 2 to 4 -
	// Ring.Count IS the shape's size now, not a fixed constant.
	public sealed class BoardVertex {
		public int Id;
		public Vector2 Position;
		public List<int> Ring = new List<int>();                // tile ids, sorted into cyclic order around this vertex

		// Penrose only. Every Penrose vertex belongs to one of exactly two classes
		// under the documented vertex-type bipartition ("Star-Queen-King-Ace" vs
		// "Deuce-Jack-Sun") - equivalently, the graph connecting two vertices
		// whenever some tile edge joins them directly is always properly
		// 2-colorable, with no tile edge ever joining two same-colored vertices.
		// Computed once in PenroseTiling.BuildAdjacency via BFS over the real
		// vertex adjacency graph, then verified for contradictions in Validate() -
		// a real, meaningful structural fact about the tiling, even though
		// nothing currently reads it for anything beyond that diagnostic (the
		// matching-rule arcs are governed by PenroseTileRules' fixed per-corner
		// roles instead - see PenroseTiling.Generate).
		public bool ColorA;
	}

	// The tiling-independent half of building a board's adjacency - the part every
	// gameplay consumer (pathfinding, merge recipes, rendering) depends on, whatever
	// shape the tiles are. PenroseTiling.BuildAdjacency adds its Penrose-only vertex
	// coloring on top.
	public static class BoardTopology {
		// Derives edge-adjacency and vertex rings purely from the already-computed
		// corner positions (snapped into shared keys) rather than reasoning about
		// which original grid line "owns" which edge direction - the geometry alone
		// determines both unambiguously. This is also exactly what Validate()
		// checks: every edge should end up shared by precisely one neighbor (or
		// none, at the patch rim), and every interior vertex's ring should sum to
		// 360 degrees of tile angles.
		//
		// Only works on boards matched edge to edge - every point where one tile has
		// a corner is a corner of every tile touching it, never the middle of a side.
		// Penrose rhombi always are; a hat needs its 14th, straight-angle corner for it
		// (see HatGenerator.StraightCorner).
		public static List<BoardVertex> Build(List<BoardTile> tiles) {
			var vertexOf = new Dictionary<(int, int), int>();
			var vertices = new List<BoardVertex>();

			int KeyOf(Vector2 p) {
				var key = (TilingMath.RoundToInt(p.X * 100.0f), TilingMath.RoundToInt(p.Y * 100.0f));
				if (!vertexOf.TryGetValue(key, out int id)) {
					id = vertices.Count;
					vertexOf[key] = id;
					vertices.Add(new BoardVertex { Id = id, Position = p });
				}
				return id;
			}

			// Tiles are reused across repeated calls (PenroseTiling.Generate calls this
			// again after RepairLocalCircles, and the game's interactive click handlers in
			// Main.cs call it again after every manual flip), but EdgeNeighborIds/
			// VertexIds only ever grew via Add - never cleared - so a second call
			// left every previous call's ids sitting alongside the fresh ones.
			// Since ids are just small list indices, a stale one from a superseded
			// vertex list could coincidentally collide with an unrelated real
			// vertex in the new list, and iterating a tile's VertexIds would then
			// silently reach into the wrong part of the board. Clearing first
			// makes this function idempotent no matter how many times it's called
			// on the same tiles.
			foreach (BoardTile tile in tiles) {
				tile.EdgeNeighborIds.Clear();
				tile.VertexIds.Clear();
				tile.OpenEdgeCount = 0;
			}

			var edgeOwners = new Dictionary<(int, int), List<int>>();
			foreach (BoardTile tile in tiles) {
				int n = tile.Corners.Length;
				var cornerVertexIds = new int[n];
				for (int i = 0; i < n; i++)
					cornerVertexIds[i] = KeyOf(tile.Corners[i]);
				tile.CornerVertexIds = cornerVertexIds;
				if (tile.CornerColorA.Length != n)
					tile.CornerColorA = new bool[n];
				foreach (int vId in cornerVertexIds) {
					if (!tile.VertexIds.Contains(vId))
						tile.VertexIds.Add(vId);
					BoardVertex vertex = vertices[vId];
					if (!vertex.Ring.Contains(tile.Id))
						vertex.Ring.Add(tile.Id);
				}
				for (int i = 0; i < n; i++) {
					int a = cornerVertexIds[i];
					int b = cornerVertexIds[(i + 1) % n];
					(int, int) edgeKey = a < b ? (a, b) : (b, a);
					if (!edgeOwners.TryGetValue(edgeKey, out List<int> owners)) {
						owners = new List<int>();
						edgeOwners[edgeKey] = owners;
					}
					owners.Add(tile.Id);
				}
			}

			// Two hats can share several edges in a row, so a neighbor is only listed
			// once however many edges it shares.
			foreach (List<int> owners in edgeOwners.Values) {
				if (owners.Count != 2) {
					foreach (int id in owners)
						tiles[id].OpenEdgeCount++;
					continue;
				}
				BoardTile a = tiles[owners[0]];
				BoardTile b = tiles[owners[1]];
				if (!a.EdgeNeighborIds.Contains(b.Id))
					a.EdgeNeighborIds.Add(b.Id);
				if (!b.EdgeNeighborIds.Contains(a.Id))
					b.EdgeNeighborIds.Add(a.Id);
			}

			foreach (BoardVertex vertex in vertices) {
				var angles = new Dictionary<int, float>();
				foreach (int id in vertex.Ring)
					angles[id] = WedgeAngle(tiles[id], vertex.Id);
				vertex.Ring.Sort((idA, idB) => angles[idA].CompareTo(angles[idB]));
			}

			return vertices;
		}

		// The direction, from one of its corners, into the wedge a tile fills there - the
		// bisector of its interior angle. Sorting a vertex's tiles by it puts them in
		// their real order around the vertex. The direction to a tile's center would do
		// for a rhombus, but not for a hat: a non-convex tile's center can lie outside its
		// own wedge at a corner, putting it out of order.
		private static float WedgeAngle(BoardTile tile, int vertexId) {
			int n = tile.Corners.Length;
			int ci = Array.IndexOf(tile.CornerVertexIds, vertexId);
			Vector2 corner = tile.Corners[ci];
			float toNext = (tile.Corners[(ci + 1) % n] - corner).Angle();
			return TilingMath.Wrap(toNext + InteriorAngle(tile, ci) / 2.0f, -TilingMath.Pi, TilingMath.Pi);
		}

		// A tile's real interior angle at a corner, in radians - reflex ones included,
		// which a hat has. With every tile wound the same way (positive signed area),
		// the interior runs from the edge toward the next corner round to the edge toward
		// the previous one, increasing in angle.
		public static float InteriorAngle(BoardTile tile, int cornerIndex) {
			int n = tile.Corners.Length;
			Vector2 corner = tile.Corners[cornerIndex];
			float toNext = (tile.Corners[(cornerIndex + 1) % n] - corner).Angle();
			float toPrev = (tile.Corners[(cornerIndex + n - 1) % n] - corner).Angle();
			return TilingMath.PosMod(toPrev - toNext, TilingMath.Tau);
		}

		// Debug-only sanity check on a generated patch, the shape-agnostic part of
		// PenroseTiling.Validate: no edge is shared by more than 2 tiles, and every
		// vertex's real surrounding angle is exactly 360 degrees if it's a genuinely
		// closed interior fan (every edge reaching it shared by exactly 2 tiles), and
		// no more than that at a partial boundary wedge. A mismatch means a real gap
		// or overlap in the tiling at that point. Returns the number of problems found
		// (0 = clean), logging each via TilingLog.Warning.
		public static int Validate(List<BoardTile> tiles, List<BoardVertex> vertices, string source) {
			int problems = 0;
			var edgeOwners = new Dictionary<(int, int), int>();
			foreach (BoardTile tile in tiles) {
				int n = tile.Corners.Length;
				for (int i = 0; i < n; i++) {
					int a = tile.CornerVertexIds[i];
					int b = tile.CornerVertexIds[(i + 1) % n];
					(int, int) key = a < b ? (a, b) : (b, a);
					edgeOwners.TryGetValue(key, out int count);
					edgeOwners[key] = count + 1;
				}
			}
			foreach (KeyValuePair<(int, int), int> entry in edgeOwners) {
				if (entry.Value > 2) {
					problems++;
					TilingLog.Warning($"{source}.Validate: edge between vertices {entry.Key.Item1}/{entry.Key.Item2} is shared by {entry.Value} tiles (expected at most 2) - tiles overlap.");
				}
			}

			foreach (BoardVertex vertex in vertices) {
				bool closed = true;
				double sum = 0.0;
				foreach (int tileId in vertex.Ring) {
					BoardTile tile = tiles[tileId];
					int n = tile.Corners.Length;
					int ci = Array.IndexOf(tile.CornerVertexIds, vertex.Id);
					sum += TilingMath.RadToDeg(InteriorAngle(tile, ci));
					foreach (int neighborVertex in new[] { tile.CornerVertexIds[(ci + n - 1) % n], tile.CornerVertexIds[(ci + 1) % n] }) {
						(int, int) key = neighborVertex < vertex.Id ? (neighborVertex, vertex.Id) : (vertex.Id, neighborVertex);
						if (!edgeOwners.TryGetValue(key, out int count) || count != 2)
							closed = false;
					}
				}
				if (closed && Math.Abs(sum - 360.0) > 0.5) {
					problems++;
					TilingLog.Warning($"{source}.Validate: closed vertex at ({vertex.Position.X:F1},{vertex.Position.Y:F1}) has {vertex.Ring.Count} tiles summing to {sum:F1} degrees (expected 360) - a real gap or overlap.");
				}
				else if (!closed && sum > 360.5) {
					problems++;
					TilingLog.Warning($"{source}.Validate: boundary vertex at ({vertex.Position.X:F1},{vertex.Position.Y:F1}) is not fully edge-closed but its tiles already sum to {sum:F1} degrees - tiles overlap without tiling correctly.");
				}
			}

			if (problems > 0)
				TilingLog.Warning($"{source}.Validate: {problems} problem(s) found in generated patch.");
			return problems;
		}
	}
}
