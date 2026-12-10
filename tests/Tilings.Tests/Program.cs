using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Tilings;
using Tilings.Einstein;

// What Shared.Run needs from the library side that differs between the old game code
// and the packages: warnings arrive through TilingLog, and the hat board's three
// random numbers are replayed from the golden file instead of drawn.
public static class Adapter {
	public static readonly List<string> Warnings = new List<string>();
	public static ReplayRandom Random;

	public static void ResetWarnings() => Warnings.Clear();

	public static List<BoardTile> HatGenerate(float unit, float radius) => HatTiling.Generate(unit, radius, Random);
}

// Hands back the recorded Randf results in order. Anything but NextSingle is a
// call the golden run never made, so it fails loudly.
public sealed class ReplayRandom : Random {
	private readonly float[] _values;
	private int _next;

	public ReplayRandom(float[] values) {
		_values = values;
	}

	public int Used => _next;

	public override float NextSingle() {
		if (_next >= _values.Length)
			throw new InvalidOperationException("The package asked for more random numbers than the golden run drew.");
		return _values[_next++];
	}

	public override int Next() => throw new InvalidOperationException("Unexpected Random.Next()");
	public override int Next(int maxValue) => throw new InvalidOperationException("Unexpected Random.Next(int)");
	public override int Next(int minValue, int maxValue) => throw new InvalidOperationException("Unexpected Random.Next(int, int)");
	public override double NextDouble() => throw new InvalidOperationException("Unexpected Random.NextDouble()");
	public override long NextInt64() => throw new InvalidOperationException("Unexpected Random.NextInt64()");
	public override void NextBytes(byte[] buffer) => throw new InvalidOperationException("Unexpected Random.NextBytes()");
}

public static class Program {
	// Reads every golden case in a folder (the first argument, or the repo's own
	// golden copy), re-runs it against the packages and compares the
	// text output line by line. Floats are written as bit patterns, so "equal" means
	// bit-identical.
	public static int Main(string[] args) {
		string folder = args.Length > 0 ? args[0] : DefaultFolder();
		if (folder == null || !Directory.Exists(folder)) {
			Console.WriteLine("No golden folder found - pass its path as the first argument.");
			return 2;
		}
		TilingLog.Warning = message => Adapter.Warnings.Add(message);
		TilingLog.DebugWarnings = true;

		string[] files = Directory.GetFiles(folder, "*.json");
		Array.Sort(files, StringComparer.Ordinal);
		int ok = 0, failed = 0;
		foreach (string file in files) {
			using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(file));
			JsonElement root = doc.RootElement;
			string name = root.GetProperty("name").GetString();
			try {
				string kind = root.GetProperty("kind").GetString();
				var a = new Dictionary<string, string>();
				foreach (JsonProperty p in root.GetProperty("args").EnumerateObject())
					a[p.Name] = p.Value.GetString();
				float[] random = root.GetProperty("random").EnumerateArray().Select(e => Shared.PF(e.GetString())).ToArray();
				Adapter.Random = new ReplayRandom(random);
				List<string> got = Shared.Run(kind, a);
				string[] want = root.GetProperty("lines").EnumerateArray().Select(e => e.GetString()).ToArray();
				string difference = FirstDifference(want, got);
				if (difference == null && Adapter.Random.Used != random.Length)
					difference = $"used {Adapter.Random.Used} random numbers, the golden run drew {random.Length}";
				if (difference == null) {
					Console.WriteLine($"PARITY ok {name}");
					ok++;
				}
				else {
					Console.WriteLine($"PARITY FAIL {name}: {difference}");
					failed++;
				}
			}
			catch (Exception e) {
				Console.WriteLine($"PARITY FAIL {name}: exception {e.GetType().Name}: {e.Message}");
				failed++;
			}
		}
		Console.WriteLine($"PARITY summary: {ok} ok, {failed} failed ({files.Length} cases in {folder})");
		return failed == 0 && ok > 0 ? 0 : 1;
	}

	private static string FirstDifference(string[] want, List<string> got) {
		int n = Math.Min(want.Length, got.Count);
		for (int i = 0; i < n; i++) {
			if (want[i] != got[i])
				return $"line {i + 1}\n    golden: {Clip(want[i])}\n    actual: {Clip(got[i])}";
		}
		return want.Length == got.Count ? null : $"golden has {want.Length} lines, the package gave {got.Count}";
	}

	private static string Clip(string s) => s.Length <= 300 ? s : s.Substring(0, 300) + "...";

	private static string DefaultFolder() {
		for (string dir = AppContext.BaseDirectory; dir != null; dir = Path.GetDirectoryName(dir)) {
			string candidate = Path.Combine(dir, "golden");
			if (Directory.Exists(candidate))
				return candidate;
			candidate = Path.Combine(dir, "tests", "Tilings.Tests", "golden");
			if (Directory.Exists(candidate))
				return candidate;
		}
		return null;
	}
}
