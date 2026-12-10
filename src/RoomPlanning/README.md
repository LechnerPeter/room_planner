# RoomPlanning

Lay a floor in a room without a game engine. Depends on `Tilings.Core`, `Tilings.Penrose`,
`Tilings.Einstein` and the NuGet package Clipper2 (Boost Software License 1.0). Lengths are
centimetres, vectors `System.Numerics.Vector2`.

Key types:

- `RoomPlan` - everything a plan is: room (a rectangle, or drawn corners), padding, expansion
  gap, doorways, the pattern (`PatternKind`: Penrose rhombi, kites and darts, Ammann-Beenker,
  hats, herringbone, chevron, straight, basket weave, ladder, windmill) with its sizes,
  rotation and offset, and the two tile materials. Also its rules: `Slide`, `Clone`, ...
- `FloorPlanner` - lays a plan: `Regenerate()` makes the pattern for the room and cuts it
  to the walls (`Floor`, `Board`, `Geometry`); `TurnTile`, `RotateCircle`, `RunPass`,
  `UndoLastFix` are the Penrose hand fixes.
- `FloorReport`, `Skirting`, `RoomSummary`, `TileGeometry` - what the floor takes: whole and
  cut tiles per type, small cuts, areas bought and laid, skirting boards, a shopping list.
- `PositionSearch` - slides the pattern to where it needs the fewest small cuts
  (`Run()`, or `Step(outOfTime)` between frames of a user interface).
- `PlanExport`, `JObject`/`JArray`, `JsonText`, `ExportOptions` - the export as JSON and as
  a Markdown shopping list; the clock and the program's name come from `ExportOptions`.
- Building blocks: `Clip` (polygon intersection and offsetting, Godot-exact), `Rect`,
  `RoomOutline`, `RoomGeometry`, `FloorPatterns`, `PlanLimits`, `PatternCatalog`.

```csharp
using System;
using RoomPlanning;

var plan = new RoomPlan { Pattern = PatternKind.Herringbone, RoomWidth = 400, RoomDepth = 300, PlankWidth = 7, PlankLength = 42 };
var planner = new FloorPlanner(plan);
planner.Regenerate();
FloorReport report = FloorReport.Of(plan, planner.Floor);
Console.WriteLine($"{report.Whole} whole, {report.Cut} cut, {report.ToBuy} to buy");

PositionSearch.Start(planner, countRules: false)?.Run();   // slides the pattern to a better place

JObject data = PlanExport.PlanData(planner, withLayout: false, "Living room");
string markdown = PlanExport.ShoppingMarkdown(planner, data, "Living room");
string json = JsonText.Layout(data);
```

A complete program is in `examples/RoomPlanningConsole`. The numbers match the Room Planner
app's bit for bit; see the repository README for what that takes.
