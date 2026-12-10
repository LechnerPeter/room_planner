# Golden: floor plan and shopping data - Windmill

Exported from the Room Planner (Squidy Defence) on 2025-01-15 10:30. Lengths in cm, areas in m² unless marked cm², angles in degrees.

## Room

- 330 × 210 cm, floor area 6.93 m².
- Laid as a windmill: four 10 × 60 cm planks round each 50 cm square insert, making 70 cm squares laid in a grid.

## Tile types

| Tile | Material | Color | Shape | Sides, going round | Corner angles, going round | Area each |
|---|---|---|---|---|---|---|
| Plank | Oak | #D6AB70 | rectangle | 60, 10, 60, 10 cm | 90°, 90°, 90°, 90° | 600.0 cm² |
| Square insert | Walnut | #61402B | square | 50, 50, 50, 50 cm | 90°, 90°, 90°, 90° | 2500.0 cm² |

Each tile type's exact outline is `outline_cm` in its `tile_types` entry in the data below.

## Quantities

| Tile | Whole tiles | Tiles to cut | Tiles to buy | Floor covered | Tile area bought | Off-cut waste | Small cuts |
|---|---|---|---|---|---|---|---|
| Plank (Oak) | 44 | 32 | **76** | 3.48 m² | 4.56 m² | 1.08 m² | 0 |
| Square insert (Walnut) | 8 | 16 | **24** | 3.45 m² | 6.00 m² | 2.55 m² | 4 |
| All | 52 | 48 | **100** | 6.93 m² | 10.56 m² | 3.63 m² | 4 |

## Skirting

- 10.80 m of skirting: 10.80 m of wall, no doorways entered.
- **5** boards of 240 cm, with 10% added for the cuts.
- 4 inside corners and 0 outside corners (jutting into the room), each a mitre cut or a corner piece.

## Assumptions

- Every tile that has to be cut is counted as one whole tile to buy; off-cuts are not reused anywhere else.
- No spare tiles and no allowance for breakage or cutting mistakes are included.
- Tiles are cut exactly at the wall lines: no expansion gap or joint width between tiles is modeled.
- A small cut keeps less than 20% of its tile - fiddly to cut and easy to break.
- Four planks lie round each square insert - a tile of its own, as long on each side as a plank's length less its width - making squares as long on each side as a plank's length plus its width, laid in a grid.

## Cut pieces

48 tiles have to be cut to fit along the walls. Each is listed in `cut_pieces` in the data below: its tile type, how much of it stays on the floor, which walls it is cut along, and the shape that stays - corners in cm from the room's top-left corner as drawn, x along the 330 cm width and y along the 210 cm depth.

## Data

