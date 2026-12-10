using System.Numerics;

namespace RoomPlanning {
	// An upright rectangle - a box round some points - with the behaviour of Godot's
	// Rect2, to the last bit and in every edge case: whether a tile counts as inside the
	// room or outside it can turn on whether a box touches another or overlaps it, and
	// Godot treats those differently on the near and the far edge. Not normalized: a
	// negative size is not turned round.
	public struct Rect {
		public Vector2 Position;
		public Vector2 Size;

		public Rect(Vector2 position, Vector2 size) {
			Position = position;
			Size = size;
		}

		public Vector2 End => Position + Size;

		public Vector2 GetCenter() => Position + (Size * 0.5f);

		// The smallest box round all of the points.
		public static Rect Around(Vector2[] points) {
			Rect bounds = new Rect(points[0], Vector2.Zero);
			foreach (Vector2 point in points)
				bounds = bounds.Expand(point);
			return bounds;
		}

		// This box, grown by `by` on every side (shrunk, if negative).
		public Rect Grow(float by) {
			Rect grown = this;
			grown.Position.X -= by;
			grown.Position.Y -= by;
			grown.Size.X += by * 2.0f;
			grown.Size.Y += by * 2.0f;
			return grown;
		}

		// This box, stretched just far enough to hold `to` as well.
		public Rect Expand(Vector2 to) {
			Vector2 begin = Position;
			Vector2 end = Position + Size;
			if (to.X < begin.X)
				begin.X = to.X;
			if (to.Y < begin.Y)
				begin.Y = to.Y;
			if (to.X > end.X)
				end.X = to.X;
			if (to.Y > end.Y)
				end.Y = to.Y;
			return new Rect(begin, end - begin);
		}

		// Whether the two boxes share any area: boxes that only touch don't.
		public bool Intersects(Rect other) {
			if (Position.X >= other.Position.X + other.Size.X)
				return false;
			if (Position.X + Size.X <= other.Position.X)
				return false;
			if (Position.Y >= other.Position.Y + other.Size.Y)
				return false;
			if (Position.Y + Size.Y <= other.Position.Y)
				return false;
			return true;
		}

		// Whether the box holds the point - on its near edges, but not its far ones.
		public bool HasPoint(Vector2 point) {
			if (point.X < Position.X)
				return false;
			if (point.Y < Position.Y)
				return false;
			if (point.X >= Position.X + Size.X)
				return false;
			if (point.Y >= Position.Y + Size.Y)
				return false;
			return true;
		}

		// Whether the other box lies wholly inside this one - touching its edges counts.
		public bool Encloses(Rect other) =>
			other.Position.X >= Position.X
			&& other.Position.Y >= Position.Y
			&& other.Position.X + other.Size.X <= Position.X + Size.X
			&& other.Position.Y + other.Size.Y <= Position.Y + Size.Y;
	}
}
