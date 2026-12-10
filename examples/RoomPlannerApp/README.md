# Room Planner (example app)

A Godot 4.7 (C#, .NET 8) app that lays a real floor into a room, in centimetres: a
rectangle or any drawn outline, one or two tile types (ten wood photos or plain colours),
Penrose rhombi, kites and darts, Ammann-Beenker, hats, herringbone, chevron, straight,
basket weave, ladder or windmill. It counts whole and cut tiles, flags awkward small
cuts, looks for the best position for the pattern, reckons skirting boards, keeps several
rooms and saved layouts, and exports the shopping data as Markdown and JSON.

The app is a thin Godot user interface on top of the `RoomPlanning` package (in `../../src`):
everything that is a plan, a floor or a number - pattern generation, laying and cutting the
tiles, counts, skirting, the position search, the export - is the package's, and runs
without Godot (see `../RoomPlanningConsole`). The app draws, takes input, keeps wood photos,
rooms, undo and saved files, and reports.

## Open and run

1. Install Godot 4.7.x, the .NET (mono) edition, and the .NET 8 SDK.
2. Open this folder (`examples/RoomPlannerApp`, where `project.godot` is) in Godot.
3. Press F5. The main scene is `scenes/RoomPlanner.tscn`.

From a terminal: `dotnet build` here builds the C# project; to make an exe, export the
"Room Planner" preset (`build/Room Planner.exe`).

## How it uses the package

- `RoomPlannerApp.csproj` has one `ProjectReference` to `../../src/RoomPlanning`, which
  brings in `Tilings.Core`, `Tilings.Penrose` and `Tilings.Einstein`. The root
  `RoomPlanner.sln` does not include this project, so a plain `dotnet build` of the
  repository needs no Godot.
- Each room holds a `RoomPlan` (the settings) and a `FloorPlanner` (the laid floor). The
  settings are read from and written to Godot's `ConfigFile` (`ReadState` / `WriteState`),
  which stays the format of saved plans and layouts. The app builds its drawn tiles
  (`FloorTile`, with wood texture coordinates) from the planner's `LaidTile`s.
- The package uses `System.Numerics.Vector2`; the app keeps Godot's `Vector2`.
  `scripts/TilingBridge.cs` converts between them (`ToGodot()` / `ToNumerics()`) and hooks
  the package's log (`TilingLog`) to `GD.PushWarning`.
- Exports go through `PlanExport`; the app sets `ExportOptions` (its name, `DateTime.Now`).

## Your data and the migration

User data lives in Godot's `user://` folder, here `%APPDATA%/Godot/app_userdata/Room Planner/`
(`room_planner.cfg`, `room_layouts/`, `room_plans/`). The planner began inside the game
"Squidy Defence", whose folder holds the older rooms: on the first start, when there is no
`room_planner.cfg` yet, the planner COPIES `room_planner.cfg`, `room_layouts/` and
`room_plans/` over from the sibling folder `Squidy Defence` (never moving or changing
anything there) and says so in the status line. The folder's name is the project setting
`room_planner/legacy_user_dir_name` (a `[room_planner]` section in `project.godot`). The
file format did not change, so migrated plans lay out exactly as before.
