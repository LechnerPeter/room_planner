# Golden: floor plan and shopping data - Straight planks

Exported from the Room Planner (Squidy Defence) on 2025-01-15 10:30. Lengths in cm, areas in m² unless marked cm², angles in degrees.

## Room

- 400 × 260 cm, floor area 10.40 m².
- The floor stops 1.0 cm short of the walls - an expansion gap, under the skirting - so 10.27 m² of it is laid.
- Laid straight: 19 × 130 cm planks end to end in rows, each row's joints a third of a plank on from the last's.

## Tile types

| Tile | Material | Color | Shape | Sides, going round | Corner angles, going round | Area each |
|---|---|---|---|---|---|---|
| Plank | Oak | #D6AB70 | rectangle | 130, 19, 130, 19 cm | 90°, 90°, 90°, 90° | 2470.0 cm² |

Each tile type's exact outline is `outline_cm` in its `tile_types` entry in the data below.

## Quantities

| Tile | Whole tiles | Tiles to cut | Tiles to buy | Floor covered | Tile area bought | Off-cut waste | Small cuts |
|---|---|---|---|---|---|---|---|
| Plank (Oak) | 24 | 32 | **56** | 10.27 m² | 13.83 m² | 3.56 m² | 9 |

## Skirting

- 13.20 m of skirting: 13.20 m of wall, no doorways entered.
- **7** boards of 240 cm, with 10% added for the cuts.
- 4 inside corners and 0 outside corners (jutting into the room), each a mitre cut or a corner piece.

## Assumptions

- Every tile that has to be cut is counted as one whole tile to buy; off-cuts are not reused anywhere else.
- No spare tiles and no allowance for breakage or cutting mistakes are included.
- The floor stops 1.0 cm short of every wall - an expansion gap, hidden under the skirting - and tiles are cut along that line; no joint width between tiles is modeled.
- A small cut keeps less than 20% of its tile - fiddly to cut and easy to break.
- All the planks are the same, laid end to end in rows, each row's joints a third of a plank on from the last's.
- In a straight lay the off-cut from the end of one row usually starts another, so fewer planks are needed than counted here: flooring for a straight lay is usually reckoned as the floor area plus 5-10% for cutting.

## Cut pieces

32 tiles have to be cut to fit along the walls. Each is listed in `cut_pieces` in the data below: its tile type, how much of it stays on the floor, which walls it is cut along, and the shape that stays - corners in cm from the room's top-left corner as drawn, x along the 400 cm width and y along the 260 cm depth.

## Data

