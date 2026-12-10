# Golden: floor plan and shopping data - Herringbone

Exported from the Room Planner (Squidy Defence) on 2025-01-15 10:30. Lengths in cm, areas in m² unless marked cm², angles in degrees.

## Room

- 190 × 130 cm, floor area 2.47 m².
- The floor stops 0.5 cm short of the walls - an expansion gap, under the skirting - so 2.44 m² of it is laid.
- Laid in herringbone: 10 × 60 cm planks, A and B, each at right angles to the ones it meets end on.

## Tile types

| Tile | Material | Color | Shape | Sides, going round | Corner angles, going round | Area each |
|---|---|---|---|---|---|---|
| Plank A | Oak | #D6AB70 | rectangle | 60, 10, 60, 10 cm | 90°, 90°, 90°, 90° | 600.0 cm² |
| Plank B | Walnut | #61402B | rectangle | 60, 10, 60, 10 cm | 90°, 90°, 90°, 90° | 600.0 cm² |

Each tile type's exact outline is `outline_cm` in its `tile_types` entry in the data below.

## Quantities

| Tile | Whole tiles | Tiles to cut | Tiles to buy | Floor covered | Tile area bought | Off-cut waste | Small cuts |
|---|---|---|---|---|---|---|---|
| Plank A (Oak) | 9 | 24 | **33** | 1.28 m² | 1.98 m² | 0.70 m² | 4 |
| Plank B (Walnut) | 10 | 21 | **31** | 1.16 m² | 1.86 m² | 0.70 m² | 1 |
| All | 19 | 45 | **64** | 2.44 m² | 3.84 m² | 1.40 m² | 5 |

## Skirting

- 6.40 m of skirting: 6.40 m of wall, no doorways entered.
- **3** boards of 240 cm, with 10% added for the cuts.
- 4 inside corners and 0 outside corners (jutting into the room), each a mitre cut or a corner piece.

## Assumptions

- Every tile that has to be cut is counted as one whole tile to buy; off-cuts are not reused anywhere else.
- No spare tiles and no allowance for breakage or cutting mistakes are included.
- The floor stops 0.5 cm short of every wall - an expansion gap, hidden under the skirting - and tiles are cut along that line; no joint width between tiles is modeled.
- A small cut keeps less than 20% of its tile - fiddly to cut and easy to break.
- A and B planks are the same size, laid at right angles to each other. In tongue-and-groove herringbone parquet they are the left- and right-handed planks sold as A and B; plain planks or tiles serve as both. There are as many of each, give or take a few along the walls.

## Cut pieces

45 tiles have to be cut to fit along the walls. Each is listed in `cut_pieces` in the data below: its tile type, how much of it stays on the floor, which walls it is cut along, and the shape that stays - corners in cm from the room's top-left corner as drawn, x along the 190 cm width and y along the 130 cm depth.

## Data

