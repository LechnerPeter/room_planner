using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Text;
using Tilings;

namespace RoomPlanning {
	// What an export says about where it comes from, and when.
	public sealed class ExportOptions {
		// The program the plan is from, as the export's text names it. The text is handed
		// to AIs and people as it is, so it is worth keeping the same from one version to
		// the next.
		public string AppName = "Squidy Defence";

		// The clock the export's time stamps are read from.
		public Func<DateTime> Now = () => DateTime.Now;
	}

	// A plan and what it takes, as the export has them: the data (see JsonText.Layout
	// for writing it) and the shopping data as Markdown - a short explanation, tables,
	// the assumptions behind the counts, and the same data again as JSON. Written to be
	// read by people and handed to an AI alike: every number says its unit, and numbers
	// always use a decimal point. A program saves the texts where it likes.
	public static class PlanExport {
		// Adding zero turns a rounded -0 into 0.
		internal static double Round(float value, int digits) => Math.Round(value, digits) + 0.0;

		private static string Text(FormattableString text) => FormattableString.Invariant(text);

		private static string Stamp(ExportOptions options) => options.Now().ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);

		// What the export calls each wall: a rectangle's by where it is as drawn, a drawn
		// room's by number, going round from its first corner.
		public static string WallName(RoomPlan plan, int wall) => plan.IsDrawn ? $"wall {wall + 1}" : new[] { "top", "right", "bottom", "left" }[wall];

		// How a straight lay's joints are staggered, in a sentence.
		public static string JointsText(RoomPlan plan) => plan.Stagger == Stagger.Wild
			? "each row's joints on from the last's by anything from a quarter to three quarters of a plank, at random"
			: $"each row's joints {PatternCatalog.StaggerNames[(int)plan.Stagger].ToLowerInvariant()} on from the last's";

		// A point, as a list of its two numbers.
		private static JArray PointData(Vector2 p, int digits) =>
			new JArray { Round(p.X, digits), Round(p.Y, digits) };

		private static JArray PointsData(Vector2[] points, int digits) =>
			new JArray(points.Select(p => (JsonNode)PointData(p, digits)));

		private static JArray PolygonsData(Vector2[][] polygons) =>
			new JArray(polygons.Select(polygon => (JsonNode)PointsData(polygon, 1)));

		public static string[] Assumptions(RoomPlan plan) {
			string joints = JointsText(plan);
			var assumptions = new List<string> {
				"Every tile that has to be cut is counted as one whole tile to buy; off-cuts are not reused anywhere else.",
				"No spare tiles and no allowance for breakage or cutting mistakes are included.",
				plan.WallGap > 0.0f
					? FormattableString.Invariant($"The floor stops {plan.WallGap:0.0#} cm short of every wall - an expansion gap, hidden under the skirting - and tiles are cut along that line; no joint width between tiles is modeled.")
					: "Tiles are cut exactly at the wall lines: no expansion gap or joint width between tiles is modeled.",
				FormattableString.Invariant($"A small cut keeps less than {PlanLimits.SmallCutShare * 100.0f:0}% of its tile - fiddly to cut and easy to break."),
			};
			assumptions.AddRange(plan.Pattern switch {
				PatternKind.KitesAndDarts => new[] { "Across a large floor kites outnumber darts by the golden ratio (about 1.618 : 1); one room deviates a little from it." },
				PatternKind.AmmannBeenker => new[] { "Across a large floor there are about 0.707 squares to each rhombus (1 : √2), the two covering equal areas; one room deviates a little from it." },
				PatternKind.Hats => new[] {
					"Across a large floor about one hat in eight is mirrored (hats to mirrored hats about 6.854 : 1); one room deviates from it.",
					"A mirrored hat is a hat turned over. Tiles with a distinct top face, such as wood, can't be turned over, so mirrored hats have to be cut as mirror images - a tile shape of their own.",
				},
				PatternKind.Herringbone => new[] {
					"A and B planks are the same size, laid at right angles to each other. In tongue-and-groove herringbone parquet they are the left- and right-handed planks sold as A and B; plain planks or tiles serve as both. There are as many of each, give or take a few along the walls."
						+ (plan.HerringboneCourses > 1 ? Text($" They are laid {plan.HerringboneCourses} side by side ({(plan.HerringboneCourses == 2 ? "double" : "triple")} herringbone).") : ""),
				},
				PatternKind.Chevron => new[] {
					FormattableString.Invariant($"Chevron planks are parallelograms, their ends cut at {plan.ChevronAngle:0}° to their long sides, so the chevrons' points are {2.0f * plan.ChevronAngle:0}°. The B planks are the A planks' mirror image: chevron parquet is sold as A and B planks, ready cut; plain planks would need their ends cut at {plan.ChevronAngle:0}°, for B planks the other way."),
					"There are as many A planks as B planks, give or take a few along the walls.",
				},
				PatternKind.Straight => new[] {
					$"All the planks are the same, laid end to end in rows, {joints}.",
					"In a straight lay the off-cut from the end of one row usually starts another, so fewer planks are needed than counted here: flooring for a straight lay is usually reckoned as the floor area plus 5-10% for cutting.",
				},
				PatternKind.BasketWeave => new[] { Text($"A and B planks are the same size, {plan.BasketPlanks} of them side by side to a square, the squares running one way and the other in turn. There are as many of each, give or take a few along the walls.") },
				PatternKind.Ladder => new[] { "Rails and rungs are the same planks: the rails end to end in rows, each row's joints half a plank on from the last's, with the rungs side by side across between them - a row of rungs as deep as a plank is long." },
				PatternKind.Windmill => new[] { plan.HasNoInserts
					? "The planks are square, so there are no inserts: four planks make each square of the grid."
					: "Four planks lie round each square insert - a tile of its own, as long on each side as a plank's length less its width - making squares as long on each side as a plank's length plus its width, laid in a grid." },
				_ => new[] { "Across a large Penrose floor thick and thin tiles occur in the golden ratio (about 1.618 : 1); one room deviates a little from it." },
			});
			return assumptions.ToArray();
		}

