using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Tilings;
using Tilings.Penrose;
using Vector2 = System.Numerics.Vector2;

namespace RoomPlanning.Tests {
	// One golden case: the plan a program fills in, what is done to it, and the text of
	// what comes out. This file has no test framework and no Godot in it on purpose: the
	// test project uses it, and so does the (sandbox) Godot harness that recorded the
	// golden files from the Room Planner app - so both sides write and read the very same
	// text, and a difference can only come from the planner's numbers.
	//
	// The input is a plain "Key=value" file (floats in round-trip form, so they come
	// back exactly); the outputs are compared as text, every float with its bit pattern.
	public sealed class CaseInput {
		public RoomPlan Plan = new RoomPlan();
		public string[] WoodKeys = { "", "" };
		public string RoomName = "Golden";
		public Vector2? PlanPosition;
		// "turn:<tile id>", "rotate:<tile id>", "undo", "pass:flipTiles", "pass:flipStars",
		// "pass:rotateCircles", "search", "search:rules" - done in this order.
		public List<string> Actions = new List<string>();

		private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

		public static string Float(float f) => f.ToString("R", Inv);
		private static string Point(Vector2 p) => Float(p.X) + "," + Float(p.Y);
		private static Vector2 ParsePoint(string text) {
			string[] parts = text.Split(',');
			return new Vector2(float.Parse(parts[0], Inv), float.Parse(parts[1], Inv));
		}
		private static string Color(TileColor c) => $"{Float(c.R)},{Float(c.G)},{Float(c.B)},{Float(c.A)}";

		public string ToText() {
			RoomPlan p = Plan;
			var s = new StringBuilder();
			void Line(string key, string value) => s.Append(key).Append('=').Append(value).Append('\n');
			Line("RoomName", RoomName);
			Line("PlanPosition", PlanPosition is Vector2 position ? Point(position) : "");
			Line("WoodKeys", string.Join(",", WoodKeys));
			Line("Pattern", p.Pattern.ToString());
			Line("Edge", Float(p.Edge));
			Line("KiteSide", Float(p.KiteSide));
			Line("SquareEdge", Float(p.SquareEdge));
			Line("HatSide", Float(p.HatSide));
			Line("PlankWidth", Float(p.PlankWidth));
			Line("PlankLength", Float(p.PlankLength));
			Line("HerringboneCourses", p.HerringboneCourses.ToString(Inv));
			Line("ChevronAngle", Float(p.ChevronAngle));
			Line("Stagger", p.Stagger.ToString());
			Line("BasketWidth", Float(p.BasketWidth));
			Line("BasketPlanks", p.BasketPlanks.ToString(Inv));
			Line("RoomShape", p.RoomShape.ToString());
			Line("RoomWidth", Float(p.RoomWidth));
			Line("RoomDepth", Float(p.RoomDepth));
			Line("DrawnCorners", string.Join(";", p.DrawnCorners.Select(Point)));
			Line("DrawnAnchor", Point(p.DrawnAnchor));
			Line("Padding", Float(p.Padding));
			Line("WallGap", Float(p.WallGap));
			Line("Doorways", Float(p.Doorways));
			Line("BoardLength", Float(p.BoardLength));
			Line("RotationDegrees", Float(p.RotationDegrees));
			Line("PatternOffset", Point(p.PatternOffset));
			for (int i = 0; i < p.Tiles.Length; i++)
				Line("Tile" + i, p.Tiles[i].Name + "|" + Color(p.Tiles[i].Color));
			foreach (string action in Actions)
				Line("Action", action);
			return s.ToString();
		}

