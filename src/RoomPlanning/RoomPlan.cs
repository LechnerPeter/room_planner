using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Tilings;

namespace RoomPlanning {
	// A colour: red, green, blue and alpha, each 0 to 1. What a tile type is shown in, and
	// what a shopping list names it by.
	public struct TileColor : IEquatable<TileColor> {
		public float R, G, B, A;

		public TileColor(float r, float g, float b, float a = 1.0f) {
			R = r;
			G = g;
			B = b;
			A = a;
		}

		// The two tile types' colours to start with: oak, and walnut.
		public static readonly TileColor Oak = new TileColor(0.84f, 0.67f, 0.44f);
		public static readonly TileColor Walnut = new TileColor(0.38f, 0.25f, 0.17f);

		// The colour as six hex digits (lower case, no #, no alpha) - what Godot's
		// Color.ToHtml(false) gives, which a shopping list names a tile type's colour by.
		public string ToHtml() => Hex(R) + Hex(G) + Hex(B);

		private static string Hex(float value) =>
			TilingMath.RoundToInt(TilingMath.Clamp(value * 255.0f, 0.0f, 255.0f)).ToString("x2", System.Globalization.CultureInfo.InvariantCulture);

		public bool Equals(TileColor other) => R == other.R && G == other.G && B == other.B && A == other.A;
		public override bool Equals(object obj) => obj is TileColor other && Equals(other);
		public override int GetHashCode() => HashCode.Combine(R, G, B, A);
		public static bool operator ==(TileColor a, TileColor b) => a.Equals(b);
		public static bool operator !=(TileColor a, TileColor b) => !a.Equals(b);
	}

	// What one tile type is made of and looks like: the words on the shopping list, and
	// the colour it's drawn in.
	public sealed class TileMaterial {
		public string Name;
		public TileColor Color;

		public TileMaterial(string name, TileColor color) {
			Name = name;
			Color = color;
		}
	}

	// One hand fix: a tile turned round, or tiles that changed shape together (a
	// rotated circle - three tiles re-laid in their hexagon), recorded in pattern
	// coordinates - the endless pattern's own, measured in tile edges - so it finds
	// the same tiles again wherever the pattern is slid, however it's turned, and at
	// any tile size (see FloorPlanner.ApplyFixes).
	public sealed class TileEdit {
		public Vector2[] OldCenters;
		public bool[] NewThin;
		public Vector2[][] NewCorners;
	}

	// Everything that makes a plan what it is: the room, the pattern and how it lies, the
	// tiles' materials, the hand fixes - plain data, in cm and degrees, which a program
	// fills in (or an app reads from its saved files) and hands to a FloorPlanner to lay.
	// What can be worked out from it - the room's corners, a tile's area, where a point
	// of the pattern lies on the floor - is worked out here, so that every caller does it
	// the same way.
	public sealed class RoomPlan {
		// The pattern.
		public PatternKind Pattern = PatternKind.PenroseRhombs;
		public float Edge = 20.0f;       // the Penrose rhombi's sides
		public float KiteSide = 25.0f;   // kites' and darts' long sides
		public float SquareEdge = 20.0f; // Ammann-Beenker's sides
		public float HatSide = 6.0f;     // a hat's short sides
		public float PlankWidth = 10.0f; // herringbone's, chevron's, the straight lay's, the ladder's and the windmill's planks - as typed, either way round (see PlankShort)
		public float PlankLength = 60.0f;
		public int HerringboneCourses = 1; // planks side by side: 2 is double herringbone
		public float ChevronAngle = 45.0f; // between a chevron plank's long sides and its ends
		public Stagger Stagger = Stagger.Wild;
		public float BasketWidth = 10.0f;  // basket weave's planks: as long as this times BasketPlanks
		public int BasketPlanks = 6;

		// The room.
		public RoomShape RoomShape = RoomShape.Rectangle;
		public float RoomWidth = 555.0f;
		public float RoomDepth = 300.0f;
		public Vector2[] DrawnCorners = Array.Empty<Vector2>(); // kept while the room's a rectangle, too, for switching back
		public Vector2 DrawnAnchor;                              // see Anchor
		public float Padding = 20.0f;
		public float WallGap;                                    // the expansion gap: how far short of the walls the floor stops
		public float Doorways;                                   // the skirting's: the door openings' widths, added up,
		public float BoardLength = PlanLimits.DefaultBoardLength; // and how long its boards come