		// The room's plan and what it takes, as the export has them - where it is on the
		// plan too, for the export of all rooms. The planner's floor must be laid out
		// (Regenerate). `woodKeys` name each tile type's wood, if the program has woods.
		public static JObject PlanData(FloorPlanner planner, bool withLayout, string roomName, Vector2? planPosition = null, string[] woodKeys = null, ExportOptions options = null) {
			options ??= new ExportOptions();
			RoomPlan plan = planner.Plan;
			FloorReport report = FloorReport.Of(plan, planner.Floor);
			TypeTotals[] totals = report.Totals;
			float bought = report.BoughtArea;
			float laid = totals.Sum(t => t.LaidArea);
			string room = plan.IsDrawn ? Text($"a room of {plan.RoomCorners.Length} straight walls") : "a rectangular room";
			var data = new JObject {
				{ "about", $"A floor plan of the room \"{roomName}\" from the Room Planner in {options.AppName}: {room}, tiled with {plan.Info.Described}. For a shopping list use tile_types (what each tile is, and how many to buy), totals, and skirting (the boards along the walls); cut_pieces lists every tile that has to be cut to fit along the walls." },
				{ "room_name", roomName },
			};
			if (planPosition is Vector2 position)
				data["plan_position_cm"] = PointData(position, 1);
			data["exported_at"] = Stamp(options);
			data["units"] = new JObject {
				{ "length", "cm" },
				{ "area", "m² for keys ending in _m2, cm² for keys ending in _cm2" },
				{ "angle", "degrees" },
				{ "coordinates", plan.IsDrawn
					? "cm in the planner's frame, x to the right and y down as drawn - the frame room.corners_cm gives the walls in"
					: "cm from the room's top-left corner as drawn in the planner: x along the width, y along the depth" },
			};
			data["room"] = RoomData(planner);
			data["layout"] = LayoutData(plan);
			data["tile_types"] = new JArray(Enumerable.Range(0, totals.Length).Select(type => (JsonNode)TypeData(planner, woodKeys, type, totals[type])));
			data["totals"] = new JObject {
				{ "whole_tiles", totals.Sum(t => t.Whole) },
				{ "tiles_to_cut", totals.Sum(t => t.Cut) },
				{ "tiles_to_buy", totals.Sum(t => t.ToBuy) },
				{ "small_cuts", totals.Sum(t => t.SmallCuts) },
				{ "floor_area_covered_m2", Round(laid / 10000.0f, 3) },
				{ "tile_area_bought_m2", Round(bought / 10000.0f, 3) },
				{ "offcut_waste_m2", Round((bought - laid) / 10000.0f, 3) },
				{ "offcut_waste_share", Round((bought - laid) / bought, 3) },
			};
			data["skirting"] = SkirtingData(plan);
			if (plan.Pattern == PatternKind.PenroseRhombs) {
				data["matching_rules"] = new JObject {
					{ "tiles_breaking_rules_on_floor", planner.Floor.Tiles.Count(tile => tile.Placement != Placement.Outside && planner.Board.RuleBreakers.Contains(tile.BoardId)) },
					{ "hand_fixes", plan.Fixes.Count },
					{ "note", "Only matters if the matching rules' decorative arcs are reproduced on the tiles (as inlays, say); plain tiles don't show them." },
				};
			}
			data["assumptions"] = JArray.Of(Assumptions(plan));
			data["cut_pieces"] = CutPiecesData(planner);
			if (withLayout)
				data["floor_tiles"] = FloorTilesData(planner);
			return data;
		}

