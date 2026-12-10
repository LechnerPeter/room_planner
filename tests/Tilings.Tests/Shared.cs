using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using RoomPlanning;
using Tilings;
using Tilings.Einstein;
using Tilings.Penrose;
using Vector2 = System.Numerics.Vector2;

// Compiled twice from this one source: against today's game code (the golden dumper)
// and against the new packages (Tilings.Tests). Both sides therefore make exactly the
// same calls in the same order and write the results out in the same text form, so a
// difference in the lines is a difference in the library, never in the harness.
public static class Shared {
	public static string F(float v) => BitConverter.SingleToInt32Bits(v).ToString("x8");
	public static string D(double v) => BitConverter.DoubleToInt64Bits(v).ToString("x16");
	public static string V(Vector2 v) => F(v.X) + "," + F(v.Y);
	public static float PF(string s) => BitConverter.Int32BitsToSingle(Convert.ToInt32(s, 16));
	public static double PD(string s) => BitConverter.Int64BitsToDouble(Convert.ToInt64(s, 16));
	public static Vector2 PV(string s) { string[] p = s.Split(','); return new Vector2(PF(p[0]), PF(p[1])); }
	public static string Join<T>(IEnumerable<T> items, Func<T, string> f) => string.Join(";", items.Select(f));
	public static string VL(IEnumerable<Vector2> pts) => Join(pts, V);
	public static Vector2[] PVL(string s) => s.Length == 0 ? new Vector2[0] : s.Split(';').Select(PV).ToArray();
	public static float[] PFL(string s) => s.Length == 0 ? new float[0] : s.Split(';').Select(PF).ToArray();
	public static int[] PIL(string s) => s.Length == 0 ? new int[0] : s.Split(';').Select(int.Parse).ToArray();

	// Dumps a list of tiles, field by field.
	public static void DumpTiles(List<string> o, string tag, List<BoardTile> tiles, bool corners = true) {
		o.Add($"{tag} count {tiles.Count}");
		foreach (BoardTile t in tiles) {
			o.Add($"{tag} tile {t.Id} thin={(t.IsThin ? 1 : 0)} mir={(t.IsMirrored ? 1 : 0)} lab={(int)t.HatLabel} c={V(t.Center)}"
				+ (corners ? $" k={VL(t.Corners)}" : $" kn={t.Corners.Length}")
				+ $" nb={string.Join(",", t.EdgeNeighborIds)} vid={string.Join(",", t.VertexIds)} cvid={string.Join(",", t.CornerVertexIds)}"
				+ $" col={string.Concat(t.CornerColorA.Select(b => b ? '1' : '0'))} open={t.OpenEdgeCount}");
		}
	}

	// Cheaper than DumpTiles, for the many snapshots of a long sequence of flips: only
	// what a flip can change (orientation and corners), plus everything when `full`.
	public static void Snap(List<string> o, string tag, List<BoardTile> tiles, List<BoardVertex> verts, bool full) {
		if (full) {
			DumpTiles(o, tag, tiles);
			DumpVertices(o, tag, verts);
			return;
		}
		long sum = 0;
		foreach (BoardTile t in tiles) {
			sum = sum * 31 + (t.IsThin ? 1 : 0);
			foreach (Vector2 c in t.Corners)
				sum = sum * 31 + BitConverter.SingleToInt32Bits(c.X) * 7L + BitConverter.SingleToInt32Bits(c.Y);
			foreach (int id in t.CornerVertexIds)
				sum = sum * 31 + id;
		}
		o.Add($"{tag} snapsum {tiles.Count} {sum}");
		foreach (BoardTile t in tiles)
			o.Add($"{tag} t {t.Id} k={VL(t.Corners)}");
	}

	public static void DumpVertices(List<string> o, string tag, List<BoardVertex> verts) {
		o.Add($"{tag} vcount {verts.Count}");
		foreach (BoardVertex v in verts)
			o.Add($"{tag} vtx {v.Id} p={V(v.Position)} ring={string.Join(",", v.Ring)} colA={(v.ColorA ? 1 : 0)}");
	}

	public static void DumpInstances(List<string> o, string tag, List<PenroseTileInstance> insts) {
		o.Add($"{tag} count {insts.Count}");
		for (int i = 0; i < insts.Count; i++)
			o.Add($"{tag} inst {i} kind={(int)insts[i].Kind} k={VL(insts[i].Corners)}");
	}

	public static void DumpFloor(List<string> o, string tag, List<FloorPatterns.Tile> tiles) {
		o.Add($"{tag} count {tiles.Count}");
		for (int i = 0; i < tiles.Count; i++)
			o.Add($"{tag} tile {i} type={tiles[i].Type} k={VL(tiles[i].Corners)}");
	}

