using Godot;

// The planner works in Godot's Vector2; the Tilings package's PolygonMath takes
// System.Numerics.Vector2. This nested class has the same name and the same members, but
// in Godot's vectors, so that the planner's code reads as it always did - the name
// inside RoomPlanner wins over the package's. The numbers are the package's own.
public partial class RoomPlanner {
	private static class PolygonMath {
		public static bool Contains(Vector2[] polygon, Vector2 point) =>
			Tilings.PolygonMath.Contains(polygon.ToNumerics(), point.ToNumerics());

		public static float DistanceToEdges(Vector2[] polygon, Vector2 point) =>
			Tilings.PolygonMath.DistanceToEdges(polygon.ToNumerics(), point.ToNumerics());

		public static float DistanceToSegment(Vector2 point, Vector2 a, Vector2 b) =>
			Tilings.PolygonMath.DistanceToSegment(point.ToNumerics(), a.ToNumerics(), b.ToNumerics());

		public static float SignedArea(Vector2[] polygon) =>
			Tilings.PolygonMath.SignedArea(polygon.ToNumerics());

		public static Vector2 VertexAverage(Vector2[] polygon) =>
			Tilings.PolygonMath.VertexAverage(polygon.ToNumerics()).ToGodot();

		public static bool SegmentStaysInside(Vector2[] polygon, Vector2 from, Vector2 to) =>
			Tilings.PolygonMath.SegmentStaysInside(polygon.ToNumerics(), from.ToNumerics(), to.ToNumerics());
	}
}
