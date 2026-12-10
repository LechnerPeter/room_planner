# Golden: floor plan and shopping data - Herringbone

Exported from the Room Planner (Squidy Defence) on 2025-01-15 10:30. Lengths in cm, areas in m² unless marked cm², angles in degrees.

## Room

- 330 × 210 cm, floor area 6.93 m².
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
| Plank A (Oak) | 40 | 40 | **80** | 3.58 m² | 4.80 m² | 1.22 m² | 7 |
| Plank B (Walnut) | 40 | 40 | **80** | 3.35 m² | 4.80 m² | 1.45 m² | 7 |
| All | 80 | 80 | **160** | 6.93 m² | 9.60 m² | 2.67 m² | 14 |

## Skirting

- 10.80 m of skirting: 10.80 m of wall, no doorways entered.
- **5** boards of 240 cm, with 10% added for the cuts.
- 4 inside corners and 0 outside corners (jutting into the room), each a mitre cut or a corner piece.

## Assumptions

- Every tile that has to be cut is counted as one whole tile to buy; off-cuts are not reused anywhere else.
- No spare tiles and no allowance for breakage or cutting mistakes are included.
- Tiles are cut exactly at the wall lines: no expansion gap or joint width between tiles is modeled.
- A small cut keeps less than 20% of its tile - fiddly to cut and easy to break.
- A and B planks are the same size, laid at right angles to each other. In tongue-and-groove herringbone parquet they are the left- and right-handed planks sold as A and B; plain planks or tiles serve as both. There are as many of each, give or take a few along the walls.

## Cut pieces

