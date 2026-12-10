# Golden: floor plan and shopping data - Basket weave

Exported from the Room Planner (Squidy Defence) on 2025-01-15 10:30. Lengths in cm, areas in m² unless marked cm², angles in degrees.

## Room

- 330 × 210 cm, floor area 6.93 m².
- Laid in basket weave: 10 × 60 cm planks, 6 side by side to each 60 cm square, running one way (A planks) and the other (B planks) in turn.

## Tile types

| Tile | Material | Color | Shape | Sides, going round | Corner angles, going round | Area each |
|---|---|---|---|---|---|---|
| Plank A | Oak | #D6AB70 | rectangle | 60, 10, 60, 10 cm | 90°, 90°, 90°, 90° | 600.0 cm² |
| Plank B | Walnut | #61402B | rectangle | 60, 10, 60, 10 cm | 90°, 90°, 90°, 90° | 600.0 cm² |

Each tile type's exact outline is `outline_cm` in its `tile_types` entry in the data below.

## Quantities

| Tile | Whole tiles | Tiles to cut | Tiles to buy | Floor covered | Tile area bought | Off-cut waste | Small cuts |
|---|---|---|---|---|---|---|---|
| Plank A (Oak) | 40 | 26 | **66** | 3.47 m² | 3.96 m² | 0.50 m² | 0 |
| Plank B (Walnut) | 32 | 36 | **68** | 3.47 m² | 4.08 m² | 0.62 m² | 0 |
| All | 72 | 62 | **134** | 6.93 m² | 8.04 m² | 1.11 m² | 0 |

## Skirting

- 10.80 m of skirting: 10.80 m of wall, no doorways entered.
- **5** boards of 240 cm, with 10% added for the cuts.
- 4 inside corners and 0 outside corners (jutting into the room), each a mitre cut or a corner piece.

## Assumptions

- Every tile that has to be cut is counted as one whole tile to buy; off-cuts are not reused anywhere else.
- No spare tiles and no allowance for breakage or cutting mistakes are included.
- Tiles are cut exactly at the wall lines: no expansion gap or joint width between tiles is modeled.
- A small cut keeps less than 20% of its tile - fiddly to cut and easy to break.
- A and B planks are the same size, 6 of them side by side to a square, the squares running one way and the other in turn. There are as many of each, give or take a few along the walls.

## Cut pieces

62 tiles have to be cut to fit along the walls. Each is listed in `cut_pieces` in the data below: its tile type, how much of it stays on the floor, which walls it is cut along, and the shape that stays - corners in cm from the room's top-left corner as drawn, x along the 330 cm width and y along the 210 cm depth.

## Data

