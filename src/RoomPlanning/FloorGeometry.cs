using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Tilings;

namespace RoomPlanning {
	// The geometry of laying tiles into a room: which tiles lie inside it, which are cut
	// by its walls, and along which walls. The tiles and the room are polygons of
	// corners, in cm.
	public static class FloorGeometry {
		// Less of a tile than this, in the room or out of it, is rounding, cm²: a corner
		// or side touching a wall, not a piece anyone would cut.
		public const float Sliver = 0.01f;

		// A cut piece's area, worked out from its own first corner rather than the origin -
		// far from the origin a thin piece's area gets lost in the rounding.
		public static float PieceArea(Vector2[] piece) {
			float twice = 0.0f;
			for (int i = 1; i + 1 < piece.Length; i++)
				twice += (piece[i] - piece[0]).Cross(piece[i + 1] - piece[0]);
			return TilingMath.Abs(twice) / 2.0f;
		}

		// Whether two polygons have any area in common.
		public static bool Overlaps(Vector2[] corners, Vector2[] outline) =>
			corners.Any(corner => PolygonMath.Contains(outline, corner)) || Clip.Intersect(corners, outline).Count > 0;

		// Whether a tile (its box `bounds`) lies wholly inside the floor - touching its
		// edge counts - without the cost of cutting it out: every corner of it inside,
		// no corner of the floor poking into it and no edge of it passing through it.
		public static bool LiesInside(Vector2[] corners, Rect bounds, Vector2[] layOutline, Rect layBounds) {
			const float Slack = 0.01f;
			if (!layBounds.Grow(Slack).Encloses(bounds))
				return false;
			foreach (Vector2 corner in corners) {
				if (!PolygonMath.Contains(layOutline, corner) && PolygonMath.DistanceToEdges(layOutline, corner) > Slack)
					return false;
			}
			Rect within = bounds.Grow(-Slack);
			for (int i = 0; i < layOutline.Length; i++) {
				Vector2 a = layOutline[i], b = layOutline[(i + 1) % layOutline.Length];
				if (within.HasPoint(a) && PolygonMath.Contains(corners, a) && PolygonMath.DistanceToEdges(corners, a) > Slack)
					return false;
				if (!within.Intersects(Rect.Around(new[] { a, b })))
					continue;
				for (int j = 0; j < corners.Length; j++) {
					if (CrossesThrough(a, b, corners[j], corners[(j + 1) % corners.Length], Slack))
						return false;
				}
			}
			return true;
		}

		// Whether segments ab and cd cross, each passing from one side of the other to the
		// other - by more than `slack` - rather than just touching.
		public static bool CrossesThrough(Vector2 a, Vector2 b, Vector2 c, Vector2 d, float slack) {
			float abLength = a.DistanceTo(b), cdLength = c.DistanceTo(d);
			if (abLength < slack || cdLength < slack)
				return false;
			float c1 = (b - a).Cross(c - a) / abLength, d1 = (b - a).Cross(d - a) / abLength;
			float a2 = (d - c).Cross(a - c) / cdLength, b2 = (d - c).Cross(b - c) / cdLength;
			return ((c1 > slack && d1 < -slack) || (c1 < -slack && d1 > slack)) && ((a2 > slack && b2 < -slack) || (a2 < -slack && b2 > slack));
		}

		// Which walls (by their index in the room outline, in order) a cut tile's pieces
		// are cut along: those that one of a piece's sides lies along - on the wall, or on
		// the expansion gap's line in front of it.
		public static List<int> WallsTouched(Vector2[][] pieces, Vector2[] room, float wallGap) {
			const float OnWall = 0.05f;
			int n = room.Length;
			SortedSet<int> walls = new SortedSet<int>();
			foreach (Vector2[] part in pieces) {
				for (int k = 0; k < part.Length; k++) {
					Vector2 p = part[k], q = part[(k + 1) % part.Length];
					if (p.DistanceTo(q) < 2.0f * OnWall)
						continue;
					for (int wall = 0; wall < n; wall++) {
						Vector2 a = room[wall], b = room[(wall + 1) % n];
						if (AlongWall(p, a, b, wallGap, OnWall) && AlongWall(q, a, b, wallGap, OnWall))
							walls.Add(wall);
					}
				}
			}
			return walls.ToList();
		}

		// Whether a point lies on the line the floor stops at in front of the wall from a
		// to b: the expansion gap from it, within `slack` - the wall itself, with no gap.
		// The line runs on past the wall's ends by the gap, to meet the next wall's line
		// round a corner that juts into the room.
		public static bool AlongWall(Vector2 point, Vector2 a, Vector2 b, float wallGap, float slack) {
			if (wallGap <= 0.0f)
				return PolygonMath.DistanceToSegment(point, a, b) < slack;
			float length = a.DistanceTo(b);
			if (length < slack)
				return false;
			Vector2 along = (b - a) / length;
			float at = (point - a).Dot(along);
			float off = TilingMath.Abs(along.Cross(point - a));
			return at > -wallGap - slack && at < length + wallGap + slack && TilingMath.Abs(off - wallGap) < slack;
		}
	}
}