		// How the pattern lies in it.
		public float RotationDegrees;
		public Vector2 PatternOffset;

		// Each tile type's material and colour (type 0 first).
		public TileMaterial[] Tiles = {
			new TileMaterial("Oak", TileColor.Oak),
			new TileMaterial("Walnut", TileColor.Walnut),
		};

		// The hand fixes, oldest first, one list per action (so an undo takes back a whole
		// button press).
		public List<List<TileEdit>> Fixes = new List<List<TileEdit>>();

		// --- Worked out from the plan ---------------------------------------------------

		public PatternInfo Info => PatternCatalog.Of(Pattern);

		// Whether the room is an outline drawn rather than a rectangle.
		public bool IsDrawn => RoomShape == RoomShape.Drawn && DrawnCorners.Length >= 3;

		// The room's corners, in cm: a rectangle's clockwise (as seen on screen) from its
		// top-left corner, or the outline drawn.
		public Vector2[] RoomCorners => IsDrawn
			? DrawnCorners
			: new[] { Vector2.Zero, new Vector2(RoomWidth, 0.0f), new Vector2(RoomWidth, RoomDepth), new Vector2(0.0f, RoomDepth) };

		// The point of the room the pattern is laid from: where PatternOffset sits, and
		// what the pattern turns about. A rectangle's middle; for a drawn room, a point
		// fixed when it was drawn, so that moving its corners doesn't move the pattern.
		public Vector2 Anchor => IsDrawn ? DrawnAnchor : Divided(new Vector2(RoomWidth, RoomDepth), 2.0f);

		// The pattern's own unit of length - its main tile size.
		public float PatternUnit => Pattern switch {
			PatternKind.PenroseRhombs => Edge,
			PatternKind.KitesAndDarts => KiteSide,
			PatternKind.AmmannBeenker => SquareEdge,
			PatternKind.Hats => HatSide,
			PatternKind.BasketWeave => BasketWidth,
			_ => PlankShort, // the plank patterns
		};

		// How many tile types the pattern has: 1 or 2.
		public int TypeCount => Info.Rows.Length;

		// A plank's sides, whichever way round they were typed in.
		public float PlankShort => TilingMath.Min(PlankWidth, PlankLength);
		public float PlankLong => TilingMath.Max(PlankWidth, PlankLength);

		// A basket weave plank's length: its square's side.
		public float BasketLength => BasketWidth * BasketPlanks;

		// A chevron plank's end, cut across it at ChevronAngle to its long sides.
		public float ChevronEnd => PlankShort / TilingMath.Sin(TilingMath.DegToRad(ChevronAngle));

		// A windmill's square insert's sides: as long as its planks less their width.
		public float InsertSide => PlankLong - PlankShort;

		// Where a point of the pattern as generated (board space: not yet turned or put
		// in the room) lies in the room, in cm.
		public Vector2 ToWorld(Vector2 boardPoint) => boardPoint.Rotated(TilingMath.DegToRad(RotationDegrees)) + Anchor;

		// The point as the endless pattern has it, in tile edges.
		public Vector2 ToPattern(Vector2 boardPoint) => Divided(boardPoint + PatternOffset, PatternUnit);

		public Vector2 FromPattern(Vector2 patternPoint) => patternPoint * PatternUnit - PatternOffset;

		public static readonly float Phi = (1.0f + TilingMath.Sqrt(5.0f)) / 2.0f;

		// A hat's area over its short side squared: the 8 kites of the grid it's drawn on.
		public const float HatArea = 13.856406f;

		// One tile's area, in cm².
		public float TypeArea(int type) => Pattern switch {
			PatternKind.KitesAndDarts => type == 0
				? KiteSide * KiteSide * TilingMath.Sin(TilingMath.DegToRad(36.0f))
				: MathF.Pow(KiteSide / Phi, 2.0f) * TilingMath.Sin(TilingMath.DegToRad(108.0f)),
			PatternKind.AmmannBeenker => SquareEdge * SquareEdge * (type == 0 ? 1.0f : TilingMath.Sin(TilingMath.DegToRad(45.0f))),
			PatternKind.Hats => HatArea * HatSide * HatSide,
			PatternKind.BasketWeave => BasketWidth * BasketLength,
			PatternKind.Windmill when type == 1 => InsertSide * InsertSide,
			PatternKind.PenroseRhombs => Edge * Edge * TilingMath.Sin(TilingMath.DegToRad(type == 0 ? 72.0f : 36.0f)),
			_ => PlankShort * PlankLong, // a plank - the chevron's a parallelogram, its long side times its width
		};