```json
{
  "about": "A floor plan of the room \"Golden\" from the Room Planner in Squidy Defence: a rectangular room, tiled with a windmill lay: four planks round each square insert, turning like a windmill's sails, the squares they make laid in a grid. For a shopping list use tile_types (what each tile is, and how many to buy), totals, and skirting (the boards along the walls); cut_pieces lists every tile that has to be cut to fit along the walls.",
  "room_name": "Golden",
  "exported_at": "2025-01-15T10:30:00",
  "units": {
    "length": "cm",
    "area": "m² for keys ending in _m2, cm² for keys ending in _cm2",
    "angle": "degrees",
    "coordinates": "cm from the room's top-left corner as drawn in the planner: x along the width, y along the depth"
  },
  "room": {
    "shape": "rectangle",
    "width_cm": 330.0,
    "depth_cm": 210.0,
    "floor_area_m2": 6.93,
    "perimeter_cm": 1080.0,
    "expansion_gap_cm": 0.0,
    "laid_floor_area_m2": 6.93,
    "corners_cm": [[0.0,0.0],[330.0,0.0],[330.0,210.0],[0.0,210.0]],
    "walls": [
      {"wall":"top","from_cm":[0.0,0.0],"to_cm":[330.0,0.0],"length_cm":330.0},
      {"wall":"right","from_cm":[330.0,0.0],"to_cm":[330.0,210.0],"length_cm":210.0},
      {"wall":"bottom","from_cm":[330.0,210.0],"to_cm":[0.0,210.0],"length_cm":330.0},
      {"wall":"left","from_cm":[0.0,210.0],"to_cm":[0.0,0.0],"length_cm":210.0}
    ],
    "expansion_gap_note": "The floor stops expansion_gap_cm short of every wall (0: it reaches the walls); laid_floor_area_m2 is the area inside that line, which the tiles cover."
  },
  "layout": {
    "pattern": "a windmill lay: four planks round each square insert, turning like a windmill's sails, the squares they make laid in a grid",
    "pattern_id": "windmill",
    "plank_width_cm": 10.0,
    "plank_length_cm": 60.0,
    "insert_side_cm": 50.0,
    "pattern_rotation_deg": 0.0,
    "pattern_offset_cm": [0.0,0.0]
  },
  "tile_types": [
    {
      "id": "plank",
      "name": "Plank",
      "material": "Oak",
      "wood_species": "oak",
      "color_hex": "#D6AB70",
      "shape": "rectangle",
      "width_cm": 10.0,
      "length_cm": 60.0,
      "sides_cm": [60.0,10.0,60.0,10.0],
      "corner_angles_deg": [90.0,90.0,90.0,90.0],
      "outline_cm": [[0.0,0.0],[60.0,0.0],[60.0,10.0],[0.0,10.0]],
      "outline_note": "One tile's corners going round, as cut: sides_cm[i] runs from corner i to the next, corner_angles_deg[i] is the angle inside corner i.",
      "area_cm2": 600.0,
      "whole_tiles": 44,
      "tiles_to_cut": 32,
      "tiles_to_buy": 76,
      "small_cuts": 0,
      "floor_area_covered_m2": 3.48,
      "tile_area_bought_m2": 4.56,
      "offcut_waste_m2": 1.08
    },
    {
      "id": "insert",
      "name": "Square insert",
      "material": "Walnut",
      "wood_species": "walnut",
      "color_hex": "#61402B",
      "shape": "square",
      "length_cm": 50.0,
      "width_cm": 50.0,
      "sides_cm": [50.0,50.0,50.0,50.0],
      "corner_angles_deg": [90.0,90.0,90.0,90.0],
      "outline_cm": [[0.0,0.0],[50.0,0.0],[50.0,50.0],[0.0,50.0]],
      "outline_note": "One tile's corners going round, as cut: sides_cm[i] runs from corner i to the next, corner_angles_deg[i] is the angle inside corner i.",
      "area_cm2": 2500.0,
      "whole_tiles": 8,
      "tiles_to_cut": 16,
      "tiles_to_buy": 24,
      "small_cuts": 4,
      "floor_area_covered_m2": 3.45,
      "tile_area_bought_m2": 6.0,
      "offcut_waste_m2": 2.55
    }
  ],
  "totals": {
    "whole_tiles": 52,
    "tiles_to_cut": 48,
    "tiles_to_buy": 100,
    "small_cuts": 4,
    "floor_area_covered_m2": 6.93,
    "tile_area_bought_m2": 10.56,
    "offcut_waste_m2": 3.63,
    "offcut_waste_share": 0.344
  },
  "skirting": {
    "wall_length_cm": 1080.0,
    "doorways_cm": 0.0,
    "skirting_length_cm": 1080.0,
    "board_length_cm": 240.0,
    "cutting_allowance_share": 0.1,
    "boards_to_buy": 5,
    "inside_corners": 4,
    "outside_corners": 0,
    "note": "Skirting runs along every wall except across the doorways (doorways_cm: the door openings' widths, added up). boards_to_buy is skirting_length_cm plus cutting_allowance_share for the cuts, in boards of board_length_cm, rounded up. Inside corners are ordinary room corners; outside corners jut into the room. Each corner takes a mitre cut, or a corner piece in clip-on systems."
  },
  "assumptions": [
    "Every tile that has to be cut is counted as one whole tile to buy; off-cuts are not reused anywhere else.",
    "No spare tiles and no allowance for breakage or cutting mistakes are included.",
    "Tiles are cut exactly at the wall lines: no expansion gap or joint width between tiles is modeled.",
    "A small cut keeps less than 20% of its tile - fiddly to cut and easy to break.",
    "Four planks lie round each square insert - a tile of its own, as long on each side as a plank's length less its width - making squares as long on each side as a plank's length plus its width, laid in a grid."
  ],
  "cut_pieces": [
    {"tile_type":"plank","kept_area_cm2":250.0,"kept_share":0.417,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[25.0,25.0],[15.0,25.0],[15.0,0.0],[25.0,0.0]]]},
    {"tile_type":"plank","kept_area_cm2":250.0,"kept_share":0.417,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[25.0,35.0],[0.0,35.0],[0.0,25.0],[25.0,25.0]]]},
    {"tile_type":"insert","kept_area_cm2":375.0,"kept_share":0.15,"small_cut":true,"walls":["top","left"],"kept_shape_cm":[[[15.0,25.0],[0.0,25.0],[0.0,0.0],[15.0,0.0]]]},
    {"tile_type":"plank","kept_area_cm2":250.0,"kept_share":0.417,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[95.0,25.0],[85.0,25.0],[85.0,0.0],[95.0,0.0]]]},
    {"tile_type":"plank","kept_area_cm2":350.0,"kept_share":0.583,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[35.0,35.0],[25.0,35.0],[25.0,0.0],[35.0,0.0]]]},
    {"tile_type":"insert","kept_area_cm2":1250.0,"kept_share":0.5,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[85.0,25.0],[35.0,25.0],[35.0,0.0],[85.0,0.0]]]},
    {"tile_type":"plank","kept_area_cm2":250.0,"kept_share":0.417,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[165.0,25.0],[155.0,25.0],[155.0,0.0],[165.0,0.0]]]},
    {"tile_type":"plank","kept_area_cm2":350.0,"kept_share":0.583,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[105.0,35.0],[95.0,35.0],[95.0,0.0],[105.0,0.0]]]},
    {"tile_type":"insert","kept_area_cm2":1250.0,"kept_share":0.5,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[155.0,25.0],[105.0,25.0],[105.0,0.0],[155.0,0.0]]]},
    {"tile_type":"plank","kept_area_cm2":250.0,"kept_share":0.417,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[235.0,25.0],[225.0,25.0],[225.0,0.0],[235.0,0.0]]]},
    {"tile_type":"plank","kept_area_cm2":350.0,"kept_share":0.583,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[175.0,35.0],[165.0,35.0],[165.0,0.0],[175.0,0.0]]]},
    {"tile_type":"insert","kept_area_cm2":1250.0,"kept_share":0.5,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[225.0,25.0],[175.0,25.0],[175.0,0.0],[225.0,0.0]]]},
    {"tile_type":"plank","kept_area_cm2":250.0,"kept_share":0.417,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[305.0,25.0],[295.0,25.0],[295.0,0.0],[305.0,0.0]]]},
    {"tile_type":"plank","kept_area_cm2":350.0,"kept_share":0.583,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[245.0,35.0],[235.0,35.0],[235.0,0.0],[245.0,0.0]]]},
    {"tile_type":"insert","kept_area_cm2":1250.0,"kept_share":0.5,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[295.0,25.0],[245.0,25.0],[245.0,0.0],[295.0,0.0]]]},
    {"tile_type":"plank","kept_area_cm2":150.0,"kept_share":0.25,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,35.0],[315.0,35.0],[315.0,25.0],[330.0,25.0]]]},
    {"tile_type":"plank","kept_area_cm2":350.0,"kept_share":0.583,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[315.0,35.0],[305.0,35.0],[305.0,0.0],[315.0,0.0]]]},
    {"tile_type":"insert","kept_area_cm2":375.0,"kept_share":0.15,"small_cut":true,"walls":["top","right"],"kept_shape_cm":[[[330.0,25.0],[315.0,25.0],[315.0,0.0],[330.0,0.0]]]},
    {"tile_type":"plank","kept_area_cm2":150.0,"kept_share":0.25,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[15.0,45.0],[0.0,45.0],[0.0,35.0],[15.0,35.0]]]},
    {"tile_type":"plank","kept_area_cm2":250.0,"kept_share":0.417,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[25.0,105.0],[0.0,105.0],[0.0,95.0],[25.0,95.0]]]},
    {"tile_type":"insert","kept_area_cm2":750.0,"kept_share":0.3,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[15.0,95.0],[0.0,95.0],[0.0,45.0],[15.0,45.0]]]},
    {"tile_type":"plank","kept_area_cm2":250.0,"kept_share":0.417,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,45.0],[305.0,45.0],[305.0,35.0],[330.0,35.0]]]},
    {"tile_type":"plank","kept_area_cm2":150.0,"kept_share":0.25,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,105.0],[315.0,105.0],[315.0,95.0],[330.0,95.0]]]},
    {"tile_type":"insert","kept_area_cm2":750.0,"kept_share":0.3,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,95.0],[315.0,95.0],[315.0,45.0],[330.0,45.0]]]},
    {"tile_type":"plank","kept_area_cm2":150.0,"kept_share":0.25,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[15.0,115.0],[0.0,115.0],[0.0,105.0],[15.0,105.0]]]},
    {"tile_type":"plank","kept_area_cm2":250.0,"kept_share":0.417,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[25.0,175.0],[0.0,175.0],[0.0,165.0],[25.0,165.0]]]},
    {"tile_type":"insert","kept_area_cm2":750.0,"kept_share":0.3,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[15.0,165.0],[0.0,165.0],[0.0,115.0],[15.0,115.0]]]},
    {"tile_type":"plank","kept_area_cm2":250.0,"kept_share":0.417,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,115.0],[305.0,115.0],[305.0,105.0],[330.0,105.0]]]},
    {"tile_type":"plank","kept_area_cm2":150.0,"kept_share":0.25,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,175.0],[315.0,175.0],[315.0,165.0],[330.0,165.0]]]},
    {"tile_type":"insert","kept_area_cm2":750.0,"kept_share":0.3,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,165.0],[315.0,165.0],[315.0,115.0],[330.0,115.0]]]},
    {"tile_type":"plank","kept_area_cm2":150.0,"kept_share":0.25,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[15.0,185.0],[0.0,185.0],[0.0,175.0],[15.0,175.0]]]},
    {"tile_type":"plank","kept_area_cm2":350.0,"kept_share":0.583,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[25.0,210.0],[15.0,210.0],[15.0,175.0],[25.0,175.0]]]},
    {"tile_type":"insert","kept_area_cm2":375.0,"kept_share":0.15,"small_cut":true,"walls":["bottom","left"],"kept_shape_cm":[[[15.0,210.0],[0.0,210.0],[0.0,185.0],[15.0,185.0]]]},
    {"tile_type":"plank","kept_area_cm2":350.0,"kept_share":0.583,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[95.0,210.0],[85.0,210.0],[85.0,175.0],[95.0,175.0]]]},
    {"tile_type":"plank","kept_area_cm2":250.0,"kept_share":0.417,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[35.0,210.0],[25.0,210.0],[25.0,185.0],[35.0,185.0]]]},
    {"tile_type":"insert","kept_area_cm2":1250.0,"kept_share":0.5,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[85.0,210.0],[35.0,210.0],[35.0,185.0],[85.0,185.0]]]},
    {"tile_type":"plank","kept_area_cm2":350.0,"kept_share":0.583,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[165.0,210.0],[155.0,210.0],[155.0,175.0],[165.0,175.0]]]},
    {"tile_type":"plank","kept_area_cm2":250.0,"kept_share":0.417,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[105.0,210.0],[95.0,210.0],[95.0,185.0],[105.0,185.0]]]},
    {"tile_type":"insert","kept_area_cm2":1250.0,"kept_share":0.5,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[155.0,210.0],[105.0,210.0],[105.0,185.0],[155.0,185.0]]]},
    {"tile_type":"plank","kept_area_cm2":350.0,"kept_share":0.583,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[235.0,210.0],[225.0,210.0],[225.0,175.0],[235.0,175.0]]]},
    {"tile_type":"plank","kept_area_cm2":250.0,"kept_share":0.417,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[175.0,210.0],[165.0,210.0],[165.0,185.0],[175.0,185.0]]]},
    {"tile_type":"insert","kept_area_cm2":1250.0,"kept_share":0.5,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[225.0,210.0],[175.0,210.0],[175.0,185.0],[225.0,185.0]]]},
    {"tile_type":"plank","kept_area_cm2":350.0,"kept_share":0.583,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[305.0,210.0],[295.0,210.0],[295.0,175.0],[305.0,175.0]]]},
    {"tile_type":"plank","kept_area_cm2":250.0,"kept_share":0.417,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[245.0,210.0],[235.0,210.0],[235.0,185.0],[245.0,185.0]]]},
    {"tile_type":"insert","kept_area_cm2":1250.0,"kept_share":0.5,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[295.0,210.0],[245.0,210.0],[245.0,185.0],[295.0,185.0]]]},
    {"tile_type":"plank","kept_area_cm2":250.0,"kept_share":0.417,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,185.0],[305.0,185.0],[305.0,175.0],[330.0,175.0]]]},
    {"tile_type":"plank","kept_area_cm2":250.0,"kept_share":0.417,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[315.0,210.0],[305.0,210.0],[305.0,185.0],[315.0,185.0]]]},
    {"tile_type":"insert","kept_area_cm2":375.0,"kept_share":0.15,"small_cut":true,"walls":["right","bottom"],"kept_shape_cm":[[[330.0,210.0],[315.0,210.0],[315.0,185.0],[330.0,185.0]]]}
  ]
}
```
