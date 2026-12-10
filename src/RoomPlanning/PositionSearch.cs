using System;
using System.Collections.Generic;
using System.Numerics;
using Tilings;

namespace RoomPlanning {
	// How the floor comes out with the pattern in one place.
	public struct PositionScore {
		public int SmallCuts;
		public int RuleBreakers; // on the floor - counted only if the search counts them
		public int ToBuy;
		public float Thinnest;   // the smallest cut piece's share of its tile, 1 if nothing's cut

		// Whether this is the better place: compared item by item, in order.
		public bool Beats(PositionScore other) =>
			SmallCuts != other.SmallCuts ? SmallCuts < other.SmallCuts
			: RuleBreakers != other.RuleBreakers ? RuleBreakers < other.RuleBreakers
			: ToBuy != other.ToBuy ? ToBuy < other.ToBuy
			: Thinnest > other.Thinnest + 0.0001f;

		// How a floor laid out comes out. `ruleBreakers` are the ids of the pattern's
		// tiles that break the matching rules, counted if `countRules`.
		public static PositionScore Of(IEnumerable<LaidTile> tiles, HashSet<int> ruleBreakers, bool countRules) {
			var score = new PositionScore { Thinnest = 1.0f };
			foreach (LaidTile tile in tiles) {
				if (tile.Placement == Placement.Outside)
					continue;
				score.ToBuy++;
				if (tile.IsSmallCut)
					score.SmallCuts++;
				if (tile.Placement == Placement.Cut)
					score.Thinnest = TilingMath.Min(score.Thinnest, tile.InsideArea / tile.Area);
				if (countRules && ruleBreakers.Contains(tile.BoardId))
					score.RuleBreakers++;
			}
			return score;
		}

		// The score in a few words.
		public string Text(bool countRules) =>
			$"{SmallCuts} small cut(s){(countRules ? $", {RuleBreakers} tile(s) breaking the rules" : "")}, {ToBuy} tiles to buy";
	}

	// What a finished search came to.
	public sealed class SearchResult {
		public bool Moved;         // the pattern was slid to a better place (else it lies where it did)
		public Vector2 From;       // where the pattern lay before
		public Vector2 Best;       // the best place found - where it lies now, if Moved
		public PositionScore FromScore;
		public PositionScore ToScore; // the floor as it is now laid
		public bool CountRules;
	}

	// Finding a good position for the pattern: the search tries it slid to a grid of
	// places round where it lies, a tile's reach either way, then to a finer grid round
	// the best of those - turned as it is - and slides it to the best of all: the fewest
	// small cuts; of places alike in that, the fewest tiles on the floor breaking the
	// matching rules (if they're counted), then the fewest tiles to buy, then the biggest
	// smallest cut piece. The pattern's generated once, far enough out for every place -
	// each place is that stretch of it moved, much quicker than generating it there
	// afresh (the Penrose rhombi's take a while, far out in the pattern).
	//
	// A search works in steps (see Step) so that a program with something to draw can
	// do some of it between frames; Run does all of it at once. The plan must stay as it
	// is while one runs.
	public sealed class PositionSearch {
		public const int SearchSteps = 13; // the first grid's places each way
		public const int RefineSteps = 7;  // the finer grid's

		private readonly FloorPlanner _planner;
		private readonly Queue<Vector2> _places = new Queue<Vector2>();
		private float _spacing;     // between the first grid's places
		private bool _refined;      // on to the finer grid
		private PatternBoard _board; // the pattern, where it lay, reaching out past every place - and its tiles that break the rules, if they're counted

		public Vector2 From; // where the pattern lay (the plan's PatternOffset)
		public PositionScore FromScore;
		public Vector2 Best;
		public PositionScore BestScore;
		public bool CountRules;
		public int Tried, Total;

		private PositionSearch(FloorPlanner planner) {
			_planner = planner;
		}

		// The pattern the search moves about.
		public PatternBoard Board => _board;

