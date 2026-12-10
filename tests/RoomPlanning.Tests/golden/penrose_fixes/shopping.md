# Golden: Penrose floor - plan and shopping data

Exported from the Room Planner (Squidy Defence) on 2025-01-15 10:30. Lengths in cm, areas in m² unless marked cm², angles in degrees.

## Room

- 330 × 210 cm, floor area 6.93 m².
- Tiled with a true Penrose rhombus tiling (P3): two rhombus tile types with 20 cm edges, laid edge to edge.

## Tile types

| Tile | Material | Color | Angles | Height | Diagonals (long × short) | Area each |
|---|---|---|---|---|---|---|
| Thick rhombus | Oak | #D6AB70 | 72° / 108° | 19.02 cm | 32.36 × 23.51 cm | 380.4 cm² |
| Thin rhombus | Walnut | #61402B | 36° / 144° | 11.76 cm | 38.04 × 12.36 cm | 235.1 cm² |

## Quantities

| Tile | Whole tiles | Tiles to cut | Tiles to buy | Floor covered | Tile area bought | Off-cut waste | Small cuts |
|---|---|---|---|---|---|---|---|
| Thick rhombus (Oak) | 108 | 49 | **157** | 5.01 m² | 5.97 m² | 0.97 m² | 12 |
| Thin rhombus (Walnut) | 69 | 30 | **99** | 1.92 m² | 2.33 m² | 0.41 m² | 7 |
| All | 177 | 79 | **256** | 6.93 m² | 8.30 m² | 1.37 m² | 19 |

## Skirting

- 10.80 m of skirting: 10.80 m of wall, no doorways entered.
- **5** boards of 240 cm, with 10% added for the cuts.
- 4 inside corners and 0 outside corners (jutting into the room), each a mitre cut or a corner piece.

## Assumptions

- Every tile that has to be cut is counted as one whole tile to buy; off-cuts are not reused anywhere else.
- No spare tiles and no allowance for breakage or cutting mistakes are included.
- Tiles are cut exactly at the wall lines: no expansion gap or joint width between tiles is modeled.
- A small cut keeps less than 20% of its tile - fiddly to cut and easy to break.
- Across a large Penrose floor thick and thin tiles occur in the golden ratio (about 1.618 : 1); one room deviates a little from it.

## Cut pieces

79 tiles have to be cut to fit along the walls. Each is listed in `cut_pieces` in the data below: its tile type, how much of it stays on the floor, which walls it is cut along, and the shape that stays - corners in cm from the room's top-left corner as drawn, x along the 330 cm width and y along the 210 cm depth.

## Data