		private static JObject RoomData(FloorPlanner planner) {
			RoomPlan plan = planner.Plan;
			Vector2[] corners = plan.RoomCorners;
			var walls = new JArray();
			for (int i = 0; i < corners.Length; i++) {
				Vector2 from = corners[i], to = corners[(i + 1) % corners.Length];
				walls.Add(new JObject {
					{ "wall", WallName(plan, i) },
					{ "from_cm", PointData(from, 1) },
					{ "to_cm", PointData(to, 1) },
					{ "length_cm", Round(from.DistanceTo(to), 1) },
				});
			}
			Rect bounds = RoomOutline.BoundsOf(corners);
			var room = new JObject {
				{ "shape", plan.IsDrawn ? "polygon" : "rectangle" },
				{ "width_cm", Round(bounds.Size.X, 1) },
				{ "depth_cm", Round(bounds.Size.Y, 1) },
				{ "floor_area_m2", Round(TilingMath.Abs(PolygonMath.SignedArea(corners)) / 10000.0f, 3) },
				{ "perimeter_cm", Round(RoomOutline.Perimeter(corners), 1) },
				{ "expansion_gap_cm", Round(plan.WallGap, 2) },
				{ "laid_floor_area_m2", Round(planner.Geometry.LayArea / 10000.0f, 3) },
				{ "corners_cm", PointsData(corners, 1) },
				{ "walls", walls },
			};
			if (plan.IsDrawn)
				room["note"] = "An outline of straight walls drawn in the planner, its corners going round in order; width_cm and depth_cm are the size of the box around it.";
			room["expansion_gap_note"] = "The floor stops expansion_gap_cm short of every wall (0: it reaches the walls); laid_floor_area_m2 is the area inside that line, which the tiles cover.";
			return room;
		}

		private static JObject SkirtingData(RoomPlan plan) {
			Skirting skirting = Skirting.Of(plan);
			return new JObject {
				{ "wall_length_cm", Round(skirting.Walls, 1) },
				{ "doorways_cm", Round(TilingMath.Min(plan.Doorways, skirting.Walls), 1) },
				{ "skirting_length_cm", Round(skirting.Length, 1) },
				{ "board_length_cm", Round(plan.BoardLength, 1) },
				{ "cutting_allowance_share", Round(PlanLimits.SkirtingAllowance, 2) },
				{ "boards_to_buy", skirting.Boards },
				{ "inside_corners", skirting.InsideCorners },
				{ "outside_corners", skirting.OutsideCorners },
				{ "note", "Skirting runs along every wall except across the doorways (doorways_cm: the door openings' widths, added up). boards_to_buy is skirting_length_cm plus cutting_allowance_share for the cuts, in boards of board_length_cm, rounded up. Inside corners are ordinary room corners; outside corners jut into the room. Each corner takes a mitre cut, or a corner piece in clip-on systems." },
			};
		}

		private static JObject LayoutData(RoomPlan plan) {
			var layout = new JObject {
				{ "pattern", plan.Pattern == PatternKind.PenroseRhombs ? "true Penrose rhombus tiling (P3), every tile edge to edge" : plan.Info.Described },
				{ "pattern_id", plan.Info.Key },
			};
			switch (plan.Pattern) {
				case PatternKind.KitesAndDarts:
					layout["kite_long_side_cm"] = Round(plan.KiteSide, 2);
					layout["kite_short_side_cm"] = Round(plan.KiteSide / RoomPlan.Phi, 2);
					break;
				case PatternKind.AmmannBeenker:
					layout["tile_edge_cm"] = Round(plan.SquareEdge, 2);
					break;
				case PatternKind.Hats:
					layout["hat_short_side_cm"] = Round(plan.HatSide, 2);
					layout["hat_long_side_cm"] = Round(plan.HatSide * TilingMath.Sqrt(3.0f), 2);
					break;
				case PatternKind.Herringbone:
					layout["plank_width_cm"] = Round(plan.PlankShort, 2);
					layout["plank_length_cm"] = Round(plan.PlankLong, 2);
					layout["planks_side_by_side"] = plan.HerringboneCourses;
					break;
				case PatternKind.Chevron:
					layout["plank_width_cm"] = Round(plan.PlankShort, 2);
					layout["plank_long_side_cm"] = Round(plan.PlankLong, 2);
					layout["plank_end_cm"] = Round(plan.ChevronEnd, 2);
					layout["end_cut_angle_deg"] = Round(plan.ChevronAngle, 1);
					layout["point_angle_deg"] = Round(2.0f * plan.ChevronAngle, 1);
					break;
				case PatternKind.Straight:
					layout["plank_width_cm"] = Round(plan.PlankShort, 2);
					layout["plank_length_cm"] = Round(plan.PlankLong, 2);
					layout["joint_stagger"] = PatternCatalog.StaggerKeys[(int)plan.Stagger];
					layout["joint_stagger_note"] = $"Rows run along the pattern's x axis, {JointsText(plan)}.";
					break;
				case PatternKind.BasketWeave:
					layout["plank_width_cm"] = Round(plan.BasketWidth, 2);
					layout["plank_length_cm"] = Round(plan.BasketLength, 2);
					layout["planks_per_square"] = plan.BasketPlanks;
					layout["square_side_cm"] = Round(plan.BasketLength, 2);
					break;
				case PatternKind.Ladder:
					layout["plank_width_cm"] = Round(plan.PlankShort, 2);
					layout["plank_length_cm"] = Round(plan.PlankLong, 2);
					break;
				case PatternKind.Windmill:
					layout["plank_width_cm"] = Round(plan.PlankShort, 2);
					layout["plank_length_cm"] = Round(plan.PlankLong, 2);
					layout["insert_side_cm"] = Round(plan.InsertSide, 2);
					break;
				default:
					layout["tile_edge_cm"] = Round(plan.Edge, 2);
					break;
			}
			layout["pattern_rotation_deg"] = Round(plan.RotationDegrees, 1);
			layout["pattern_offset_cm"] = new JArray { Round(plan.PatternOffset.X, 2), Round(plan.PatternOffset.Y, 2) };
			return layout;
		}

