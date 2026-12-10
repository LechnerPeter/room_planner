using System.Numerics;
using Tilings;

namespace RoomPlanning {
	// What a room's skirting boards come to.
	public sealed class Skirting {
		public float Walls;       // cm: all the walls together
		public float Length;     // cm: the skirting itself, the walls less the doorways
		public int Boards;
		public int InsideCorners;
		public int OutsideCorners;

		// The skirting runs along every wall but across the doorways, in boards of a
		// length: as many as it takes, a tenth more for the cuts, rounded up. Its
		// corners are the ones it turns: inside ones, as in a rectangle's, and outside
		// ones, round a corner that juts into the room - each a mitre cut, or a corner
		// piece. A corner put in a straight wall isn't one.
		public static Skirting Of(RoomPlan plan) => Of(plan.RoomCorners, plan.Doorways, plan.BoardLength);

		public static Skirting Of(Vector2[] room, float doorways, float boardLength) {
			Skirting skirting = new Skirting();
			skirting.Walls = RoomOutline.Perimeter(room);
			skirting.Length = TilingMath.Max(0.0f, skirting.Walls - doorways);
			skirting.Boards = TilingMath.CeilToInt(skirting.Length * (1.0f + PlanLimits.SkirtingAllowance) / boardLength - 0.0001f);

			int n = room.Length;
			float winding = System.Math.Sign(PolygonMath.SignedArea(room));
			for (int i = 0; i < n; i++) {
				Vector2 from = (room[i] - room[(i + n - 1) % n]).Normalized();
				Vector2 to = (room[(i + 1) % n] - room[i]).Normalized();
				float turn = from.Cross(to) * winding;
				if (TilingMath.Abs(turn) < 0.001f && from.Dot(to) > 0.0f)
					continue;
				if (turn > 0.0f)
					skirting.InsideCorners++;
				else
					skirting.OutsideCorners++;
			}
			return skirting;
		}
	}
}
