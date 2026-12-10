using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Tilings;

namespace RoomPlanning {
	// What a room takes: its tiles, and its skirting.
	public sealed class RoomSummary {
		public string Pattern; // e.g. "Penrose rhombi"
		public float FloorArea; // cm²
		public bool TooManyTiles;
		public int SmallCuts;
		public TileLine[] Tiles;
		public float SkirtingLength; // cm
		public int Boards;
		public float BoardLength; // cm

		// What the planner's plan laid out takes. `woodKeys` name each tile type's wood, if
		// the program has woods (the plan itself only knows a material's name); `format`
		// is what TileLine.Size is written in, for showing - the text for an export,
		// SizeText, always has a decimal point.
		public static RoomSummary Of(FloorPlanner planner, string[] woodKeys = null, IFormatProvider format = null) {
			RoomPlan plan = planner.Plan;
			FloorReport report = FloorReport.Of(plan, planner.Floor);
			Skirting skirting = Skirting.Of(plan);
			return new RoomSummary {
				Pattern = plan.Info.Name,
				FloorArea = planner.Geometry.RoomArea,
				TooManyTiles = planner.Board.TooManyTiles,
				SmallCuts = report.SmallCuts,
				Tiles = Enumerable.Range(0, plan.TypeCount).Select(type => new TileLine {
					Key = $"{plan.Info.Key}|{type}|{TileLine.SizeOf(plan, type, CultureInfo.InvariantCulture)}|{plan.Tiles[type].Name.ToLowerInvariant()}",
					PatternKey = plan.Info.Key,
					TypeId = plan.Info.Ids[type],
					Tile = plan.Info.Names[type],
					Shape = plan.Info.Shapes[type],
					Size = TileLine.SizeOf(plan, type, format ?? CultureInfo.CurrentCulture),
					SizeText = TileLine.SizeOf(plan, type, CultureInfo.InvariantCulture),
					Material = plan.Tiles[type].Name,
					Species = WoodKey(woodKeys, type),
					Color = plan.Tiles[type].Color,
					AreaEach = plan.TypeArea(type),
					ToBuy = report.Totals[type].ToBuy,
				}).ToArray(),
				SkirtingLength = skirting.Length,
				Boards = skirting.Boards,
				BoardLength = plan.BoardLength,
			};
		}

		internal static string WoodKey(string[] woodKeys, int type) => woodKeys != null && type < woodKeys.Length ? woodKeys[type] : "";
	}

	// One tile type's tiles to buy for a room. Tiles alike in every room - of the same
	// pattern, type, size and material - share a Key, and are added up.
	public sealed class TileLine {
		public string Key;
		public string PatternKey; // e.g. "penrose_rhombs"
		public string TypeId;     // e.g. "thick"
		public string Tile;     // e.g. "Thick rhombus"
		public string Shape;    // e.g. "rhombus"
		public string Size;     // e.g. "20 cm edges", in the numbers' format for showing
		public string SizeText; // the same with a decimal point, for the export
		public string Material;
		public string Species;  // its wood's key
		public TileColor Color;
		public float AreaEach;  // cm²
		public int ToBuy;

		// A tile type's size in a few words - what tells its tiles from others' alike.
		public static string SizeOf(RoomPlan plan, int type, IFormatProvider format) {
			FormattableString size = plan.Pattern switch {
				PatternKind.PenroseRhombs => $"{plan.Edge:0.##} cm edges",
				PatternKind.KitesAndDarts => $"{plan.KiteSide:0.##} cm long sides",
				PatternKind.AmmannBeenker => $"{plan.SquareEdge:0.##} cm sides",
				PatternKind.Hats => $"{plan.HatSide:0.##} cm short sides",
				PatternKind.Chevron => $"{plan.PlankShort:0.##} cm wide, {plan.PlankLong:0.##} cm long sides, ends cut at {plan.ChevronAngle:0}°",
				PatternKind.BasketWeave => $"{plan.BasketWidth:0.##} × {plan.BasketLength:0.##} cm",
				PatternKind.Windmill when type == 1 => $"{plan.InsertSide:0.##} cm square",
				_ => $"{plan.PlankShort:0.##} × {plan.PlankLong:0.##} cm",
			};
			return size.ToString(format);
		}
	}

	// One line of the shopping list for all rooms: tiles alike in every way, or
	// skirting boards of a length, with how many to buy and the rooms they're for.
	public sealed class ShoppingLine {
		public TileLine Tile;     // null for skirting boards
		public string Pattern;
		public float BoardLength; // cm, for skirting boards
		public float Length;      // cm of skirting
		public int ToBuy;
		public readonly List<string> Rooms = new List<string>();
	}

	// What several rooms take altogether.
	public static class ShoppingList {
		// The shopping list for all rooms: tiles alike in every way added up, then the
		// skirting boards of each length - each line with its rooms.
		public static List<ShoppingLine> Of(List<(string Name, RoomSummary Summary)> rooms) {
			var tiles = new List<ShoppingLine>();
			var boards = new List<ShoppingLine>();
			foreach ((string name, RoomSummary summary) in rooms) {
				foreach (TileLine tile in summary.Tiles) {
					if (tile.ToBuy == 0)
						continue;
					ShoppingLine line = tiles.FirstOrDefault(other => other.Tile.Key == tile.Key);
					if (line == null)
						tiles.Add(line = new ShoppingLine { Tile = tile, Pattern = summary.Pattern });
					line.ToBuy += tile.ToBuy;
					line.Rooms.Add(name);
				}
				if (summary.Boards > 0) {
					ShoppingLine line = boards.FirstOrDefault(other => TilingMath.IsEqualApprox(other.BoardLength, summary.BoardLength));
					if (line == null)
						boards.Add(line = new ShoppingLine { BoardLength = summary.BoardLength });
					line.ToBuy += summary.Boards;
					line.Length += summary.SkirtingLength;
					line.Rooms.Add(name);
				}
			}
			tiles.AddRange(boards.OrderBy(line => line.BoardLength));
			return tiles;
		}

		// What all the rooms take together, in a few words each: tiles alike in every
		// way added up, then the skirting boards of each length. A room that's not been
		// laid (null) or has too many tiles to lay is left out. The words use `format`'s
		// numbers - the current culture's if none is given.
		public static List<(string Label, int Count)> Together(IEnumerable<RoomSummary> rooms, IFormatProvider format = null) {
			format ??= CultureInfo.CurrentCulture;
			var tiles = new List<(string Key, string Label, int Count)>();
			var boards = new SortedDictionary<float, int>();
			foreach (RoomSummary summary in rooms) {
				if (summary == null || summary.TooManyTiles)
					continue;
				foreach (TileLine line in summary.Tiles) {
					int at = tiles.FindIndex(tile => tile.Key == line.Key);
					string material = line.Material == "" ? "" : $"{line.Material} ";
					if (at < 0)
						tiles.Add((line.Key, $"{material}{line.Tile.ToLowerInvariant()}, {line.Size}", line.ToBuy));
					else
						tiles[at] = (tiles[at].Key, tiles[at].Label, tiles[at].Count + line.ToBuy);
				}
				if (summary.Boards > 0)
					boards[summary.BoardLength] = boards.GetValueOrDefault(summary.BoardLength) + summary.Boards;
			}
			var together = tiles.Select(tile => (tile.Label, tile.Count)).ToList();
			together.AddRange(boards.Select(entry => (((FormattableString)$"Skirting boards, {entry.Key:0.#} cm").ToString(format), entry.Value)));
			return together;
		}
	}
}