		public static CaseInput Parse(string text) {
			var c = new CaseInput();
			RoomPlan p = c.Plan;
			var tiles = new List<TileMaterial>();
			foreach (string raw in text.Split('\n')) {
				string line = raw.TrimEnd('\r');
				if (line.Length == 0)
					continue;
				int eq = line.IndexOf('=');
				string key = line.Substring(0, eq), v = line.Substring(eq + 1);
				float F() => float.Parse(v, Inv);
				switch (key) {
					case "RoomName": c.RoomName = v; break;
					case "PlanPosition": c.PlanPosition = v.Length == 0 ? null : ParsePoint(v); break;
					case "WoodKeys": c.WoodKeys = v.Split(','); break;
					case "Pattern": p.Pattern = Enum.Parse<PatternKind>(v); break;
					case "Edge": p.Edge = F(); break;
					case "KiteSide": p.KiteSide = F(); break;
					case "SquareEdge": p.SquareEdge = F(); break;
					case "HatSide": p.HatSide = F(); break;
					case "PlankWidth": p.PlankWidth = F(); break;
					case "PlankLength": p.PlankLength = F(); break;
					case "HerringboneCourses": p.HerringboneCourses = int.Parse(v, Inv); break;
					case "ChevronAngle": p.ChevronAngle = F(); break;
					case "Stagger": p.Stagger = Enum.Parse<Stagger>(v); break;
					case "BasketWidth": p.BasketWidth = F(); break;
					case "BasketPlanks": p.BasketPlanks = int.Parse(v, Inv); break;
					case "RoomShape": p.RoomShape = Enum.Parse<RoomShape>(v); break;
					case "RoomWidth": p.RoomWidth = F(); break;
					case "RoomDepth": p.RoomDepth = F(); break;
					case "DrawnCorners": p.DrawnCorners = v.Length == 0 ? new Vector2[0] : v.Split(';').Select(ParsePoint).ToArray(); break;
					case "DrawnAnchor": p.DrawnAnchor = ParsePoint(v); break;
					case "Padding": p.Padding = F(); break;
					case "WallGap": p.WallGap = F(); break;
					case "Doorways": p.Doorways = F(); break;
					case "BoardLength": p.BoardLength = F(); break;
					case "RotationDegrees": p.RotationDegrees = F(); break;
					case "PatternOffset": p.PatternOffset = ParsePoint(v); break;
					case "Action": c.Actions.Add(v); break;
					default:
						if (key.StartsWith("Tile")) {
							string[] bar = v.Split('|'), rgba = bar[1].Split(',');
							tiles.Add(new TileMaterial(bar[0], new TileColor(float.Parse(rgba[0], Inv), float.Parse(rgba[1], Inv), float.Parse(rgba[2], Inv), float.Parse(rgba[3], Inv))));
						} else
							throw new FormatException("unknown key " + key);
						break;
				}
			}
			p.Tiles = tiles.ToArray();
			return c;
		}
	}

	// Laying a case and writing down what came out, in text.
	public static class CaseRun {
		private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

		private static string Bits(float f) => BitConverter.SingleToInt32Bits(f).ToString("X8", Inv);
		// The number to read, then its exact bits.
		public static string F(float f) => f.ToString("R", Inv) + "#" + Bits(f);
		private static string Pt(Vector2 p) => "(" + F(p.X) + "," + F(p.Y) + ")";
		private static string Pts(IEnumerable<Vector2> points) => "[" + string.Join(" ", points.Select(Pt)) + "]";

		// A planner for the case: its plan laid, the case's hand fixes and position search
		// done. `actionsText` says what each action did ("" if there were none).
		public static FloorPlanner Build(CaseInput input, out string actionsText) {
			var planner = new FloorPlanner(input.Plan);
			planner.Regenerate();
			actionsText = "";
			foreach (string action in input.Actions)
				actionsText += Do(planner, action);
			return planner;
		}

		// One action on a laid planner, and what it did as a line of text.
		public static string Do(FloorPlanner planner, string action) {
			float edge = planner.Plan.Edge;
			if (action.StartsWith("turn:"))
				return $"{action} -> {planner.TurnTile(int.Parse(action.Substring(5), Inv))}\n";
			if (action.StartsWith("rotate:"))
				return $"{action} -> {planner.RotateCircle(int.Parse(action.Substring(7), Inv))}\n";
			switch (action) {
				case "undo":
					return $"{action} -> {planner.UndoLastFix()}\n";
				case "pass:flipTiles":
					return $"{action} -> {planner.RunPass(breakers => PenroseTiling.TryFlipAllSingleTiles(planner.Board.Tiles, edge, breakers))}\n";
				case "pass:flipStars":
					return $"{action} -> {planner.RunPass(breakers => PenroseTiling.TryFlipAllStarsInsideOut(planner.Board.Tiles, planner.Board.Vertices, edge, breakers))}\n";
				case "pass:rotateCircles":
					return $"{action} -> {planner.RunPass(breakers => PenroseTiling.TryFlipAllCircleTriplets(planner.Board.Tiles, planner.Board.Vertices, edge, breakers))}\n";
				case "search":
				case "search:rules": {
					bool rules = action == "search:rules";
					PositionSearch search = PositionSearch.Start(planner, rules);
					if (search == null)
						return "search: nothing to search\n";
					int total = search.Total;
					SearchResult r = search.Run();
					return $"search {action} places={total} moved={r.Moved} from={Pt(r.From)} best={Pt(r.Best)}\n" +
						$"  fromScore={Score(r.FromScore)}\n  toScore={Score(r.ToScore)}\n";
				}
				default:
					throw new ArgumentException("unknown action " + action);
			}
		}

