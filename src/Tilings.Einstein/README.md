# Tilings.Einstein

The "hat" aperiodic monotile (Smith, Myers, Kaplan, Goodman-Strauss): one 13-sided tile, and
its mirror image, that tiles the plane only without repeating. Depends on `Tilings.Core`.

- `HatTiling.Generate(hatUnit, radius, random)` - hats as `BoardTile`s (14 corners, the 14th
  a straight angle so that neighbours meet edge to edge), around the origin. The `Random` is
  asked for the few free choices; pass a seeded one for a repeatable result.
- `HatGenerator` - the metatile substitution that makes the pattern.
- `HatMorph` - the Tile(a,b) family: morphing the hat's shape.

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Tilings;
using Tilings.Einstein;

List<BoardTile> hats = HatTiling.Generate(hatUnit: 6.0f, radius: 100.0f, new Random(1));
Console.WriteLine($"{hats.Count} hats, {hats.Count(h => h.IsMirrored)} mirrored");
```
