using System.Numerics;

namespace Tilings {
	// The one corner of Godot's Transform2D that HatMorph needs: a 2x2 matrix (stored
	// as its two column vectors, like Transform2D's X and Y axes) applied to a vector
	// without any translation. BasisXform is Godot's own Tdotx/Tdoty product.
	public readonly struct Basis2D {
		public readonly Vector2 X; // first column
		public readonly Vector2 Y; // second column

		public Basis2D(Vector2 xAxis, Vector2 yAxis) {
			X = xAxis;
			Y = yAxis;
		}

		public Vector2 BasisXform(Vector2 v) => new Vector2((X.X * v.X) + (Y.X * v.Y), (X.Y * v.X) + (Y.Y * v.Y));
	}
}
