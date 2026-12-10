using System;

namespace Tilings {
	// The handful of Godot 4.7 `Mathf` functions the tilings were written against,
	// re-implemented from GodotSharp's own source (Mathf.cs / MathfEx.cs) with the
	// same MathF calls in the same order. Saved floor plans and board layouts depend
	// on every generated corner coming out bit-identical to what Godot's Mathf gave,
	// so none of these may be "simplified" - a different but equally correct formula
	// can differ in the last bit. Named TilingMath, not Mathf, so a Godot project can
	// import both this namespace and Godot without the two clashing.
	public static class TilingMath {
		public const float Tau = (float)6.2831853071795864769252867666M;
		public const float Pi = (float)3.1415926535897932384626433833M;

		private const float DegToRadConstF = (float)0.0174532925199432957692369077M;
		private const float RadToDegConstF = (float)57.295779513082320876798154814M;
		private const float EpsilonF = 1e-06f;
		public const float Epsilon = EpsilonF;

		public static float Abs(float s) => Math.Abs(s);
		public static double Abs(double s) => Math.Abs(s);
		public static int Abs(int s) => Math.Abs(s);

		public static float Ceil(float s) => MathF.Ceiling(s);
		public static int CeilToInt(float s) => (int)MathF.Ceiling(s);
		public static int CeilToInt(double s) => (int)Math.Ceiling(s);

		public static float Clamp(float value, float min, float max) => Math.Clamp(value, min, max);
		public static double Clamp(double value, double min, double max) => Math.Clamp(value, min, max);
		public static int Clamp(int value, int min, int max) => Math.Clamp(value, min, max);

		public static float Cos(float s) => MathF.Cos(s);
		public static float Sin(float s) => MathF.Sin(s);
		public static (float Sin, float Cos) SinCos(float s) => MathF.SinCos(s);
		public static float Atan2(float y, float x) => MathF.Atan2(y, x);
		public static float Sqrt(float s) => MathF.Sqrt(s);

		public static float Floor(float s) => MathF.Floor(s);
		public static int FloorToInt(float s) => (int)MathF.Floor(s);
		public static int FloorToInt(double s) => (int)Math.Floor(s);

		public static float Round(float s) => MathF.Round(s);
		public static int RoundToInt(float s) => (int)MathF.Round(s);
		public static int RoundToInt(double s) => (int)Math.Round(s);

		public static float Lerp(float from, float to, float weight) => from + ((to - from) * weight);

		public static float Max(float a, float b) => Math.Max(a, b);
		public static double Max(double a, double b) => Math.Max(a, b);
		public static int Max(int a, int b) => Math.Max(a, b);
		public static float Min(float a, float b) => Math.Min(a, b);
		public static double Min(double a, double b) => Math.Min(a, b);
		public static int Min(int a, int b) => Math.Min(a, b);

		public static bool IsZeroApprox(float s) => Math.Abs(s) < EpsilonF;

		public static bool IsEqualApprox(float a, float b) {
			// Exact equality first, which is what makes infinities compare equal.
			if (a == b)
				return true;
			float tolerance = EpsilonF * Math.Abs(a);
			if (tolerance < EpsilonF)
				tolerance = EpsilonF;
			return Math.Abs(a - b) < tolerance;
		}

		public static float PosMod(float a, float b) {
			float c = a % b;
			if ((c < 0 && b > 0) || (c > 0 && b < 0))
				c += b;
			return c;
		}

		public static float Wrap(float value, float min, float max) {
			float range = max - min;
			if (IsZeroApprox(range))
				return min;
			return min + ((((value - min) % range) + range) % range);
		}

		public static float Snapped(float s, float step) {
			if (step != 0f)
				return MathF.Floor((s / step) + 0.5f) * step;
			return s;
		}

		public static float DegToRad(float deg) => deg * DegToRadConstF;
		public static float RadToDeg(float rad) => rad * RadToDegConstF;
	}
}
