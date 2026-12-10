# Golden: Penrose floor - plan and shopping data

Exported from the Room Planner (Squidy Defence) on 2025-01-15 10:30. Lengths in cm, areas in m² unless marked cm², angles in degrees.

## Room

- An outline of 6 straight walls, floor area 7.56 m², 12.00 m of wall all round, inside a 300 × 300 cm box.
- The floor stops 1.2 cm short of the walls - an expansion gap, under the skirting - so 7.42 m² of it is laid.
- Tiled with a true Penrose rhombus tiling (P3): two rhombus tile types with 20 cm edges, laid edge to edge.

| Wall | From (x, y) | To (x, y) | Length |
|---|---|---|---|
| wall 1 | 0, 0 | 300, 0 | 300 cm |
| wall 2 | 300, 0 | 300, 180 | 180 cm |
| wall 3 | 300, 180 | 180, 180 | 120 cm |
| wall 4 | 180, 180 | 180, 300 | 120 cm |
| wall 5 | 180, 300 | 0, 300 | 180 cm |
| wall 6 | 0, 300 | 0, 0 | 300 cm |

## Tile types

| Tile | Material | Color | Angles | Height | Diagonals (long × short) | Area each |
|---|---|---|---|---|---|---|
| Thick rhombus | Oak | #D6AB70 | 72° / 108° | 19.02 cm | 32.36 × 23.51 cm | 380.4 cm² |
| Thin rhombus | Walnut | #61402B | 36° / 144° | 11.76 cm | 38.04 × 12.36 cm | 235.1 cm² |

## Quantities

| Tile | Whole tiles | Tiles to cut | Tiles to buy | Floor covered | Tile area bought | Off-cut waste | Small cuts |
|---|---|---|---|---|---|---|---|
| Thick rhombus (Oak) | 113 | 61 | **174** | 5.35 m² | 6.62 m² | 1.27 m² | 18 |
| Thin rhombus (Walnut) | 67 | 34 | **101** | 2.07 m² | 2.37 m² | 0.31 m² | 8 |
| All | 180 | 95 | **275** | 7.42 m² | 8.99 m² | 1.58 m² | 26 |

## Skirting

- 11.20 m of skirting: 12.00 m of wall, less 0.80 m of doorways.
- **6** boards of 240 cm, with 10% added for the cuts.
- 5 inside corners and 1 outside corner (jutting into the room), each a mitre cut or a corner piece.

## Assumptions

- Every tile that has to be cut is counted as one whole tile to buy; off-cuts are not reused anywhere else.
- No spare tiles and no allowance for breakage or cutting mistakes are included.
- The floor stops 1.2 cm short of every wall - an expansion gap, hidden under the skirting - and tiles are cut along that line; no joint width between tiles is modeled.
- A small cut keeps less than 20% of its tile - fiddly to cut and easy to break.
- Across a large Penrose floor thick and thin tiles occur in the golden ratio (about 1.618 : 1); one room deviates a little from it.

## Cut pieces

95 tiles have to be cut to fit along the walls. Each is listed in `cut_pieces` in the data below: its tile type, how much of it stays on the floor, which walls it is cut along, and the shape that stays - corners in cm in the same frame as the walls above (x to the right, y down as drawn).

## Data