		// A search from the plan as the planner has it laid out now; null if there's
		// nothing to search - no tiles are laid.
		public static PositionSearch Start(FloorPlanner planner, bool countRules) {
			if (planner.Board.TooManyTiles || planner.Floor.Tiles.Count == 0)
				return null;
			RoomPlan plan = planner.Plan;
			var search = new PositionSearch(planner) {
				From = plan.PatternOffset,
				Best = plan.PatternOffset,
				CountRules = countRules,
				_spacing = 2.0f * plan.TileReach / (SearchSteps - 1),
				Tried = 1,
				Total = SearchSteps * SearchSteps + RefineSteps * RefineSteps - 1,
			};
			search.FromScore = search.BestScore = ScoreFloor(planner, countRules);
			// The finer grid reaches a step past the first; a place is that far each way,
			// and the pattern turns, so it's moved up to √2 times as far.
			search._board = planner.GenerateBoard((plan.TileReach + search._spacing) * Sqrt2);
			search._board.RuleBreakers = countRules ? planner.FindRuleBreakers(search._board) : new HashSet<int>();
			search.AddPlaces(search.From, SearchSteps, search._spacing);
			return search;
		}

		private const float Sqrt2 = 1.4142135623730950488016887242f;

		// A square grid of places, `steps` each way and `spacing` apart, round `middle` -
		// which has been tried already.
		private void AddPlaces(Vector2 middle, int steps, float spacing) {
			int half = steps / 2;
			for (int y = -half; y <= half; y++) {
				for (int x = -half; x <= half; x++) {
					if (x != 0 || y != 0)
						_places.Enqueue(middle + new Vector2(x, y) * spacing);
				}
			}
		}

		// Tries places until `outOfTime` says so (it's asked before each place, so one
		// is always tried per call if the first answer is no) or there are none left.
		// True once all are tried - the search is over, and Finish ends it.
		public bool Step(Func<bool> outOfTime) {
			while (_places.Count > 0 && !outOfTime()) {
				Vector2 place = _places.Dequeue();
				Tried++;
				// The pattern only goes so far (see PlanLimits.MaxPatternOffset).
				if (TilingMath.Sqrt(place.X * place.X + place.Y * place.Y) > PlanLimits.MaxPatternOffset)
					continue;
				PositionScore score = ScoreAt(place);
				if (score.Beats(BestScore)) {
					Best = place;
					BestScore = score;
				}
			}
			if (_places.Count == 0 && !_refined) {
				// The finer grid reaches the first grid's places either side of the best.
				_refined = true;
				AddPlaces(Best, RefineSteps, _spacing / (RefineSteps / 2));
			}
			return _places.Count == 0;
		}

		// How the floor comes out with the pattern slid to `place` - the search's stretch
		// of it moved there, laid out and counted, and the floor as it is left untouched.
		public PositionScore ScoreAt(Vector2 place) {
			FloorLayout laid = _planner.Lay(_board, place - From);
			return PositionScore.Of(laid.Tiles, _board.RuleBreakers, CountRules);
		}

		// How the floor laid out now does.
		public static PositionScore ScoreFloor(FloorPlanner planner, bool countRules) =>
			PositionScore.Of(planner.Floor.Tiles, planner.Board.RuleBreakers, countRules);

		// Slides the pattern to the best place found - laid out there afresh, which is
		// what's reported, and kept only if it's better than where the pattern lay. (The
		// rules can come out a little differently with the pattern generated afresh.)
		// Either way the planner has the floor laid out as it is left.
		public SearchResult Finish() {
			RoomPlan plan = _planner.Plan;
			var result = new SearchResult { From = From, Best = Best, FromScore = FromScore, ToScore = FromScore, CountRules = CountRules };
			if (BestScore.Beats(FromScore)) {
				plan.PatternOffset = Best;
				_planner.Regenerate();
				PositionScore to = ScoreFloor(_planner, CountRules);
				if (to.Beats(FromScore)) {
					result.Moved = true;
					result.ToScore = to;
					return result;
				}
				plan.PatternOffset = From;
				_planner.Regenerate();
			}
			return result;
		}

		// All of it at once: searches, and finishes.
		public SearchResult Run() {
			while (!Step(() => false)) {
			}
			return Finish();
		}
	}
}
