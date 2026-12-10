# Golden: floor plan and shopping data - Ladder

Exported from the Room Planner (Squidy Defence) on 2025-01-15 10:30. Lengths in cm, areas in m² unless marked cm², angles in degrees.

## Room

- 330 × 210 cm, floor area 6.93 m².
- The floor stops 0.8 cm short of the walls - an expansion gap, under the skirting - so 6.84 m² of it is laid.
- Laid as a ladder: 10 × 60 cm planks, the rails end to end in rows and the rungs side by side across between them.

## Tile types

| Tile | Material | Color | Shape | Sides, going round | Corner angles, going round | Area each |
|---|---|---|---|---|---|---|
| Rail plank | Oak | #D6AB70 | rectangle | 60, 10, 60, 10 cm | 90°, 90°, 90°, 90° | 600.0 cm² |
| Rung plank | Walnut | #61402B | rectangle | 60, 10, 60, 10 cm | 90°, 90°, 90°, 90° | 600.0 cm² |

Each tile type's exact outline is `outline_cm` in its `tile_types` entry in the data below.

## Quantities

| Tile | Whole tiles | Tiles to cut | Tiles to buy | Floor covered | Tile area bought | Off-cut waste | Small cuts |
|---|---|---|---|---|---|---|---|
| Rail plank (Oak) | 14 | 6 | **20** | 0.99 m² | 1.20 m² | 0.21 m² | 0 |
| Rung plank (Walnut) | 64 | 72 | **136** | 5.86 m² | 8.16 m² | 2.30 m² | 2 |
| All | 78 | 78 | **156** | 6.84 m² | 9.36 m² | 2.52 m² | 2 |

## Skirting

- 10.80 m of skirting: 10.80 m of wall, no doorways entered.
- **5** boards of 240 cm, with 10% added for the cuts.
- 4 inside corners and 0 outside corners (jutting into the room), each a mitre cut or a corner piece.

## Assumptions

- Every tile that has to be cut is counted as one whole tile to buy; off-cuts are not reused anywhere else.
- No spare tiles and no allowance for breakage or cutting mistakes are included.
- The floor stops 0.8 cm short of every wall - an expansion gap, hidden under the skirting - and tiles are cut along that line; no joint width between tiles is modeled.
- A small cut keeps less than 20% of its tile - fiddly to cut and easy to break.
- Rails and rungs are the same planks: the rails end to end in rows, each row's joints half a plank on from the last's, with the rungs side by side across between them - a row of rungs as deep as a plank is long.

## Cut pieces

78 tiles have to be cut to fit along the walls. Each is listed in `cut_pieces` in the data below: its tile type, how much of it stays on the floor, which walls it is cut along, and the shape that stays - corners in cm from the room's top-left corner as drawn, x along the 330 cm width and y along the 210 cm depth.

## Data

