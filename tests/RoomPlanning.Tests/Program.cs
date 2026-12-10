using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Tilings;
using Vector2 = System.Numerics.Vector2;

namespace RoomPlanning.Tests {
	// Checks of the RoomPlanning package that need no Godot and no test framework: a
	// pass/fail line for each, a summary, and a non-zero exit code if anything failed.
	//
	// Two kinds of check:
	//  * golden cases (golden/<case>/): the plan a program fills in (input.txt) and what the
	//    Room Planner app, built on this package, produced from it - the floor tile by tile,
	//    the shopping numbers, the export JSON and Markdown, a position search. Each is
	//    rebuilt here from the input alone and compared as text, floats as their exact bits.
	//  * small hand-written checks of the pieces (Rect, RoomOutline, Clip, JsonText ...).
	public static class Program {
		private static int _ok, _failed;

		private static void Check(string name, bool good, string detail = null) {
			if (good) {
				_ok++;
				Console.WriteLine($"ok   {name}");
			} else {
				_failed++;
				Console.WriteLine($"FAIL {name}{(detail == null ? "" : ": " + detail)}");
			}
		}

		public static int Main(string[] args) {
			string folder = args.Length > 0 ? args[0] : GoldenFolder();
			Units();
			Properties();
			if (folder == null || !Directory.Exists(folder)) {
				Console.WriteLine("No golden folder found - pass its path as the first argument.");
				_failed++;
			} else
				GoldenCases(folder);
			Console.WriteLine($"SUMMARY: {_ok} ok, {_failed} failed");
			return _failed == 0 && _ok > 0 ? 0 : 1;
		}

		private static string GoldenFolder() {
			for (string dir = AppContext.BaseDirectory; dir != null; dir = Path.GetDirectoryName(dir)) {
				string candidate = Path.Combine(dir, "tests", "RoomPlanning.Tests", "golden");
				if (Directory.Exists(candidate))
					return candidate;
				candidate = Path.Combine(dir, "golden");
				if (Directory.Exists(candidate) && File.Exists(Path.Combine(dir, "RoomPlanning.Tests.csproj")))
					return candidate;
			}
			return null;
		}

		// --- Golden cases ---------------------------------------------------------------

		// What the export's clock says in the golden files.
		private static readonly DateTime FixedNow = new DateTime(2025, 1, 15, 10, 30, 0);

		private static string Read(string dir, string file) {
			string path = Path.Combine(dir, file);
			return File.Exists(path) ? File.ReadAllText(path) : null;
		}

		// The Markdown's line breaks are the platform's (see PlanExport), the golden file's
		// are those of the machine that recorded it: compare them as one kind.
		private static string Unified(string text) => text.Replace("\r\n", "\n");

		private static string FirstDifference(string want, string got) {
			string[] a = want.Split('\n'), b = got.Split('\n');
			for (int i = 0; i < Math.Min(a.Length, b.Length); i++) {
				if (a[i] != b[i])
					return $"line {i + 1}\n    golden: {Short(a[i])}\n    actual: {Short(b[i])}";
			}
			return $"golden has {a.Length} lines, the package gave {b.Length}";
		}

		private static string Short(string s) => s.Length <= 300 ? s : s.Substring(0, 300) + "...";

		private static void Compare(string caseName, string file, string want, string got) {
			if (want == null) {
				Check($"{caseName}/{file}", false, "golden file missing");
				return;
			}
			Check($"{caseName}/{file}", want == got, want == got ? null : FirstDifference(want, got));
		}

		// Lays one case from its input and compares everything it writes.
		private static void LayCase(string dir, string caseName) {
			CaseInput input = CaseInput.Parse(Read(dir, "input.txt"));
			FloorPlanner planner = CaseRun.Build(input, out string actions);
			Compare(caseName, "floor.txt", Read(dir, "floor.txt"), CaseRun.FloorText(planner));
			Compare(caseName, "report.txt", Read(dir, "report.txt"), CaseRun.ReportText(planner, input));
			string wantActions = Read(dir, "actions.txt");
			if (wantActions != null)
				Compare(caseName, "actions.txt", wantActions, actions);
			else
				Check($"{caseName}/actions", actions == "", "the case has no actions.txt but the package ran some");

			var options = new ExportOptions { Now = () => FixedNow };
			Vector2? position = input.PlanPosition;
			JObject plain = PlanExport.PlanData(planner, false, input.RoomName, position, input.WoodKeys, options);
			string markdown = PlanExport.ShoppingMarkdown(planner, plain, input.RoomName, options);
			Compare(caseName, "shopping.md", Unified(Read(dir, "shopping.md") ?? ""), Unified(markdown));
			JObject full = PlanExport.PlanData(planner, true, input.RoomName, position, input.WoodKeys, options);
			Compare(caseName, "layout.json", Read(dir, "layout.json"), JsonText.Layout(full));
		}