```json
{
  "about": "A floor plan of the room \"Golden\" from the Room Planner in Squidy Defence: a rectangular room, tiled with basket weave: squares of planks side by side, running along the pattern's x axis in one square and across it in the next, like a chessboard. For a shopping list use tile_types (what each tile is, and how many to buy), totals, and skirting (the boards along the walls); cut_pieces lists every tile that has to be cut to fit along the walls.",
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
    "pattern": "basket weave: squares of planks side by side, running along the pattern's x axis in one square and across it in the next, like a chessboard",
    "pattern_id": "basket_weave",
    "plank_width_cm": 10.0,
    "plank_length_cm": 60.0,
    "planks_per_square": 6,
    "square_side_cm": 60.0,
    "pattern_rotation_deg": 0.0,
    "pattern_offset_cm": [0.0,0.0]
  },
  "tile_types": [
    {
      "id": "plank_a",
      "name": "Plank A",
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
      "whole_tiles": 40,
      "tiles_to_cut": 26,
      "tiles_to_buy": 66,
      "small_cuts": 0,
      "floor_area_covered_m2": 3.465,
      "tile_area_bought_m2": 3.96,
      "offcut_waste_m2": 0.495
    },
    {
      "id": "plank_b",
      "name": "Plank B",
      "material": "Walnut",
      "wood_species": "walnut",
      "color_hex": "#61402B",
      "shape": "rectangle",
      "width_cm": 10.0,
      "length_cm": 60.0,
      "sides_cm": [60.0,10.0,60.0,10.0],
      "corner_angles_deg": [90.0,90.0,90.0,90.0],
      "outline_cm": [[0.0,0.0],[60.0,0.0],[60.0,10.0],[0.0,10.0]],
      "outline_note": "One tile's corners going round, as cut: sides_cm[i] runs from corner i to the next, corner_angles_deg[i] is the angle inside corner i.",
      "area_cm2": 600.0,
      "whole_tiles": 32,
      "tiles_to_cut": 36,
      "tiles_to_buy": 68,
      "small_cuts": 0,
      "floor_area_covered_m2": 3.465,
      "tile_area_bought_m2": 4.08,
      "offcut_waste_m2": 0.615
    }
  ],
  "totals": {
    "whole_tiles": 72,
    "tiles_to_cut": 62,
    "tiles_to_buy": 134,
    "small_cuts": 0,
    "floor_area_covered_m2": 6.93,
    "tile_area_bought_m2": 8.04,
    "offcut_waste_m2": 1.11,
    "offcut_waste_share": 0.138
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
    "A and B planks are the same size, 6 of them side by side to a square, the squares running one way and the other in turn. There are as many of each, give or take a few along the walls."
  ],
  "cut_pieces": [
    {"tile_type":"plank_b","kept_area_cm2":225.0,"kept_share":0.375,"small_cut":false,"walls":["top","left"],"kept_shape_cm":[[[5.0,45.0],[0.0,45.0],[0.0,0.0],[5.0,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[15.0,45.0],[5.0,45.0],[5.0,0.0],[15.0,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[25.0,45.0],[15.0,45.0],[15.0,0.0],[25.0,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[35.0,45.0],[25.0,45.0],[25.0,0.0],[35.0,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[45.0,45.0],[35.0,45.0],[35.0,0.0],[45.0,0.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":300.0,"kept_share":0.5,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[105.0,5.0],[45.0,5.0],[45.0,0.0],[105.0,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[115.0,45.0],[105.0,45.0],[105.0,0.0],[115.0,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[125.0,45.0],[115.0,45.0],[115.0,0.0],[125.0,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[135.0,45.0],[125.0,45.0],[125.0,0.0],[135.0,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[145.0,45.0],[135.0,45.0],[135.0,0.0],[145.0,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[155.0,45.0],[145.0,45.0],[145.0,0.0],[155.0,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[165.0,45.0],[155.0,45.0],[155.0,0.0],[165.0,0.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":300.0,"kept_share":0.5,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[225.0,5.0],[165.0,5.0],[165.0,0.0],[225.0,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[235.0,45.0],[225.0,45.0],[225.0,0.0],[235.0,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[245.0,45.0],[235.0,45.0],[235.0,0.0],[245.0,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[255.0,45.0],[245.0,45.0],[245.0,0.0],[255.0,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[265.0,45.0],[255.0,45.0],[255.0,0.0],[265.0,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[275.0,45.0],[265.0,45.0],[265.0,0.0],[275.0,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[285.0,45.0],[275.0,45.0],[275.0,0.0],[285.0,0.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":225.0,"kept_share":0.375,"small_cut":false,"walls":["top","right"],"kept_shape_cm":[[[330.0,5.0],[285.0,5.0],[285.0,0.0],[330.0,0.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,15.0],[285.0,15.0],[285.0,5.0],[330.0,5.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,25.0],[285.0,25.0],[285.0,15.0],[330.0,15.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,35.0],[285.0,35.0],[285.0,25.0],[330.0,25.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,45.0],[285.0,45.0],[285.0,35.0],[330.0,35.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[45.0,55.0],[0.0,55.0],[0.0,45.0],[45.0,45.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[45.0,65.0],[0.0,65.0],[0.0,55.0],[45.0,55.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[45.0,75.0],[0.0,75.0],[0.0,65.0],[45.0,65.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[45.0,85.0],[0.0,85.0],[0.0,75.0],[45.0,75.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[45.0,95.0],[0.0,95.0],[0.0,85.0],[45.0,85.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[45.0,105.0],[0.0,105.0],[0.0,95.0],[45.0,95.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":300.0,"kept_share":0.5,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,105.0],[325.0,105.0],[325.0,45.0],[330.0,45.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":300.0,"kept_share":0.5,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[5.0,165.0],[0.0,165.0],[0.0,105.0],[5.0,105.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,115.0],[285.0,115.0],[285.0,105.0],[330.0,105.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,125.0],[285.0,125.0],[285.0,115.0],[330.0,115.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,135.0],[285.0,135.0],[285.0,125.0],[330.0,125.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,145.0],[285.0,145.0],[285.0,135.0],[330.0,135.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,155.0],[285.0,155.0],[285.0,145.0],[330.0,145.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,165.0],[285.0,165.0],[285.0,155.0],[330.0,155.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[45.0,175.0],[0.0,175.0],[0.0,165.0],[45.0,165.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[45.0,185.0],[0.0,185.0],[0.0,175.0],[45.0,175.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[45.0,195.0],[0.0,195.0],[0.0,185.0],[45.0,185.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[45.0,205.0],[0.0,205.0],[0.0,195.0],[45.0,195.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":225.0,"kept_share":0.375,"small_cut":false,"walls":["bottom","left"],"kept_shape_cm":[[[45.0,210.0],[0.0,210.0],[0.0,205.0],[45.0,205.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[55.0,210.0],[45.0,210.0],[45.0,165.0],[55.0,165.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[65.0,210.0],[55.0,210.0],[55.0,165.0],[65.0,165.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[75.0,210.0],[65.0,210.0],[65.0,165.0],[75.0,165.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[85.0,210.0],[75.0,210.0],[75.0,165.0],[85.0,165.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[95.0,210.0],[85.0,210.0],[85.0,165.0],[95.0,165.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[105.0,210.0],[95.0,210.0],[95.0,165.0],[105.0,165.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":300.0,"kept_share":0.5,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[165.0,210.0],[105.0,210.0],[105.0,205.0],[165.0,205.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[175.0,210.0],[165.0,210.0],[165.0,165.0],[175.0,165.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[185.0,210.0],[175.0,210.0],[175.0,165.0],[185.0,165.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[195.0,210.0],[185.0,210.0],[185.0,165.0],[195.0,165.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[205.0,210.0],[195.0,210.0],[195.0,165.0],[205.0,165.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[215.0,210.0],[205.0,210.0],[205.0,165.0],[215.0,165.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[225.0,210.0],[215.0,210.0],[215.0,165.0],[225.0,165.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":300.0,"kept_share":0.5,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[285.0,210.0],[225.0,210.0],[225.0,205.0],[285.0,205.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[295.0,210.0],[285.0,210.0],[285.0,165.0],[295.0,165.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[305.0,210.0],[295.0,210.0],[295.0,165.0],[305.0,165.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[315.0,210.0],[305.0,210.0],[305.0,165.0],[315.0,165.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":450.0,"kept_share":0.75,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[325.0,210.0],[315.0,210.0],[315.0,165.0],[325.0,165.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":225.0,"kept_share":0.375,"small_cut":false,"walls":["right","bottom"],"kept_shape_cm":[[[330.0,210.0],[325.0,210.0],[325.0,165.0],[330.0,165.0]]]}
  ]
}
```