		private static JObject TypeData(FloorPlanner planner, string[] woodKeys, int type, TypeTotals totals) {
			RoomPlan plan = planner.Plan;
			float area = plan.TypeArea(type);
			var data = new JObject {
				{ "id", plan.Info.Ids[type] },
				{ "name", plan.Info.Names[type] },
				{ "material", plan.Tiles[type].Name },
				{ "wood_species", RoomSummary.WoodKey(woodKeys, type) },
				{ "color_hex", "#" + plan.Tiles[type].Color.ToHtml().ToUpperInvariant() },
				{ "shape", plan.Info.Shapes[type] },
			};
			if (plan.Pattern == PatternKind.PenroseRhombs) {
				float acute = type == 1 ? 36.0f : 72.0f;
				data["edge_cm"] = Round(plan.Edge, 2);
				data["angles_deg"] = new JArray { (int)acute, (int)(180.0f - acute) };
				data["height_cm"] = Round(plan.Edge * TilingMath.Sin(TilingMath.DegToRad(acute)), 2);
				data["long_diagonal_cm"] = Round(2.0f * plan.Edge * TilingMath.Cos(TilingMath.DegToRad(acute / 2.0f)), 2);
				data["short_diagonal_cm"] = Round(2.0f * plan.Edge * TilingMath.Sin(TilingMath.DegToRad(acute / 2.0f)), 2);
			}
			else {
				switch (plan.Pattern) {
					case PatternKind.Herringbone or PatternKind.Straight or PatternKind.Ladder:
					case PatternKind.Windmill when type == 0:
						data["width_cm"] = Round(plan.PlankShort, 2);
						data["length_cm"] = Round(plan.PlankLong, 2);
						break;
					case PatternKind.Windmill:
						data["width_cm"] = data["length_cm"] = Round(plan.InsertSide, 2);
						break;
					case PatternKind.BasketWeave:
						data["width_cm"] = Round(plan.BasketWidth, 2);
						data["length_cm"] = Round(plan.BasketLength, 2);
						break;
					case PatternKind.Chevron:
						data["width_cm"] = Round(plan.PlankShort, 2);
						data["long_side_cm"] = Round(plan.PlankLong, 2);
						data["end_cm"] = Round(plan.ChevronEnd, 2);
						data["end_cut_angle_deg"] = Round(plan.ChevronAngle, 1);
						data["width_note"] = "width_cm is measured square across the long sides; the ends are cut at end_cut_angle_deg to the long sides.";
						break;
				}
				TileGeometry geometry = TileGeometry.Of(planner.Board, type);
				if (geometry != null) {
					data["sides_cm"] = new JArray(geometry.Sides.Select(side => (JsonNode)Round(side, 2)));
					data["corner_angles_deg"] = new JArray(geometry.Angles.Select(angle => (JsonNode)Round(angle, 1)));
					data["outline_cm"] = PointsData(geometry.Outline, 2);
					data["outline_note"] = "One tile's corners going round, as cut: sides_cm[i] runs from corner i to the next, corner_angles_deg[i] is the angle inside corner i.";
				}
			}
			data["area_cm2"] = Round(area, 1);
			data["whole_tiles"] = totals.Whole;
			data["tiles_to_cut"] = totals.Cut;
			data["tiles_to_buy"] = totals.ToBuy;
			data["small_cuts"] = totals.SmallCuts;
			data["floor_area_covered_m2"] = Round(totals.LaidArea / 10000.0f, 3);
			data["tile_area_bought_m2"] = Round(totals.ToBuy * area / 10000.0f, 3);
			data["offcut_waste_m2"] = Round((totals.ToBuy * area - totals.LaidArea) / 10000.0f, 3);
			return data;
		}

		private static JArray CutPiecesData(FloorPlanner planner) {
			RoomPlan plan = planner.Plan;
			var pieces = new JArray();
			foreach (LaidTile tile in planner.Floor.Tiles) {
				if (tile.Placement != Placement.Cut)
					continue;
				pieces.Add(new JObject {
					{ "tile_type", plan.Info.Ids[tile.Type] },
					{ "kept_area_cm2", Round(tile.InsideArea, 1) },
					{ "kept_share", Round(tile.InsideArea / tile.Area, 3) },
					{ "small_cut", tile.IsSmallCut },
					{ "walls", WallsTouched(planner, tile) },
					{ "kept_shape_cm", PolygonsData(tile.InsideParts) },
				});
			}
			return pieces;
		}

