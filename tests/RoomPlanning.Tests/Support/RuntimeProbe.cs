using System;

namespace RoomPlanning.Tests {
	// MathF.SinCos, which Vector2.Rotated is built on (as it is in Godot), does not give
	// the same last bits in every .NET runtime: .NET 8.0 and .NET 9.0 differ on some
	// angles. Godot 4.7's host runs the newest runtime installed (9.x here), and the golden
	// files were recorded under it, so a plan that is turned (RotationDegrees) only comes
	// out bit for bit the same where the runtime's SinCos is the same too. This is a small
	// fingerprint of the runtime's SinCos, recorded in golden/runtime.txt along with the
	// golden files, so that the test can say which it is when floors differ.
	public static class RuntimeProbe {
		public static string SinCosFingerprint() {
			var random = new Random(7);
			ulong hash = 14695981039346656037UL;
			for (int i = 0; i < 5000; i++) {
				float angle = (float)(random.NextDouble() * 6.0 - 3.0);
				var (sin, cos) = MathF.SinCos(angle);
				hash = (hash ^ (uint)BitConverter.SingleToInt32Bits(sin)) * 1099511628211UL;
				hash = (hash ^ (uint)BitConverter.SingleToInt32Bits(cos)) * 1099511628211UL;
			}
			return hash.ToString("X16");
		}
	}
}