```json
{
  "about": "A floor plan of the room \"Golden\" from the Room Planner in Squidy Defence: a rectangular room, tiled with a straight lay: planks end to end in rows along the pattern's x axis, each row's joints staggered from the last's. For a shopping list use tile_types (what each tile is, and how many to buy), totals, and skirting (the boards along the walls); cut_pieces lists every tile that has to be cut to fit along the walls.",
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
    "width_cm": 400.0,
    "depth_cm": 260.0,
    "floor_area_m2": 10.4,
    "perimeter_cm": 1320.0,
    "expansion_gap_cm": 1.0,
    "laid_floor_area_m2": 10.268,
    "corners_cm": [[0.0,0.0],[400.0,0.0],[400.0,260.0],[0.0,260.0]],
    "walls": [
      {"wall":"top","from_cm":[0.0,0.0],"to_cm":[400.0,0.0],"length_cm":400.0},
      {"wall":"right","from_cm":[400.0,0.0],"to_cm":[400.0,260.0],"length_cm":260.0},
      {"wall":"bottom","from_cm":[400.0,260.0],"to_cm":[0.0,260.0],"length_cm":400.0},
      {"wall":"left","from_cm":[0.0,260.0],"to_cm":[0.0,0.0],"length_cm":260.0}
    ],
    "expansion_gap_note": "The floor stops expansion_gap_cm short of every wall (0: it reaches the walls); laid_floor_area_m2 is the area inside that line, which the tiles cover."
  },
  "layout": {
    "pattern": "a straight lay: planks end to end in rows along the pattern's x axis, each row's joints staggered from the last's",
    "pattern_id": "straight",
    "plank_width_cm": 19.0,
    "plank_length_cm": 130.0,
    "joint_stagger": "third",
    "joint_stagger_note": "Rows run along the pattern's x axis, each row's joints a third of a plank on from the last's.",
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
      "width_cm": 19.0,
      "length_cm": 130.0,
      "sides_cm": [130.0,19.0,130.0,19.0],
      "corner_angles_deg": [90.0,90.0,90.0,90.0],
      "outline_cm": [[0.0,0.0],[130.0,0.0],[130.0,19.0],[0.0,19.0]],
      "outline_note": "One tile's corners going round, as cut: sides_cm[i] runs from corner i to the next, corner_angles_deg[i] is the angle inside corner i.",
      "area_cm2": 2470.0,
      "whole_tiles": 24,
      "tiles_to_cut": 32,
      "tiles_to_buy": 56,
      "small_cuts": 9,
      "floor_area_covered_m2": 10.268,
      "tile_area_bought_m2": 13.832,
      "offcut_waste_m2": 3.564
    }
  ],
  "totals": {
    "whole_tiles": 24,
    "tiles_to_cut": 32,
    "tiles_to_buy": 56,
    "small_cuts": 9,
    "floor_area_covered_m2": 10.268,
    "tile_area_bought_m2": 13.832,
    "offcut_waste_m2": 3.564,
    "offcut_waste_share": 0.258
  },
  "skirting": {
    "wall_length_cm": 1320.0,
    "doorways_cm": 0.0,
    "skirting_length_cm": 1320.0,
    "board_length_cm": 240.0,
    "cutting_allowance_share": 0.1,
    "boards_to_buy": 7,
    "inside_corners": 4,
    "outside_corners": 0,
    "note": "Skirting runs along every wall except across the doorways (doorways_cm: the door openings' widths, added up). boards_to_buy is skirting_length_cm plus cutting_allowance_share for the cuts, in boards of board_length_cm, rounded up. Inside corners are ordinary room corners; outside corners jut into the room. Each corner takes a mitre cut, or a corner piece in clip-on systems."
  },
  "assumptions": [
    "Every tile that has to be cut is counted as one whole tile to buy; off-cuts are not reused anywhere else.",
    "No spare tiles and no allowance for breakage or cutting mistakes are included.",
    "The floor stops 1.0 cm short of every wall - an expansion gap, hidden under the skirting - and tiles are cut along that line; no joint width between tiles is modeled.",
    "A small cut keeps less than 20% of its tile - fiddly to cut and easy to break.",
    "All the planks are the same, laid end to end in rows, each row's joints a third of a plank on from the last's.",
    "In a straight lay the off-cut from the end of one row usually starts another, so fewer planks are needed than counted here: flooring for a straight lay is usually reckoned as the floor area plus 5-10% for cutting."
  ],
  "cut_pieces": [
    {"tile_type":"plank","kept_area_cm2":385.0,"kept_share":0.156,"small_cut":true,"walls":["top","left"],"kept_shape_cm":[[[26.7,16.0],[1.0,16.0],[1.0,1.0],[26.7,1.0]]]},
    {"tile_type":"plank","kept_area_cm2":1950.0,"kept_share":0.789,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[156.7,16.0],[26.7,16.0],[26.7,1.0],[156.7,1.0]]]},
    {"tile_type":"plank","kept_area_cm2":1950.0,"kept_share":0.789,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[286.7,16.0],[156.7,16.0],[156.7,1.0],[286.7,1.0]]]},
    {"tile_type":"plank","kept_area_cm2":1685.0,"kept_share":0.682,"small_cut":false,"walls":["top","right"],"kept_shape_cm":[[[399.0,16.0],[286.7,16.0],[286.7,1.0],[399.0,1.0]]]},
    {"tile_type":"plank","kept_area_cm2":1311.0,"kept_share":0.531,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[70.0,35.0],[1.0,35.0],[1.0,16.0],[70.0,16.0]]]},
    {"tile_type":"plank","kept_area_cm2":1311.0,"kept_share":0.531,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[399.0,35.0],[330.0,35.0],[330.0,16.0],[399.0,16.0]]]},
    {"tile_type":"plank","kept_area_cm2":2134.3,"kept_share":0.864,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[113.3,54.0],[1.0,54.0],[1.0,35.0],[113.3,35.0]]]},
    {"tile_type":"plank","kept_area_cm2":487.7,"kept_share":0.197,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[399.0,54.0],[373.3,54.0],[373.3,35.0],[399.0,35.0]]]},
    {"tile_type":"plank","kept_area_cm2":487.7,"kept_share":0.197,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[26.7,73.0],[1.0,73.0],[1.0,54.0],[26.7,54.0]]]},
    {"tile_type":"plank","kept_area_cm2":2134.3,"kept_share":0.864,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[399.0,73.0],[286.7,73.0],[286.7,54.0],[399.0,54.0]]]},
    {"tile_type":"plank","kept_area_cm2":1311.0,"kept_share":0.531,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[70.0,92.0],[1.0,92.0],[1.0,73.0],[70.0,73.0]]]},
    {"tile_type":"plank","kept_area_cm2":1311.0,"kept_share":0.531,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[399.0,92.0],[330.0,92.0],[330.0,73.0],[399.0,73.0]]]},
    {"tile_type":"plank","kept_area_cm2":2134.3,"kept_share":0.864,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[113.3,111.0],[1.0,111.0],[1.0,92.0],[113.3,92.0]]]},
    {"tile_type":"plank","kept_area_cm2":487.7,"kept_share":0.197,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[399.0,111.0],[373.3,111.0],[373.3,92.0],[399.0,92.0]]]},
    {"tile_type":"plank","kept_area_cm2":487.7,"kept_share":0.197,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[26.7,130.0],[1.0,130.0],[1.0,111.0],[26.7,111.0]]]},
    {"tile_type":"plank","kept_area_cm2":2134.3,"kept_share":0.864,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[399.0,130.0],[286.7,130.0],[286.7,111.0],[399.0,111.0]]]},
    {"tile_type":"plank","kept_area_cm2":1311.0,"kept_share":0.531,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[70.0,149.0],[1.0,149.0],[1.0,130.0],[70.0,130.0]]]},
    {"tile_type":"plank","kept_area_cm2":1311.0,"kept_share":0.531,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[399.0,149.0],[330.0,149.0],[330.0,130.0],[399.0,130.0]]]},
    {"tile_type":"plank","kept_area_cm2":2134.3,"kept_share":0.864,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[113.3,168.0],[1.0,168.0],[1.0,149.0],[113.3,149.0]]]},
    {"tile_type":"plank","kept_area_cm2":487.7,"kept_share":0.197,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[399.0,168.0],[373.3,168.0],[373.3,149.0],[399.0,149.0]]]},
    {"tile_type":"plank","kept_area_cm2":487.7,"kept_share":0.197,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[26.7,187.0],[1.0,187.0],[1.0,168.0],[26.7,168.0]]]},
    {"tile_type":"plank","kept_area_cm2":2134.3,"kept_share":0.864,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[399.0,187.0],[286.7,187.0],[286.7,168.0],[399.0,168.0]]]},
    {"tile_type":"plank","kept_area_cm2":1311.0,"kept_share":0.531,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[70.0,206.0],[1.0,206.0],[1.0,187.0],[70.0,187.0]]]},
    {"tile_type":"plank","kept_area_cm2":1311.0,"kept_share":0.531,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[399.0,206.0],[330.0,206.0],[330.0,187.0],[399.0,187.0]]]},
    {"tile_type":"plank","kept_area_cm2":2134.3,"kept_share":0.864,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[113.3,225.0],[1.0,225.0],[1.0,206.0],[113.3,206.0]]]},
    {"tile_type":"plank","kept_area_cm2":487.7,"kept_share":0.197,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[399.0,225.0],[373.3,225.0],[373.3,206.0],[399.0,206.0]]]},
    {"tile_type":"plank","kept_area_cm2":487.7,"kept_share":0.197,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[26.7,244.0],[1.0,244.0],[1.0,225.0],[26.7,225.0]]]},
    {"tile_type":"plank","kept_area_cm2":2134.3,"kept_share":0.864,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[399.0,244.0],[286.7,244.0],[286.7,225.0],[399.0,225.0]]]},
    {"tile_type":"plank","kept_area_cm2":1035.0,"kept_share":0.419,"small_cut":false,"walls":["bottom","left"],"kept_shape_cm":[[[70.0,259.0],[1.0,259.0],[1.0,244.0],[70.0,244.0]]]},
    {"tile_type":"plank","kept_area_cm2":1950.0,"kept_share":0.789,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[200.0,259.0],[70.0,259.0],[70.0,244.0],[200.0,244.0]]]},
    {"tile_type":"plank","kept_area_cm2":1950.0,"kept_share":0.789,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[330.0,259.0],[200.0,259.0],[200.0,244.0],[330.0,244.0]]]},
    {"tile_type":"plank","kept_area_cm2":1035.0,"kept_share":0.419,"small_cut":false,"walls":["right","bottom"],"kept_shape_cm":[[[399.0,259.0],[330.0,259.0],[330.0,244.0],[399.0,244.0]]]}
  ]
}
```