		private static JArray FloorTilesData(FloorPlanner planner) {
			RoomPlan plan = planner.Plan;
			var tiles = new JArray();
			foreach (LaidTile tile in planner.Floor.Tiles) {
				if (tile.Placement == Placement.Outside)
					continue;
				var data = new JObject {
					{ "tile_type", plan.Info.Ids[tile.Type] },
					{ "placement", tile.Placement == Placement.Whole ? "whole" : "cut" },
					{ "corners_cm", PointsData(tile.Corners, 1) },
				};
				if (tile.Placement == Placement.Cut)
					data["kept_shape_cm"] = PolygonsData(tile.InsideParts);
				if (plan.Pattern == PatternKind.PenroseRhombs)
					data["breaks_matching_rules"] = planner.Board.RuleBreakers.Contains(tile.BoardId);
				tiles.Add(data);
			}
			return tiles;
		}

		// Which walls a cut piece is cut along: those that one of its sides lies along -
		// on the wall, or on the expansion gap's line in front of it.
		private static JArray WallsTouched(FloorPlanner planner, LaidTile tile) =>
			JArray.Of(FloorGeometry.WallsTouched(tile.InsideParts, planner.Geometry.Room, planner.Plan.WallGap)
				.Select(wall => WallName(planner.Plan, wall)));

		// The shopping data as Markdown, with `data` (see PlanData) as JSON at its end.
		public static string ShoppingMarkdown(FloorPlanner planner, JObject data, string roomName, ExportOptions options = null) {
			options ??= new ExportOptions();
			RoomPlan plan = planner.Plan;
			var md = new StringBuilder();
			md.AppendLine(plan.Pattern == PatternKind.PenroseRhombs ? $"# {roomName}: Penrose floor - plan and shopping data" : $"# {roomName}: floor plan and shopping data - {plan.Info.Name}");
			md.AppendLine();
			md.AppendLine(Text($"Exported from the Room Planner ({options.AppName}) on {options.Now():yyyy-MM-dd HH:mm}. Lengths in cm, areas in m² unless marked cm², angles in degrees."));
			md.AppendLine();
			AppendRoomMarkdown(md, planner, "##", "`cut_pieces` in the data below");
			md.AppendLine("## Data");
			md.AppendLine();
			md.AppendLine("```json");
			md.AppendLine(JsonText.Layout(data));
			md.AppendLine("```");
			return md.ToString();
		}

