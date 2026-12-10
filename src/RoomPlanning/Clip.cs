using Clipper2Lib;
using System;
using System.Collections.Generic;
using System.Numerics;

namespace RoomPlanning {
	// Cuts polygons to each other and grows or shrinks them, the way Godot's Geometry2D
	// does - which is Clipper2 too, in the very version (1.5.4) this package takes, set up
	// as Godot sets it up. The floor's tiles are cut to the room with this, and what they
	// keep is printed in the export, vertex by vertex, so the settings below are not free
	// to change: they are Godot's (geometry_2d.cpp), and the Godot-side parity test holds
	// them to it.
	public static class Clip {
		// Points are scaled up by 10^5 inside Clipper, then back: Godot's "clipper_precision".
		private const int Precision = 5;

		// Where two polygons overlap: IntersectPolygons. Returns the pieces, each with its
		// corners in the order Clipper gives them (the start corner and the winding are
		// part of what must match Godot's).
		public static List<Vector2[]> Intersect(Vector2[] a, Vector2[] b) {
			// What Godot's C++ ClipperD(5) does, done by hand on a Clipper64: the C# ClipperD
			// scales by 10^5, but the C++ one (1.5.4) by the power of two next above that,
			// 2^17, so that scaling back is exact - and the corners it returns come out on
			// that finer grid, which the export prints. PreserveCollinear is off, to drop
			// redundant vertices.
			Clipper64 clipper = new Clipper64 { PreserveCollinear = false };
			clipper.AddSubject(new Paths64 { ToPath(a) });
			clipper.AddClip(new Paths64 { ToPath(b) });
			Paths64 paths = new Paths64();
			clipper.Execute(ClipType.Intersection, FillRule.EvenOdd, paths); // closed polygons only
			return FromPaths(paths);
		}

		// A polygon grown by distance (shrunk, if negative) with mitred corners:
		// OffsetPolygon(distance, Miter). The miter limit, 2, and the arc tolerance, 0.25,
		// are Godot's.
		public static List<Vector2[]> OffsetMiter(Vector2[] polygon, float distance) {
			PathsD paths = Clipper.InflatePaths(new PathsD { ToPathD(polygon) }, distance, JoinType.Miter,
				EndType.Polygon, 2.0, Precision, 0.25);
			return FromPaths(paths);
		}

		private static PathD ToPathD(Vector2[] polygon) {
			PathD path = new PathD(polygon.Length);
			foreach (Vector2 point in polygon)
				path.Add(new PointD(point.X, point.Y));
			return path;
		}

		// 2^17: the power of two above 10^5 (std::pow(2, ilogb(10^5) + 1) in Clipper2 C++).
		private const double Scale = 131072.0;

		// Floats go in as the doubles that are exactly their values, scaled up (exactly) and
		// rounded to whole numbers, halves away from zero as C++'s std::round does.
		private static Path64 ToPath(Vector2[] polygon) {
			Path64 path = new Path64(polygon.Length);
			foreach (Vector2 point in polygon) {
				path.Add(new Point64(
					(long)Math.Round((double)point.X * Scale, MidpointRounding.AwayFromZero),
					(long)Math.Round((double)point.Y * Scale, MidpointRounding.AwayFromZero)));
			}
			return path;
		}

		// And back: scaled down exactly, then cut to a float, as Godot's static_cast does.
		private static List<Vector2[]> FromPaths(Paths64 paths) {
			List<Vector2[]> result = new List<Vector2[]>(paths.Count);
			foreach (Path64 path in paths) {
				Vector2[] polygon = new Vector2[path.Count];
				for (int i = 0; i < polygon.Length; i++)
					polygon[i] = new Vector2((float)(path[i].X / Scale), (float)(path[i].Y / Scale));
				result.Add(polygon);
			}
			return result;
		}

		private static List<Vector2[]> FromPaths(PathsD paths) {
			List<Vector2[]> result = new List<Vector2[]>(paths.Count);
			foreach (PathD path in paths) {
				Vector2[] polygon = new Vector2[path.Count];
				for (int i = 0; i < polygon.Length; i++)
					polygon[i] = new Vector2((float)path[i].x, (float)path[i].y);
				result.Add(polygon);
			}
			return result;
		}
	}
}
