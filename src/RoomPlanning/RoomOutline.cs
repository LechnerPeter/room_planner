using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Tilings;

namespace RoomPlanning {
	// Questions about a room's outline - a polygon of straight walls, in cm - and the
	// outlines it gives rise to.
	public static class RoomOutline {
		// Whether an outline makes a room: three corners or more around some floor, its
		// walls meeting only where they join - none crossing or touching another, none
		// turning right back along the one before.
		public static bool IsProper(IReadOnlyList<Vector2> outline) {
			int n = outline.Count;
			if (n < 3 || TilingMath.Abs(PolygonMath.SignedArea(outline.ToArray())) < PlanLimits.MinRoomArea)
				return false;
			for (int i = 0; i < n; i++) {
				Vector2 a = outline[i], b = outline[(i + 1) % n];
				if (a.DistanceTo(b) < 1.0f || FoldsBack(a, b, outline[(i + 2) % n]))
					return false;
				for (int j = i + 2; j < n; j++) {
					if ((j + 1) % n == i)
						continue;
					if (SegmentsMeet(a, b, outline[j], outline[(j + 1) % n]))
						return false;
				}
			}
			return true;
		}

		// Whether the walls a-b and b-c run back along each other.
		public static bool FoldsBack(Vector2 a, Vector2 b, Vector2 c) {
			Vector2 ab = (b - a).Normalized(), bc = (c - b).Normalized();
			return TilingMath.Abs(ab.Cross(bc)) < 0.001f && ab.Dot(bc) < 0.0f;
		}

		// Whether two segments have any point in common, or nearly.
		public static bool SegmentsMeet(Vector2 a, Vector2 b, Vector2 c, Vector2 d) =>
			SegmentsIntersect(a, b, c, d)
			|| PolygonMath.DistanceToSegment(a, c, d) < 0.01f || PolygonMath.DistanceToSegment(b, c, d) < 0.01f
			|| PolygonMath.DistanceToSegment(c, a, b) < 0.01f || PolygonMath.DistanceToSegment(d, a, b) < 0.01f;

		// Whether the segment a-b crosses the segment c-d at a single point. A port of
		// Godot's Geometry2D.SegmentIntersectsSegment, step for step and in the same float
		// arithmetic (only the answer is wanted, so the point itself is dropped): segments
		// that run side by side - parallel or in a line - never count, and neither does a
		// zero-length a-b.
		public static bool SegmentsIntersect(Vector2 a, Vector2 b, Vector2 c, Vector2 d) {
			const float epsilon = 0.00001f; // Godot's CMP_EPSILON

			Vector2 ab = b - a;
			Vector2 ac = c - a;
			Vector2 ad = d - a;

			float abLength = ab.Dot(ab);
			if (abLength <= 0.0f)
				return false;
			Vector2 unit = new Vector2(ab.X / abLength, ab.Y / abLength);
			// c and d in a frame where a-b runs from 0 to 1 along x
			ac = new Vector2(ac.X * unit.X + ac.Y * unit.Y, ac.Y * unit.X - ac.X * unit.Y);
			ad = new Vector2(ad.X * unit.X + ad.Y * unit.Y, ad.Y * unit.X - ad.X * unit.Y);

			// c and d on the same side of the line through a and b: no crossing
			if ((ac.Y < -epsilon && ad.Y < -epsilon) || (ac.Y > epsilon && ad.Y > epsilon))
				return false;

			// parallel or in a line
			if (TilingMath.IsEqualApprox(ac.Y, ad.Y))
				return false;

			// where c-d crosses the line a-b, as a share of a-b
			float position = ad.X + (ac.X - ad.X) * ad.Y / (ad.Y - ac.Y);
			return !(position < 0.0f || position > 1.0f);
		}

		// The box round an outline.
		public static Rect BoundsOf(Vector2[] outline) => Rect.Around(outline);

		// The length of all the walls together.
		public static float Perimeter(Vector2[] outline) {
			float around = 0.0f;
			for (int i = 0; i < outline.Length; i++)
				around += outline[i].DistanceTo(outline[(i + 1) % outline.Length]);
			return around;
		}

		// The outline pushed out by `distance` all round - whichever way round it's wound.
		public static Vector2[] Grown(Vector2[] outline, float distance) {
			Vector2[] best = outline;
			float bestArea = TilingMath.Abs(PolygonMath.SignedArea(outline));
			if (distance <= 0.0f)
				return best;
			foreach (Vector2[] wound in new[] { outline, outline.Reverse().ToArray() }) {
				foreach (Vector2[] grown in Clip.OffsetMiter(wound, distance)) {
					float area = TilingMath.Abs(PolygonMath.SignedArea(grown));
					if (area > bestArea) {
						best = grown;
						bestArea = area;
					}
				}
			}
			return best;
		}

		// The outline pulled in by `distance` all round, whichever way round it's wound,
		// its corners kept sharp - the biggest piece of it, where a passage narrower than
		// twice the distance splits it; the outline itself, if nothing's left of it.
		public static Vector2[] Shrunk(Vector2[] outline, float distance) {
			if (distance <= 0.0f)
				return outline;
			float area = TilingMath.Abs(PolygonMath.SignedArea(outline));
			Vector2[] best = null;
			float bestArea = 0.0f;
			foreach (Vector2[] wound in new[] { outline, outline.Reverse().ToArray() }) {
				foreach (Vector2[] shrunk in Clip.OffsetMiter(wound, -distance)) {
					float shrunkArea = TilingMath.Abs(PolygonMath.SignedArea(shrunk));
					if (shrunkArea < area && shrunkArea > bestArea) {
						best = shrunk;
						bestArea = shrunkArea;
					}
				}
			}
			return best ?? outline;
		}
	}
}
