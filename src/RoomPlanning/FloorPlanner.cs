using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Tilings;
using Tilings.Penrose;

namespace RoomPlanning {
	// One tile as laid on the floor, in the room's own coordinates (cm).
	public sealed class LaidTile {
		public int BoardId;                                         // its tile on the PatternBoard
		public int Type;                                            // 0 or 1 (see PatternInfo)
		public Vector2[] Corners;
		public Placement Placement;
		public Vector2[][] InsideParts = Array.Empty<Vector2[]>(); // a cut tile's piece(s) inside the room
		public float Area;
		public float InsideArea;
		public Vector2 PatternCenter;                               // where it is in the endless pattern (see RoomPlan.ToPattern)

		// A cut piece this small a share of its tile is fiddly to cut and easy to break.
		public bool IsSmallCut => Placement == Placement.Cut && InsideArea < Area * PlanLimits.SmallCutShare;
	}

	// The stretch of pattern under a padded room: its tiles and how they meet, which
	// of them break the matching rules (Penrose rhombi only) - and whether there would
	// be too many tiles to lay, in which case there are none.
	public sealed class PatternBoard {
		public List<BoardTile> Tiles = new List<BoardTile>();
		public List<BoardVertex> Vertices = new List<BoardVertex>();
		public HashSet<int> RuleBreakers = new HashSet<int>(); // tile ids
		public bool TooManyTiles;
	}

	// A pattern laid into a room: every tile that reaches the padded room, each sorted by
	// where it lands.
	public sealed class FloorLayout {
		public List<LaidTile> Tiles = new List<LaidTile>();
		public RoomGeometry Geometry; // the room it was laid in
		public PatternBoard Board;    // the pattern it was laid from
	}

	// Lays a plan's pattern into its room, and holds what it lays: the room's outlines,
	// the pattern's tiles and the floor made of them. After the plan changes, Regenerate
	// brings all of it up to date; the hand fixes (Penrose rhombi) change the board in
	// place, and are kept in the plan.
	public sealed class FloorPlanner {
		public RoomPlan Plan { get; }

		// The room's outlines, as last worked out (see UpdateGeometry).
		public RoomGeometry Geometry { get; private set; }

		// The pattern as last generated, and the floor as last laid.
		public PatternBoard Board { get; private set; } = new PatternBoard();
		public FloorLayout Floor { get; private set; } = new FloorLayout();

		public FloorPlanner(RoomPlan plan) {
			Plan = plan;
		}

		// Works out the room's outlines from the plan.
		public void UpdateGeometry() {
			Geometry = RoomGeometry.Of(Plan);
		}

		// Rebuilds everything from the plan: the outlines, the pattern, which of its tiles
		// break the rules, and the floor.
		public void Regenerate() {
			UpdateGeometry();
			Board = GenerateBoard();
			Relay();
		}

		// After a change to the board - hand fixes - or the outlines: which tiles break
		// the rules, and the floor laid from it again.
		public void Relay() {
			Board.RuleBreakers = FindRuleBreakers(Board);
			Floor = Lay(Board);
		}