```json
{
  "about": "A floor plan of the room \"Golden\" from the Room Planner in Squidy Defence: a rectangular room, tiled with a ladder lay: rows of planks end to end along the pattern's x axis (the rails), between rows of planks side by side across them (the rungs). For a shopping list use tile_types (what each tile is, and how many to buy), totals, and skirting (the boards along the walls); cut_pieces lists every tile that has to be cut to fit along the walls.",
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
    "expansion_gap_cm": 0.8,
    "laid_floor_area_m2": 6.844,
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
    "pattern": "a ladder lay: rows of planks end to end along the pattern's x axis (the rails), between rows of planks side by side across them (the rungs)",
    "pattern_id": "ladder",
    "plank_width_cm": 10.0,
    "plank_length_cm": 60.0,
    "pattern_rotation_deg": 0.0,
    "pattern_offset_cm": [0.0,0.0]
  },
  "tile_types": [
    {
      "id": "rail",
      "name": "Rail plank",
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
      "whole_tiles": 14,
      "tiles_to_cut": 6,
      "tiles_to_buy": 20,
      "small_cuts": 0,
      "floor_area_covered_m2": 0.985,
      "tile_area_bought_m2": 1.2,
      "offcut_waste_m2": 0.215
    },
    {
      "id": "rung",
      "name": "Rung plank",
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
      "whole_tiles": 64,
      "tiles_to_cut": 72,
      "tiles_to_buy": 136,
      "small_cuts": 2,
      "floor_area_covered_m2": 5.859,
      "tile_area_bought_m2": 8.16,
      "offcut_waste_m2": 2.301
    }
  ],
  "totals": {
    "whole_tiles": 78,
    "tiles_to_cut": 78,
    "tiles_to_buy": 156,
    "small_cuts": 2,
    "floor_area_covered_m2": 6.844,
    "tile_area_bought_m2": 9.36,
    "offcut_waste_m2": 2.516,
    "offcut_waste_share": 0.269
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
    "The floor stops 0.8 cm short of every wall - an expansion gap, hidden under the skirting - and tiles are cut along that line; no joint width between tiles is modeled.",
    "A small cut keeps less than 20% of its tile - fiddly to cut and easy to break.",
    "Rails and rungs are the same planks: the rails end to end in rows, each row's joints half a plank on from the last's, with the rungs side by side across between them - a row of rungs as deep as a plank is long."
  ],
  "cut_pieces": [
    {"tile_type":"rung","kept_area_cm2":143.6,"kept_share":0.239,"small_cut":false,"walls":["top","left"],"kept_shape_cm":[[[5.0,35.0],[0.8,35.0],[0.8,0.8],[5.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[15.0,35.0],[5.0,35.0],[5.0,0.8],[15.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[25.0,35.0],[15.0,35.0],[15.0,0.8],[25.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[35.0,35.0],[25.0,35.0],[25.0,0.8],[35.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[45.0,35.0],[35.0,35.0],[35.0,0.8],[45.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[55.0,35.0],[45.0,35.0],[45.0,0.8],[55.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[65.0,35.0],[55.0,35.0],[55.0,0.8],[65.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[75.0,35.0],[65.0,35.0],[65.0,0.8],[75.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[85.0,35.0],[75.0,35.0],[75.0,0.8],[85.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[95.0,35.0],[85.0,35.0],[85.0,0.8],[95.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[105.0,35.0],[95.0,35.0],[95.0,0.8],[105.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[115.0,35.0],[105.0,35.0],[105.0,0.8],[115.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[125.0,35.0],[115.0,35.0],[115.0,0.8],[125.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[135.0,35.0],[125.0,35.0],[125.0,0.8],[135.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[145.0,35.0],[135.0,35.0],[135.0,0.8],[145.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[155.0,35.0],[145.0,35.0],[145.0,0.8],[155.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[165.0,35.0],[155.0,35.0],[155.0,0.8],[165.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[175.0,35.0],[165.0,35.0],[165.0,0.8],[175.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[185.0,35.0],[175.0,35.0],[175.0,0.8],[185.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[195.0,35.0],[185.0,35.0],[185.0,0.8],[195.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[205.0,35.0],[195.0,35.0],[195.0,0.8],[205.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[215.0,35.0],[205.0,35.0],[205.0,0.8],[215.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[225.0,35.0],[215.0,35.0],[215.0,0.8],[225.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[235.0,35.0],[225.0,35.0],[225.0,0.8],[235.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[245.0,35.0],[235.0,35.0],[235.0,0.8],[245.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[255.0,35.0],[245.0,35.0],[245.0,0.8],[255.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[265.0,35.0],[255.0,35.0],[255.0,0.8],[265.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[275.0,35.0],[265.0,35.0],[265.0,0.8],[275.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[285.0,35.0],[275.0,35.0],[275.0,0.8],[285.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[295.0,35.0],[285.0,35.0],[285.0,0.8],[295.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[305.0,35.0],[295.0,35.0],[295.0,0.8],[305.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[315.0,35.0],[305.0,35.0],[305.0,0.8],[315.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":342.0,"kept_share":0.57,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[325.0,35.0],[315.0,35.0],[315.0,0.8],[325.0,0.8]]]},
    {"tile_type":"rung","kept_area_cm2":143.6,"kept_share":0.239,"small_cut":false,"walls":["top","right"],"kept_shape_cm":[[[329.2,35.0],[325.0,35.0],[325.0,0.8],[329.2,0.8]]]},
    {"tile_type":"rail","kept_area_cm2":142.0,"kept_share":0.237,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[15.0,45.0],[0.8,45.0],[0.8,35.0],[15.0,35.0]]]},
    {"tile_type":"rail","kept_area_cm2":142.0,"kept_share":0.237,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[329.2,45.0],[315.0,45.0],[315.0,35.0],[329.2,35.0]]]},
    {"tile_type":"rung","kept_area_cm2":252.0,"kept_share":0.42,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[5.0,105.0],[0.8,105.0],[0.8,45.0],[5.0,45.0]]]},
    {"tile_type":"rung","kept_area_cm2":252.0,"kept_share":0.42,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[329.2,105.0],[325.0,105.0],[325.0,45.0],[329.2,45.0]]]},
    {"tile_type":"rail","kept_area_cm2":442.0,"kept_share":0.737,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[45.0,115.0],[0.8,115.0],[0.8,105.0],[45.0,105.0]]]},
    {"tile_type":"rail","kept_area_cm2":442.0,"kept_share":0.737,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[329.2,115.0],[285.0,115.0],[285.0,105.0],[329.2,105.0]]]},
    {"tile_type":"rung","kept_area_cm2":252.0,"kept_share":0.42,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[5.0,175.0],[0.8,175.0],[0.8,115.0],[5.0,115.0]]]},
    {"tile_type":"rung","kept_area_cm2":252.0,"kept_share":0.42,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[329.2,175.0],[325.0,175.0],[325.0,115.0],[329.2,115.0]]]},
    {"tile_type":"rail","kept_area_cm2":142.0,"kept_share":0.237,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[15.0,185.0],[0.8,185.0],[0.8,175.0],[15.0,175.0]]]},
    {"tile_type":"rail","kept_area_cm2":142.0,"kept_share":0.237,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[329.2,185.0],[315.0,185.0],[315.0,175.0],[329.2,175.0]]]},
    {"tile_type":"rung","kept_area_cm2":101.6,"kept_share":0.169,"small_cut":true,"walls":["bottom","left"],"kept_shape_cm":[[[5.0,209.2],[0.8,209.2],[0.8,185.0],[5.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[15.0,209.2],[5.0,209.2],[5.0,185.0],[15.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[25.0,209.2],[15.0,209.2],[15.0,185.0],[25.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[35.0,209.2],[25.0,209.2],[25.0,185.0],[35.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[45.0,209.2],[35.0,209.2],[35.0,185.0],[45.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[55.0,209.2],[45.0,209.2],[45.0,185.0],[55.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[65.0,209.2],[55.0,209.2],[55.0,185.0],[65.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[75.0,209.2],[65.0,209.2],[65.0,185.0],[75.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[85.0,209.2],[75.0,209.2],[75.0,185.0],[85.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[95.0,209.2],[85.0,209.2],[85.0,185.0],[95.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[105.0,209.2],[95.0,209.2],[95.0,185.0],[105.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[115.0,209.2],[105.0,209.2],[105.0,185.0],[115.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[125.0,209.2],[115.0,209.2],[115.0,185.0],[125.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[135.0,209.2],[125.0,209.2],[125.0,185.0],[135.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[145.0,209.2],[135.0,209.2],[135.0,185.0],[145.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[155.0,209.2],[145.0,209.2],[145.0,185.0],[155.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[165.0,209.2],[155.0,209.2],[155.0,185.0],[165.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[175.0,209.2],[165.0,209.2],[165.0,185.0],[175.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[185.0,209.2],[175.0,209.2],[175.0,185.0],[185.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[195.0,209.2],[185.0,209.2],[185.0,185.0],[195.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[205.0,209.2],[195.0,209.2],[195.0,185.0],[205.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[215.0,209.2],[205.0,209.2],[205.0,185.0],[215.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[225.0,209.2],[215.0,209.2],[215.0,185.0],[225.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[235.0,209.2],[225.0,209.2],[225.0,185.0],[235.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[245.0,209.2],[235.0,209.2],[235.0,185.0],[245.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[255.0,209.2],[245.0,209.2],[245.0,185.0],[255.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[265.0,209.2],[255.0,209.2],[255.0,185.0],[265.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[275.0,209.2],[265.0,209.2],[265.0,185.0],[275.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[285.0,209.2],[275.0,209.2],[275.0,185.0],[285.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[295.0,209.2],[285.0,209.2],[285.0,185.0],[295.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[305.0,209.2],[295.0,209.2],[295.0,185.0],[305.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[315.0,209.2],[305.0,209.2],[305.0,185.0],[315.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":242.0,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[325.0,209.2],[315.0,209.2],[315.0,185.0],[325.0,185.0]]]},
    {"tile_type":"rung","kept_area_cm2":101.6,"kept_share":0.169,"small_cut":true,"walls":["right","bottom"],"kept_shape_cm":[[[329.2,209.2],[325.0,209.2],[325.0,185.0],[329.2,185.0]]]}
  ]
}
```
