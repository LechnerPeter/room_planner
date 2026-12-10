# Room Planner

Plain .NET packages for laying a floor in a room, plus two example programs. The packages
know nothing about Godot or any other engine; the Room Planner app in `examples/` is a
Godot user interface on top of them.

## Layout

| Folder | What it is |
|---|---|
| `src/Tilings.Core` | Board tiles, vertices and adjacency, polygon maths, Godot-exact float helpers, `TilingLog` |
| `src/Tilings.Penrose` | Penrose (P3) rhombus tilings, their matching rules and hand fixes |
| `src/Tilings.Einstein` | The "hat" aperiodic monotile |
| `src/RoomPlanning` | Floor patterns, room outlines, laying and cutting, counts, skirting, position search, JSON and Markdown export |
| `tests/Tilings.Tests` | Parity checks of the tilings against data recorded from Godot (147 cases) |
| `tests/RoomPlanning.Tests` | Golden and unit checks of `RoomPlanning` (about 200 checks) |
| `examples/RoomPlanningConsole` | `RoomPlanning` used from a console program |
| `examples/RoomPlannerApp` | The Room Planner, a Godot 4.7 (C#) app |

Each package has its own README in its folder. All lengths are centimetres, vectors are
`System.Numerics.Vector2`, nothing reads the clock, the culture or the disk behind your back.

## Build and test

Needs the .NET 8 SDK (the tests prefer a .NET 9 runtime, see below). No Godot.

    dotnet build RoomPlanner.sln
    dotnet run --project tests/Tilings.Tests
    dotnet run --project tests/RoomPlanning.Tests
    dotnet pack RoomPlanner.sln -o packs        # one .nupkg per package

Both test programs are plain console programs (no test framework): a line per check, a
summary, a non-zero exit code on failure.

## Examples

    dotnet run --project examples/RoomPlanningConsole -- out

lays a Penrose floor and a herringbone floor in an L-shaped room, prints tile counts, areas
and waste, and writes the export JSON and shopping list Markdown into `out/`.

The Room Planner app is a Godot project (not in `RoomPlanner.sln`, so the repository builds
without Godot): open `examples/RoomPlannerApp` in Godot 4.7 (.NET) and press F5. See its README.

## Same numbers as Godot

The app used to hold all of this logic itself and the people who use it have saved floor
plans: a pattern offset and hand fixes only stay valid if every tile comes out exactly as
before. So the packages reproduce Godot's float arithmetic and algorithms bit for bit, and
the tests hold them to it:

- **Polygon clipping and offsetting** use Clipper2 1.5.4, the version bundled with Godot 4.7.
  Godot's C++ `ClipperD(5)` scales coordinates by 2^17 (the power of two above 10^5), while
  the C# `ClipperD` scales by 10^5, which puts results on a different grid. `Clip.Intersect`
  therefore does it by hand on a `Clipper64` (scale by 2^17, round half away from zero,
  `PreserveCollinear` off, even-odd). Do not "simplify" it to `ClipperD`.
- **JSON numbers** are written as Godot's `Json.Stringify` writes them: 14 significant digits,
  trailing zeros dropped but one (`2.5`, `3.0`), `0.0` for zero, `null` for NaN. `JsonText`
  does this itself and does not depend on the culture.
- **Maths helpers** (`PosMod`, `Rotated`, `Angle`, `Rect2` rules, ...) are ported with Godot's
  operation order.
- **Runtime caveat**: `MathF.SinCos`, which a rotation is built on, differs in the last bits
  between .NET 8.0 and 9.0. Godot 4.7's host runs the newest runtime installed (here 9.x), so
  turned floors are bit-identical to the app's only under the same runtime.
  `tests/RoomPlanning.Tests` rolls forward to the latest runtime and says so if its
  `MathF.SinCos` is not the one the golden files were recorded with.
- Markdown line breaks are the platform's (`Environment.NewLine`), as the app always wrote them.

The golden files in `tests/RoomPlanning.Tests/golden` were recorded from the app's headless
test run on synthetic plans (no one's real rooms): the plan as input, and the floor tile by
tile, the numbers, the export JSON and Markdown (fixed clock) and a position search as text.

## Dependencies and licences

`RoomPlanning` depends on the NuGet package [Clipper2](https://www.angusj.com/clipper2/Docs/Overview.htm)
(Boost Software License 1.0). Nothing else is needed.