		// The room's sections of the shopping data, under headings of `level`: the room,
		// its tile types, how many of each, the skirting, the assumptions behind the
		// counts, and the cut pieces - to be found at `cutPiecesAt`.
		public static void AppendRoomMarkdown(StringBuilder md, FloorPlanner planner, string level, string cutPiecesAt) {
			RoomPlan plan = planner.Plan;
			FloorReport report = FloorReport.Of(plan, planner.Floor);
			TypeTotals[] totals = report.Totals;
			string TypeName(int type) => $"{plan.Info.Names[type]} ({plan.Tiles[type].Name})";
			string Color(int type) => "#" + plan.Tiles[type].Color.ToHtml().ToUpperInvariant();
			Vector2[] corners = plan.RoomCorners;
			Rect bounds = RoomOutline.BoundsOf(corners);
			float floorArea = TilingMath.Abs(PolygonMath.SignedArea(corners));
			float perimeter = RoomOutline.Perimeter(corners);
			string joints = JointsText(plan);
			md.AppendLine($"{level} Room");
			md.AppendLine();
			if (plan.IsDrawn)
				md.AppendLine(Text($"- An outline of {corners.Length} straight walls, floor area {floorArea / 10000.0f:0.00} m², {perimeter / 100.0f:0.00} m of wall all round, inside a {bounds.Size.X:0.#} × {bounds.Size.Y:0.#} cm box."));
			else
				md.AppendLine(Text($"- {plan.RoomWidth:0.#} × {plan.RoomDepth:0.#} cm, floor area {floorArea / 10000.0f:0.00} m²."));
			if (plan.WallGap > 0.0f)
				md.AppendLine(Text($"- The floor stops {plan.WallGap:0.0#} cm short of the walls - an expansion gap, under the skirting - so {planner.Geometry.LayArea / 10000.0f:0.00} m² of it is laid."));
			md.AppendLine(plan.Pattern switch {
				PatternKind.KitesAndDarts => Text($"- Tiled with a Penrose kite and dart tiling (P2): kites and darts with {plan.KiteSide:0.##} cm long sides and {plan.KiteSide / RoomPlan.Phi:0.##} cm short sides, laid edge to edge."),
				PatternKind.AmmannBeenker => Text($"- Tiled with an Ammann-Beenker tiling: squares and 45° rhombi with {plan.SquareEdge:0.##} cm sides, laid edge to edge."),
				PatternKind.Hats => Text($"- Tiled with the \"hat\" aperiodic monotile: 13-sided hats and mirrored hats, with sides of {plan.HatSide:0.##}, {plan.HatSide * TilingMath.Sqrt(3.0f):0.##} and {2.0f * plan.HatSide:0.##} cm."),
				PatternKind.Herringbone => Text($"- Laid in herringbone: {plan.PlankShort:0.##} × {plan.PlankLong:0.##} cm planks, A and B, each at right angles to the ones it meets end on")
					+ (plan.HerringboneCourses > 1 ? Text($", {plan.HerringboneCourses} side by side ({(plan.HerringboneCourses == 2 ? "double" : "triple")} herringbone).") : "."),
				PatternKind.Chevron => Text($"- Laid in chevron (French herringbone): parallelogram planks {plan.PlankShort:0.##} cm wide with {plan.PlankLong:0.##} cm long sides, their ends cut at {plan.ChevronAngle:0}° - A planks and their mirror image, B planks - meeting in {2.0f * plan.ChevronAngle:0}° points."),
				PatternKind.Straight => Text($"- Laid straight: {plan.PlankShort:0.##} × {plan.PlankLong:0.##} cm planks end to end in rows, {joints}."),
				PatternKind.BasketWeave => Text($"- Laid in basket weave: {plan.BasketWidth:0.##} × {plan.BasketLength:0.##} cm planks, {plan.BasketPlanks} side by side to each {plan.BasketLength:0.##} cm square, running one way (A planks) and the other (B planks) in turn."),
				PatternKind.Ladder => Text($"- Laid as a ladder: {plan.PlankShort:0.##} × {plan.PlankLong:0.##} cm planks, the rails end to end in rows and the rungs side by side across between them."),
				PatternKind.Windmill => plan.HasNoInserts
					? Text($"- Laid as a windmill: {plan.PlankShort:0.##} cm square planks, four to a square of the grid - no inserts.")
					: Text($"- Laid as a windmill: four {plan.PlankShort:0.##} × {plan.PlankLong:0.##} cm planks round each {plan.InsertSide:0.##} cm square insert, making {plan.PlankShort + plan.PlankLong:0.##} cm squares laid in a grid."),
				_ => Text($"- Tiled with a true Penrose rhombus tiling (P3): two rhombus tile types with {plan.Edge:0.#} cm edges, laid edge to edge."),
			});
			if (plan.IsDrawn) {
				md.AppendLine();
				md.AppendLine("| Wall | From (x, y) | To (x, y) | Length |");
				md.AppendLine("|---|---|---|---|");
				for (int i = 0; i < corners.Length; i++) {
					Vector2 from = corners[i], to = corners[(i + 1) % corners.Length];
					md.AppendLine(Text($"| {WallName(plan, i)} | {from.X:0.#}, {from.Y:0.#} | {to.X:0.#}, {to.Y:0.#} | {from.DistanceTo(to):0.#} cm |"));
				}
			}
			md.AppendLine();
			md.AppendLine($"{level} Tile types");
			md.AppendLine();
			if (plan.Pattern == PatternKind.PenroseRhombs) {
				md.AppendLine("| Tile | Material | Color | Angles | Height | Diagonals (long × short) | Area each |");
				md.AppendLine("|---|---|---|---|---|---|---|");
				for (int type = 0; type < 2; type++) {
					float acute = type == 1 ? 36.0f : 72.0f;
					float height = plan.Edge * TilingMath.Sin(TilingMath.DegToRad(acute));
					float longDiagonal = 2.0f * plan.Edge * TilingMath.Cos(TilingMath.DegToRad(acute / 2.0f));
					float shortDiagonal = 2.0f * plan.Edge * TilingMath.Sin(TilingMath.DegToRad(acute / 2.0f));
					md.AppendLine(Text($"| {plan.Info.Names[type]} | {plan.Tiles[type].Name} | {Color(type)} | {acute:0}° / {180.0f - acute:0}° | {height:0.00} cm | {longDiagonal:0.00} × {shortDiagonal:0.00} cm | {plan.TypeArea(type):0.0} cm² |"));
				}
			}
			else {
				md.AppendLine("| Tile | Material | Color | Shape | Sides, going round | Corner angles, going round | Area each |");
				md.AppendLine("|---|---|---|---|---|---|---|");
				for (int type = 0; type < plan.TypeCount; type++) {
					TileGeometry geometry = TileGeometry.Of(planner.Board, type);
					string sides = geometry == null ? "-" : string.Join(", ", geometry.Sides.Select(side => side.ToString("0.##", CultureInfo.InvariantCulture))) + " cm";
					string angles = geometry == null ? "-" : string.Join(", ", geometry.Angles.Select(angle => angle.ToString("0.#", CultureInfo.InvariantCulture) + "°"));
					md.AppendLine(Text($"| {plan.Info.Names[type]} | {plan.Tiles[type].Name} | {Color(type)} | {plan.Info.Shapes[type]} | {sides} | {angles} | {plan.TypeArea(type):0.0} cm² |"));
				}
				md.AppendLine();
				md.AppendLine("Each tile type's exact outline is `outline_cm` in its `tile_types` entry in the data below.");
			}
			md.AppendLine();
			md.AppendLine($"{level} Quantities");
			md.AppendLine();
			md.AppendLine("| Tile | Whole tiles | Tiles to cut | Tiles to buy | Floor covered | Tile area bought | Off-cut waste | Small cuts |");
			md.AppendLine("|---|---|---|---|---|---|---|---|");
			for (int type = 0; type < totals.Length; type++) {
				TypeTotals t = totals[type];
				float bought = t.ToBuy * plan.TypeArea(type);
				md.AppendLine(Text($"| {TypeName(type)} | {t.Whole} | {t.Cut} | **{t.ToBuy}** | {t.LaidArea / 10000.0f:0.00} m² | {bought / 10000.0f:0.00} m² | {(bought - t.LaidArea) / 10000.0f:0.00} m² | {t.SmallCuts} |"));
			}
			if (totals.Length > 1) {
				float allBought = report.BoughtArea;
				float allLaid = totals.Sum(t => t.LaidArea);
				md.AppendLine(Text($"| All | {totals.Sum(t => t.Whole)} | {totals.Sum(t => t.Cut)} | **{totals.Sum(t => t.ToBuy)}** | {allLaid / 10000.0f:0.00} m² | {allBought / 10000.0f:0.00} m² | {(allBought - allLaid) / 10000.0f:0.00} m² | {totals.Sum(t => t.SmallCuts)} |"));
			}
			md.AppendLine();
			md.AppendLine($"{level} Skirting");
			md.AppendLine();
			Skirting skirting = Skirting.Of(plan);
			string doorways = plan.Doorways > 0.0f ? Text($", less {TilingMath.Min(plan.Doorways, skirting.Walls) / 100.0f:0.00} m of doorways") : ", no doorways entered";
			md.AppendLine(Text($"- {skirting.Length / 100.0f:0.00} m of skirting: {skirting.Walls / 100.0f:0.00} m of wall{doorways}."));
			md.AppendLine(Text($"- **{skirting.Boards}** boards of {plan.BoardLength:0.#} cm, with {PlanLimits.SkirtingAllowance * 100.0f:0}% added for the cuts."));
			md.AppendLine(Text($"- {skirting.InsideCorners} inside corner{(skirting.InsideCorners == 1 ? "" : "s")} and {skirting.OutsideCorners} outside corner{(skirting.OutsideCorners == 1 ? "" : "s")} (jutting into the room), each a mitre cut or a corner piece."));
			md.AppendLine();
			md.AppendLine($"{level} Assumptions");
			md.AppendLine();
			foreach (string assumption in Assumptions(plan))
				md.AppendLine($"- {assumption}");
			md.AppendLine();
			md.AppendLine($"{level} Cut pieces");
			md.AppendLine();
			string frame = plan.IsDrawn
				? "corners in cm in the same frame as the walls above (x to the right, y down as drawn)"
				: Text($"corners in cm from the room's top-left corner as drawn, x along the {plan.RoomWidth:0.#} cm width and y along the {plan.RoomDepth:0.#} cm depth");
			md.AppendLine(Text($"{totals.Sum(t => t.Cut)} tiles have to be cut to fit along the walls. Each is listed in {cutPiecesAt}: its tile type, how much of it stays on the floor, which walls it is cut along, and the shape that stays - {frame}."));
			md.AppendLine();
		}