		// The stretch of pattern under the padded room, where the plan's PatternOffset puts
		// it - for the Penrose rhombi a few tiles more all round, so circles at the edge
		// stay whole, oriented to the matching rules, with the hand fixes applied again on
		// top. `beyond` reaches that much further out. The planner's own board is left as
		// it is.
		public PatternBoard GenerateBoard(float beyond = 0.0f) {
			RoomGeometry geometry = Geometry ??= RoomGeometry.Of(Plan);
			var board = new PatternBoard();
			board.TooManyTiles = geometry.PaddedArea / Plan.MeanTileArea > PlanLimits.MaxTiles;
			if (board.TooManyTiles)
				return board;
			bool rhombs = Plan.Pattern == PatternKind.PenroseRhombs;
			Rect keep = geometry.PaddedBounds.Grow((rhombs ? 3.0f * Plan.Edge : Plan.TileReach) + beyond);
			// The generators keep tiles whose middles are within `radius` of the
			// anchor, so reach the corners of `keep`; only those inside it are kept.
			Vector2 anchor = Plan.Anchor;
			float radius = new[] { keep.Position, keep.End, new Vector2(keep.Position.X, keep.End.Y), new Vector2(keep.End.X, keep.Position.Y) }.Max(corner => corner.DistanceTo(anchor));
			if (rhombs) {
				var near = new List<PenroseTileInstance>();
				foreach (PenroseTileInstance raw in PenroseGenerator.Generate(Plan.Edge, radius, Plan.PatternOffset, PenroseGenerator.GenuineGamma)) {
					if (keep.HasPoint(Plan.ToWorld(Average(raw.Corners))))
						near.Add(raw);
				}
				(board.Tiles, board.Vertices) = PenroseTiling.Orient(near, Plan.Edge, repair: false);
				if (ApplyFixes(board))
					board.Vertices = PenroseTiling.BuildAdjacency(board.Tiles);
			}
			else {
				// The other patterns have no rules to keep: their tiles go straight on
				// the board, type 1 marked as IsThin.
				foreach (FloorPatterns.Tile tile in GeneratePattern(radius)) {
					Vector2 middle = Average(tile.Corners);
					if (keep.HasPoint(Plan.ToWorld(middle)))
						board.Tiles.Add(new BoardTile { Id = board.Tiles.Count, IsThin = tile.Type == 1, Corners = tile.Corners, Center = middle });
				}
			}
			return board;
		}

		// The tiles of any pattern but the Penrose rhombs (which PenroseGenerator makes),
		// whose middles are within `radius` of the anchor.
		public List<FloorPatterns.Tile> GeneratePattern(float radius) => Plan.Pattern switch {
			PatternKind.KitesAndDarts => FloorPatterns.KitesAndDarts(Plan.KiteSide, Plan.PatternOffset, radius),
			PatternKind.AmmannBeenker => FloorPatterns.AmmannBeenker(Plan.SquareEdge, Plan.PatternOffset, radius),
			PatternKind.Hats => FloorPatterns.Hats(Plan.HatSide, Plan.PatternOffset, radius),
			PatternKind.Herringbone => FloorPatterns.Herringbone(Plan.PlankShort, Plan.PlankLong, Plan.HerringboneCourses, Plan.PatternOffset, radius),
			PatternKind.Chevron => FloorPatterns.Chevron(Plan.PlankShort, Plan.PlankLong, Plan.ChevronAngle, Plan.PatternOffset, radius),
			PatternKind.Straight => FloorPatterns.Straight(Plan.PlankShort, Plan.PlankLong, PatternCatalog.StaggerParts[(int)Plan.Stagger], Plan.PatternOffset, radius),
			PatternKind.BasketWeave => FloorPatterns.BasketWeave(Plan.BasketWidth, Plan.BasketPlanks, Plan.PatternOffset, radius),
			PatternKind.Ladder => FloorPatterns.Ladder(Plan.PlankShort, Plan.PlankLong, Plan.PatternOffset, radius),
			PatternKind.Windmill => FloorPatterns.Windmill(Plan.PlankShort, Plan.PlankLong, Plan.PatternOffset, radius),
			_ => throw new InvalidOperationException("The Penrose rhombi come from PenroseGenerator."),
		};

		// The ids of the board's tiles that break the matching rules - which only the
		// Penrose rhombi have.
		public HashSet<int> FindRuleBreakers(PatternBoard board) {
			if (Plan.Pattern != PatternKind.PenroseRhombs)
				return new HashSet<int>();
			var instances = new List<PenroseTileInstance>(board.Tiles.Count);
			foreach (BoardTile tile in board.Tiles)
				instances.Add(new PenroseTileInstance { Kind = tile.IsThin ? TileKind.Thin : TileKind.Thick, Corners = tile.Corners });
			return PenroseTileRules.FindProblemTiles(instances, Plan.Edge);
		}