		private static void GoldenCases(string folder) {
			// Which runtime the golden files were recorded under (see RuntimeProbe).
			string recorded = Read(folder, "runtime.txt")?.Trim();
			string here = RuntimeProbe.SinCosFingerprint();
			Check("runtime's MathF.SinCos is the one the golden files were recorded with", recorded == here,
				$"golden {recorded}, this runtime ({System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription}) {here}: turned floors will differ in the last bits; run under the runtime Godot's host uses (.NET 9)");
			foreach (string dir in Directory.GetDirectories(folder).OrderBy(d => d, StringComparer.Ordinal)) {
				string name = Path.GetFileName(dir);
				try {
					LayCase(dir, name);
				} catch (Exception e) {
					Check(name, false, $"exception {e.GetType().Name}: {e.Message}");
				}
			}

			// The export must not depend on the machine's culture: lay a case once more
			// under German number formats and compare with the same golden files.
			CultureInfo before = CultureInfo.CurrentCulture;
			try {
				CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");
				string dir = Path.Combine(folder, "drawn_l_shape");
				if (Directory.Exists(dir))
					LayCase(dir, "drawn_l_shape[de-DE]");
			} finally {
				CultureInfo.CurrentCulture = before;
			}

			// Laying is deterministic: twice from one input gives the same floor.
			string once = Path.Combine(folder, "pattern_Hats");
			if (Directory.Exists(once)) {
				CaseInput input = CaseInput.Parse(Read(once, "input.txt"));
				string a = CaseRun.FloorText(CaseRun.Build(input, out _));
				string b = CaseRun.FloorText(CaseRun.Build(CaseInput.Parse(Read(once, "input.txt")), out _));
				Check("hats laid twice", a == b);
			}

			// A search gives the same result however it is sliced: all at once (Run), and a
			// place at a time (a program drawing frames between steps).
			string small = Path.Combine(folder, "search_herringbone");
			if (Directory.Exists(small)) {
				CaseInput input = CaseInput.Parse(Read(small, "input.txt"));
				input.Actions.Clear();
				FloorPlanner whole = CaseRun.Build(input, out _);
				PositionSearch all = PositionSearch.Start(whole, false);
				SearchResult wholeResult = all.Run();
				CaseInput again = CaseInput.Parse(Read(small, "input.txt"));
				again.Actions.Clear();
				FloorPlanner sliced = CaseRun.Build(again, out _);
				PositionSearch step = PositionSearch.Start(sliced, false);
				// Step asks "out of time?" before each place: no, then yes, so that every call
				// tries exactly one place.
				int calls = 0;
				bool askedOnce = false;
				while (!step.Step(() => askedOnce = !askedOnce))
					calls++;
				SearchResult slicedResult = step.Finish();
				Check("search sliced into single steps", calls > 100 && slicedResult.Best == wholeResult.Best &&
					slicedResult.ToScore.SmallCuts == wholeResult.ToScore.SmallCuts && slicedResult.ToScore.ToBuy == wholeResult.ToScore.ToBuy,
					$"steps {calls}, best {slicedResult.Best} vs {wholeResult.Best}");
			}
		}

		// --- Invariants over laid floors --------------------------------------------------

		private static void Properties() {
			foreach (PatternKind kind in Enum.GetValues(typeof(PatternKind))) {
				var plan = new RoomPlan { Pattern = kind, RoomWidth = 300, RoomDepth = 200, Padding = 10, WallGap = 0.0f };
				var planner = new FloorPlanner(plan);
				planner.Regenerate();
				FloorReport report = FloorReport.Of(plan, planner.Floor);
				// The tiles that are on the floor cover the room: their parts inside it add up
				// to the room's (lay) area, within what the cut pieces' float sums lose.
				float covered = 0.0f;
				foreach (LaidTile tile in planner.Floor.Tiles) {
					if (tile.Placement == Placement.Whole)
						covered += tile.Area;
					else if (tile.Placement == Placement.Cut)
						covered += tile.InsideArea;
				}
				float lay = Math.Abs(Tilings.PolygonMath.SignedArea(planner.Geometry.Lay));
				Check($"{kind}: tiles cover the room", Math.Abs(covered - lay) < lay * 0.001f, $"covered {covered}, room {lay}");
				Check($"{kind}: counts add up", report.ToBuy == report.Whole + report.Cut && report.Cut == planner.Floor.Tiles.Count(t => t.Placement == Placement.Cut)
					&& report.Whole == planner.Floor.Tiles.Count(t => t.Placement == Placement.Whole));
				Check($"{kind}: bought area covers laid area", report.BoughtArea >= report.LaidArea - 0.01f);
			}
		}