```json
{
  "about": "A floor plan of the room \"Golden\" from the Room Planner in Squidy Defence: a rectangular room, tiled with a true Penrose rhombus tiling (P3) of thick and thin rhombi, every tile edge to edge. For a shopping list use tile_types (what each tile is, and how many to buy), totals, and skirting (the boards along the walls); cut_pieces lists every tile that has to be cut to fit along the walls.",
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
    "pattern": "true Penrose rhombus tiling (P3), every tile edge to edge",
    "pattern_id": "penrose_rhombs",
    "tile_edge_cm": 20.0,
    "pattern_rotation_deg": 0.0,
    "pattern_offset_cm": [0.0,0.0]
  },
  "tile_types": [
    {
      "id": "thick",
      "name": "Thick rhombus",
      "material": "Oak",
      "wood_species": "oak",
      "color_hex": "#D6AB70",
      "shape": "rhombus",
      "edge_cm": 20.0,
      "angles_deg": [72,108],
      "height_cm": 19.02,
      "long_diagonal_cm": 32.36,
      "short_diagonal_cm": 23.51,
      "area_cm2": 380.4,
      "whole_tiles": 108,
      "tiles_to_cut": 49,
      "tiles_to_buy": 157,
      "small_cuts": 12,
      "floor_area_covered_m2": 5.008,
      "tile_area_bought_m2": 5.973,
      "offcut_waste_m2": 0.965
    },
    {
      "id": "thin",
      "name": "Thin rhombus",
      "material": "Walnut",
      "wood_species": "walnut",
      "color_hex": "#61402B",
      "shape": "rhombus",
      "edge_cm": 20.0,
      "angles_deg": [36,144],
      "height_cm": 11.76,
      "long_diagonal_cm": 38.04,
      "short_diagonal_cm": 12.36,
      "area_cm2": 235.1,
      "whole_tiles": 69,
      "tiles_to_cut": 30,
      "tiles_to_buy": 99,
      "small_cuts": 7,
      "floor_area_covered_m2": 1.922,
      "tile_area_bought_m2": 2.328,
      "offcut_waste_m2": 0.405
    }
  ],
  "totals": {
    "whole_tiles": 177,
    "tiles_to_cut": 79,
    "tiles_to_buy": 256,
    "small_cuts": 19,
    "floor_area_covered_m2": 6.93,
    "tile_area_bought_m2": 8.3,
    "offcut_waste_m2": 1.37,
    "offcut_waste_share": 0.165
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
  "matching_rules": {
    "tiles_breaking_rules_on_floor": 2,
    "hand_fixes": 9,
    "note": "Only matters if the matching rules' decorative arcs are reproduced on the tiles (as inlays, say); plain tiles don't show them."
  },
  "assumptions": [
    "Every tile that has to be cut is counted as one whole tile to buy; off-cuts are not reused anywhere else.",
    "No spare tiles and no allowance for breakage or cutting mistakes are included.",
    "Tiles are cut exactly at the wall lines: no expansion gap or joint width between tiles is modeled.",
    "A small cut keeps less than 20% of its tile - fiddly to cut and easy to break.",
    "Across a large Penrose floor thick and thin tiles occur in the golden ratio (about 1.618 : 1); one room deviates a little from it."
  ],
  "cut_pieces": [
    {"tile_type":"thick","kept_area_cm2":200.9,"kept_share":0.528,"small_cut":false,"walls":["top","left"],"kept_shape_cm":[[[17.9,12.7],[0.0,12.7],[0.0,0.0],[13.8,0.0]]]},
    {"tile_type":"thick","kept_area_cm2":4.6,"kept_share":0.012,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[1.7,62.5],[0.0,62.5],[0.0,57.1]]]},
    {"tile_type":"thick","kept_area_cm2":4.6,"kept_share":0.012,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[1.7,124.0],[0.0,124.0],[0.0,118.7]]]},
    {"tile_type":"thick","kept_area_cm2":18.3,"kept_share":0.048,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[54.1,0.9],[34.1,0.9],[33.8,0.0],[53.8,0.0]]]},
    {"tile_type":"thick","kept_area_cm2":108.1,"kept_share":0.284,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[49.7,210.0],[29.7,210.0],[27.9,204.6],[47.9,204.6]]]},
    {"tile_type":"thick","kept_area_cm2":253.4,"kept_share":0.666,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[155.0,12.7],[135.0,12.7],[130.9,0.0],[150.9,0.0]]]},
    {"tile_type":"thick","kept_area_cm2":253.4,"kept_share":0.666,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[207.4,12.7],[187.4,12.7],[183.2,0.0],[203.2,0.0]]]},
    {"tile_type":"thick","kept_area_cm2":108.1,"kept_share":0.284,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[186.8,210.0],[166.8,210.0],[165.0,204.6],[185.0,204.6]]]},
    {"tile_type":"thick","kept_area_cm2":108.1,"kept_share":0.284,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[303.8,210.0],[283.8,210.0],[282.1,204.6],[302.1,204.6]]]},
    {"tile_type":"thick","kept_area_cm2":96.5,"kept_share":0.254,"small_cut":false,"walls":["top","right"],"kept_shape_cm":[[[330.0,12.7],[324.4,12.7],[320.3,0.0],[330.0,0.0]]]},
    {"tile_type":"thick","kept_area_cm2":164.5,"kept_share":0.432,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,173.8],[324.4,173.8],[318.3,154.8],[330.0,154.8]]]},
    {"tile_type":"thin","kept_area_cm2":115.5,"kept_share":0.491,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[1.7,24.4],[0.0,24.4],[0.0,12.7],[17.9,12.7]]]},
    {"tile_type":"thin","kept_area_cm2":50.0,"kept_share":0.213,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[0.0,101.8],[0.0,93.2],[11.7,93.2]]]},
    {"tile_type":"thin","kept_area_cm2":50.0,"kept_share":0.213,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[0.0,201.4],[0.0,192.8],[11.7,192.8]]]},
    {"tile_type":"thin","kept_area_cm2":108.1,"kept_share":0.46,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[157.6,210.0],[137.6,210.0],[145.0,204.6],[165.0,204.6]]]},
    {"tile_type":"thin","kept_area_cm2":108.1,"kept_share":0.46,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[302.1,5.4],[282.1,5.4],[289.5,0.0],[309.5,0.0]]]},
    {"tile_type":"thin","kept_area_cm2":11.2,"kept_share":0.048,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,74.2],[324.4,74.2],[330.0,70.2]]]},
    {"tile_type":"thin","kept_area_cm2":50.0,"kept_share":0.213,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,154.8],[318.3,154.8],[330.0,146.3]]]},
    {"tile_type":"thick","kept_area_cm2":282.0,"kept_share":0.741,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[11.7,154.8],[17.9,173.8],[0.0,173.8],[0.0,154.8]]]},
    {"tile_type":"thin","kept_area_cm2":115.5,"kept_share":0.491,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[17.9,74.2],[0.0,74.2],[0.0,62.5],[1.7,62.5]]]},
    {"tile_type":"thin","kept_area_cm2":11.2,"kept_share":0.048,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,177.9],[324.4,173.8],[330.0,173.8]]]},
    {"tile_type":"thin","kept_area_cm2":50.0,"kept_share":0.213,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,101.8],[318.3,93.2],[330.0,93.2]]]},
    {"tile_type":"thin","kept_area_cm2":11.2,"kept_share":0.048,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,16.7],[324.4,12.7],[330.0,12.7]]]},
    {"tile_type":"thick","kept_area_cm2":282.0,"kept_share":0.741,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[11.7,192.8],[0.0,192.8],[0.0,173.8],[17.9,173.8]]]},
    {"tile_type":"thick","kept_area_cm2":4.6,"kept_share":0.012,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[0.0,129.4],[0.0,124.0],[1.7,124.0]]]},
    {"tile_type":"thick","kept_area_cm2":282.0,"kept_share":0.741,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[11.7,93.2],[0.0,93.2],[0.0,74.2],[17.9,74.2]]]},
    {"tile_type":"thick","kept_area_cm2":4.6,"kept_share":0.012,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[0.0,29.8],[0.0,24.4],[1.7,24.4]]]},
    {"tile_type":"thick","kept_area_cm2":108.1,"kept_share":0.284,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[110.9,210.0],[90.9,210.0],[92.6,204.6],[112.6,204.6]]]},
    {"tile_type":"thick","kept_area_cm2":253.4,"kept_share":0.666,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[90.3,12.7],[70.3,12.7],[74.4,0.0],[94.4,0.0]]]},
    {"tile_type":"thick","kept_area_cm2":108.1,"kept_share":0.284,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[248.0,210.0],[228.0,210.0],[229.7,204.6],[249.7,204.6]]]},
    {"tile_type":"thick","kept_area_cm2":253.4,"kept_share":0.666,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[259.7,12.7],[239.7,12.7],[243.8,0.0],[263.8,0.0]]]},
    {"tile_type":"thick","kept_area_cm2":164.5,"kept_share":0.432,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,93.2],[318.3,93.2],[324.4,74.2],[330.0,74.2]]]},
    {"tile_type":"thick","kept_area_cm2":135.8,"kept_share":0.357,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[34.1,0.9],[17.9,12.7],[13.8,0.0],[33.8,0.0]]]},
    {"tile_type":"thick","kept_area_cm2":346.1,"kept_share":0.91,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[187.4,12.7],[171.2,24.4],[165.0,5.4],[172.4,0.0],[183.2,0.0]]]},
    {"tile_type":"thick","kept_area_cm2":346.1,"kept_share":0.91,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[324.4,12.7],[308.3,24.4],[302.1,5.4],[309.5,0.0],[320.3,0.0]]]},
    {"tile_type":"thick","kept_area_cm2":342.9,"kept_share":0.901,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[17.9,112.3],[1.7,124.0],[0.0,118.7],[0.0,101.8],[11.7,93.2]]]},
    {"tile_type":"thick","kept_area_cm2":203.3,"kept_share":0.534,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,70.2],[324.4,74.2],[318.3,55.2],[330.0,46.7]]]},
    {"tile_type":"thick","kept_area_cm2":199.2,"kept_share":0.524,"small_cut":false,"walls":["bottom","left"],"kept_shape_cm":[[[17.3,210.0],[0.0,210.0],[0.0,201.4],[11.7,192.8]]]},
    {"tile_type":"thick","kept_area_cm2":225.6,"kept_share":0.593,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[206.8,210.0],[186.8,210.0],[185.0,204.6],[201.2,192.8]]]},
    {"tile_type":"thick","kept_area_cm2":24.8,"kept_share":0.065,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[166.8,210.0],[157.6,210.0],[165.0,204.6]]]},
    {"tile_type":"thick","kept_area_cm2":3.3,"kept_share":0.009,"small_cut":true,"walls":["right","bottom"],"kept_shape_cm":[[[330.0,210.0],[327.0,210.0],[330.0,207.8]]]},
    {"tile_type":"thin","kept_area_cm2":213.9,"kept_share":0.91,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[165.0,5.4],[171.2,24.4],[155.0,12.7],[150.9,0.0],[157.6,0.0]]]},
    {"tile_type":"thin","kept_area_cm2":211.9,"kept_share":0.901,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[11.7,55.2],[17.9,74.2],[1.7,62.5],[0.0,57.1],[0.0,46.7]]]},
    {"tile_type":"thin","kept_area_cm2":50.0,"kept_share":0.213,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[11.7,154.8],[0.0,154.8],[0.0,146.3]]]},
    {"tile_type":"thin","kept_area_cm2":125.7,"kept_share":0.534,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,101.8],[330.0,116.3],[324.4,112.3],[318.3,93.2]]]},
    {"tile_type":"thin","kept_area_cm2":139.5,"kept_share":0.593,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[27.9,204.6],[29.7,210.0],[17.3,210.0],[11.7,192.8]]]},
    {"tile_type":"thin","kept_area_cm2":139.5,"kept_share":0.593,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[217.4,204.6],[219.1,210.0],[206.8,210.0],[201.2,192.8]]]},
    {"tile_type":"thin","kept_area_cm2":15.4,"kept_share":0.065,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[309.5,210.0],[303.8,210.0],[302.1,204.6]]]},
    {"tile_type":"thin","kept_area_cm2":0.3,"kept_share":0.001,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[54.1,0.9],[53.8,0.0],[54.4,0.0]]]},
    {"tile_type":"thin","kept_area_cm2":222.0,"kept_share":0.944,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[135.0,12.7],[128.8,31.7],[122.6,12.7],[126.8,0.0],[130.9,0.0]]]},
    {"tile_type":"thin","kept_area_cm2":52.2,"kept_share":0.222,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[207.4,12.7],[203.2,0.0],[211.5,0.0]]]},
    {"tile_type":"thin","kept_area_cm2":174.9,"kept_share":0.744,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[60.3,204.6],[58.5,210.0],[49.7,210.0],[47.9,204.6],[54.1,185.6]]]},
    {"tile_type":"thin","kept_area_cm2":174.9,"kept_share":0.744,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[229.7,204.6],[228.0,210.0],[219.1,210.0],[217.4,204.6],[223.5,185.6]]]},
    {"tile_type":"thin","kept_area_cm2":9.5,"kept_share":0.04,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[283.8,210.0],[280.3,210.0],[282.1,204.6]]]},
    {"tile_type":"thick","kept_area_cm2":366.1,"kept_share":0.962,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,40.2],[330.0,46.7],[318.3,55.2],[302.1,43.4],[318.3,31.7]]]},
    {"tile_type":"thick","kept_area_cm2":40.2,"kept_share":0.106,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[282.1,5.4],[274.6,0.0],[289.5,0.0]]]},
    {"tile_type":"thick","kept_area_cm2":298.4,"kept_share":0.784,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,116.3],[330.0,131.7],[324.4,135.8],[308.3,124.0],[324.4,112.3]]]},
    {"tile_type":"thick","kept_area_cm2":310.6,"kept_share":0.816,"small_cut":false,"walls":["right","bottom"],"kept_shape_cm":[[[330.0,201.4],[330.0,207.8],[327.0,210.0],[309.5,210.0],[302.1,204.6],[318.3,192.8]]]},
    {"tile_type":"thick","kept_area_cm2":40.2,"kept_share":0.106,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[165.0,5.4],[157.6,0.0],[172.4,0.0]]]},
    {"tile_type":"thick","kept_area_cm2":324.9,"kept_share":0.854,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[282.1,204.6],[274.6,210.0],[257.2,210.0],[249.7,204.6],[265.9,192.8]]]},
    {"tile_type":"thick","kept_area_cm2":40.2,"kept_share":0.106,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[112.6,5.4],[105.2,0.0],[120.1,0.0]]]},
    {"tile_type":"thick","kept_area_cm2":324.9,"kept_share":0.854,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[145.0,204.6],[137.6,210.0],[120.1,210.0],[112.6,204.6],[128.8,192.8]]]},
    {"tile_type":"thick","kept_area_cm2":366.1,"kept_share":0.962,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[27.9,43.4],[11.7,55.2],[0.0,46.7],[0.0,40.2],[11.7,31.7]]]},
    {"tile_type":"thin","kept_area_cm2":125.7,"kept_share":0.534,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,146.3],[318.3,154.8],[324.4,135.8],[330.0,131.7]]]},
    {"tile_type":"thin","kept_area_cm2":83.9,"kept_share":0.357,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[223.5,0.9],[207.4,12.7],[211.5,0.0],[223.8,0.0]]]},
    {"tile_type":"thin","kept_area_cm2":15.4,"kept_share":0.065,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[280.3,210.0],[274.6,210.0],[282.1,204.6]]]},
    {"tile_type":"thin","kept_area_cm2":213.9,"kept_share":0.91,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[122.6,12.7],[106.5,24.4],[112.6,5.4],[120.1,0.0],[126.8,0.0]]]},
    {"tile_type":"thin","kept_area_cm2":211.9,"kept_share":0.901,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[11.7,31.7],[0.0,40.2],[0.0,29.8],[1.7,24.4],[17.9,12.7]]]},
    {"tile_type":"thin","kept_area_cm2":139.5,"kept_share":0.593,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[70.9,210.0],[58.5,210.0],[60.3,204.6],[76.5,192.8]]]},
    {"tile_type":"thick","kept_area_cm2":203.3,"kept_share":0.534,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,177.9],[330.0,201.4],[318.3,192.8],[324.4,173.8]]]},
    {"tile_type":"thick","kept_area_cm2":24.8,"kept_share":0.065,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[257.2,210.0],[248.0,210.0],[249.7,204.6]]]},
    {"tile_type":"thick","kept_area_cm2":203.3,"kept_share":0.534,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,16.7],[330.0,40.2],[318.3,31.7],[324.4,12.7]]]},
    {"tile_type":"thick","kept_area_cm2":24.8,"kept_share":0.065,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[120.1,210.0],[110.9,210.0],[112.6,204.6]]]},
    {"tile_type":"thick","kept_area_cm2":346.1,"kept_share":0.91,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[282.1,5.4],[275.9,24.4],[259.7,12.7],[263.8,0.0],[274.6,0.0]]]},
    {"tile_type":"thick","kept_area_cm2":225.6,"kept_share":0.593,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[92.6,204.6],[90.9,210.0],[70.9,210.0],[76.5,192.8]]]},
    {"tile_type":"thick","kept_area_cm2":135.8,"kept_share":0.357,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[239.7,12.7],[223.5,0.9],[223.8,0.0],[243.8,0.0]]]},
    {"tile_type":"thick","kept_area_cm2":342.9,"kept_share":0.901,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[17.9,135.8],[11.7,154.8],[0.0,146.3],[0.0,129.4],[1.7,124.0]]]},
    {"tile_type":"thick","kept_area_cm2":346.1,"kept_share":0.91,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[112.6,5.4],[106.5,24.4],[90.3,12.7],[94.4,0.0],[105.2,0.0]]]},
    {"tile_type":"thick","kept_area_cm2":135.8,"kept_share":0.357,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[70.3,12.7],[54.1,0.9],[54.4,0.0],[74.4,0.0]]]}
  ]
}
```