	static List<PenroseTileInstance> Raw(Dictionary<string, string> a) {
		float edge = PF(a["edge"]);
		float radius = PF(a["radius"]);
		Vector2 center = PV(a["center"]);
		double[] gamma = a["gamma"] == "null" ? null : a["gamma"].Split(';').Select(PD).ToArray();
		return PenroseGenerator.Generate(edge, radius, center, gamma);
	}

	static List<PenroseTileInstance> Keep(List<PenroseTileInstance> raw, Dictionary<string, string> a) {
		if (!a.ContainsKey("keep"))
			return raw;
		float[] r = PFL(a["keep"]);
		var near = new List<PenroseTileInstance>();
		foreach (PenroseTileInstance inst in raw) {
			float x = 0.0f, y = 0.0f;
			foreach (Vector2 c in inst.Corners) { x += c.X; y += c.Y; }
			x /= inst.Corners.Length;
			y /= inst.Corners.Length;
			if (x >= r[0] && y >= r[1] && x <= r[2] && y <= r[3])
				near.Add(inst);
		}
		return near;
	}

	public static List<string> Run(string kind, Dictionary<string, string> a) {
		var o = new List<string>();
		Adapter.ResetWarnings();
		switch (kind) {
			case "poly": RunPoly(o, a); break;
			case "pgen": RunPenroseGenerator(o, a); break;
			case "orient": RunOrient(o, a); break;
			case "pgenerate": RunPenroseGenerate(o, a); break;
			case "topo": RunTopo(o, a); break;
			case "hat": RunHat(o, a); break;
			case "hatgen": RunHatGenerator(o, a); break;
			case "floor": RunFloor(o, a); break;
			case "describe": foreach (float amount in PFL(a["amounts"])) o.Add($"describe {F(amount)} {HatMorph.Describe(amount)}"); break;
			default: throw new InvalidOperationException("unknown case kind " + kind);
		}
		foreach (string w in Adapter.Warnings)
			o.Add("warn " + w);
		return o;
	}

	static void RunPoly(List<string> o, Dictionary<string, string> a) {
		Vector2[] poly = PVL(a["poly"]);
		Vector2[] pts = PVL(a["pts"]);
		Vector2[] segs = PVL(a["segs"]);
		o.Add($"area {F(PolygonMath.SignedArea(poly))}");
		o.Add($"avg {V(PolygonMath.VertexAverage(poly))}");
		foreach (Vector2 p in pts) {
			o.Add($"pt {V(p)} in={(PolygonMath.Contains(poly, p) ? 1 : 0)} dedge={F(PolygonMath.DistanceToEdges(poly, p))}");
			for (int s = 0; s + 1 < segs.Length; s += 2)
				o.Add($"pt {V(p)} seg{s / 2} {F(PolygonMath.DistanceToSegment(p, segs[s], segs[s + 1]))}");
		}
		for (int s = 0; s + 1 < segs.Length; s += 2)
			o.Add($"stays seg{s / 2} {(PolygonMath.SegmentStaysInside(poly, segs[s], segs[s + 1]) ? 1 : 0)}");
		// Walks from the polygon's own middle to every point, the way the planner tests a tile.
		Vector2 mid = PolygonMath.VertexAverage(poly);
		foreach (Vector2 p in pts)
			o.Add($"walk {V(p)} {(PolygonMath.SegmentStaysInside(poly, mid, p) ? 1 : 0)}");
	}

	static void RunPenroseGenerator(List<string> o, Dictionary<string, string> a) {
		float edge = PF(a["edge"]);
		List<PenroseTileInstance> raw = Keep(Raw(a), a);
		DumpInstances(o, "raw", raw);
		for (int i = 0; i < raw.Count; i++) {
			int n = 0;
			foreach (ArcGeometry arc in PenroseTileRules.GetArcs(raw[i], edge))
				o.Add($"arc {i}.{n++} c={V(arc.Center)} r={F(arc.Radius)} p={V(arc.EndpointTowardPrev)} n={V(arc.EndpointTowardNext)} col={(int)arc.Color}");
		}
		o.Add($"problems {string.Join(",", PenroseTileRules.FindProblemTiles(raw, edge).OrderBy(x => x))}");
		o.Add($"connections {PenroseTileRules.ValidateConnections(raw)}");
		o.Add($"arccolors {PenroseTileRules.ValidateArcColors(raw, edge)}");
		o.Add($"connections-quiet {PenroseTileRules.ValidateConnections(raw, false)}");
	}