		// Lays the board's pattern into the room, sorting each tile by where it lands: the
		// floor reaches the expansion gap's line, short of the walls, and the tiles are cut
		// to it. The board can be laid `shifted` back by that much (see PositionSearch).
		// Nothing of the planner's own is changed.
		public FloorLayout Lay(PatternBoard board, Vector2 shifted = default) {
			RoomGeometry geometry = Geometry ??= RoomGeometry.Of(Plan);
			var layout = new FloorLayout { Geometry = geometry, Board = board };
			Vector2[] padded = geometry.Padded, lay = geometry.Lay;
			Rect paddedBounds = geometry.PaddedBounds, layBounds = geometry.LayBounds;
			foreach (BoardTile boardTile in board.Tiles) {
				var corners = new Vector2[boardTile.Corners.Length];
				for (int i = 0; i < corners.Length; i++)
					corners[i] = Plan.ToWorld(boardTile.Corners[i] - shifted);
				Rect bounds = RoomOutline.BoundsOf(corners);
				if (!bounds.Intersects(paddedBounds) || !FloorGeometry.Overlaps(corners, padded))
					continue;
				var tile = new LaidTile {
					BoardId = boardTile.Id,
					Type = boardTile.IsThin ? 1 : 0,
					Corners = corners,
					Area = FloorGeometry.PieceArea(corners), // as precise as its pieces' areas, to tell what's missing from it
					PatternCenter = Plan.ToPattern(Average(boardTile.Corners) - shifted),
				};
				if (FloorGeometry.LiesInside(corners, bounds, lay, layBounds)) {
					tile.Placement = Placement.Whole;
					tile.InsideArea = tile.Area;
				}
				else {
					// The tile's pieces inside the room - but not slivers: rounding artifacts
					// of a corner or side touching a wall, not pieces anyone would cut.
					var parts = new List<Vector2[]>();
					float inside = 0.0f;
					if (bounds.Intersects(layBounds)) {
						foreach (Vector2[] part in Clip.Intersect(corners, lay)) {
							float area = FloorGeometry.PieceArea(part);
							if (area < FloorGeometry.Sliver)
								continue;
							parts.Add(part);
							inside += area;
						}
					}
					// Missing this little, a tile is one lying right along the walls.
					if (inside < FloorGeometry.Sliver) {
						tile.Placement = Placement.Outside;
					}
					else if (inside > tile.Area - FloorGeometry.Sliver) {
						tile.Placement = Placement.Whole;
						tile.InsideArea = tile.Area;
					}
					else {
						tile.Placement = Placement.Cut;
						tile.InsideParts = parts.ToArray();
						tile.InsideArea = inside;
					}
				}
				layout.Tiles.Add(tile);
			}
			return layout;
		}

		// The average of some points - a tile's middle, from its corners.
		public static Vector2 Average(Vector2[] points) {
			Vector2 sum = Vector2.Zero;
			foreach (Vector2 p in points)
				sum += p;
			return new Vector2(sum.X / points.Length, sum.Y / points.Length);
		}

		// --- Hand fixes (Penrose rhombi) -------------------------------------------------

		// Turns a tile round (180 degrees) - same shape, same place, but its two decorated
		// corners swap, and so do the rules its sides follow. Whether the board changed (it
		// has, unless there's no such tile); the floor is laid again, and the change kept
		// as a fix.
		public bool TurnTile(int boardId) {
			if (boardId < 0 || boardId >= Board.Tiles.Count)
				return false;
			return Fix(() => {
				Vector2[] c = Board.Tiles[boardId].Corners;
				Board.Tiles[boardId].Corners = new[] { c[2], c[3], c[0], c[1] };
				return true;
			});
		}

