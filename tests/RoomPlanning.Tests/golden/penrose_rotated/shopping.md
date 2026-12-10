# Golden: Penrose floor - plan and shopping data

Exported from the Room Planner (Squidy Defence) on 2025-01-15 10:30. Lengths in cm, areas in m² unless marked cm², angles in degrees.

## Room

- 300 × 220 cm, floor area 6.60 m².
- The floor stops 0.5 cm short of the walls - an expansion gap, under the skirting - so 6.55 m² of it is laid.
- Tiled with a true Penrose rhombus tiling (P3): two rhombus tile types with 20 cm edges, laid edge to edge.

## Tile types

| Tile | Material | Color | Angles | Height | Diagonals (long × short) | Area each |
|---|---|---|---|---|---|---|
| Thick rhombus | Oak | #D6AB70 | 72° / 108° | 19.02 cm | 32.36 × 23.51 cm | 380.4 cm² |
| Thin rhombus | Walnut | #61402B | 36° / 144° | 11.76 cm | 38.04 × 12.36 cm | 235.1 cm² |

## Quantities

| Tile | Whole tiles | Tiles to cut | Tiles to buy | Floor covered | Tile area bought | Off-cut waste | Small cuts |
|---|---|---|---|---|---|---|---|
| Thick rhombus (Oak) | 101 | 52 | **153** | 4.76 m² | 5.82 m² | 1.06 m² | 17 |
| Thin rhombus (Walnut) | 60 | 28 | **88** | 1.79 m² | 2.07 m² | 0.28 m² | 9 |
| All | 161 | 80 | **241** | 6.55 m² | 7.89 m² | 1.34 m² | 26 |

## Skirting

- 9.50 m of skirting: 10.40 m of wall, less 0.90 m of doorways.
- **5** boards of 240 cm, with 10% added for the cuts.
- 4 inside corners and 0 outside corners (jutting into the room), each a mitre cut or a corner piece.

## Assumptions

- Every tile that has to be cut is counted as one whole tile to buy; off-cuts are not reused anywhere else.
- No spare tiles and no allowance for breakage or cutting mistakes are included.
- The floor stops 0.5 cm short of every wall - an expansion gap, hidden under the skirting - and tiles are cut along that line; no joint width between tiles is modeled.
- A small cut keeps less than 20% of its tile - fiddly to cut and easy to break.
- Across a large Penrose floor thick and thin tiles occur in the golden ratio (about 1.618 : 1); one room deviates a little from it.

## Cut pieces

