using System;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Text;
using RoomPlanning;

// RoomPlanning from a plain console program: describe a room and a floor pattern, lay the
// floor, read off what to buy, and write the export (JSON and a shopping list in
// Markdown). No Godot anywhere - the Room Planner app in examples/RoomPlannerApp is this
// same package with a user interface on top.
//
//   dotnet run --project examples/RoomPlanningConsole -- [output folder]   (default ./out)
public static class Program {
	public static int Main(string[] args) {
		string outputFolder = args.Length > 0 ? args[0] : "out";
		Directory.CreateDirectory(outputFolder);

		// An L-shaped room, 4 m by 3 m with a 1.8 m by 1.2 m corner cut away. Lengths are
		// centimetres, y runs down the page. The walls are given corner by corner.
		Vector2[] lRoom = {
			new Vector2(0, 0), new Vector2(400, 0), new Vector2(400, 180),
			new Vector2(220, 180), new Vector2(220, 300), new Vector2(0, 300),
		};

		// First plan: a Penrose rhombus floor (the default pattern), 20 cm edges.
		var penrose = new RoomPlan {
			Pattern = PatternKind.PenroseRhombs,
			Edge = 20.0f,
			RoomShape = RoomShape.Drawn,
			DrawnCorners = lRoom,
			DrawnAnchor = new Vector2(200, 150), // the point the pattern turns about
			Padding = 20.0f,                     // the ring of floor kept in view round the walls
			WallGap = 0.8f,                      // expansion gap: the floor stops 8 mm short of every wall
			Doorways = 90.0f,                    // one door: no skirting across it
		};
		Show("L room, Penrose rhombi", penrose, outputFolder, "l_room_penrose");

		// Second plan: herringbone planks, 7 cm by 42 cm, in the same room.
		var herringbone = new RoomPlan {
			Pattern = PatternKind.Herringbone,
			PlankWidth = 7.0f,
			PlankLength = 42.0f,
			RoomShape = RoomShape.Drawn,
			DrawnCorners = lRoom,
			DrawnAnchor = new Vector2(200, 150),
			Padding = 0.0f,
			WallGap = 0.8f,
			Doorways = 90.0f,
		};
		// What the two types of tile are made of, for the export (a plan only knows a
		// material's name and colour; photos of wood are the program's business).
		herringbone.Tiles[0] = new TileMaterial("Oak", TileColor.Oak);
		Show("L room, herringbone", herringbone, outputFolder, "l_room_herringbone");

		Console.WriteLine($"Written to {Path.GetFullPath(outputFolder)}");
		return 0;
	}

	// Lays one plan, looks for a good place for the pattern, prints what it takes and
	// writes the export files `<name>.json` and `<name>.md`.
	private static void Show(string title, RoomPlan plan, string outputFolder, string name) {
		// A FloorPlanner lays a plan: Regenerate makes the pattern for the room and lays
		// it out, tile by tile, cutting those that stick out over the walls.
		var planner = new FloorPlanner(plan);
		planner.Regenerate();

		// The pattern can lie anywhere under the room. The search slides it about and keeps
		// the place with the fewest small awkward cuts (then the fewest tiles to buy).
		SearchResult search = PositionSearch.Start(planner, countRules: false)?.Run();

		FloorReport report = FloorReport.Of(plan, planner.Floor);
		Skirting skirting = Skirting.Of(plan);

		Console.WriteLine($"== {title}");
		Console.WriteLine(FormattableString.Invariant($"   room {planner.Geometry.RoomArea / 10000.0f:0.00} m2, walls {planner.Geometry.Perimeter / 100.0f:0.0} m"));
		if (search != null)
			Console.WriteLine($"   pattern position: {(search.Moved ? "moved" : "kept")}, small cuts {search.FromScore.SmallCuts} -> {search.ToScore.SmallCuts}");
		for (int type = 0; type < plan.TypeCount; type++) {
			TypeTotals totals = report.Totals[type];
			Console.WriteLine(FormattableString.Invariant($"   {plan.Info.Names[type],-16} whole {totals.Whole,4}  cut {totals.Cut,4}  to buy {totals.ToBuy,4}  ({plan.TypeArea(type):0.0} cm2 each)"));
		}
		// Every cut tile is one to buy whole, so what is bought exceeds what is laid.
		float waste = report.BoughtArea - report.LaidArea;
		Console.WriteLine(FormattableString.Invariant($"   laid {report.LaidArea / 10000.0f:0.00} m2, bought {report.BoughtArea / 10000.0f:0.00} m2, offcuts {waste / 10000.0f:0.00} m2 ({100.0f * waste / report.BoughtArea:0.0}%)"));
		Console.WriteLine($"   small cuts {report.SmallCuts}, skirting {skirting.Boards} boards of {plan.BoardLength:0} cm");

		// The export. The clock is the program's to give: here, now.
		var options = new ExportOptions { Now = () => DateTime.Now };
		string[] woodKeys = { "", "" }; // no wood photos in a console
		JObject plain = PlanExport.PlanData(planner, withLayout: false, name, planPosition: null, woodKeys, options);
		string markdown = PlanExport.ShoppingMarkdown(planner, plain, name, options);
		JObject full = PlanExport.PlanData(planner, withLayout: true, name, planPosition: null, woodKeys, options);
		var utf8 = new UTF8Encoding(false); // no byte order mark, as the app writes them
		File.WriteAllText(Path.Combine(outputFolder, name + ".json"), JsonText.Layout(full), utf8);
		File.WriteAllText(Path.Combine(outputFolder, name + ".md"), markdown, utf8);
	}
}
