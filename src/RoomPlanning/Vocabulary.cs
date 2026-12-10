using System;
using System.Collections.Generic;
using System.Linq;

namespace RoomPlanning {
	// The words of the Room Planner: what its plans, saved files and exports are made of.
	// The saved files and the export store the pattern and joint-stagger keys below as text,
	// so those keys must never change - they live here, once, for the app and for any
	// program that reads or writes such a plan.

	public enum Placement {
		Whole,   // entirely inside the room
		Cut,     // crosses a wall: needs cutting to fit
		Outside, // only in the padding
	}

	// The floor patterns on offer (see FloorPatterns), each of one or two tile types:
	// type 0, oak to start with, and type 1, walnut. (Not called Pattern: that would
	// clash with the many things named Pattern that are not the kind.)
	public enum PatternKind {
		PenroseRhombs, // thick and thin - the one with matching rules to keep (see Hand fixes)
		KitesAndDarts,
		AmmannBeenker, // squares and 45-degree rhombi
		Hats,          // hats and mirrored hats
		Herringbone,   // planks one way and the other, singly or in twos or threes
		Chevron,       // parallelogram planks, A and B mirror images
		Straight,      // planks in rows, one type
		BasketWeave,   // squares of planks, one way and the other
		Ladder,        // rails and rungs
		Windmill,      // planks round square inserts
	}

	// How a straight lay's rows' joints are staggered (see FloorPatterns.Straight).
	public enum Stagger {
		Wild,    // each row on by a different amount
		Half,    // English bond
		Third,
		Quarter,
	}

	public enum RoomShape {
		Rectangle, // a width by a depth
		Drawn,     // corners given one by one
	}

	// The limits and allowances the planner works to.
	public static class PlanLimits {
		// A cut piece smaller than this share of its tile is flagged - fiddly to cut and
		// easy to break, so worth sliding the pattern to avoid.
		public const float SmallCutShare = 0.2f;

		// Past this many tiles the floor gets too slow to rebuild while dragging.
		public const int MaxTiles = 25000;

		// How far the pattern can be slid from where it starts - the pattern never repeats,
		// so there's always fresh layout further out, but generating it costs more the
		// farther out it is.
		public const float MaxPatternOffset = 2000.0f;

		// The smallest room that counts as one, in cm squared.
		public const float MinRoomArea = 400.0f;

		// Real parquet stops short of the walls - by an expansion gap, hidden under the
		// skirting, that lets it swell and shrink with the seasons. Its tiles are cut to
		// the gap's line rather than to the walls.
		public const float MaxWallGap = 5.0f;

		// Skirting boards come in lengths, and a tenth more than the walls take is bought
		// for the cuts at corners and doorways - the usual allowance.
		public const float DefaultBoardLength = 240.0f;
		public const float SkirtingAllowance = 0.1f;

		public const int MaxCourses = 3;      // herringbone's planks side by side: triple
		public const int MinBasketPlanks = 2;
		public const int MaxBasketPlanks = 8;
	}

	// What the planner calls a pattern and its one or two tile types.
	public sealed class PatternInfo {
		public string Key;       // in settings and the export
		public string Name;      // in the panel's list
		public string Described; // in the export: what the floor is
		public string[] Rows;    // each type's row in the tiles table, e.g. "Thick"
		public string[] Names;   // each type in full, e.g. "Thick rhombus"
		public string[] Words;   // each type in a sentence, e.g. "thick"
		public string[] Ids;     // each type in the export, e.g. "thick"
		public string[] Shapes;  // each type's shape, for the export
		public string RatioName; // e.g. "Thick : thin"
	}