```json
{
  "about": "A floor plan of the room \"Golden\" from the Room Planner in Squidy Defence: a room of 6 straight walls, tiled with a true Penrose rhombus tiling (P3) of thick and thin rhombi, every tile edge to edge. For a shopping list use tile_types (what each tile is, and how many to buy), totals, and skirting (the boards along the walls); cut_pieces lists every tile that has to be cut to fit along the walls.",
  "room_name": "Golden",
  "plan_position_cm": [120.5,80.0],
  "exported_at": "2025-01-15T10:30:00",
  "units": {
    "length": "cm",
    "area": "m² for keys ending in _m2, cm² for keys ending in _cm2",
    "angle": "degrees",
    "coordinates": "cm in the planner's frame, x to the right and y down as drawn - the frame room.corners_cm gives the walls in"
  },
  "room": {
    "shape": "polygon",
    "width_cm": 300.0,
    "depth_cm": 300.0,
    "floor_area_m2": 7.56,
    "perimeter_cm": 1200.0,
    "expansion_gap_cm": 1.2,
    "laid_floor_area_m2": 7.417,
    "corners_cm": [[0.0,0.0],[300.0,0.0],[300.0,180.0],[180.0,180.0],[180.0,300.0],[0.0,300.0]],
    "walls": [
      {"wall":"wall 1","from_cm":[0.0,0.0],"to_cm":[300.0,0.0],"length_cm":300.0},
      {"wall":"wall 2","from_cm":[300.0,0.0],"to_cm":[300.0,180.0],"length_cm":180.0},
      {"wall":"wall 3","from_cm":[300.0,180.0],"to_cm":[180.0,180.0],"length_cm":120.0},
      {"wall":"wall 4","from_cm":[180.0,180.0],"to_cm":[180.0,300.0],"length_cm":120.0},
      {"wall":"wall 5","from_cm":[180.0,300.0],"to_cm":[0.0,300.0],"length_cm":180.0},
      {"wall":"wall 6","from_cm":[0.0,300.0],"to_cm":[0.0,0.0],"length_cm":300.0}
    ],
    "note": "An outline of straight walls drawn in the planner, its corners going round in order; width_cm and depth_cm are the size of the box around it.",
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
      "whole_tiles": 113,
      "tiles_to_cut": 61,
      "tiles_to_buy": 174,
      "small_cuts": 18,
      "floor_area_covered_m2": 5.349,
      "tile_area_bought_m2": 6.619,
      "offcut_waste_m2": 1.271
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
      "whole_tiles": 67,
      "tiles_to_cut": 34,
      "tiles_to_buy": 101,
      "small_cuts": 8,
      "floor_area_covered_m2": 2.068,
      "tile_area_bought_m2": 2.375,
      "offcut_waste_m2": 0.307
    }
  ],
  "totals": {
    "whole_tiles": 180,
    "tiles_to_cut": 95,
    "tiles_to_buy": 275,
    "small_cuts": 26,
    "floor_area_covered_m2": 7.417,
    "tile_area_bought_m2": 8.994,
    "offcut_waste_m2": 1.577,
    "offcut_waste_share": 0.175
  },
  "skirting": {
    "wall_length_cm": 1200.0,
    "doorways_cm": 80.0,
    "skirting_length_cm": 1120.0,
    "board_length_cm": 240.0,
    "cutting_allowance_share": 0.1,
    "boards_to_buy": 6,
    "inside_corners": 5,
    "outside_corners": 1,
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
    "The floor stops 1.2 cm short of every wall - an expansion gap, hidden under the skirting - and tiles are cut along that line; no joint width between tiles is modeled.",
    "A small cut keeps less than 20% of its tile - fiddly to cut and easy to break.",
    "Across a large Penrose floor thick and thin tiles occur in the golden ratio (about 1.618 : 1); one room deviates a little from it."
  ],
  "cut_pieces": [
    {"tile_type":"thick","kept_area_cm2":4.5,"kept_share":0.012,"small_cut":true,"walls":["wall 6"],"kept_shape_cm":[[[2.9,57.7],[1.2,57.7],[1.2,52.4]]]},
    {"tile_type":"thick","kept_area_cm2":4.5,"kept_share":0.012,"small_cut":true,"walls":["wall 6"],"kept_shape_cm":[[[2.9,218.8],[1.2,218.8],[1.2,213.5]]]},
    {"tile_type":"thick","kept_area_cm2":133.4,"kept_share":0.351,"small_cut":false,"walls":["wall 1"],"kept_shape_cm":[[[36.9,1.2],[39.1,7.9],[19.1,7.9],[16.9,1.2]]]},
    {"tile_type":"thick","kept_area_cm2":368.5,"kept_share":0.969,"small_cut":false,"walls":["wall 5"],"kept_shape_cm":[[[81.3,298.8],[61.3,298.8],[55.3,280.4],[75.3,280.4]]]},
    {"tile_type":"thick","kept_area_cm2":133.4,"kept_share":0.351,"small_cut":false,"walls":["wall 1"],"kept_shape_cm":[[[154.0,1.2],[156.2,7.9],[136.2,7.9],[134.0,1.2]]]},
    {"tile_type":"thick","kept_area_cm2":181.3,"kept_share":0.476,"small_cut":false,"walls":["wall 4"],"kept_shape_cm":[[[178.8,218.8],[172.4,218.8],[166.2,199.8],[178.8,199.8]]]},
    {"tile_type":"thick","kept_area_cm2":195.6,"kept_share":0.514,"small_cut":false,"walls":["wall 3"],"kept_shape_cm":[[[231.7,178.8],[211.7,178.8],[208.5,169.0],[228.5,169.0]]]},
    {"tile_type":"thick","kept_area_cm2":133.4,"kept_share":0.351,"small_cut":false,"walls":["wall 1"],"kept_shape_cm":[[[291.1,1.2],[293.3,7.9],[273.3,7.9],[271.1,1.2]]]},
    {"tile_type":"thin","kept_area_cm2":1.1,"kept_share":0.005,"small_cut":true,"walls":["wall 6"],"kept_shape_cm":[[[1.2,58.9],[1.2,57.7],[2.9,57.7]]]},
    {"tile_type":"thin","kept_area_cm2":218.4,"kept_share":0.929,"small_cut":false,"walls":["wall 5","wall 6"],"kept_shape_cm":[[[17.6,298.8],[1.2,298.8],[1.2,296.2],[12.9,287.6],[32.9,287.6]]]},
    {"tile_type":"thin","kept_area_cm2":133.4,"kept_share":0.568,"small_cut":false,"walls":["wall 1"],"kept_shape_cm":[[[185.4,1.2],[176.2,7.9],[156.2,7.9],[165.4,1.2]]]},
    {"tile_type":"thin","kept_area_cm2":215.3,"kept_share":0.916,"small_cut":false,"walls":["wall 4"],"kept_shape_cm":[[[178.8,243.2],[170.0,249.6],[150.0,249.6],[166.2,237.8],[178.8,237.8]]]},
    {"tile_type":"thin","kept_area_cm2":227.9,"kept_share":0.969,"small_cut":false,"walls":["wall 2"],"kept_shape_cm":[[[298.8,41.9],[287.1,50.4],[267.1,50.4],[283.3,38.6],[298.8,38.6]]]},
    {"tile_type":"thin","kept_area_cm2":227.9,"kept_share":0.969,"small_cut":false,"walls":["wall 2"],"kept_shape_cm":[[[298.8,141.5],[287.1,150.0],[267.1,150.0],[283.3,138.2],[298.8,138.2]]]},
    {"tile_type":"thin","kept_area_cm2":1.1,"kept_share":0.005,"small_cut":true,"walls":["wall 6"],"kept_shape_cm":[[[2.9,119.2],[1.2,119.2],[1.2,118.0]]]},
    {"tile_type":"thin","kept_area_cm2":168.3,"kept_share":0.716,"small_cut":false,"walls":["wall 4"],"kept_shape_cm":[[[178.8,270.5],[178.8,280.4],[172.4,280.4],[156.2,268.6],[176.2,268.6]]]},
    {"tile_type":"thin","kept_area_cm2":211.0,"kept_share":0.897,"small_cut":false,"walls":["wall 3","wall 4"],"kept_shape_cm":[[[189.6,178.8],[178.8,178.8],[178.8,180.8],[172.4,180.8],[156.2,169.0],[176.2,169.0]]]},
    {"tile_type":"thin","kept_area_cm2":227.9,"kept_share":0.969,"small_cut":false,"walls":["wall 2"],"kept_shape_cm":[[[298.8,135.0],[298.8,138.2],[283.3,138.2],[267.1,126.5],[287.1,126.5]]]},
    {"tile_type":"thin","kept_area_cm2":227.9,"kept_share":0.969,"small_cut":false,"walls":["wall 2"],"kept_shape_cm":[[[298.8,35.4],[298.8,38.6],[283.3,38.6],[267.1,26.9],[287.1,26.9]]]},
    {"tile_type":"thick","kept_area_cm2":4.5,"kept_share":0.012,"small_cut":true,"walls":["wall 6"],"kept_shape_cm":[[[1.2,224.1],[1.2,218.8],[2.9,218.8]]]},
    {"tile_type":"thick","kept_area_cm2":4.5,"kept_share":0.012,"small_cut":true,"walls":["wall 6"],"kept_shape_cm":[[[1.2,124.5],[1.2,119.2],[2.9,119.2]]]},
    {"tile_type":"thick","kept_area_cm2":133.4,"kept_share":0.351,"small_cut":false,"walls":["wall 1"],"kept_shape_cm":[[[93.6,1.2],[91.5,7.9],[71.5,7.9],[73.6,1.2]]]},
    {"tile_type":"thick","kept_area_cm2":368.5,"kept_share":0.969,"small_cut":false,"walls":["wall 5"],"kept_shape_cm":[[[134.0,298.8],[114.0,298.8],[120.0,280.4],[140.0,280.4]]]},
    {"tile_type":"thick","kept_area_cm2":173.8,"kept_share":0.457,"small_cut":false,"walls":["wall 4","wall 5"],"kept_shape_cm":[[[178.8,298.8],[166.4,298.8],[172.4,280.4],[178.8,280.4]]]},
    {"tile_type":"thick","kept_area_cm2":181.3,"kept_share":0.476,"small_cut":false,"walls":["wall 4"],"kept_shape_cm":[[[178.8,237.8],[166.2,237.8],[172.4,218.8],[178.8,218.8]]]},
    {"tile_type":"thick","kept_area_cm2":181.3,"kept_share":0.476,"small_cut":false,"walls":["wall 4"],"kept_shape_cm":[[[178.8,199.8],[166.2,199.8],[172.4,180.8],[178.8,180.8]]]},
    {"tile_type":"thick","kept_area_cm2":133.4,"kept_share":0.351,"small_cut":false,"walls":["wall 1"],"kept_shape_cm":[[[230.7,1.2],[228.5,7.9],[208.5,7.9],[210.7,1.2]]]},
    {"tile_type":"thick","kept_area_cm2":195.6,"kept_share":0.514,"small_cut":false,"walls":["wall 3"],"kept_shape_cm":[[[290.1,178.8],[270.1,178.8],[273.3,169.0],[293.3,169.0]]]},
    {"tile_type":"thick","kept_area_cm2":37.9,"kept_share":0.1,"small_cut":true,"walls":["wall 1"],"kept_shape_cm":[[[165.4,1.2],[156.2,7.9],[154.0,1.2]]]},
    {"tile_type":"thick","kept_area_cm2":251.0,"kept_share":0.66,"small_cut":false,"walls":["wall 1"],"kept_shape_cm":[[[134.0,1.2],[136.2,7.9],[120.0,19.6],[114.0,1.2]]]},
    {"tile_type":"thick","kept_area_cm2":342.5,"kept_share":0.9,"small_cut":false,"walls":["wall 6"],"kept_shape_cm":[[[19.1,45.9],[2.9,57.7],[1.2,52.4],[1.2,35.4],[12.9,26.9]]]},
    {"tile_type":"thick","kept_area_cm2":33.0,"kept_share":0.087,"small_cut":true,"walls":["wall 1","wall 2"],"kept_shape_cm":[[[298.8,1.2],[298.8,3.8],[293.3,7.9],[291.1,1.2]]]},
    {"tile_type":"thick","kept_area_cm2":342.5,"kept_share":0.9,"small_cut":false,"walls":["wall 6"],"kept_shape_cm":[[[19.1,107.5],[2.9,119.2],[1.2,113.9],[1.2,97.0],[12.9,88.4]]]},
    {"tile_type":"thick","kept_area_cm2":202.9,"kept_share":0.533,"small_cut":false,"walls":["wall 2"],"kept_shape_cm":[[[298.8,65.4],[293.3,69.4],[287.1,50.4],[298.8,41.9]]]},
    {"tile_type":"thick","kept_area_cm2":5.6,"kept_share":0.015,"small_cut":true,"walls":["wall 6"],"kept_shape_cm":[[[2.9,157.3],[1.2,158.5],[1.2,152.0]]]},
    {"tile_type":"thick","kept_area_cm2":342.5,"kept_share":0.9,"small_cut":false,"walls":["wall 6"],"kept_shape_cm":[[[19.1,207.1],[2.9,218.8],[1.2,213.5],[1.2,196.6],[12.9,188.0]]]},
    {"tile_type":"thick","kept_area_cm2":202.9,"kept_share":0.533,"small_cut":false,"walls":["wall 2"],"kept_shape_cm":[[[298.8,165.0],[293.3,169.0],[287.1,150.0],[298.8,141.5]]]},
    {"tile_type":"thick","kept_area_cm2":81.3,"kept_share":0.214,"small_cut":false,"walls":["wall 3"],"kept_shape_cm":[[[264.1,178.8],[247.4,178.8],[260.9,169.0]]]},
    {"tile_type":"thick","kept_area_cm2":81.3,"kept_share":0.214,"small_cut":false,"walls":["wall 3"],"kept_shape_cm":[[[211.7,178.8],[195.1,178.8],[208.5,169.0]]]},
    {"tile_type":"thick","kept_area_cm2":5.6,"kept_share":0.015,"small_cut":true,"walls":["wall 6"],"kept_shape_cm":[[[2.9,256.9],[1.2,258.1],[1.2,251.6]]]},
    {"tile_type":"thick","kept_area_cm2":134.2,"kept_share":0.353,"small_cut":false,"walls":["wall 4"],"kept_shape_cm":[[[178.8,266.7],[176.2,268.6],[170.0,249.6],[178.8,243.2]]]},
    {"tile_type":"thick","kept_area_cm2":380.1,"kept_share":0.999,"small_cut":false,"walls":["wall 5"],"kept_shape_cm":[[[97.6,287.6],[82.3,298.8],[81.3,298.8],[75.3,280.4],[91.5,268.6]]]},
    {"tile_type":"thick","kept_area_cm2":106.0,"kept_share":0.279,"small_cut":false,"walls":["wall 5"],"kept_shape_cm":[[[36.5,298.8],[17.6,298.8],[32.9,287.6]]]},
    {"tile_type":"thin","kept_area_cm2":23.4,"kept_share":0.1,"small_cut":true,"walls":["wall 1"],"kept_shape_cm":[[[16.9,1.2],[19.1,7.9],[9.9,1.2]]]},
    {"tile_type":"thin","kept_area_cm2":155.1,"kept_share":0.66,"small_cut":false,"walls":["wall 1"],"kept_shape_cm":[[[114.0,1.2],[120.0,19.6],[103.8,7.9],[101.7,1.2]]]},
    {"tile_type":"thin","kept_area_cm2":3.5,"kept_share":0.015,"small_cut":true,"walls":["wall 6"],"kept_shape_cm":[[[2.9,119.2],[1.2,118.0],[1.2,113.9]]]},
    {"tile_type":"thin","kept_area_cm2":211.7,"kept_share":0.9,"small_cut":false,"walls":["wall 6"],"kept_shape_cm":[[[12.9,150.0],[19.1,169.0],[2.9,157.3],[1.2,152.0],[1.2,141.5]]]},
    {"tile_type":"thin","kept_area_cm2":125.4,"kept_share":0.533,"small_cut":false,"walls":["wall 2"],"kept_shape_cm":[[[298.8,97.0],[298.8,111.5],[293.3,107.5],[287.1,88.4]]]},
    {"tile_type":"thin","kept_area_cm2":50.3,"kept_share":0.214,"small_cut":false,"walls":["wall 3"],"kept_shape_cm":[[[242.0,178.8],[231.7,178.8],[228.5,169.0]]]},
    {"tile_type":"thin","kept_area_cm2":211.7,"kept_share":0.9,"small_cut":false,"walls":["wall 6"],"kept_shape_cm":[[[12.9,249.6],[19.1,268.6],[2.9,256.9],[1.2,251.6],[1.2,241.1]]]},
    {"tile_type":"thin","kept_area_cm2":234.9,"kept_share":0.999,"small_cut":false,"walls":["wall 5"],"kept_shape_cm":[[[107.6,280.4],[113.6,298.8],[113.0,298.8],[97.6,287.6],[91.5,268.6]]]},
    {"tile_type":"thin","kept_area_cm2":65.5,"kept_share":0.279,"small_cut":false,"walls":["wall 5"],"kept_shape_cm":[[[48.3,298.8],[36.5,298.8],[32.9,287.6]]]},
    {"tile_type":"thin","kept_area_cm2":14.5,"kept_share":0.062,"small_cut":true,"walls":["wall 1"],"kept_shape_cm":[[[41.3,1.2],[39.1,7.9],[36.9,1.2]]]},
    {"tile_type":"thin","kept_area_cm2":185.6,"kept_share":0.789,"small_cut":false,"walls":["wall 1"],"kept_shape_cm":[[[101.7,1.2],[103.8,7.9],[97.6,26.9],[91.5,7.9],[93.6,1.2]]]},
    {"tile_type":"thin","kept_area_cm2":185.6,"kept_share":0.789,"small_cut":false,"walls":["wall 1"],"kept_shape_cm":[[[271.1,1.2],[273.3,7.9],[267.1,26.9],[260.9,7.9],[263.1,1.2]]]},
    {"tile_type":"thin","kept_area_cm2":207.4,"kept_share":0.882,"small_cut":false,"walls":["wall 3"],"kept_shape_cm":[[[273.3,169.0],[270.1,178.8],[264.1,178.8],[260.9,169.0],[267.1,150.0]]]},
    {"tile_type":"thin","kept_area_cm2":110.3,"kept_share":0.469,"small_cut":false,"walls":["wall 5"],"kept_shape_cm":[[[61.3,298.8],[49.3,298.8],[55.3,280.4]]]},
    {"tile_type":"thin","kept_area_cm2":235.0,"kept_share":1.0,"small_cut":false,"walls":["wall 5"],"kept_shape_cm":[[[120.0,280.4],[114.0,298.8],[113.6,298.8],[107.6,280.4],[113.8,261.4]]]},
    {"tile_type":"thick","kept_area_cm2":22.3,"kept_share":0.059,"small_cut":true,"walls":["wall 2"],"kept_shape_cm":[[[298.8,11.9],[293.3,7.9],[298.8,3.8]]]},
    {"tile_type":"thick","kept_area_cm2":99.8,"kept_share":0.262,"small_cut":false,"walls":["wall 2"],"kept_shape_cm":[[[298.8,97.0],[287.1,88.4],[298.8,79.9]]]},
    {"tile_type":"thick","kept_area_cm2":344.8,"kept_share":0.906,"small_cut":false,"walls":["wall 1"],"kept_shape_cm":[[[251.7,1.2],[260.9,7.9],[244.7,19.6],[228.5,7.9],[237.7,1.2]]]},
    {"tile_type":"thick","kept_area_cm2":22.3,"kept_share":0.059,"small_cut":true,"walls":["wall 2"],"kept_shape_cm":[[[298.8,173.0],[293.3,169.0],[298.8,165.0]]]},
    {"tile_type":"thick","kept_area_cm2":344.8,"kept_share":0.906,"small_cut":false,"walls":["wall 1"],"kept_shape_cm":[[[199.4,1.2],[208.5,7.9],[192.4,19.6],[176.2,7.9],[185.4,1.2]]]},
    {"tile_type":"thick","kept_area_cm2":375.0,"kept_share":0.986,"small_cut":false,"walls":["wall 3"],"kept_shape_cm":[[[260.9,169.0],[247.4,178.8],[242.0,178.8],[228.5,169.0],[244.7,157.3]]]},
    {"tile_type":"thick","kept_area_cm2":375.0,"kept_share":0.986,"small_cut":false,"walls":["wall 3"],"kept_shape_cm":[[[208.5,169.0],[195.1,178.8],[189.6,178.8],[176.2,169.0],[192.4,157.3]]]},
    {"tile_type":"thick","kept_area_cm2":344.8,"kept_share":0.906,"small_cut":false,"walls":["wall 1"],"kept_shape_cm":[[[62.3,1.2],[71.5,7.9],[55.3,19.6],[39.1,7.9],[48.3,1.2]]]},
    {"tile_type":"thick","kept_area_cm2":5.0,"kept_share":0.013,"small_cut":true,"walls":["wall 4"],"kept_shape_cm":[[[178.8,270.5],[176.2,268.6],[178.8,266.7]]]},
    {"tile_type":"thick","kept_area_cm2":203.0,"kept_share":0.534,"small_cut":false,"walls":["wall 1","wall 6"],"kept_shape_cm":[[[9.9,1.2],[19.1,7.9],[2.9,19.6],[1.2,18.4],[1.2,1.2]]]},
    {"tile_type":"thick","kept_area_cm2":171.5,"kept_share":0.451,"small_cut":false,"walls":["wall 5"],"kept_shape_cm":[[[165.4,298.8],[134.6,298.8],[150.0,287.6]]]},
    {"tile_type":"thick","kept_area_cm2":99.8,"kept_share":0.262,"small_cut":false,"walls":["wall 6"],"kept_shape_cm":[[[12.9,88.4],[1.2,97.0],[1.2,79.9]]]},
    {"tile_type":"thick","kept_area_cm2":171.5,"kept_share":0.451,"small_cut":false,"walls":["wall 5"],"kept_shape_cm":[[[113.0,298.8],[82.3,298.8],[97.6,287.6]]]},
    {"tile_type":"thick","kept_area_cm2":228.5,"kept_share":0.601,"small_cut":false,"walls":["wall 6"],"kept_shape_cm":[[[19.1,169.0],[2.9,180.8],[1.2,179.5],[1.2,158.5],[2.9,157.3]]]},
    {"tile_type":"thick","kept_area_cm2":228.5,"kept_share":0.601,"small_cut":false,"walls":["wall 6"],"kept_shape_cm":[[[19.1,268.6],[2.9,280.4],[1.2,279.1],[1.2,258.1],[2.9,256.9]]]},
    {"tile_type":"thin","kept_area_cm2":125.4,"kept_share":0.533,"small_cut":false,"walls":["wall 2"],"kept_shape_cm":[[[298.8,79.9],[287.1,88.4],[293.3,69.4],[298.8,65.4]]]},
    {"tile_type":"thin","kept_area_cm2":23.4,"kept_share":0.1,"small_cut":true,"walls":["wall 1"],"kept_shape_cm":[[[237.7,1.2],[228.5,7.9],[230.7,1.2]]]},
    {"tile_type":"thin","kept_area_cm2":23.4,"kept_share":0.1,"small_cut":true,"walls":["wall 1"],"kept_shape_cm":[[[48.3,1.2],[39.1,7.9],[41.3,1.2]]]},
    {"tile_type":"thin","kept_area_cm2":211.7,"kept_share":0.9,"small_cut":false,"walls":["wall 6"],"kept_shape_cm":[[[12.9,26.9],[1.2,35.4],[1.2,24.9],[2.9,19.6],[19.1,7.9]]]},
    {"tile_type":"thin","kept_area_cm2":234.9,"kept_share":0.999,"small_cut":false,"walls":["wall 5"],"kept_shape_cm":[[[150.0,287.6],[134.6,298.8],[134.0,298.8],[140.0,280.4],[156.2,268.6]]]},
    {"tile_type":"thin","kept_area_cm2":3.5,"kept_share":0.015,"small_cut":true,"walls":["wall 6"],"kept_shape_cm":[[[1.2,63.0],[1.2,58.9],[2.9,57.7]]]},
    {"tile_type":"thin","kept_area_cm2":211.7,"kept_share":0.9,"small_cut":false,"walls":["wall 6"],"kept_shape_cm":[[[12.9,188.0],[1.2,196.6],[1.2,186.1],[2.9,180.8],[19.1,169.0]]]},
    {"tile_type":"thin","kept_area_cm2":211.7,"kept_share":0.9,"small_cut":false,"walls":["wall 6"],"kept_shape_cm":[[[12.9,287.6],[1.2,296.2],[1.2,285.7],[2.9,280.4],[19.1,268.6]]]},
    {"tile_type":"thick","kept_area_cm2":58.5,"kept_share":0.154,"small_cut":true,"walls":["wall 2","wall 3"],"kept_shape_cm":[[[298.8,173.0],[298.8,178.8],[290.1,178.8],[293.3,169.0]]]},
    {"tile_type":"thick","kept_area_cm2":380.1,"kept_share":0.999,"small_cut":false,"walls":["wall 5"],"kept_shape_cm":[[[172.4,280.4],[166.4,298.8],[165.4,298.8],[150.0,287.6],[156.2,268.6]]]},
    {"tile_type":"thick","kept_area_cm2":202.9,"kept_share":0.533,"small_cut":false,"walls":["wall 2"],"kept_shape_cm":[[[298.8,111.5],[298.8,135.0],[287.1,126.5],[293.3,107.5]]]},
    {"tile_type":"thick","kept_area_cm2":202.9,"kept_share":0.533,"small_cut":false,"walls":["wall 2"],"kept_shape_cm":[[[298.8,11.9],[298.8,35.4],[287.1,26.9],[293.3,7.9]]]},
    {"tile_type":"thick","kept_area_cm2":380.1,"kept_share":0.999,"small_cut":false,"walls":["wall 5"],"kept_shape_cm":[[[55.3,280.4],[49.3,298.8],[48.3,298.8],[32.9,287.6],[39.1,268.6]]]},
    {"tile_type":"thick","kept_area_cm2":37.9,"kept_share":0.1,"small_cut":true,"walls":["wall 1"],"kept_shape_cm":[[[263.1,1.2],[260.9,7.9],[251.7,1.2]]]},
    {"tile_type":"thick","kept_area_cm2":5.6,"kept_share":0.015,"small_cut":true,"walls":["wall 6"],"kept_shape_cm":[[[2.9,280.4],[1.2,285.7],[1.2,279.1]]]},
    {"tile_type":"thick","kept_area_cm2":342.5,"kept_share":0.9,"small_cut":false,"walls":["wall 6"],"kept_shape_cm":[[[19.1,230.6],[12.9,249.6],[1.2,241.1],[1.2,224.1],[2.9,218.8]]]},
    {"tile_type":"thick","kept_area_cm2":37.9,"kept_share":0.1,"small_cut":true,"walls":["wall 1"],"kept_shape_cm":[[[210.7,1.2],[208.5,7.9],[199.4,1.2]]]},
    {"tile_type":"thick","kept_area_cm2":5.6,"kept_share":0.015,"small_cut":true,"walls":["wall 6"],"kept_shape_cm":[[[2.9,180.8],[1.2,186.1],[1.2,179.5]]]},
    {"tile_type":"thick","kept_area_cm2":342.5,"kept_share":0.9,"small_cut":false,"walls":["wall 6"],"kept_shape_cm":[[[19.1,131.0],[12.9,150.0],[1.2,141.5],[1.2,124.5],[2.9,119.2]]]},
    {"tile_type":"thick","kept_area_cm2":342.5,"kept_share":0.9,"small_cut":false,"walls":["wall 6"],"kept_shape_cm":[[[19.1,69.4],[12.9,88.4],[1.2,79.9],[1.2,63.0],[2.9,57.7]]]},
    {"tile_type":"thick","kept_area_cm2":37.9,"kept_share":0.1,"small_cut":true,"walls":["wall 1"],"kept_shape_cm":[[[73.6,1.2],[71.5,7.9],[62.3,1.2]]]},
    {"tile_type":"thick","kept_area_cm2":5.6,"kept_share":0.015,"small_cut":true,"walls":["wall 6"],"kept_shape_cm":[[[2.9,19.6],[1.2,24.9],[1.2,18.4]]]}
  ]
}
```
