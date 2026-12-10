using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Tilings;

namespace RoomPlanning {
	// One tile type's numbers on the floor (the padding doesn't count).
	public sealed class TypeTotals {
		public int Whole;
		public int Cut;
		public int SmallCuts;
		public float LaidArea; // cm² of floor its tiles cover
		public int ToBuy => Whole + Cut;
	}

	// What the floor laid out comes to: each tile type's tiles, and all of them together.
	// Every tile that has to be cut counts as a whole tile to buy.
	public sealed class FloorReport {
		public TypeTotals[] Totals;  // one for each tile type of the plan's pattern
		public int Whole;
		public int Cut;
		public int ToBuy;
		public int SmallCuts;
		public float LaidArea;       // cm² of floor all the tiles cover
		public float BoughtArea;     // cm² of tile bought, a whole tile for each one that's cut

		public static FloorReport Of(RoomPlan plan, FloorLayout floor) {
			TypeTotals[] totals = Enumerable.Range(0, plan.TypeCount).Select(type => TotalsOf(floor, type)).ToArray();
			return new FloorReport {
				Totals = totals,
				Whole = totals.Sum(t => t.Whole),
				Cut = totals.Sum(t => t.Cut),
				ToBuy = totals.Sum(t => t.ToBuy),
				SmallCuts = totals.Sum(t => t.SmallCuts),
				LaidArea = totals.Sum(t => t.LaidArea),
				BoughtArea = Enumerable.Range(0, totals.Length).Sum(type => totals[type].ToBuy * plan.TypeArea(type)),
			};
		}

		private static TypeTotals TotalsOf(FloorLayout floor, int type) {
			var totals = new TypeTotals();
			foreach (LaidTile tile in floor.Tiles) {
				if (tile.Type != type || tile.Placement == Placement.Outside)
					continue;
				if (tile.Placement == Placement.Whole)
					totals.Whole++;
				else
					totals.Cut++;
				if (tile.IsSmallCut)
					totals.SmallCuts++;
				totals.LaidArea += tile.InsideArea;
			}
			return totals;
		}
	}

	// One tile of a type, as it's cut: its corners going round, turned so that its
	// first longest side runs along x and moved to start at 0, 0 - with each side's
	// length, from the first corner to the next, and the angle inside each corner.
	public sealed class TileGeometry {
		public Vector2[] Outline;
		public float[] Sides;
		public float[] Angles; // degrees

		// Taken from a tile of the type in the pattern laid out, so it's exactly what's
		// on the floor; null if there's none.
		public static TileGeometry Of(PatternBoard board, int type) {
			BoardTile example = board.Tiles.FirstOrDefault(tile => (tile.IsThin ? 1 : 0) == type);
			if (example == null)
				return null;
			Vector2[] corners = example.Corners;
			int n = corners.Length;
			float longest = 0.0f;
			for (int i = 0; i < n; i++)
				longest = TilingMath.Max(longest, corners[i].DistanceTo(corners[(i + 1) % n]));
			int first = Enumerable.Range(0, n).First(i => corners[i].DistanceTo(corners[(i + 1) % n]) > longest * 0.999f);
			float turn = -(corners[(first + 1) % n] - corners[first]).Angle();
			var outline = new Vector2[n];
			for (int i = 0; i < n; i++)
				outline[i] = (corners[(first + i) % n] - corners[first]).Rotated(turn);
			Vector2 least = RoomOutline.BoundsOf(outline).Position;
			for (int i = 0; i < n; i++)
				outline[i] -= least;
			var geometry = new TileGeometry { Outline = outline, Sides = new float[n], Angles = new float[n] };
			float winding = Sign(PolygonMath.SignedArea(outline));
			for (int i = 0; i < n; i++) {
				Vector2 previous = outline[(i + n - 1) % n], here = outline[i], next = outline[(i + 1) % n];
				geometry.Sides[i] = here.DistanceTo(next);
				geometry.Angles[i] = TilingMath.RadToDeg(TilingMath.Pi - winding * (here - previous).AngleTo(next - here));
			}
			return geometry;
		}

		// -1, 0 or 1, as Godot's Mathf.Sign has it.
		private static int Sign(float s) => s == 0.0f ? 0 : s < 0.0f ? -1 : 1;
	}
}