		// Rotates the circle of three tiles (two thin, one thick) at one of the tile's
		// corners - re-lays them the other way round in the hexagon they fill (see
		// PenroseTiling.TryFlipCircleTriplet). Whether there was one.
		public bool RotateCircle(int boardId) {
			if (boardId < 0 || boardId >= Board.Tiles.Count)
				return false;
			return Fix(() => {
				foreach (int vertexId in Board.Tiles[boardId].VertexIds) {
					if (PenroseTiling.TryFlipCircleTriplet(Board.Tiles, Board.Vertices, vertexId))
						return true;
				}
				return false;
			});
		}

		// One of the "try every" passes, tried only where tiles break the rules (see
		// PenroseTiling.TryFlipAllCircleTriplets' onlyTouching): `pass` is given the tiles
		// that do, and returns how many it changed - which is what this returns, the change
		// kept as a fix if there was one.
		public int RunPass(Func<HashSet<int>, int> pass) {
			HashSet<int> breakers = Board.RuleBreakers;
			int changed = 0;
			Fix(() => (changed = pass(breakers)) > 0);
			return changed;
		}

		// Takes back the last fix. The board isn't changed - Regenerate lays it afresh
		// without. Whether there was one.
		public bool UndoLastFix() {
			if (Plan.Fixes.Count == 0)
				return false;
			Plan.Fixes.RemoveAt(Plan.Fixes.Count - 1);
			return true;
		}

		// Runs one change to the pattern - a click's fix, or one of the "try every" passes
		// - and keeps whatever it changed as a fix. `change` returns whether it did
		// anything.
		private bool Fix(Func<bool> change) {
			var before = new (bool IsThin, Vector2[] Corners)[Board.Tiles.Count];
			for (int i = 0; i < before.Length; i++)
				before[i] = (Board.Tiles[i].IsThin, (Vector2[])Board.Tiles[i].Corners.Clone()); // copied: a change may rework the corners in place
			if (!change())
				return false;
			List<TileEdit> edits = RecordEdits(before);
			if (edits.Count > 0)
				Plan.Fixes.Add(edits);
			Board.Vertices = PenroseTiling.BuildAdjacency(Board.Tiles);
			Relay();
			return true;
		}

		// What a change did, as fixes: a tile that kept its place but was turned round is
		// a fix of its own; tiles that changed shape together only make sense as a group,
		// re-applied all at once or not at all.
		private List<TileEdit> RecordEdits((bool IsThin, Vector2[] Corners)[] before) {
			var turned = new List<int>();
			var reshaped = new List<int>();
			for (int i = 0; i < Board.Tiles.Count; i++) {
				BoardTile tile = Board.Tiles[i];
				Vector2[] now = tile.Corners;
				if (tile.IsThin == before[i].IsThin && now.SequenceEqual(before[i].Corners))
					continue;
				bool samePlace = tile.IsThin == before[i].IsThin && now.All(before[i].Corners.Contains);
				(samePlace ? turned : reshaped).Add(i);
			}

			var edits = new List<TileEdit>();
			foreach (int id in turned)
				edits.Add(MakeEdit(new List<int> { id }, before));

			// Reshaped tiles that share a corner, before or after, belong together.
			var group = new Dictionary<int, int>();
			foreach (int id in reshaped)
				group[id] = id;
			int Root(int id) => group[id] == id ? id : group[id] = Root(group[id]);
			var cornerOwner = new Dictionary<Vector2, int>();
			foreach (int id in reshaped) {
				foreach (Vector2 corner in before[id].Corners.Concat(Board.Tiles[id].Corners)) {
					if (cornerOwner.TryGetValue(corner, out int other))
						group[Root(id)] = Root(other);
					else
						cornerOwner[corner] = id;
				}
			}
			foreach (IGrouping<int, int> together in reshaped.GroupBy(Root))
				edits.Add(MakeEdit(together.ToList(), before));
			return edits;
		}

		private TileEdit MakeEdit(List<int> ids, (bool IsThin, Vector2[] Corners)[] before) => new TileEdit {
			OldCenters = ids.Select(id => Plan.ToPattern(Average(before[id].Corners))).ToArray(),
			NewThin = ids.Select(id => Board.Tiles[id].IsThin).ToArray(),
			NewCorners = ids.Select(id => Board.Tiles[id].Corners.Select(Plan.ToPattern).ToArray()).ToArray(),
		};