		// How many tiles of type 0 there are to each of type 1 across a large floor (for
		// patterns of two types).
		public float LongRunRatio => Pattern switch {
			PatternKind.AmmannBeenker => 1.0f / TilingMath.Sqrt(2.0f),
			PatternKind.Hats => MathF.Pow(Phi, 4.0f),
			PatternKind.Ladder => PlankShort / PlankLong, // a rail's length of rail takes a rung per plank width
			PatternKind.Windmill => 4.0f,
			PatternKind.PenroseRhombs or PatternKind.KitesAndDarts => Phi,
			_ => 1.0f, // herringbone, chevron, basket weave: as many one way as the other
		};

		// A windmill of square planks has no inserts.
		public bool HasNoInserts => Pattern == PatternKind.Windmill && InsertSide < 0.01f;

		public float MeanTileArea => TypeCount == 1 || HasNoInserts
			? TypeArea(0)
			: (LongRunRatio * TypeArea(0) + TypeArea(1)) / (LongRunRatio + 1.0f);

		// How far a tile reaches from its middle, at most - the margin of pattern laid
		// round the padding so that none of its tiles is missed.
		public float TileReach => Pattern switch {
			PatternKind.KitesAndDarts => KiteSide,
			PatternKind.AmmannBeenker => SquareEdge,
			PatternKind.Hats => 4.0f * HatSide,
			PatternKind.Chevron => PlankLong / 2.0f + ChevronEnd,
			PatternKind.BasketWeave => BasketLength / 2.0f + BasketWidth,
			PatternKind.PenroseRhombs => Edge,
			_ => PlankLong / 2.0f + PlankShort, // the other plank patterns
		};

		// --- Changing the plan by the rules ---------------------------------------------

		// Moves the pattern by `delta` (world space) under the room, which stays put.
		public void Slide(Vector2 delta) {
			PatternOffset -= delta.Rotated(-TilingMath.DegToRad(RotationDegrees));
			KeepOffsetInReach();
		}

		// Moves a drawn room's anchor, and the pattern's offset with it, so the pattern
		// stays where it is on the floor - unless that would take the offset past
		// PlanLimits.MaxPatternOffset.
		public void MoveAnchor(Vector2 anchor) {
			PatternOffset += (anchor - DrawnAnchor).Rotated(-TilingMath.DegToRad(RotationDegrees));
			KeepOffsetInReach();
			DrawnAnchor = anchor;
		}

		// Once a drawn room's corners have moved off far enough to leave its anchor
		// outside it, the anchor goes back to the room's middle - else the pattern turns
		// about a point off in the distance, and has ever more of it to generate. Whether
		// it had to.
		public bool KeepAnchorNear() {
			Rect bounds = RoomOutline.BoundsOf(DrawnCorners);
			if (bounds.Grow(Padding + 1.0f).HasPoint(DrawnAnchor))
				return false;
			MoveAnchor(bounds.GetCenter());
			return true;
		}

		// The pattern never repeats, so there's always fresh layout further out, but
		// generating it costs more the farther out it is.
		private void KeepOffsetInReach() {
			if (PatternOffset.Length() > PlanLimits.MaxPatternOffset)
				PatternOffset = PatternOffset.Normalized() * PlanLimits.MaxPatternOffset;
		}

		// A copy to change without touching this: the corners, materials and fixes are
		// copied too.
		public RoomPlan Clone() {
			RoomPlan copy = (RoomPlan)MemberwiseClone();
			copy.DrawnCorners = (Vector2[])DrawnCorners.Clone();
			copy.Tiles = Tiles.Select(tile => new TileMaterial(tile.Name, tile.Color)).ToArray();
			copy.Fixes = Fixes.Select(fix => fix.Select(edit => new TileEdit {
				OldCenters = (Vector2[])edit.OldCenters.Clone(),
				NewThin = (bool[])edit.NewThin.Clone(),
				NewCorners = edit.NewCorners.Select(corners => (Vector2[])corners.Clone()).ToArray(),
			}).ToList()).ToList();
			return copy;
		}

		// A point's coordinates each divided by a number (Godot divides; System.Numerics'
		// operator may multiply by the reciprocal, which rounds differently).
		internal static Vector2 Divided(Vector2 v, float by) => new Vector2(v.X / by, v.Y / by);
	}
}