	static void RunOrient(List<string> o, Dictionary<string, string> a) {
		float edge = PF(a["edge"]);
		List<PenroseTileInstance> near = Keep(Raw(a), a);
		(List<BoardTile> tiles, List<BoardVertex> verts) = PenroseTiling.Orient(near, edge, a["repair"] == "1");
		DumpTiles(o, "orient", tiles);
		DumpVertices(o, "orient", verts);
		o.Add($"validate {PenroseTiling.Validate(tiles, verts)}");
		if (a["fixes"] != "1")
			return;
		bool snap = a["snap"] == "1";
		var touching = new HashSet<int>(Enumerable.Range(0, 12));
		o.Add($"flip-single-touching {PenroseTiling.TryFlipAllSingleTiles(tiles, edge, touching)}");
		Snap(o, "after-single-touching", tiles, verts, snap);
		o.Add($"flip-single {PenroseTiling.TryFlipAllSingleTiles(tiles, edge)}");
		Snap(o, "after-single", tiles, verts, snap);
		verts = PenroseTiling.BuildAdjacency(tiles);
		DumpVertices(o, "after-single-rebuilt", verts);
		o.Add($"flip-stars-touching {PenroseTiling.TryFlipAllStarsInsideOut(tiles, verts, edge, touching)}");
		o.Add($"flip-stars {PenroseTiling.TryFlipAllStarsInsideOut(tiles, verts, edge)}");
		Snap(o, "after-stars", tiles, verts, snap);
		o.Add($"flip-circles-touching {PenroseTiling.TryFlipAllCircleTriplets(tiles, verts, edge, touching)}");
		o.Add($"flip-circles {PenroseTiling.TryFlipAllCircleTriplets(tiles, verts, edge)}");
		Snap(o, "after-circles", tiles, verts, snap);
		int flipped = 0;
		for (int v = 0; v < verts.Count; v++) {
			if (PenroseTiling.TryFlipCircleTriplet(tiles, verts, v)) {
				flipped++;
				o.Add($"flip-triplet at {v}");
			}
		}
		o.Add($"flip-triplet total {flipped}");
		Snap(o, "after-triplets", tiles, verts, snap);
		verts = PenroseTiling.BuildAdjacency(tiles);
		DumpVertices(o, "rebuilt", verts);
		o.Add($"validate-final {PenroseTiling.Validate(tiles, verts)}");
		var insts = tiles.Select(t => new PenroseTileInstance { Kind = t.IsThin ? TileKind.Thin : TileKind.Thick, Corners = t.Corners }).ToList();
		o.Add($"problems-final {string.Join(",", PenroseTileRules.FindProblemTiles(insts, edge).OrderBy(x => x))}");
	}

	static void RunPenroseGenerate(List<string> o, Dictionary<string, string> a) {
		(List<BoardTile> tiles, List<BoardVertex> verts) = PenroseTiling.Generate(PF(a["edge"]), PF(a["radius"]), PV(a["center"]));
		DumpTiles(o, "gen", tiles);
		DumpVertices(o, "gen", verts);
		o.Add($"validate {PenroseTiling.Validate(tiles, verts)}");
	}

	// BoardTopology on a damaged patch: a few tiles dropped (holes) and a few doubled up
	// (overlaps), so Validate has something to complain about.
	static void RunTopo(List<string> o, Dictionary<string, string> a) {
		List<PenroseTileInstance> near = Keep(Raw(a), a);
		(List<BoardTile> tiles, _) = PenroseTiling.Orient(near, PF(a["edge"]), false);
		var drop = new HashSet<int>(PIL(a["drop"]));
		var dup = PIL(a["dup"]);
		var damaged = new List<BoardTile>();
		foreach (BoardTile t in tiles) {
			if (drop.Contains(t.Id))
				continue;
			damaged.Add(new BoardTile { Id = damaged.Count, IsThin = t.IsThin, Center = t.Center, Corners = t.Corners });
		}
		foreach (int d in dup) {
			BoardTile t = damaged[d % damaged.Count];
			damaged.Add(new BoardTile { Id = damaged.Count, IsThin = t.IsThin, Center = t.Center, Corners = (Vector2[])t.Corners.Clone() });
		}
		List<BoardVertex> verts = BoardTopology.Build(damaged);
		DumpTiles(o, "topo", damaged);
		DumpVertices(o, "topo", verts);
		o.Add($"validate {BoardTopology.Validate(damaged, verts, "Test")}");
		foreach (BoardTile t in damaged.Take(40))
			o.Add($"interior {t.Id} {string.Join(",", Enumerable.Range(0, t.Corners.Length).Select(i => F(BoardTopology.InteriorAngle(t, i))))}");
		// Building a second time must give the same again (it clears what it wrote).
		List<BoardVertex> again = BoardTopology.Build(damaged);
		o.Add($"rebuild same {again.Count}");
		DumpTiles(o, "topo2", damaged);
	}