		// Re-applies every fix, oldest first, to a freshly generated pattern. Each finds
		// its tiles again by where their centers sit in the endless pattern, and is
		// skipped if they aren't all there (outside this stretch of it, say) - but kept,
		// for when they are again. New corners are put exactly on the corners already
		// there, so a fixed tile meets its neighbors edge to edge.
		private bool ApplyFixes(PatternBoard board) {
			if (Plan.Fixes.Count == 0)
				return false;
			var centers = new PointIndex<int>();
			var corners = new PointIndex<Vector2>();
			foreach (BoardTile tile in board.Tiles) {
				centers.Add(Plan.ToPattern(tile.Center), tile.Id);
				foreach (Vector2 corner in tile.Corners)
					corners.Add(Plan.ToPattern(corner), corner);
			}
			bool applied = false;
			foreach (List<TileEdit> fix in Plan.Fixes) {
				foreach (TileEdit edit in fix) {
					var ids = new int[edit.OldCenters.Length];
					bool found = true;
					for (int k = 0; k < ids.Length && found; k++)
						found = centers.TryFind(edit.OldCenters[k], out ids[k]);
					if (!found || ids.Distinct().Count() != ids.Length)
						continue;
					for (int k = 0; k < ids.Length; k++) {
						BoardTile tile = board.Tiles[ids[k]];
						centers.Remove(Plan.ToPattern(tile.Center), ids[k]);
						tile.IsThin = edit.NewThin[k];
						tile.Corners = edit.NewCorners[k].Select(p => corners.TryFind(p, out Vector2 existing) ? existing : corners.AddAndReturn(p, Plan.FromPattern(p))).ToArray();
						tile.Center = Average(tile.Corners);
						centers.Add(Plan.ToPattern(tile.Center), ids[k]);
					}
					applied = true;
				}
			}
			return applied;
		}

		// Points in pattern coordinates (tile edges as units), found again within a small
		// tolerance - no two distinct tile corners, or tile centers, are ever nearly that
		// close.
		private sealed class PointIndex<T> {
			private const float Cell = 0.25f;
			private const float Tolerance = 0.05f;
			private readonly Dictionary<(int, int), List<(Vector2 Point, T Value)>> _cells = new Dictionary<(int, int), List<(Vector2, T)>>();

			private static (int, int) CellOf(Vector2 p) => (TilingMath.FloorToInt(p.X / Cell), TilingMath.FloorToInt(p.Y / Cell));

			public void Add(Vector2 point, T value) {
				if (!_cells.TryGetValue(CellOf(point), out List<(Vector2, T)> entries))
					_cells[CellOf(point)] = entries = new List<(Vector2, T)>();
				entries.Add((point, value));
			}

			public T AddAndReturn(Vector2 point, T value) {
				Add(point, value);
				return value;
			}

			public void Remove(Vector2 point, T value) {
				if (_cells.TryGetValue(CellOf(point), out List<(Vector2 Point, T Value)> entries))
					entries.RemoveAll(e => EqualityComparer<T>.Default.Equals(e.Value, value) && e.Point.DistanceTo(point) < Tolerance);
			}

			public bool TryFind(Vector2 point, out T value) {
				(int cx, int cy) = CellOf(point);
				float best = Tolerance;
				value = default;
				bool found = false;
				for (int dy = -1; dy <= 1; dy++) {
					for (int dx = -1; dx <= 1; dx++) {
						if (!_cells.TryGetValue((cx + dx, cy + dy), out List<(Vector2 Point, T Value)> entries))
							continue;
						foreach ((Vector2 p, T v) in entries) {
							float d = p.DistanceTo(point);
							if (d < best) {
								best = d;
								value = v;
								found = true;
							}
						}
					}
				}
				return found;
			}
		}
	}
}