	public static class PatternCatalog {
		private static readonly Dictionary<PatternKind, PatternInfo> Infos = new Dictionary<PatternKind, PatternInfo> {
			[PatternKind.PenroseRhombs] = new PatternInfo {
				Key = "penrose_rhombs",
				Name = "Penrose rhombi",
				Described = "a true Penrose rhombus tiling (P3) of thick and thin rhombi, every tile edge to edge",
				Rows = new[] { "Thick", "Thin" },
				Names = new[] { "Thick rhombus", "Thin rhombus" },
				Words = new[] { "thick", "thin" },
				Ids = new[] { "thick", "thin" },
				Shapes = new[] { "rhombus", "rhombus" },
				RatioName = "Thick : thin",
			},
			[PatternKind.KitesAndDarts] = new PatternInfo {
				Key = "kites_darts",
				Name = "Penrose kites and darts",
				Described = "a Penrose kite and dart tiling (P2), every tile edge to edge",
				Rows = new[] { "Kite", "Dart" },
				Names = new[] { "Kite", "Dart" },
				Words = new[] { "kites", "darts" },
				Ids = new[] { "kite", "dart" },
				Shapes = new[] { "kite", "dart (an arrowhead: a quadrilateral with one inward corner)" },
				RatioName = "Kite : dart",
			},
			[PatternKind.AmmannBeenker] = new PatternInfo {
				Key = "ammann_beenker",
				Name = "Ammann-Beenker",
				Described = "an Ammann-Beenker tiling of squares and 45-degree rhombi, all sides equal, eightfold and never repeating, every tile edge to edge",
				Rows = new[] { "Square", "Rhombus" },
				Names = new[] { "Square", "Rhombus (45°)" },
				Words = new[] { "squares", "rhombi" },
				Ids = new[] { "square", "rhombus" },
				Shapes = new[] { "square", "rhombus" },
				RatioName = "Square : rhombus",
			},
			[PatternKind.Hats] = new PatternInfo {
				Key = "hats",
				Name = "Einstein hats",
				Described = "the \"hat\" aperiodic monotile (Smith, Myers, Kaplan and Goodman-Strauss, 2023): one 13-sided tile and its mirror image, never repeating",
				Rows = new[] { "Hat", "Mirrored" },
				Names = new[] { "Hat", "Mirrored hat" },
				Words = new[] { "hats", "mirrored hats" },
				Ids = new[] { "hat", "mirrored_hat" },
				Shapes = new[] { "hat (13 sides)", "hat (13 sides), mirror image" },
				RatioName = "Hat : mirrored",
			},
			[PatternKind.Herringbone] = new PatternInfo {
				Key = "herringbone",
				Name = "Herringbone",
				Described = "classic herringbone: rectangular planks, each at right angles to the ones it meets end on, zig-zagging along the pattern's x axis",
				Rows = new[] { "Plank A", "Plank B" },
				Names = new[] { "Plank A", "Plank B" },
				Words = new[] { "A planks", "B planks" },
				Ids = new[] { "plank_a", "plank_b" },
				Shapes = new[] { "rectangle", "rectangle" },
				RatioName = "A : B planks",
			},
			[PatternKind.Chevron] = new PatternInfo {
				Key = "chevron",
				Name = "Chevron",
				Described = "chevron, or French herringbone: parallelogram planks with their ends cut at an angle, in bands along the pattern's x axis, leaning one way in one band and the other way in the next, so that their ends meet in a zig-zag of points",
				Rows = new[] { "Plank A", "Plank B" },
				Names = new[] { "Plank A", "Plank B" },
				Words = new[] { "A planks", "B planks" },
				Ids = new[] { "plank_a", "plank_b" },
				Shapes = new[] { "parallelogram", "parallelogram, the mirror image of plank A" },
				RatioName = "A : B planks",
			},
			[PatternKind.Straight] = new PatternInfo {
				Key = "straight",
				Name = "Straight planks",
				Described = "a straight lay: planks end to end in rows along the pattern's x axis, each row's joints staggered from the last's",
				Rows = new[] { "Plank" },
				Names = new[] { "Plank" },
				Words = new[] { "planks" },
				Ids = new[] { "plank" },
				Shapes = new[] { "rectangle" },
				RatioName = "",
			},
			[PatternKind.BasketWeave] = new PatternInfo {
				Key = "basket_weave",
				Name = "Basket weave",
				Described = "basket weave: squares of planks side by side, running along the pattern's x axis in one square and across it in the next, like a chessboard",
				Rows = new[] { "Plank A", "Plank B" },
				Names = new[] { "Plank A", "Plank B" },
				Words = new[] { "A planks", "B planks" },
				Ids = new[] { "plank_a", "plank_b" },
				Shapes = new[] { "rectangle", "rectangle" },
				RatioName = "A : B planks",
			},
			[PatternKind.Ladder] = new PatternInfo {
				Key = "ladder",
				Name = "Ladder",
				Described = "a ladder lay: rows of planks end to end along the pattern's x axis (the rails), between rows of planks side by side across them (the rungs)",
				Rows = new[] { "Rail", "Rung" },
				Names = new[] { "Rail plank", "Rung plank" },
				Words = new[] { "rails", "rungs" },
				Ids = new[] { "rail", "rung" },
				Shapes = new[] { "rectangle", "rectangle" },
				RatioName = "Rails : rungs",
			},
			[PatternKind.Windmill] = new PatternInfo {
				Key = "windmill",
				Name = "Windmill",
				Described = "a windmill lay: four planks round each square insert, turning like a windmill's sails, the squares they make laid in a grid",
				Rows = new[] { "Plank", "Insert" },
				Names = new[] { "Plank", "Square insert" },
				Words = new[] { "planks", "inserts" },
				Ids = new[] { "plank", "insert" },
				Shapes = new[] { "rectangle", "square" },
				RatioName = "Planks : inserts",
			},
		};

		// A pattern's names and texts.
		public static PatternInfo Of(PatternKind kind) => Infos[kind];

		// The pattern with that key in a saved file - or the fallback, if none has.
		public static PatternKind FromKey(string key, PatternKind fallback = PatternKind.PenroseRhombs) {
			foreach (KeyValuePair<PatternKind, PatternInfo> entry in Infos) {
				if (entry.Value.Key == key)
					return entry.Key;
			}
			return fallback;
		}

		// Each Stagger's name in settings and the export, in the panel's list, and for
		// FloorPatterns.Straight: the joints are 1/that of a plank on from the row
		// before's (0: wild).
		public static readonly string[] StaggerKeys = { "wild", "half", "third", "quarter" };
		public static readonly string[] StaggerNames = { "Wild (at random)", "Half a plank", "A third of a plank", "A quarter of a plank" };
		public static readonly int[] StaggerParts = { 0, 2, 3, 4 };

		// The chevron's cuts on offer: the angle between a plank's long sides and its
		// ends - the chevrons' points are twice it.
		public static readonly float[] ChevronAngles = { 30.0f, 45.0f, 60.0f };
	}
}