```json
{
  "about": "A floor plan of the room \"Golden\" from the Room Planner in Squidy Defence: a rectangular room, tiled with classic herringbone: rectangular planks, each at right angles to the ones it meets end on, zig-zagging along the pattern's x axis. For a shopping list use tile_types (what each tile is, and how many to buy), totals, and skirting (the boards along the walls); cut_pieces lists every tile that has to be cut to fit along the walls.",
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
    "width_cm": 190.0,
    "depth_cm": 130.0,
    "floor_area_m2": 2.47,
    "perimeter_cm": 640.0,
    "expansion_gap_cm": 0.5,
    "laid_floor_area_m2": 2.438,
    "corners_cm": [[0.0,0.0],[190.0,0.0],[190.0,130.0],[0.0,130.0]],
    "walls": [
      {"wall":"top","from_cm":[0.0,0.0],"to_cm":[190.0,0.0],"length_cm":190.0},
      {"wall":"right","from_cm":[190.0,0.0],"to_cm":[190.0,130.0],"length_cm":130.0},
      {"wall":"bottom","from_cm":[190.0,130.0],"to_cm":[0.0,130.0],"length_cm":190.0},
      {"wall":"left","from_cm":[0.0,130.0],"to_cm":[0.0,0.0],"length_cm":130.0}
    ],
    "expansion_gap_note": "The floor stops expansion_gap_cm short of every wall (0: it reaches the walls); laid_floor_area_m2 is the area inside that line, which the tiles cover."
  },
  "layout": {
    "pattern": "classic herringbone: rectangular planks, each at right angles to the ones it meets end on, zig-zagging along the pattern's x axis",
    "pattern_id": "herringbone",
    "plank_width_cm": 10.0,
    "plank_length_cm": 60.0,
    "planks_side_by_side": 1,
    "pattern_rotation_deg": 0.0,
    "pattern_offset_cm": [-46.67,-42.22]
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
      "whole_tiles": 9,
      "tiles_to_cut": 24,
      "tiles_to_buy": 33,
      "small_cuts": 4,
      "floor_area_covered_m2": 1.282,
      "tile_area_bought_m2": 1.98,
      "offcut_waste_m2": 0.698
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
      "whole_tiles": 10,
      "tiles_to_cut": 21,
      "tiles_to_buy": 31,
      "small_cuts": 1,
      "floor_area_covered_m2": 1.156,
      "tile_area_bought_m2": 1.86,
      "offcut_waste_m2": 0.704
    }
  ],
  "totals": {
    "whole_tiles": 19,
    "tiles_to_cut": 45,
    "tiles_to_buy": 64,
    "small_cuts": 5,
    "floor_area_covered_m2": 2.438,
    "tile_area_bought_m2": 3.84,
    "offcut_waste_m2": 1.402,
    "offcut_waste_share": 0.365
  },
  "skirting": {
    "wall_length_cm": 640.0,
    "doorways_cm": 0.0,
    "skirting_length_cm": 640.0,
    "board_length_cm": 240.0,
    "cutting_allowance_share": 0.1,
    "boards_to_buy": 3,
    "inside_corners": 4,
    "outside_corners": 0,
    "note": "Skirting runs along every wall except across the doorways (doorways_cm: the door openings' widths, added up). boards_to_buy is skirting_length_cm plus cutting_allowance_share for the cuts, in boards of board_length_cm, rounded up. Inside corners are ordinary room corners; outside corners jut into the room. Each corner takes a mitre cut, or a corner piece in clip-on systems."
  },
  "assumptions": [
    "Every tile that has to be cut is counted as one whole tile to buy; off-cuts are not reused anywhere else.",
    "No spare tiles and no allowance for breakage or cutting mistakes are included.",
    "The floor stops 0.5 cm short of every wall - an expansion gap, hidden under the skirting - and tiles are cut along that line; no joint width between tiles is modeled.",
    "A small cut keeps less than 20% of its tile - fiddly to cut and easy to break.",
    "A and B planks are the same size, laid at right angles to each other. In tongue-and-groove herringbone parquet they are the left- and right-handed planks sold as A and B; plain planks or tiles serve as both. There are as many of each, give or take a few along the walls."
  ],
  "cut_pieces": [
    {"tile_type":"plank_a","kept_area_cm2":46.5,"kept_share":0.077,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[7.3,71.9],[0.5,78.7],[0.5,65.1]]]},
    {"tile_type":"plank_b","kept_area_cm2":146.4,"kept_share":0.244,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[14.4,64.8],[7.3,71.9],[0.5,65.1],[0.5,50.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":27.9,"kept_share":0.047,"small_cut":true,"walls":["top","left"],"kept_shape_cm":[[[0.5,8.0],[0.5,0.5],[8.0,0.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":246.4,"kept_share":0.411,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[21.5,71.9],[0.5,92.8],[0.5,78.7],[14.4,64.8]]]},
    {"tile_type":"plank_b","kept_area_cm2":346.4,"kept_share":0.577,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[28.5,64.8],[21.5,71.9],[0.5,50.9],[0.5,36.8]]]},
    {"tile_type":"plank_b","kept_area_cm2":31.1,"kept_share":0.052,"small_cut":true,"walls":["bottom","left"],"kept_shape_cm":[[[8.4,129.5],[0.5,129.5],[0.5,121.6]]]},
    {"tile_type":"plank_a","kept_area_cm2":205.7,"kept_share":0.343,"small_cut":false,"walls":["top","left"],"kept_shape_cm":[[[0.5,22.1],[0.5,8.0],[8.0,0.5],[22.1,0.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":446.4,"kept_share":0.744,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[35.6,71.9],[0.5,107.0],[0.5,92.8],[28.5,64.8]]]},
    {"tile_type":"plank_b","kept_area_cm2":546.4,"kept_share":0.911,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[42.7,64.8],[35.6,71.9],[0.5,36.8],[0.5,22.6]]]},
    {"tile_type":"plank_b","kept_area_cm2":211.5,"kept_share":0.352,"small_cut":false,"walls":["bottom","left"],"kept_shape_cm":[[[22.5,129.5],[8.4,129.5],[0.5,121.6],[0.5,107.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":359.2,"kept_share":0.599,"small_cut":false,"walls":["top","left"],"kept_shape_cm":[[[7.3,29.4],[0.5,22.6],[0.5,22.1],[22.1,0.5],[36.3,0.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":599.9,"kept_share":1.0,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[49.7,71.9],[7.3,114.3],[0.5,107.5],[0.5,107.0],[42.7,64.8]]]},
    {"tile_type":"plank_b","kept_area_cm2":265.1,"kept_share":0.442,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[36.7,129.5],[22.5,129.5],[7.3,114.3],[14.4,107.2]]]},
    {"tile_type":"plank_a","kept_area_cm2":359.3,"kept_share":0.599,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[21.5,29.4],[14.4,22.4],[36.3,0.5],[50.4,0.5]]]},
    {"tile_type":"plank_b","kept_area_cm2":265.1,"kept_share":0.442,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[50.8,129.5],[36.7,129.5],[21.5,114.3],[28.5,107.2]]]},
    {"tile_type":"plank_a","kept_area_cm2":359.3,"kept_share":0.599,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[35.6,29.4],[28.5,22.4],[50.4,0.5],[64.5,0.5]]]},
    {"tile_type":"plank_b","kept_area_cm2":265.1,"kept_share":0.442,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[64.9,129.5],[50.8,129.5],[35.6,114.3],[42.7,107.2]]]},
    {"tile_type":"plank_a","kept_area_cm2":359.3,"kept_share":0.599,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[49.7,29.4],[42.7,22.4],[64.5,0.5],[78.7,0.5]]]},
    {"tile_type":"plank_b","kept_area_cm2":265.1,"kept_share":0.442,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[79.1,129.5],[64.9,129.5],[49.7,114.3],[56.8,107.2]]]},
    {"tile_type":"plank_a","kept_area_cm2":359.3,"kept_share":0.599,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[63.9,29.4],[56.8,22.4],[78.7,0.5],[92.8,0.5]]]},
    {"tile_type":"plank_b","kept_area_cm2":265.1,"kept_share":0.442,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[93.2,129.5],[79.1,129.5],[63.9,114.3],[71.0,107.2]]]},
    {"tile_type":"plank_a","kept_area_cm2":359.3,"kept_share":0.599,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[78.0,29.4],[71.0,22.4],[92.8,0.5],[107.0,0.5]]]},
    {"tile_type":"plank_b","kept_area_cm2":265.1,"kept_share":0.442,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[107.4,129.5],[93.2,129.5],[78.0,114.3],[85.1,107.2]]]},
    {"tile_type":"plank_a","kept_area_cm2":359.3,"kept_share":0.599,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[92.2,29.4],[85.1,22.4],[107.0,0.5],[121.1,0.5]]]},
    {"tile_type":"plank_b","kept_area_cm2":265.1,"kept_share":0.442,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[121.5,129.5],[107.4,129.5],[92.2,114.3],[99.2,107.2]]]},
    {"tile_type":"plank_a","kept_area_cm2":359.3,"kept_share":0.599,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[106.3,29.4],[99.2,22.4],[121.1,0.5],[135.3,0.5]]]},
    {"tile_type":"plank_b","kept_area_cm2":265.1,"kept_share":0.442,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[135.7,129.5],[121.5,129.5],[106.3,114.3],[113.4,107.2]]]},
    {"tile_type":"plank_a","kept_area_cm2":359.3,"kept_share":0.599,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[120.5,29.4],[113.4,22.4],[135.3,0.5],[149.4,0.5]]]},
    {"tile_type":"plank_b","kept_area_cm2":265.1,"kept_share":0.442,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[149.8,129.5],[135.7,129.5],[120.5,114.3],[127.5,107.2]]]},
    {"tile_type":"plank_a","kept_area_cm2":359.3,"kept_share":0.599,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[134.6,29.4],[127.5,22.4],[149.4,0.5],[163.5,0.5]]]},
    {"tile_type":"plank_b","kept_area_cm2":265.1,"kept_share":0.442,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[163.9,129.5],[149.8,129.5],[134.6,114.3],[141.7,107.2]]]},
    {"tile_type":"plank_a","kept_area_cm2":359.3,"kept_share":0.599,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[148.7,29.4],[141.7,22.4],[163.5,0.5],[177.7,0.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":597.2,"kept_share":0.995,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[189.5,70.2],[189.5,73.5],[148.7,114.3],[141.7,107.2],[184.1,64.8]]]},
    {"tile_type":"plank_b","kept_area_cm2":526.5,"kept_share":0.877,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[189.5,56.1],[189.5,70.2],[148.7,29.4],[155.8,22.4]]]},
    {"tile_type":"plank_b","kept_area_cm2":265.1,"kept_share":0.442,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[178.1,129.5],[163.9,129.5],[148.7,114.3],[155.8,107.2]]]},
    {"tile_type":"plank_a","kept_area_cm2":356.6,"kept_share":0.594,"small_cut":false,"walls":["top","right"],"kept_shape_cm":[[[189.5,2.8],[162.9,29.4],[155.8,22.4],[177.7,0.5],[189.5,0.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":426.5,"kept_share":0.711,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[189.5,87.7],[162.9,114.3],[155.8,107.2],[189.5,73.5]]]},
    {"tile_type":"plank_b","kept_area_cm2":326.5,"kept_share":0.544,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[189.5,41.9],[189.5,56.1],[162.9,29.4],[170.0,22.4]]]},
    {"tile_type":"plank_b","kept_area_cm2":261.3,"kept_share":0.436,"small_cut":false,"walls":["right","bottom"],"kept_shape_cm":[[[189.5,126.8],[189.5,129.5],[178.1,129.5],[162.9,114.3],[170.0,107.2]]]},
    {"tile_type":"plank_a","kept_area_cm2":226.5,"kept_share":0.377,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[189.5,17.0],[177.0,29.4],[170.0,22.4],[189.5,2.8]]]},
    {"tile_type":"plank_a","kept_area_cm2":226.5,"kept_share":0.377,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[189.5,101.8],[177.0,114.3],[170.0,107.2],[189.5,87.7]]]},
    {"tile_type":"plank_b","kept_area_cm2":126.5,"kept_share":0.211,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[189.5,27.8],[189.5,41.9],[177.0,29.4],[184.1,22.4]]]},
    {"tile_type":"plank_b","kept_area_cm2":126.5,"kept_share":0.211,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[189.5,112.6],[189.5,126.8],[177.0,114.3],[184.1,107.2]]]},
    {"tile_type":"plank_a","kept_area_cm2":29.2,"kept_share":0.049,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[189.5,27.8],[184.1,22.4],[189.5,17.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":29.2,"kept_share":0.049,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[189.5,112.6],[184.1,107.2],[189.5,101.8]]]}
  ]
}
```
