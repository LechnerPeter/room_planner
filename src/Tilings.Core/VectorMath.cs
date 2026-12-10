using System;
using System.Numerics;

namespace Tilings {
	// Godot's Vector2 methods as extensions on System.Numerics.Vector2, written out
	// the way GodotSharp 4.7 writes them (same operation order), because
	// System.Numerics has no instance versions of these - or, for Lerp and friends,
	// a differently rounded one. Length(), LengthSquared() and Dot() are left to
	// System.Numerics: for a Vector2 they are the same x*x+y*y sums.
	public static class VectorMath {
		public static float Angle(this Vector2 v) => TilingMath.Atan2(v.Y, v.X);

		public static float AngleTo(this Vector2 v, Vector2 to) => TilingMath.Atan2(v.Cross(to), v.Dot(to));

		public static float Cross(this Vector2 v, Vector2 with) => (v.X * with.Y) - (v.Y * with.X);

		public static float Dot(this Vector2 v, Vector2 with) => (v.X * with.X) + (v.Y * with.Y);

		public static float DistanceTo(this Vector2 v, Vector2 to) => TilingMath.Sqrt((v.X - to.X) * (v.X - to.X) + (v.Y - to.Y) * (v.Y - to.Y));

		public static float DistanceSquaredTo(this Vector2 v, Vector2 to) => (v.X - to.X) * (v.X - to.X) + (v.Y - to.Y) * (v.Y - to.Y);

		public static Vector2 Lerp(this Vector2 v, Vector2 to, float weight) => new Vector2(TilingMath.Lerp(v.X, to.X, weight), TilingMath.Lerp(v.Y, to.Y, weight));

		// Godot divides each component by the length (not multiplies by its reciprocal).
		public static Vector2 Normalized(this Vector2 v) {
			float lengthSquared = (v.X * v.X) + (v.Y * v.Y);
			if (lengthSquared == 0)
				return new Vector2(0f, 0f);
			float length = TilingMath.Sqrt(lengthSquared);
			return new Vector2(v.X / length, v.Y / length);
		}

		public static Vector2 Rotated(this Vector2 v, float angle) {
			(float sin, float cos) = TilingMath.SinCos(angle);
			return new Vector2(v.X * cos - v.Y * sin, v.X * sin + v.Y * cos);
		}

		public static Vector2 FromAngle(float angle) {
			(float sin, float cos) = TilingMath.SinCos(angle);
			return new Vector2(cos, sin);
		}

		public static bool IsEqualApprox(this Vector2 v, Vector2 other) => TilingMath.IsEqualApprox(v.X, other.X) && TilingMath.IsEqualApprox(v.Y, other.Y);

		public static Vector2 Abs(this Vector2 v) => new Vector2(Math.Abs(v.X), Math.Abs(v.Y));

		public static Vector2 Floor(this Vector2 v) => new Vector2(TilingMath.Floor(v.X), TilingMath.Floor(v.Y));

		public static Vector2 Round(this Vector2 v) => new Vector2(TilingMath.Round(v.X), TilingMath.Round(v.Y));
	}
}
