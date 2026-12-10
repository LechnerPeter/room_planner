using Godot;
using RoomPlanning;
using Tilings;

// Glue between the Godot-free tiling packages and the game. The packages use
// System.Numerics.Vector2; the game keeps Godot.Vector2 for everything it draws.
//
// Goes in: scripts/TilingBridge.cs of the game. Call TilingBridge.Init() once at
// start-up (GameManager._Ready, before any board is generated).
public static class TilingBridge {
	// Sends the packages' warnings where GD.PushWarning used to send them, and keeps
	// the old "only in debug builds" behaviour of the two warnings that had it.
	public static void Init() {
		TilingLog.Warning = message => GD.PushWarning(message);
		TilingLog.DebugWarnings = OS.IsDebugBuild();
	}

	public static Vector2 ToGodot(this System.Numerics.Vector2 v) => new Vector2(v.X, v.Y);
	public static System.Numerics.Vector2 ToNumerics(this Vector2 v) => new System.Numerics.Vector2(v.X, v.Y);
	public static Rect2 ToGodot(this Rect r) => new Rect2(r.Position.ToGodot(), r.Size.ToGodot());
	public static Rect ToNumerics(this Rect2 r) => new Rect(r.Position.ToNumerics(), r.Size.ToNumerics());

	// Arrays are copied point by point: the two vector types have the same layout, but
	// the arrays are not the same type to .NET.
	public static Vector2[] ToGodot(this System.Numerics.Vector2[] v) {
		Vector2[] result = new Vector2[v.Length];
		for (int i = 0; i < v.Length; i++)
			result[i] = new Vector2(v[i].X, v[i].Y);
		return result;
	}

	public static System.Numerics.Vector2[] ToNumerics(this Vector2[] v) {
		System.Numerics.Vector2[] result = new System.Numerics.Vector2[v.Length];
		for (int i = 0; i < v.Length; i++)
			result[i] = new System.Numerics.Vector2(v[i].X, v[i].Y);
		return result;
	}
}