		// --- Several rooms ----------------------------------------------------------

		// The all-rooms export's data, but for its rooms (see "rooms" in the data: each
		// room's own PlanData, which the program adds). `leftOut` are the names of rooms
		// with no tiles laid.
		public static JObject AllRoomsData(List<(string Name, RoomSummary Summary)> rooms, List<string> leftOut, ExportOptions options = null) {
			options ??= new ExportOptions();
			List<ShoppingLine> list = ShoppingList.Of(rooms);
			var tiles = new JArray();
			var skirting = new JArray();
			foreach (ShoppingLine line in list) {
				if (line.Tile == null) {
					skirting.Add(new JObject {
						{ "board_length_cm", Round(line.BoardLength, 1) },
						{ "boards_to_buy", line.ToBuy },
						{ "skirting_length_cm", Round(line.Length, 1) },
						{ "rooms", JArray.Of(line.Rooms) },
					});
					continue;
				}
				tiles.Add(new JObject {
					{ "pattern_id", line.Tile.PatternKey },
					{ "pattern", line.Pattern },
					{ "tile_type", line.Tile.TypeId },
					{ "name", line.Tile.Tile },
					{ "shape", line.Tile.Shape },
					{ "size_description", line.Tile.SizeText },
					{ "material", line.Tile.Material },
					{ "wood_species", line.Tile.Species },
					{ "area_each_cm2", Round(line.Tile.AreaEach, 1) },
					{ "tiles_to_buy", line.ToBuy },
					{ "rooms", JArray.Of(line.Rooms) },
				});
			}
			return new JObject {
				{ "about", $"Floor plans of several rooms from the Room Planner in {options.AppName}, each laid in a pattern of its own. For a shopping list use shopping_list: the tiles of every room, added up where they are alike in every way (pattern, tile type, size and material), and the skirting boards of each length. rooms holds each room's own plan, just as exported for one room, with plan_position_cm: where that room is on the plan of all the rooms." },
				{ "exported_at", Stamp(options) },
				{ "units", new JObject {
					{ "length", "cm" },
					{ "area", "m² for keys ending in _m2, cm² for keys ending in _cm2" },
					{ "angle", "degrees" },
					{ "coordinates", "each room's in cm in its own frame (see units in its entry in rooms); plan_position_cm is where that frame's origin, 0, 0, is on the plan of all the rooms, x to the right and y down" },
				} },
				{ "room_count", rooms.Count },
				{ "rooms_left_out", JArray.Of(leftOut) },
				{ "shopping_list", new JObject {
					{ "tiles", tiles },
					{ "skirting", skirting },
					{ "totals", new JObject {
						{ "tiles_to_buy", list.Where(line => line.Tile != null).Sum(line => line.ToBuy) },
						{ "boards_to_buy", list.Where(line => line.Tile == null).Sum(line => line.ToBuy) },
						{ "floor_area_m2", Round(rooms.Sum(entry => entry.Summary.FloorArea) / 10000.0f, 3) },
					} },
					{ "note", "Tiles are added up across rooms only where pattern, tile type, size and material all match. Each room counts its cut tiles as whole tiles to buy - off-cuts aren't carried from room to room - and rounds its skirting boards up on its own, so sharing off-cuts between rooms may save a few. No spares or breakage allowance are included. rooms_left_out lists rooms with no tiles laid, which aren't counted." },
				} },
			};
		}