		private static string Score(PositionScore s) => $"smallCuts={s.SmallCuts} ruleBreakers={s.RuleBreakers} toBuy={s.ToBuy} thinnest={F(s.Thinnest)}";

		// The room's outlines and every laid tile: its corners, its pieces inside the room, its areas.
		public static string FloorText(FloorPlanner planner) {
			var s = new StringBuilder();
			RoomGeometry g = planner.Geometry;
			s.Append($"areas room={F(g.RoomArea)} lay={F(g.LayArea)} padded={F(g.PaddedArea)} perimeter={F(g.Perimeter)}\n");
			s.Append("room " + Pts(g.Room) + "\n");
			s.Append("lay " + Pts(g.Lay) + "\n");
			s.Append("padded " + Pts(g.Padded) + "\n");
			s.Append($"bounds {Pt(g.Bounds.Position)} {Pt(g.Bounds.Size)}\n");
			s.Append($"board tiles={planner.Board.Tiles.Count} vertices={planner.Board.Vertices.Count} tooMany={planner.Board.TooManyTiles} ruleBreakers=[{string.Join(",", planner.Board.RuleBreakers.OrderBy(id => id))}]\n");
			s.Append($"floor tiles={planner.Floor.Tiles.Count} fixes={planner.Plan.Fixes.Count} offset={Pt(planner.Plan.PatternOffset)}\n");
			foreach (LaidTile t in planner.Floor.Tiles) {
				s.Append($"{t.BoardId} type={t.Type} {t.Placement} corners={Pts(t.Corners)} inside=[{string.Join(" ", t.InsideParts.Select(part => Pts(part)))}] area={F(t.Area)} insideArea={F(t.InsideArea)} center={Pt(t.PatternCenter)}\n");
			}
			return s.ToString();
		}

		// The numbers a shopping list is made from, apart from the export itself.
		public static string ReportText(FloorPlanner planner, CaseInput input) {
			var s = new StringBuilder();
			RoomPlan plan = planner.Plan;
			FloorReport r = FloorReport.Of(plan, planner.Floor);
			s.Append($"report whole={r.Whole} cut={r.Cut} toBuy={r.ToBuy} smallCuts={r.SmallCuts} laid={F(r.LaidArea)} bought={F(r.BoughtArea)}\n");
			for (int i = 0; i < r.Totals.Length; i++)
				s.Append($"  type {i}: whole={r.Totals[i].Whole} cut={r.Totals[i].Cut} small={r.Totals[i].SmallCuts} laid={F(r.Totals[i].LaidArea)} toBuy={r.Totals[i].ToBuy} area={F(plan.TypeArea(i))}\n");
			Skirting k = Skirting.Of(plan);
			s.Append($"skirting walls={F(k.Walls)} length={F(k.Length)} boards={k.Boards} inside={k.InsideCorners} outside={k.OutsideCorners}\n");
			RoomSummary m = RoomSummary.Of(planner, input.WoodKeys, Inv);
			s.Append($"summary {m.Pattern} floor={F(m.FloorArea)} tooMany={m.TooManyTiles} smallCuts={m.SmallCuts} skirting={F(m.SkirtingLength)} boards={m.Boards} boardLength={F(m.BoardLength)}\n");
			foreach (TileLine t in m.Tiles)
				s.Append($"  line {t.Key} id={t.TypeId} tile={t.Tile} shape={t.Shape} size={t.Size} sizeText={t.SizeText} material={t.Material} species={t.Species} color={t.Color.ToHtml()} each={F(t.AreaEach)} toBuy={t.ToBuy}\n");
			var rooms = new List<(string, RoomSummary)> { (input.RoomName, m), ("Second", m) };
			foreach (var line in ShoppingList.Of(rooms))
				s.Append($"  shop {line.Pattern} {(line.Tile == null ? "skirting" : line.Tile.Key)} buy={line.ToBuy} length={F(line.Length)} rooms={string.Join("/", line.Rooms)}\n");
			foreach (var (label, count) in ShoppingList.Together(new[] { m, m }, Inv))
				s.Append($"  together {label} x{count}\n");
			for (int type = 0; type < plan.TypeCount; type++) {
				TileGeometry geometry = TileGeometry.Of(planner.Board, type);
				if (geometry != null)
					s.Append($"  geometry {type} sides=[{string.Join(" ", geometry.Sides.Select(F))}] angles=[{string.Join(" ", geometry.Angles.Select(F))}]\n");
			}
			s.Append("score " + Score(PositionSearch.ScoreFloor(planner, false)) + "\n");
			s.Append("score(rules) " + Score(PositionSearch.ScoreFloor(planner, true)) + "\n");
			return s.ToString();
		}
	}
}