		// --- Small checks of the pieces -----------------------------------------------------

		private static bool Near(float a, float b, float eps = 0.001f) => Math.Abs(a - b) <= eps;

		private static float Area(Vector2[] polygon) => Math.Abs(Tilings.PolygonMath.SignedArea(polygon));

		private static Vector2[] Square(float x, float y, float size) => new[] {
			new Vector2(x, y), new Vector2(x + size, y), new Vector2(x + size, y + size), new Vector2(x, y + size),
		};

		private static void Units() {
			// Rect, with Godot's Rect2 edge cases.
			var r = new Rect(new Vector2(0, 0), new Vector2(10, 10));
			Check("Rect.Intersects overlapping", r.Intersects(new Rect(new Vector2(5, 5), new Vector2(10, 10))));
			Check("Rect.Intersects touching is not intersecting", !r.Intersects(new Rect(new Vector2(10, 0), new Vector2(5, 5))));
			Check("Rect.HasPoint near edge is in", r.HasPoint(new Vector2(0, 0)) && r.HasPoint(new Vector2(9.999f, 5)));
			Check("Rect.HasPoint far edge is out", !r.HasPoint(new Vector2(10, 5)) && !r.HasPoint(new Vector2(5, 10)));
			Check("Rect.Encloses is inclusive", r.Encloses(new Rect(new Vector2(0, 0), new Vector2(10, 10))) && !r.Encloses(new Rect(new Vector2(1, 1), new Vector2(10, 10))));
			Rect expanded = r.Expand(new Vector2(20, -5));
			Check("Rect.Expand", expanded.Position == new Vector2(0, -5) && expanded.End == new Vector2(20, 10));
			Rect grown = r.Grow(2);
			Check("Rect.Grow", grown.Position == new Vector2(-2, -2) && grown.Size == new Vector2(14, 14));
			Rect around = Rect.Around(new[] { new Vector2(3, 4), new Vector2(-1, 9), new Vector2(5, 0) });
			Check("Rect.Around", around.Position == new Vector2(-1, 0) && around.End == new Vector2(5, 9));

			// RoomOutline.
			Vector2[] square = Square(0, 0, 100);
			Check("Shrunk is the same array at distance 0", ReferenceEquals(RoomOutline.Shrunk(square, 0.0f), square));
			Check("Shrunk is the same array at a negative distance", ReferenceEquals(RoomOutline.Shrunk(square, -3.0f), square));
			Check("Grown is the same array at distance 0", ReferenceEquals(RoomOutline.Grown(square, 0.0f), square));
			Check("Shrunk 100 square by 10 is 80 square", Near(Area(RoomOutline.Shrunk(square, 10.0f)), 6400.0f));
			Check("Grown 100 square by 10 is 120 square", Near(Area(RoomOutline.Grown(square, 10.0f)), 14400.0f));
			Check("Shrunk handles the other winding", Near(Area(RoomOutline.Shrunk(square.Reverse().ToArray(), 10.0f)), 6400.0f));
			Check("Perimeter of a square", Near(RoomOutline.Perimeter(square), 400.0f));
			Check("IsProper: a square", RoomOutline.IsProper(square));
			Check("IsProper: a bow tie is not", !RoomOutline.IsProper(new[] { new Vector2(0, 0), new Vector2(100, 100), new Vector2(100, 0), new Vector2(0, 100) }));
			Check("IsProper: too small is not", !RoomOutline.IsProper(Square(0, 0, 5)));
			Check("FoldsBack", RoomOutline.FoldsBack(new Vector2(0, 0), new Vector2(10, 0), new Vector2(5, 0)) && !RoomOutline.FoldsBack(new Vector2(0, 0), new Vector2(10, 0), new Vector2(10, 10)));
			Check("SegmentsIntersect crossing", RoomOutline.SegmentsIntersect(new Vector2(0, 0), new Vector2(10, 10), new Vector2(0, 10), new Vector2(10, 0)));
			Check("SegmentsIntersect apart", !RoomOutline.SegmentsIntersect(new Vector2(0, 0), new Vector2(10, 0), new Vector2(0, 5), new Vector2(10, 5)));

			// Clip: a simple square case.
			List<Vector2[]> inter = Clip.Intersect(Square(0, 0, 10), Square(5, 5, 10));
			Check("Clip.Intersect of two overlapping squares", inter.Count == 1 && Near(Area(inter[0]), 25.0f) && inter[0].Length == 4);
			var box = Rect.Around(inter[0]);
			Check("Clip.Intersect piece lies at 5..10", box.Position == new Vector2(5, 5) && box.End == new Vector2(10, 10));
			Check("Clip.Intersect of squares far apart is empty", Clip.Intersect(Square(0, 0, 10), Square(20, 20, 10)).Count == 0);
			List<Vector2[]> offset = Clip.OffsetMiter(Square(0, 0, 10), 2.0f);
			Check("Clip.OffsetMiter of a square", offset.Count == 1 && Near(Area(offset[0]), 196.0f));

			// JsonText.Number: how Godot's Json.Stringify prints a float.
			(double, string)[] numbers = {
				(0.0, "0.0"), (-0.0, "0.0"), (1.0, "1.0"), (2.5, "2.5"), (-2.5, "-2.5"), (3.0, "3.0"), (0.1, "0.1"), (120.5, "120.5"),
				(12345.678, "12345.678"), (0.5, "0.5"), (100.0, "100.0"), (1e-7, "0.0000001"), (1.0 / 3.0, "0.333333333333333"),
				(555.0, "555.0"), (double.NaN, "null"), (double.PositiveInfinity, "1e99999"), (double.NegativeInfinity, "-1e99999"),
				(9.99999999999999999, "10.0"), (-0.001, "-0.001"),
			};
			foreach ((double value, string text) in numbers)
				Check($"JsonText.Number({value.ToString("R", CultureInfo.InvariantCulture)})", JsonText.Number(value) == text, JsonText.Number(value));
			Check("JsonText.Number ignores the culture", WithCulture("de-DE", () => JsonText.Number(2.5)) == "2.5");
			Check("JsonText.Quote escapes", JsonText.Quote("a\"b\\c\n\t") == "\"a\\\"b\\\\c\\n\\t\"" && JsonText.Quote("m²") == "\"m²\"");
			var json = new JObject { { "a", 1 }, { "b", new JArray { 1.5, "x", true } } };
			json["a"] = 2;
			json["c"] = 3.0;
			Check("JObject keeps order and sets in place", JsonText.Compact(json) == "{\"a\":2,\"b\":[1.5,\"x\",true],\"c\":3.0}", JsonText.Compact(json));
			bool threw = false;
			try { json.Add("a", 1); } catch (ArgumentException) { threw = true; }
			Check("JObject.Add refuses a duplicate key", threw);

			// TileColor.ToHtml: 6 lower-case hex digits, halves away from zero.
			Check("TileColor.ToHtml", new TileColor(1.0f, 0.5f, 0.0f).ToHtml() == "ff8000" && TileColor.Oak.ToHtml() == "d6ab70");

			// Vocabulary.
			foreach (PatternKind kind in Enum.GetValues(typeof(PatternKind))) {
				PatternInfo info = PatternCatalog.Of(kind);
				Check($"PatternCatalog {kind}", PatternCatalog.FromKey(info.Key, PatternKind.Hats) == kind && info.Rows.Length >= 1 && info.Ids.Length == info.Rows.Length);
			}
			Check("PatternCatalog.FromKey falls back", PatternCatalog.FromKey("nonsense", PatternKind.Hats) == PatternKind.Hats);

			// RoomPlan rules.
			var plan = new RoomPlan { Pattern = PatternKind.PenroseRhombs };
			plan.Slide(new Vector2(1.0e5f, 0));
			Check("RoomPlan.Slide stays within PlanLimits.MaxPatternOffset", Near(plan.PatternOffset.Length(), PlanLimits.MaxPatternOffset, 0.01f));
			RoomPlan copy = plan.Clone();
			copy.Tiles[0].Name = "Changed";
			copy.DrawnCorners = new[] { new Vector2(1, 1) };
			Check("RoomPlan.Clone is deep", plan.Tiles[0].Name != "Changed" && plan.DrawnCorners.Length == 0);
			var rect = new RoomPlan { RoomWidth = 200, RoomDepth = 100 };
			Check("RoomPlan.Anchor of a rectangle is its middle", rect.Anchor == new Vector2(100, 50) && rect.RoomCorners.Length == 4);
		}

		private static T WithCulture<T>(string name, Func<T> work) {
			CultureInfo before = CultureInfo.CurrentCulture;
			try {
				CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(name);
				return work();
			} finally {
				CultureInfo.CurrentCulture = before;
			}
		}
	}
}