	static void RunHat(List<string> o, Dictionary<string, string> a) {
		float unit = PF(a["unit"]);
		float radius = PF(a["radius"]);
		bool full = a["full"] == "1";
		List<BoardTile> tiles = Adapter.HatGenerate(unit, radius);
		List<BoardVertex> verts = BoardTopology.Build(tiles);
		DumpTiles(o, "hat", tiles);
		DumpVertices(o, "hat", verts);
		o.Add($"validate {BoardTopology.Validate(tiles, verts, "HatTiling")}");
		o.Add($"clearance {F(HatTiling.Clearance(unit))}");
		o.Add($"platform {VL(HatTiling.PlatformHatCorners(unit))}");
		var morph = new HatMorph(tiles, verts);
		foreach (float amount in PFL(a["amounts"])) {
			o.Add($"describe {F(amount)} {HatMorph.Describe(amount)}");
			morph.Apply(amount, tiles, verts);
			o.Add($"morph {F(amount)} verts {VL(verts.Select(v => v.Position))}");
			o.Add($"morph {F(amount)} centers {VL(tiles.Select(t => t.Center))}");
			if (full) {
				foreach (BoardTile t in tiles)
					o.Add($"morph {F(amount)} tile {t.Id} {VL(t.Corners)}");
			}
			else {
				// Corners are rebuilt from the vertices, so a checksum of their bits will do.
				long sum = 0;
				foreach (BoardTile t in tiles)
					foreach (Vector2 c in t.Corners)
						sum = sum * 31 + BitConverter.SingleToInt32Bits(c.X) * 7L + BitConverter.SingleToInt32Bits(c.Y);
				o.Add($"morph {F(amount)} cornersum {sum}");
			}
		}
		foreach (int id in new[] { 0, tiles.Count / 2, tiles.Count - 1 }) {
			(Vector2[] corners, Vector2 center) = morph.HatShape(id);
			o.Add($"shape {id} c={V(center)} k={VL(corners)}");
		}
	}

	static void RunHatGenerator(List<string> o, Dictionary<string, string> a) {
		o.Add($"outline {Join(HatGenerator.HatOutline, p => D(p.X) + "," + D(p.Y))}");
		o.Add($"straight {D(HatGenerator.StraightCorner.X)},{D(HatGenerator.StraightCorner.Y)} after={HatGenerator.StraightCornerAfter}");
		o.Add($"withstraight {Join(HatGenerator.OutlineWithStraightCorner(), p => D(p.X) + "," + D(p.Y))}");
		(HatPoint c, double clearance) = HatGenerator.VisualCenter(HatGenerator.HatOutline);
		o.Add($"visual {D(c.X)},{D(c.Y)} {D(clearance)}");
		foreach (int n in PIL(a["subs"])) {
			HatMetaTile s = HatGenerator.BuildSupertile(n);
			o.Add($"super {n} {Join(s.Shape, p => D(p.X) + "," + D(p.Y))}");
		}
		string[] cc = a["cut"].Split(';');
		HatMetaTile big = HatGenerator.BuildSupertile(int.Parse(a["flatten"]));
		List<PlacedHat> hats = HatGenerator.Flatten(big, HatTransform.Identity, new HatPoint(PD(cc[0]), PD(cc[1])), PD(cc[2]));
		o.Add($"flatten {hats.Count}");
		foreach (PlacedHat h in hats)
			o.Add($"hat {(int)h.Label} {(h.IsReflected ? 1 : 0)} {D(h.Transform.A)} {D(h.Transform.B)} {D(h.Transform.C)} {D(h.Transform.D)} {D(h.Transform.E)} {D(h.Transform.F)}");
	}

	static void RunFloor(List<string> o, Dictionary<string, string> a) {
		float[] f = PFL(a["f"]);
		int i = int.Parse(a["i"]);
		Vector2 center = PV(a["center"]);
		float radius = PF(a["radius"]);
		List<FloorPatterns.Tile> tiles = a["p"] switch {
			"kites" => FloorPatterns.KitesAndDarts(f[0], center, radius),
			"ammann" => FloorPatterns.AmmannBeenker(f[0], center, radius),
			"hats" => FloorPatterns.Hats(f[0], center, radius),
			"herringbone" => FloorPatterns.Herringbone(f[0], f[1], i, center, radius),
			"chevron" => FloorPatterns.Chevron(f[0], f[1], f[2], center, radius),
			"straight" => FloorPatterns.Straight(f[0], f[1], i, center, radius),
			"basket" => FloorPatterns.BasketWeave(f[0], i, center, radius),
			"ladder" => FloorPatterns.Ladder(f[0], f[1], center, radius),
			"windmill" => FloorPatterns.Windmill(f[0], f[1], center, radius),
			_ => throw new InvalidOperationException("pattern " + a["p"]),
		};
		DumpFloor(o, "floor", tiles);
	}
}