80 tiles have to be cut to fit along the walls. Each is listed in `cut_pieces` in the data below: its tile type, how much of it stays on the floor, which walls it is cut along, and the shape that stays - corners in cm from the room's top-left corner as drawn, x along the 300 cm width and y along the 220 cm depth.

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
    "width_cm": 300.0,
    "depth_cm": 220.0,
    "floor_area_m2": 6.6,
    "perimeter_cm": 1040.0,
    "expansion_gap_cm": 0.5,
    "laid_floor_area_m2": 6.548,
    "corners_cm": [[0.0,0.0],[300.0,0.0],[300.0,220.0],[0.0,220.0]],
    "walls": [
      {"wall":"top","from_cm":[0.0,0.0],"to_cm":[300.0,0.0],"length_cm":300.0},
      {"wall":"right","from_cm":[300.0,0.0],"to_cm":[300.0,220.0],"length_cm":220.0},
      {"wall":"bottom","from_cm":[300.0,220.0],"to_cm":[0.0,220.0],"length_cm":300.0},
      {"wall":"left","from_cm":[0.0,220.0],"to_cm":[0.0,0.0],"length_cm":220.0}
    ],
    "expansion_gap_note": "The floor stops expansion_gap_cm short of every wall (0: it reaches the walls); laid_floor_area_m2 is the area inside that line, which the tiles cover."
  },
  "layout": {
    "pattern": "true Penrose rhombus tiling (P3), every tile edge to edge",
    "pattern_id": "penrose_rhombs",
    "tile_edge_cm": 20.0,
    "pattern_rotation_deg": 17.0,
    "pattern_offset_cm": [123.4,-567.8]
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
      "whole_tiles": 101,
      "tiles_to_cut": 52,
      "tiles_to_buy": 153,
      "small_cuts": 17,
      "floor_area_covered_m2": 4.758,
      "tile_area_bought_m2": 5.82,
      "offcut_waste_m2": 1.063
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
      "whole_tiles": 60,
      "tiles_to_cut": 28,
      "tiles_to_buy": 88,
      "small_cuts": 9,
      "floor_area_covered_m2": 1.791,
      "tile_area_bought_m2": 2.069,
      "offcut_waste_m2": 0.278
    }
  ],
  "totals": {
    "whole_tiles": 161,
    "tiles_to_cut": 80,
    "tiles_to_buy": 241,
    "small_cuts": 26,
    "floor_area_covered_m2": 6.548,
    "tile_area_bought_m2": 7.889,
    "offcut_waste_m2": 1.341,
    "offcut_waste_share": 0.17
  },
  "skirting": {
    "wall_length_cm": 1040.0,
    "doorways_cm": 90.0,
    "skirting_length_cm": 950.0,
    "board_length_cm": 240.0,
    "cutting_allowance_share": 0.1,
    "boards_to_buy": 5,
    "inside_corners": 4,
    "outside_corners": 0,
    "note": "Skirting runs along every wall except across the doorways (doorways_cm: the door openings' widths, added up). boards_to_buy is skirting_length_cm plus cutting_allowance_share for the cuts, in boards of board_length_cm, rounded up. Inside corners are ordinary room corners; outside corners jut into the room. Each corner takes a mitre cut, or a corner piece in clip-on systems."
  },
  "matching_rules": {
    "tiles_breaking_rules_on_floor": 0,
    "hand_fixes": 0,
    "note": "Only matters if the matching rules' decorative arcs are reproduced on the tiles (as inlays, say); plain tiles don't show them."
  },
  "assumptions": [
    "Every tile that has to be cut is counted as one whole tile to buy; off-cuts are not reused anywhere else.",
    "No spare tiles and no allowance for breakage or cutting mistakes are included.",
    "The floor stops 0.5 cm short of every wall - an expansion gap, hidden under the skirting - and tiles are cut along that line; no joint width between tiles is modeled.",
    "A small cut keeps less than 20% of its tile - fiddly to cut and easy to break.",
    "Across a large Penrose floor thick and thin tiles occur in the golden ratio (about 1.618 : 1); one room deviates a little from it."
  ],
  "cut_pieces": [
    {"tile_type":"thick","kept_area_cm2":121.1,"kept_share":0.318,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[6.4,102.2],[6.8,122.2],[0.5,120.3],[0.5,100.4]]]},
    {"tile_type":"thick","kept_area_cm2":183.3,"kept_share":0.482,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[27.4,212.8],[27.5,219.5],[8.5,219.5],[8.2,206.9]]]},
    {"tile_type":"thick","kept_area_cm2":378.5,"kept_share":0.995,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[135.1,5.3],[135.5,25.2],[116.3,19.4],[116.0,0.5],[119.6,0.5]]]},
    {"tile_type":"thick","kept_area_cm2":203.8,"kept_share":0.536,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[88.9,211.7],[89.1,219.5],[70.0,219.5],[69.8,205.9]]]},
    {"tile_type":"thick","kept_area_cm2":372.8,"kept_share":0.98,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[196.7,4.2],[197.0,24.2],[177.9,18.3],[177.6,0.5],[184.6,0.5]]]},
    {"tile_type":"thick","kept_area_cm2":236.8,"kept_share":0.623,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[188.5,210.0],[188.7,219.5],[169.6,219.5],[169.4,204.1]]]},
    {"tile_type":"thick","kept_area_cm2":355.6,"kept_share":0.935,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[296.2,2.4],[296.6,22.4],[277.5,16.6],[277.2,0.5],[289.9,0.5]]]},
    {"tile_type":"thick","kept_area_cm2":257.3,"kept_share":0.676,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[250.0,208.9],[250.2,219.5],[231.2,219.5],[230.9,203.1]]]},
    {"tile_type":"thick","kept_area_cm2":25.0,"kept_share":0.066,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[299.5,107.6],[299.5,127.5],[298.4,127.1],[298.1,107.1]]]},
    {"tile_type":"thick","kept_area_cm2":380.4,"kept_share":1.0,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[299.2,171.9],[299.5,189.1],[299.5,191.8],[280.4,186.0],[280.1,166.0]]]},
    {"tile_type":"thick","kept_area_cm2":269.9,"kept_share":0.709,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[288.1,208.2],[288.3,219.5],[269.2,219.5],[268.9,202.4]]]},
    {"tile_type":"thin","kept_area_cm2":128.8,"kept_share":0.548,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[35.5,7.0],[16.4,1.1],[18.3,0.5],[54.4,0.5]]]},
    {"tile_type":"thin","kept_area_cm2":234.1,"kept_share":0.996,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[36.8,79.3],[17.9,85.9],[0.5,80.5],[0.5,79.4],[17.7,73.5]]]},
    {"tile_type":"thin","kept_area_cm2":15.2,"kept_share":0.064,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[7.3,154.6],[0.5,156.9],[0.5,152.5]]]},
    {"tile_type":"thin","kept_area_cm2":69.7,"kept_share":0.297,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[135.1,5.3],[119.6,0.5],[148.9,0.5]]]},
    {"tile_type":"thin","kept_area_cm2":41.8,"kept_share":0.178,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[196.7,4.2],[184.6,0.5],[207.3,0.5]]]},
    {"tile_type":"thin","kept_area_cm2":10.6,"kept_share":0.045,"small_cut":true,"walls":["top","right"],"kept_shape_cm":[[[299.5,1.3],[296.2,2.4],[289.9,0.5],[299.5,0.5]]]},
    {"tile_type":"thin","kept_area_cm2":1.3,"kept_share":0.006,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[299.5,75.4],[297.5,74.8],[299.5,74.1]]]},
    {"tile_type":"thin","kept_area_cm2":129.3,"kept_share":0.55,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[299.5,127.5],[299.5,139.2],[298.6,139.5],[279.5,133.7],[298.4,127.1]]]},
    {"tile_type":"thin","kept_area_cm2":23.8,"kept_share":0.101,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[7.3,154.6],[0.5,152.5],[0.5,145.5]]]},
    {"tile_type":"thin","kept_area_cm2":36.9,"kept_share":0.157,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[97.1,5.9],[79.4,0.5],[93.0,0.5]]]},
    {"tile_type":"thin","kept_area_cm2":225.0,"kept_share":0.957,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[234.7,3.5],[246.7,19.5],[227.6,13.6],[217.7,0.5],[224.8,0.5]]]},
    {"tile_type":"thin","kept_area_cm2":171.4,"kept_share":0.729,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[298.6,139.5],[299.5,140.7],[299.5,152.1],[291.5,149.6],[279.5,133.7]]]},
    {"tile_type":"thin","kept_area_cm2":2.0,"kept_share":0.009,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[299.5,75.4],[299.5,77.4],[297.5,74.8]]]},
    {"tile_type":"thick","kept_area_cm2":34.0,"kept_share":0.089,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[6.8,122.2],[0.5,131.2],[0.5,120.3]]]},
    {"tile_type":"thick","kept_area_cm2":231.8,"kept_share":0.609,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[17.9,85.9],[6.4,102.2],[0.5,100.4],[0.5,80.5]]]},
    {"tile_type":"thick","kept_area_cm2":380.1,"kept_share":0.999,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[97.1,5.9],[85.6,22.3],[66.5,16.5],[77.7,0.5],[79.4,0.5]]]},
    {"tile_type":"thick","kept_area_cm2":180.2,"kept_share":0.474,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[138.8,214.7],[135.4,219.5],[112.2,219.5],[119.6,208.8]]]},
    {"tile_type":"thick","kept_area_cm2":18.0,"kept_share":0.047,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[234.7,3.5],[224.8,0.5],[236.8,0.5]]]},
    {"tile_type":"thick","kept_area_cm2":272.3,"kept_share":0.716,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[299.5,152.1],[299.5,171.4],[299.2,171.9],[280.1,166.0],[291.5,149.6]]]},
    {"tile_type":"thick","kept_area_cm2":1.8,"kept_share":0.005,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[299.5,107.6],[298.1,107.1],[299.5,105.1]]]},
    {"tile_type":"thick","kept_area_cm2":62.0,"kept_share":0.163,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[299.5,21.4],[296.6,22.4],[296.2,2.4],[299.5,1.3]]]},
    {"tile_type":"thick","kept_area_cm2":368.7,"kept_share":0.969,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[215.9,17.7],[197.0,24.2],[196.7,4.2],[207.3,0.5],[215.6,0.5]]]},
    {"tile_type":"thick","kept_area_cm2":375.9,"kept_share":0.988,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[154.4,18.7],[135.5,25.2],[135.1,5.3],[148.9,0.5],[154.1,0.5]]]},
    {"tile_type":"thick","kept_area_cm2":378.7,"kept_share":0.995,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[116.3,19.4],[97.4,25.9],[97.1,5.9],[112.8,0.5],[116.0,0.5]]]},
    {"tile_type":"thick","kept_area_cm2":92.8,"kept_share":0.244,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[5.3,37.5],[0.5,39.2],[0.5,19.1],[4.9,17.5]]]},
    {"tile_type":"thick","kept_area_cm2":43.7,"kept_share":0.115,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[299.5,74.1],[297.5,74.8],[297.2,54.8],[299.5,54.0]]]},
    {"tile_type":"thick","kept_area_cm2":341.9,"kept_share":0.899,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[17.7,73.5],[0.5,79.4],[0.5,59.3],[17.3,53.5]]]},
    {"tile_type":"thick","kept_area_cm2":140.9,"kept_share":0.37,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[7.7,174.6],[0.5,177.1],[0.5,156.9],[7.3,154.6]]]},
    {"tile_type":"thick","kept_area_cm2":263.6,"kept_share":0.693,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[269.2,219.5],[250.2,219.5],[250.0,208.9],[268.9,202.4]]]},
    {"tile_type":"thick","kept_area_cm2":230.5,"kept_share":0.606,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[169.6,219.5],[150.6,219.5],[150.5,210.6],[169.4,204.1]]]},
    {"tile_type":"thick","kept_area_cm2":210.1,"kept_share":0.552,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[108.1,219.5],[89.1,219.5],[88.9,211.7],[107.8,205.2]]]},
    {"tile_type":"thick","kept_area_cm2":197.5,"kept_share":0.519,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[70.0,219.5],[51.0,219.5],[50.9,212.4],[69.8,205.9]]]},
    {"tile_type":"thick","kept_area_cm2":88.3,"kept_share":0.232,"small_cut":false,"walls":["bottom","left"],"kept_shape_cm":[[[8.5,219.5],[0.5,219.5],[0.5,209.6],[8.2,206.9]]]},
    {"tile_type":"thin","kept_area_cm2":232.2,"kept_share":0.987,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[227.6,13.6],[228.0,33.6],[215.9,17.7],[215.6,0.5],[217.7,0.5]]]},
    {"tile_type":"thin","kept_area_cm2":234.0,"kept_share":0.995,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[166.1,14.7],[166.4,34.7],[154.4,18.7],[154.1,0.5],[155.4,0.5]]]},
    {"tile_type":"thin","kept_area_cm2":230.5,"kept_share":0.98,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[230.9,203.1],[231.2,219.5],[228.6,219.5],[219.2,207.1],[218.9,187.1]]]},
    {"tile_type":"thin","kept_area_cm2":189.5,"kept_share":0.806,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[150.5,210.6],[150.6,219.5],[142.4,219.5],[138.8,214.7],[138.4,194.7]]]},
    {"tile_type":"thin","kept_area_cm2":174.1,"kept_share":0.741,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[50.9,212.4],[51.0,219.5],[41.5,219.5],[39.2,216.4],[38.8,196.4]]]},
    {"tile_type":"thin","kept_area_cm2":233.4,"kept_share":0.993,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[177.9,18.3],[166.4,34.7],[166.1,14.7],[176.0,0.5],[177.6,0.5]]]},
    {"tile_type":"thin","kept_area_cm2":229.6,"kept_share":0.977,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[277.5,16.6],[266.0,33.0],[265.6,13.0],[274.4,0.5],[277.2,0.5]]]},
    {"tile_type":"thin","kept_area_cm2":2.7,"kept_share":0.011,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[299.5,189.1],[299.2,171.9],[299.5,171.4]]]},
    {"tile_type":"thin","kept_area_cm2":171.8,"kept_share":0.731,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[39.2,216.4],[37.0,219.5],[27.5,219.5],[27.4,212.8],[38.8,196.4]]]},
    {"tile_type":"thin","kept_area_cm2":223.5,"kept_share":0.95,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[119.6,208.8],[112.2,219.5],[108.1,219.5],[107.8,205.2],[119.3,188.8]]]},
    {"tile_type":"thin","kept_area_cm2":195.8,"kept_share":0.833,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[200.3,213.6],[196.2,219.5],[188.7,219.5],[188.5,210.0],[200.0,193.6]]]},
    {"tile_type":"thin","kept_area_cm2":203.2,"kept_share":0.864,"small_cut":false,"walls":["right","bottom"],"kept_shape_cm":[[[299.5,212.4],[294.5,219.5],[288.3,219.5],[288.1,208.2],[299.5,191.9]]]},
    {"tile_type":"thick","kept_area_cm2":7.1,"kept_share":0.019,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[299.5,26.3],[296.6,22.4],[299.5,21.4]]]},
    {"tile_type":"thick","kept_area_cm2":0.6,"kept_share":0.002,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[299.5,140.7],[298.6,139.5],[299.5,139.2]]]},
    {"tile_type":"thick","kept_area_cm2":12.4,"kept_share":0.033,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[258.2,3.1],[256.2,0.5],[265.8,0.5]]]},
    {"tile_type":"thick","kept_area_cm2":218.3,"kept_share":0.574,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[228.6,219.5],[204.8,219.5],[200.3,213.6],[219.2,207.1]]]},
    {"tile_type":"thick","kept_area_cm2":53.6,"kept_share":0.141,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[97.1,5.9],[93.0,0.5],[112.8,0.5]]]},
    {"tile_type":"thick","kept_area_cm2":0.8,"kept_share":0.002,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[16.4,1.1],[15.9,0.5],[18.3,0.5]]]},
    {"tile_type":"thick","kept_area_cm2":217.4,"kept_share":0.571,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[17.3,53.5],[0.5,59.3],[0.5,39.2],[5.3,37.5]]]},
    {"tile_type":"thick","kept_area_cm2":16.5,"kept_share":0.043,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[4.9,17.5],[0.5,19.1],[0.5,11.6]]]},
    {"tile_type":"thick","kept_area_cm2":265.4,"kept_share":0.698,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[19.7,190.6],[0.8,197.1],[0.5,196.7],[0.5,177.1],[7.7,174.6]]]},
    {"tile_type":"thin","kept_area_cm2":3.0,"kept_share":0.013,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[299.5,54.0],[297.2,54.8],[299.5,51.4]]]},
    {"tile_type":"thin","kept_area_cm2":218.3,"kept_share":0.928,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[265.6,13.0],[246.7,19.5],[258.2,3.1],[265.8,0.5],[274.4,0.5]]]},
    {"tile_type":"thin","kept_area_cm2":167.5,"kept_share":0.713,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[8.2,206.9],[0.5,209.6],[0.5,197.5],[0.8,197.1],[19.7,190.6]]]},
    {"tile_type":"thick","kept_area_cm2":17.6,"kept_share":0.046,"small_cut":true,"walls":["right","bottom"],"kept_shape_cm":[[[299.5,219.5],[294.5,219.5],[299.5,212.4]]]},
    {"tile_type":"thick","kept_area_cm2":25.4,"kept_share":0.067,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[204.8,219.5],[196.2,219.5],[200.3,213.6]]]},
    {"tile_type":"thick","kept_area_cm2":17.0,"kept_share":0.045,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[142.4,219.5],[135.4,219.5],[138.8,214.7]]]},
    {"tile_type":"thick","kept_area_cm2":241.6,"kept_share":0.635,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[299.5,77.4],[299.5,105.1],[298.1,107.1],[286.0,91.2],[297.5,74.8]]]},
    {"tile_type":"thick","kept_area_cm2":7.0,"kept_share":0.018,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[41.5,219.5],[37.0,219.5],[39.2,216.4]]]},
    {"tile_type":"thick","kept_area_cm2":265.7,"kept_share":0.698,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[299.5,26.3],[299.5,51.4],[297.2,54.8],[285.1,38.8],[296.6,22.4]]]},
    {"tile_type":"thick","kept_area_cm2":0.1,"kept_share":0.0,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[0.8,197.1],[0.5,197.5],[0.5,196.7]]]},
    {"tile_type":"thick","kept_area_cm2":250.5,"kept_share":0.658,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[258.2,3.1],[246.7,19.5],[234.7,3.5],[236.8,0.5],[256.2,0.5]]]},
    {"tile_type":"thick","kept_area_cm2":343.1,"kept_share":0.902,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[18.8,138.2],[7.3,154.6],[0.5,145.5],[0.5,131.2],[6.8,122.2]]]},
    {"tile_type":"thick","kept_area_cm2":146.8,"kept_share":0.386,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[166.1,14.7],[155.4,0.5],[176.0,0.5]]]},
    {"tile_type":"thick","kept_area_cm2":185.0,"kept_share":0.486,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[66.5,16.5],[54.5,0.5],[77.7,0.5]]]},
    {"tile_type":"thick","kept_area_cm2":163.7,"kept_share":0.43,"small_cut":false,"walls":["top","left"],"kept_shape_cm":[[[16.4,1.1],[4.9,17.5],[0.5,11.6],[0.5,0.5],[15.9,0.5]]]}
  ]
}
```
