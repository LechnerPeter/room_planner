# Tilings.Core

The shared base of the tiling packages: no Godot, no dependencies.

- `BoardTile`, `BoardVertex`, `BoardTopology` - a tiling as tiles (corners, neighbours) and the
  vertices where they meet, with checks (`BoardTopology.Validate`).
- `PolygonMath` - area, containment, distances for `System.Numerics.Vector2` polygons.
- `TilingMath`, `VectorMath` - the float helpers the packages use, with Godot's exact
  arithmetic (`PosMod`, `DegToRad`, `Vector2.Rotated`, `Angle`, `Normalized`, ...), so that
  results match Godot bit for bit.
- `TilingLog.Warning` - where the packages send warnings (default: `Debug.WriteLine`). Point
  it at your own log.

```csharp
using System;
using System.Numerics;
using Tilings;

TilingLog.Warning = message => Console.Error.WriteLine(message);
Vector2[] square = { new Vector2(0, 0), new Vector2(10, 0), new Vector2(10, 10), new Vector2(0, 10) };
float area = PolygonMath.SignedArea(square);                              // 100
Vector2 turned = new Vector2(1, 0).Rotated(TilingMath.DegToRad(90.0f));   // as Godot computes it
```