80 tiles have to be cut to fit along the walls. Each is listed in `cut_pieces` in the data below: its tile type, how much of it stays on the floor, which walls it is cut along, and the shape that stays - corners in cm from the room's top-left corner as drawn, x along the 330 cm width and y along the 210 cm depth.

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
    "pattern": "classic herringbone: rectangular planks, each at right angles to the ones it meets end on, zig-zagging along the pattern's x axis",
    "pattern_id": "herringbone",
    "plank_width_cm": 10.0,
    "plank_length_cm": 60.0,
    "planks_side_by_side": 1,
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
      "tiles_to_cut": 40,
      "tiles_to_buy": 80,
      "small_cuts": 7,
      "floor_area_covered_m2": 3.583,
      "tile_area_bought_m2": 4.8,
      "offcut_waste_m2": 1.217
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
      "whole_tiles": 40,
      "tiles_to_cut": 40,
      "tiles_to_buy": 80,
      "small_cuts": 7,
      "floor_area_covered_m2": 3.347,
      "tile_area_bought_m2": 4.8,
      "offcut_waste_m2": 1.453
    }
  ],
  "totals": {
    "whole_tiles": 80,
    "tiles_to_cut": 80,
    "tiles_to_buy": 160,
    "small_cuts": 14,
    "floor_area_covered_m2": 6.93,
    "tile_area_bought_m2": 9.6,
    "offcut_waste_m2": 2.67,
    "offcut_waste_share": 0.278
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
    "A and B planks are the same size, laid at right angles to each other. In tongue-and-groove herringbone parquet they are the left- and right-handed planks sold as A and B; plain planks or tiles serve as both. There are as many of each, give or take a few along the walls."
  ],
  "cut_pieces": [
    {"tile_type":"plank_a","kept_area_cm2":5.6,"kept_share":0.009,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[2.4,69.6],[0.0,72.0],[0.0,67.3]]]},
    {"tile_type":"plank_b","kept_area_cm2":83.5,"kept_share":0.139,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[9.4,62.6],[2.4,69.6],[0.0,67.3],[0.0,53.1]]]},
    {"tile_type":"plank_a","kept_area_cm2":5.6,"kept_share":0.009,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[2.4,154.5],[0.0,156.9],[0.0,152.1]]]},
    {"tile_type":"plank_b","kept_area_cm2":83.5,"kept_share":0.139,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[9.4,147.4],[2.4,154.5],[0.0,152.1],[0.0,138.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":0.8,"kept_share":0.001,"small_cut":true,"walls":["top","left"],"kept_shape_cm":[[[0.0,1.3],[0.0,0.0],[1.3,0.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":183.5,"kept_share":0.306,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[16.5,69.6],[0.0,86.2],[0.0,72.0],[9.4,62.6]]]},
    {"tile_type":"plank_b","kept_area_cm2":283.5,"kept_share":0.472,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[23.6,62.6],[16.5,69.6],[0.0,53.1],[0.0,39.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":183.5,"kept_share":0.306,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[16.5,154.5],[0.0,171.0],[0.0,156.9],[9.4,147.4]]]},
    {"tile_type":"plank_b","kept_area_cm2":283.5,"kept_share":0.472,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[23.6,147.4],[16.5,154.5],[0.0,138.0],[0.0,123.8]]]},
    {"tile_type":"plank_b","kept_area_cm2":0.8,"kept_share":0.001,"small_cut":true,"walls":["bottom","left"],"kept_shape_cm":[[[1.3,210.0],[0.0,210.0],[0.0,208.7]]]},
    {"tile_type":"plank_a","kept_area_cm2":118.4,"kept_share":0.197,"small_cut":true,"walls":["top","left"],"kept_shape_cm":[[[0.0,15.4],[0.0,1.3],[1.3,0.0],[15.4,0.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":383.5,"kept_share":0.639,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[30.6,69.6],[0.0,100.3],[0.0,86.2],[23.6,62.6]]]},
    {"tile_type":"plank_b","kept_area_cm2":483.5,"kept_share":0.806,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[37.7,62.6],[30.6,69.6],[0.0,39.0],[0.0,24.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":383.5,"kept_share":0.639,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[30.6,154.5],[0.0,185.1],[0.0,171.0],[23.6,147.4]]]},
    {"tile_type":"plank_b","kept_area_cm2":483.5,"kept_share":0.806,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[37.7,147.4],[30.6,154.5],[0.0,123.8],[0.0,109.7]]]},
    {"tile_type":"plank_b","kept_area_cm2":118.4,"kept_share":0.197,"small_cut":true,"walls":["bottom","left"],"kept_shape_cm":[[[15.4,210.0],[1.3,210.0],[0.0,208.7],[0.0,194.6]]]},
    {"tile_type":"plank_a","kept_area_cm2":312.8,"kept_share":0.521,"small_cut":false,"walls":["top","left"],"kept_shape_cm":[[[2.4,27.2],[0.0,24.9],[0.0,15.4],[15.4,0.0],[29.6,0.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":577.9,"kept_share":0.963,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[44.8,69.6],[2.4,112.1],[0.0,109.7],[0.0,100.3],[37.7,62.6]]]},
    {"tile_type":"plank_a","kept_area_cm2":577.9,"kept_share":0.963,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[44.8,154.5],[2.4,196.9],[0.0,194.6],[0.0,185.1],[37.7,147.4]]]},
    {"tile_type":"plank_b","kept_area_cm2":234.9,"kept_share":0.392,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[29.6,210.0],[15.4,210.0],[2.4,196.9],[9.4,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":334.9,"kept_share":0.558,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[16.5,27.2],[9.4,20.1],[29.6,0.0],[43.7,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":234.9,"kept_share":0.392,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[43.7,210.0],[29.6,210.0],[16.5,196.9],[23.6,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":334.9,"kept_share":0.558,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[30.6,27.2],[23.6,20.1],[43.7,0.0],[57.9,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":234.9,"kept_share":0.392,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[57.9,210.0],[43.7,210.0],[30.6,196.9],[37.7,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":334.9,"kept_share":0.558,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[44.8,27.2],[37.7,20.1],[57.9,0.0],[72.0,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":234.9,"kept_share":0.392,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[72.0,210.0],[57.9,210.0],[44.8,196.9],[51.9,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":334.9,"kept_share":0.558,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[58.9,27.2],[51.9,20.1],[72.0,0.0],[86.2,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":234.9,"kept_share":0.392,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[86.2,210.0],[72.0,210.0],[58.9,196.9],[66.0,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":334.9,"kept_share":0.558,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[73.1,27.2],[66.0,20.1],[86.2,0.0],[100.3,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":234.9,"kept_share":0.392,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[100.3,210.0],[86.2,210.0],[73.1,196.9],[80.1,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":334.9,"kept_share":0.558,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[87.2,27.2],[80.1,20.1],[100.3,0.0],[114.4,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":234.9,"kept_share":0.392,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[114.4,210.0],[100.3,210.0],[87.2,196.9],[94.3,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":334.9,"kept_share":0.558,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[101.4,27.2],[94.3,20.1],[114.4,0.0],[128.6,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":234.9,"kept_share":0.392,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[128.6,210.0],[114.4,210.0],[101.4,196.9],[108.4,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":334.9,"kept_share":0.558,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[115.5,27.2],[108.4,20.1],[128.6,0.0],[142.7,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":234.9,"kept_share":0.392,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[142.7,210.0],[128.6,210.0],[115.5,196.9],[122.6,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":334.9,"kept_share":0.558,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[129.6,27.2],[122.6,20.1],[142.7,0.0],[156.9,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":234.9,"kept_share":0.392,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[156.9,210.0],[142.7,210.0],[129.6,196.9],[136.7,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":334.9,"kept_share":0.558,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[143.8,27.2],[136.7,20.1],[156.9,0.0],[171.0,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":234.9,"kept_share":0.392,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[171.0,210.0],[156.9,210.0],[143.8,196.9],[150.9,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":334.9,"kept_share":0.558,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[157.9,27.2],[150.9,20.1],[171.0,0.0],[185.1,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":234.9,"kept_share":0.392,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[185.1,210.0],[171.0,210.0],[157.9,196.9],[165.0,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":334.9,"kept_share":0.558,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[172.1,27.2],[165.0,20.1],[185.1,0.0],[199.3,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":234.9,"kept_share":0.392,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[199.3,210.0],[185.1,210.0],[172.1,196.9],[179.1,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":334.9,"kept_share":0.558,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[186.2,27.2],[179.1,20.1],[199.3,0.0],[213.4,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":234.9,"kept_share":0.392,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[213.4,210.0],[199.3,210.0],[186.2,196.9],[193.3,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":334.9,"kept_share":0.558,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[200.4,27.2],[193.3,20.1],[213.4,0.0],[227.6,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":234.9,"kept_share":0.392,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[227.6,210.0],[213.4,210.0],[200.4,196.9],[207.4,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":334.9,"kept_share":0.558,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[214.5,27.2],[207.4,20.1],[227.6,0.0],[241.7,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":234.9,"kept_share":0.392,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[241.7,210.0],[227.6,210.0],[214.5,196.9],[221.6,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":334.9,"kept_share":0.558,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[228.6,27.2],[221.6,20.1],[241.7,0.0],[255.9,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":234.9,"kept_share":0.392,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[255.9,210.0],[241.7,210.0],[228.6,196.9],[235.7,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":334.9,"kept_share":0.558,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[242.8,27.2],[235.7,20.1],[255.9,0.0],[270.0,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":234.9,"kept_share":0.392,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[270.0,210.0],[255.9,210.0],[242.8,196.9],[249.9,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":334.9,"kept_share":0.558,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[256.9,27.2],[249.9,20.1],[270.0,0.0],[284.1,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":234.9,"kept_share":0.392,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[284.1,210.0],[270.0,210.0],[256.9,196.9],[264.0,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":334.9,"kept_share":0.558,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[271.1,27.2],[264.0,20.1],[284.1,0.0],[298.3,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":234.9,"kept_share":0.392,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[298.3,210.0],[284.1,210.0],[271.1,196.9],[278.1,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":334.9,"kept_share":0.558,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[285.2,27.2],[278.1,20.1],[298.3,0.0],[312.4,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":577.9,"kept_share":0.963,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,57.9],[330.0,67.3],[327.6,69.6],[285.2,27.2],[292.3,20.1]]]},
    {"tile_type":"plank_b","kept_area_cm2":577.9,"kept_share":0.963,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,142.7],[330.0,152.1],[327.6,154.5],[285.2,112.1],[292.3,105.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":234.9,"kept_share":0.392,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[312.4,210.0],[298.3,210.0],[285.2,196.9],[292.3,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":334.9,"kept_share":0.558,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[299.4,27.2],[292.3,20.1],[312.4,0.0],[326.6,0.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":483.5,"kept_share":0.806,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,81.4],[299.4,112.1],[292.3,105.0],[330.0,67.3]]]},
    {"tile_type":"plank_b","kept_area_cm2":383.5,"kept_share":0.639,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,43.7],[330.0,57.9],[299.4,27.2],[306.4,20.1]]]},
    {"tile_type":"plank_a","kept_area_cm2":483.5,"kept_share":0.806,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,166.3],[299.4,196.9],[292.3,189.9],[330.0,152.1]]]},
    {"tile_type":"plank_b","kept_area_cm2":383.5,"kept_share":0.639,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,128.6],[330.0,142.7],[299.4,112.1],[306.4,105.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":234.9,"kept_share":0.392,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[326.6,210.0],[312.4,210.0],[299.4,196.9],[306.4,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":277.6,"kept_share":0.463,"small_cut":false,"walls":["top","right"],"kept_shape_cm":[[[330.0,10.7],[313.5,27.2],[306.4,20.1],[326.6,0.0],[330.0,0.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":283.5,"kept_share":0.472,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,95.6],[313.5,112.1],[306.4,105.0],[330.0,81.4]]]},
    {"tile_type":"plank_b","kept_area_cm2":183.5,"kept_share":0.306,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,29.6],[330.0,43.7],[313.5,27.2],[320.6,20.1]]]},
    {"tile_type":"plank_a","kept_area_cm2":283.5,"kept_share":0.472,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,180.4],[313.5,196.9],[306.4,189.9],[330.0,166.3]]]},
    {"tile_type":"plank_b","kept_area_cm2":183.5,"kept_share":0.306,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,114.4],[330.0,128.6],[313.5,112.1],[320.6,105.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":177.6,"kept_share":0.296,"small_cut":false,"walls":["right","bottom"],"kept_shape_cm":[[[330.0,199.3],[330.0,210.0],[326.6,210.0],[313.5,196.9],[320.6,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":83.5,"kept_share":0.139,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,24.9],[327.6,27.2],[320.6,20.1],[330.0,10.7]]]},
    {"tile_type":"plank_a","kept_area_cm2":83.5,"kept_share":0.139,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,109.7],[327.6,112.1],[320.6,105.0],[330.0,95.6]]]},
    {"tile_type":"plank_b","kept_area_cm2":5.6,"kept_share":0.009,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,29.6],[327.6,27.2],[330.0,24.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":83.5,"kept_share":0.139,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,194.6],[327.6,196.9],[320.6,189.9],[330.0,180.4]]]},
    {"tile_type":"plank_b","kept_area_cm2":5.6,"kept_share":0.009,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,114.4],[327.6,112.1],[330.0,109.7]]]},
    {"tile_type":"plank_b","kept_area_cm2":5.6,"kept_share":0.009,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,199.3],[327.6,196.9],[330.0,194.6]]]}
  ]
}
```
