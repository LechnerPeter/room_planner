using System.Numerics;
using Tilings;

namespace RoomPlanning {
	// A room's three outlines and what is worked out from them: the walls, the line the
	// floor is laid to - short of the walls by the expansion gap - and the padded outline
	// round the room, which the pattern covers so that tiles are cut at the walls and not
	// at the edge of the pattern.
	public sealed class RoomGeometry {
		public Vector2[] Room, Lay, Padded;
		public Rect Bounds, LayBounds, PaddedBounds;
		public float RoomArea, LayArea, PaddedArea; // cm²
		public float Perimeter;                     // cm: all the walls together

		public static RoomGeometry Of(RoomPlan plan) => Of(plan.RoomCorners, plan.WallGap, plan.Padding);

		public static RoomGeometry Of(Vector2[] room, float wallGap, float padding) {
			RoomGeometry geometry = new RoomGeometry { Room = room };
			geometry.RoomArea = TilingMath.Abs(PolygonMath.SignedArea(room));
			geometry.Bounds = RoomOutline.BoundsOf(room);
			geometry.Lay = RoomOutline.Shrunk(room, wallGap);
			geometry.LayArea = TilingMath.Abs(PolygonMath.SignedArea(geometry.Lay));
			geometry.LayBounds = RoomOutline.BoundsOf(geometry.Lay);
			geometry.Padded = RoomOutline.Grown(room, padding);
			geometry.PaddedArea = TilingMath.Abs(PolygonMath.SignedArea(geometry.Padded));
			geometry.PaddedBounds = RoomOutline.BoundsOf(geometry.Padded);
			geometry.Perimeter = RoomOutline.Perimeter(room);
			return geometry;
		}
	}
}