		// All the rooms' shopping data as Markdown: the shopping list for all of them
		// together, each room in a line, then `sections` - each room's own sections (see
		// AppendRoomMarkdown), the program puts together - and `data` (see AllRoomsData)
		// as JSON at the end.
		public static string AllRoomsMarkdown(JObject data, List<(string Name, RoomSummary Summary)> rooms, List<string> leftOut, string sections, ExportOptions options = null) {
			options ??= new ExportOptions();
			var md = new StringBuilder();
			md.AppendLine(Text($"# Floor plans and shopping data - {rooms.Count} room{(rooms.Count == 1 ? "" : "s")}"));
			md.AppendLine();
			md.AppendLine(Text($"Exported from the Room Planner ({options.AppName}) on {options.Now():yyyy-MM-dd HH:mm}. Lengths in cm, areas in m² unless marked cm², angles in degrees."));
			md.AppendLine();
			md.AppendLine("## Shopping list, all rooms together");
			md.AppendLine();
			md.AppendLine("| Item | Pattern | Size | Material | To buy | Rooms |");
			md.AppendLine("|---|---|---|---|---|---|");
			foreach (ShoppingLine line in ShoppingList.Of(rooms)) {
				string names = string.Join(", ", line.Rooms);
				if (line.Tile == null)
					md.AppendLine(Text($"| Skirting boards | | {line.BoardLength:0.#} cm long, for {line.Length / 100.0f:0.00} m of wall | | **{line.ToBuy}** | {names} |"));
				else
					md.AppendLine(Text($"| {line.Tile.Tile} | {line.Pattern} | {line.Tile.SizeText} | {line.Tile.Material} | **{line.ToBuy}** | {names} |"));
			}
			md.AppendLine();
			md.AppendLine("- Tiles are added up across rooms only where pattern, tile type, size and material all match.");
			md.AppendLine("- Each room counts its cut tiles as whole tiles to buy - off-cuts aren't carried from room to room - and rounds its skirting boards up on its own. No spares are included.");
			if (leftOut.Count > 0)
				md.AppendLine($"- Left out, with no tiles laid: {string.Join(", ", leftOut)}.");
			md.AppendLine();
			md.AppendLine("## Rooms");
			md.AppendLine();
			md.AppendLine("| Room | Pattern | Floor area | Tiles to buy | Skirting boards |");
			md.AppendLine("|---|---|---|---|---|");
			foreach ((string name, RoomSummary summary) in rooms)
				md.AppendLine(Text($"| {name} | {summary.Pattern} | {summary.FloorArea / 10000.0f:0.00} m² | {summary.Tiles.Sum(tile => tile.ToBuy)} | {summary.Boards} × {summary.BoardLength:0.#} cm |"));
			md.AppendLine();
			md.Append(sections);
			md.AppendLine("## Data");
			md.AppendLine();
			md.AppendLine("```json");
			md.AppendLine(JsonText.Layout(data));
			md.AppendLine("```");
			return md.ToString();
		}
	}
}
