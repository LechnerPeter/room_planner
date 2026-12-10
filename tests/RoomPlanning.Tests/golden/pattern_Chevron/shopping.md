# Golden: floor plan and shopping data - Chevron

Exported from the Room Planner (Squidy Defence) on 2025-01-15 10:30. Lengths in cm, areas in m² unless marked cm², angles in degrees.

## Room

- 330 × 210 cm, floor area 6.93 m².
- Laid in chevron (French herringbone): parallelogram planks 10 cm wide with 60 cm long sides, their ends cut at 45° - A planks and their mirror image, B planks - meeting in 90° points.

## Tile types

| Tile | Material | Color | Shape | Sides, going round | Corner angles, going round | Area each |
|---|---|---|---|---|---|---|
| Plank A | Oak | #D6AB70 | parallelogram | 60, 14.14, 60, 14.14 cm | 135°, 45°, 135°, 45° | 600.0 cm² |
| Plank B | Walnut | #61402B | parallelogram, the mirror image of plank A | 60, 14.14, 60, 14.14 cm | 45°, 135°, 45°, 135° | 600.0 cm² |

Each tile type's exact outline is `outline_cm` in its `tile_types` entry in the data below.

## Quantities

| Tile | Whole tiles | Tiles to cut | Tiles to buy | Floor covered | Tile area bought | Off-cut waste | Small cuts |
|---|---|---|---|---|---|---|---|
| Plank A (Oak) | 38 | 42 | **80** | 3.47 m² | 4.80 m² | 1.34 m² | 7 |
| Plank B (Walnut) | 38 | 42 | **80** | 3.47 m² | 4.80 m² | 1.33 m² | 7 |
| All | 76 | 84 | **160** | 6.93 m² | 9.60 m² | 2.67 m² | 14 |

## Skirting

- 10.80 m of skirting: 10.80 m of wall, no doorways entered.
- **5** boards of 240 cm, with 10% added for the cuts.
- 4 inside corners and 0 outside corners (jutting into the room), each a mitre cut or a corner piece.

## Assumptions

- Every tile that has to be cut is counted as one whole tile to buy; off-cuts are not reused anywhere else.
- No spare tiles and no allowance for breakage or cutting mistakes are included.
- Tiles are cut exactly at the wall lines: no expansion gap or joint width between tiles is modeled.
- A small cut keeps less than 20% of its tile - fiddly to cut and easy to break.
- Chevron planks are parallelograms, their ends cut at 45° to their long sides, so the chevrons' points are 90°. The B planks are the A planks' mirror image: chevron parquet is sold as A and B planks, ready cut; plain planks would need their ends cut at 45°, for B planks the other way.
- There are as many A planks as B planks, give or take a few along the walls.

## Cut pieces

84 tiles have to be cut to fit along the walls. Each is listed in `cut_pieces` in the data below: its tile type, how much of it stays on the floor, which walls it is cut along, and the shape that stays - corners in cm from the room's top-left corner as drawn, x along the 330 cm width and y along the 210 cm depth.

## Data

```json
{
  "about": "A floor plan of the room \"Golden\" from the Room Planner in Squidy Defence: a rectangular room, tiled with chevron, or French herringbone: parallelogram planks with their ends cut at an angle, in bands along the pattern's x axis, leaning one way in one band and the other way in the next, so that their ends meet in a zig-zag of points. For a shopping list use tile_types (what each tile is, and how many to buy), totals, and skirting (the boards along the walls); cut_pieces lists every tile that has to be cut to fit along the walls.",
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
    "pattern": "chevron, or French herringbone: parallelogram planks with their ends cut at an angle, in bands along the pattern's x axis, leaning one way in one band and the other way in the next, so that their ends meet in a zig-zag of points",
    "pattern_id": "chevron",
    "plank_width_cm": 10.0,
    "plank_long_side_cm": 60.0,
    "plank_end_cm": 14.14,
    "end_cut_angle_deg": 45.0,
    "point_angle_deg": 90.0,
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
      "shape": "parallelogram",
      "width_cm": 10.0,
      "long_side_cm": 60.0,
      "end_cm": 14.14,
      "end_cut_angle_deg": 45.0,
      "width_note": "width_cm is measured square across the long sides; the ends are cut at end_cut_angle_deg to the long sides.",
      "sides_cm": [60.0,14.14,60.0,14.14],
      "corner_angles_deg": [135.0,45.0,135.0,45.0],
      "outline_cm": [[10.0,0.0],[70.0,0.0],[60.0,10.0],[0.0,10.0]],
      "outline_note": "One tile's corners going round, as cut: sides_cm[i] runs from corner i to the next, corner_angles_deg[i] is the angle inside corner i.",
      "area_cm2": 600.0,
      "whole_tiles": 38,
      "tiles_to_cut": 42,
      "tiles_to_buy": 80,
      "small_cuts": 7,
      "floor_area_covered_m2": 3.465,
      "tile_area_bought_m2": 4.8,
      "offcut_waste_m2": 1.335
    },
    {
      "id": "plank_b",
      "name": "Plank B",
      "material": "Walnut",
      "wood_species": "walnut",
      "color_hex": "#61402B",
      "shape": "parallelogram, the mirror image of plank A",
      "width_cm": 10.0,
      "long_side_cm": 60.0,
      "end_cm": 14.14,
      "end_cut_angle_deg": 45.0,
      "width_note": "width_cm is measured square across the long sides; the ends are cut at end_cut_angle_deg to the long sides.",
      "sides_cm": [60.0,14.14,60.0,14.14],
      "corner_angles_deg": [45.0,135.0,45.0,135.0],
      "outline_cm": [[0.0,0.0],[60.0,0.0],[70.0,10.0],[10.0,10.0]],
      "outline_note": "One tile's corners going round, as cut: sides_cm[i] runs from corner i to the next, corner_angles_deg[i] is the angle inside corner i.",
      "area_cm2": 600.0,
      "whole_tiles": 38,
      "tiles_to_cut": 42,
      "tiles_to_buy": 80,
      "small_cuts": 7,
      "floor_area_covered_m2": 3.465,
      "tile_area_bought_m2": 4.8,
      "offcut_waste_m2": 1.335
    }
  ],
  "totals": {
    "whole_tiles": 76,
    "tiles_to_cut": 84,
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
    "Chevron planks are parallelograms, their ends cut at 45° to their long sides, so the chevrons' points are 90°. The B planks are the A planks' mirror image: chevron parquet is sold as A and B planks, ready cut; plain planks would need their ends cut at 45°, for B planks the other way.",
    "There are as many A planks as B planks, give or take a few along the walls."
  ],
  "cut_pieces": [
    {"tile_type":"plank_b","kept_area_cm2":0.8,"kept_share":0.001,"small_cut":true,"walls":["top","left"],"kept_shape_cm":[[[0.0,1.3],[0.0,0.0],[1.3,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":118.4,"kept_share":0.197,"small_cut":true,"walls":["top","left"],"kept_shape_cm":[[[0.0,15.4],[0.0,1.3],[1.3,0.0],[15.4,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":273.9,"kept_share":0.456,"small_cut":false,"walls":["top","left"],"kept_shape_cm":[[[9.4,20.1],[0.0,20.1],[0.0,15.4],[15.4,0.0],[29.6,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[23.6,20.1],[9.4,20.1],[29.6,0.0],[43.7,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[37.7,20.1],[23.6,20.1],[43.7,0.0],[57.9,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[51.9,20.1],[37.7,20.1],[57.9,0.0],[72.0,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[66.0,20.1],[51.9,20.1],[72.0,0.0],[86.2,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[80.1,20.1],[66.0,20.1],[86.2,0.0],[100.3,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[94.3,20.1],[80.1,20.1],[100.3,0.0],[114.4,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[108.4,20.1],[94.3,20.1],[114.4,0.0],[128.6,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[122.6,20.1],[108.4,20.1],[128.6,0.0],[142.7,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[136.7,20.1],[122.6,20.1],[142.7,0.0],[156.9,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[150.9,20.1],[136.7,20.1],[156.9,0.0],[171.0,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[165.0,20.1],[150.9,20.1],[171.0,0.0],[185.1,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[179.1,20.1],[165.0,20.1],[185.1,0.0],[199.3,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[193.3,20.1],[179.1,20.1],[199.3,0.0],[213.4,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[207.4,20.1],[193.3,20.1],[213.4,0.0],[227.6,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[221.6,20.1],[207.4,20.1],[227.6,0.0],[241.7,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[235.7,20.1],[221.6,20.1],[241.7,0.0],[255.9,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[249.9,20.1],[235.7,20.1],[255.9,0.0],[270.0,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[264.0,20.1],[249.9,20.1],[270.0,0.0],[284.1,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[278.1,20.1],[264.0,20.1],[284.1,0.0],[298.3,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[292.3,20.1],[278.1,20.1],[298.3,0.0],[312.4,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[306.4,20.1],[292.3,20.1],[312.4,0.0],[326.6,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":227.6,"kept_share":0.379,"small_cut":false,"walls":["top","right"],"kept_shape_cm":[[[330.0,10.7],[320.6,20.1],[306.4,20.1],[326.6,0.0],[330.0,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":44.5,"kept_share":0.074,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,20.1],[320.6,20.1],[330.0,10.7]]]},
    {"tile_type":"plank_a","kept_area_cm2":44.5,"kept_share":0.074,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[9.4,62.6],[0.0,62.6],[0.0,53.1]]]},
    {"tile_type":"plank_a","kept_area_cm2":233.5,"kept_share":0.389,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[23.6,62.6],[9.4,62.6],[0.0,53.1],[0.0,39.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":433.5,"kept_share":0.722,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[37.7,62.6],[23.6,62.6],[0.0,39.0],[0.0,24.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":588.9,"kept_share":0.982,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[51.9,62.6],[37.7,62.6],[0.0,24.9],[0.0,20.1],[9.4,20.1]]]},
    {"tile_type":"plank_a","kept_area_cm2":588.9,"kept_share":0.982,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,57.9],[330.0,62.6],[320.6,62.6],[278.1,20.1],[292.3,20.1]]]},
    {"tile_type":"plank_a","kept_area_cm2":433.5,"kept_share":0.722,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,43.7],[330.0,57.9],[292.3,20.1],[306.4,20.1]]]},
    {"tile_type":"plank_a","kept_area_cm2":233.5,"kept_share":0.389,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,29.6],[330.0,43.7],[306.4,20.1],[320.6,20.1]]]},
    {"tile_type":"plank_a","kept_area_cm2":44.5,"kept_share":0.074,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,29.6],[320.6,20.1],[330.0,20.1]]]},
    {"tile_type":"plank_b","kept_area_cm2":44.5,"kept_share":0.074,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[0.0,72.0],[0.0,62.6],[9.4,62.6]]]},
    {"tile_type":"plank_b","kept_area_cm2":233.5,"kept_share":0.389,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[0.0,86.2],[0.0,72.0],[9.4,62.6],[23.6,62.6]]]},
    {"tile_type":"plank_b","kept_area_cm2":433.5,"kept_share":0.722,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[0.0,100.3],[0.0,86.2],[23.6,62.6],[37.7,62.6]]]},
    {"tile_type":"plank_b","kept_area_cm2":588.9,"kept_share":0.982,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[9.4,105.0],[0.0,105.0],[0.0,100.3],[37.7,62.6],[51.9,62.6]]]},
    {"tile_type":"plank_b","kept_area_cm2":588.9,"kept_share":0.982,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,67.3],[292.3,105.0],[278.1,105.0],[320.6,62.6],[330.0,62.6]]]},
    {"tile_type":"plank_b","kept_area_cm2":433.5,"kept_share":0.722,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,81.4],[306.4,105.0],[292.3,105.0],[330.0,67.3]]]},
    {"tile_type":"plank_b","kept_area_cm2":233.5,"kept_share":0.389,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,95.6],[320.6,105.0],[306.4,105.0],[330.0,81.4]]]},
    {"tile_type":"plank_b","kept_area_cm2":44.5,"kept_share":0.074,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,105.0],[320.6,105.0],[330.0,95.6]]]},
    {"tile_type":"plank_a","kept_area_cm2":44.5,"kept_share":0.074,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[9.4,147.4],[0.0,147.4],[0.0,138.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":233.5,"kept_share":0.389,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[23.6,147.4],[9.4,147.4],[0.0,138.0],[0.0,123.8]]]},
    {"tile_type":"plank_a","kept_area_cm2":433.5,"kept_share":0.722,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[37.7,147.4],[23.6,147.4],[0.0,123.8],[0.0,109.7]]]},
    {"tile_type":"plank_a","kept_area_cm2":588.9,"kept_share":0.982,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[51.9,147.4],[37.7,147.4],[0.0,109.7],[0.0,105.0],[9.4,105.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":588.9,"kept_share":0.982,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,142.7],[330.0,147.4],[320.6,147.4],[278.1,105.0],[292.3,105.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":433.5,"kept_share":0.722,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,128.6],[330.0,142.7],[292.3,105.0],[306.4,105.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":233.5,"kept_share":0.389,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,114.4],[330.0,128.6],[306.4,105.0],[320.6,105.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":44.5,"kept_share":0.074,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,114.4],[320.6,105.0],[330.0,105.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":44.5,"kept_share":0.074,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[0.0,156.9],[0.0,147.4],[9.4,147.4]]]},
    {"tile_type":"plank_b","kept_area_cm2":233.5,"kept_share":0.389,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[0.0,171.0],[0.0,156.9],[9.4,147.4],[23.6,147.4]]]},
    {"tile_type":"plank_b","kept_area_cm2":433.5,"kept_share":0.722,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[0.0,185.1],[0.0,171.0],[23.6,147.4],[37.7,147.4]]]},
    {"tile_type":"plank_b","kept_area_cm2":588.9,"kept_share":0.982,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[9.4,189.9],[0.0,189.9],[0.0,185.1],[37.7,147.4],[51.9,147.4]]]},
    {"tile_type":"plank_b","kept_area_cm2":588.9,"kept_share":0.982,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,152.1],[292.3,189.9],[278.1,189.9],[320.6,147.4],[330.0,147.4]]]},
    {"tile_type":"plank_b","kept_area_cm2":433.5,"kept_share":0.722,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,166.3],[306.4,189.9],[292.3,189.9],[330.0,152.1]]]},
    {"tile_type":"plank_b","kept_area_cm2":233.5,"kept_share":0.389,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,180.4],[320.6,189.9],[306.4,189.9],[330.0,166.3]]]},
    {"tile_type":"plank_b","kept_area_cm2":44.5,"kept_share":0.074,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,189.9],[320.6,189.9],[330.0,180.4]]]},
    {"tile_type":"plank_a","kept_area_cm2":0.8,"kept_share":0.001,"small_cut":true,"walls":["bottom","left"],"kept_shape_cm":[[[1.3,210.0],[0.0,210.0],[0.0,208.7]]]},
    {"tile_type":"plank_a","kept_area_cm2":118.4,"kept_share":0.197,"small_cut":true,"walls":["bottom","left"],"kept_shape_cm":[[[15.4,210.0],[1.3,210.0],[0.0,208.7],[0.0,194.6]]]},
    {"tile_type":"plank_a","kept_area_cm2":273.9,"kept_share":0.456,"small_cut":false,"walls":["bottom","left"],"kept_shape_cm":[[[29.6,210.0],[15.4,210.0],[0.0,194.6],[0.0,189.9],[9.4,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[43.7,210.0],[29.6,210.0],[9.4,189.9],[23.6,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[57.9,210.0],[43.7,210.0],[23.6,189.9],[37.7,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[72.0,210.0],[57.9,210.0],[37.7,189.9],[51.9,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[86.2,210.0],[72.0,210.0],[51.9,189.9],[66.0,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[100.3,210.0],[86.2,210.0],[66.0,189.9],[80.1,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[114.4,210.0],[100.3,210.0],[80.1,189.9],[94.3,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[128.6,210.0],[114.4,210.0],[94.3,189.9],[108.4,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[142.7,210.0],[128.6,210.0],[108.4,189.9],[122.6,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[156.9,210.0],[142.7,210.0],[122.6,189.9],[136.7,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[171.0,210.0],[156.9,210.0],[136.7,189.9],[150.9,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[185.1,210.0],[171.0,210.0],[150.9,189.9],[165.0,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[199.3,210.0],[185.1,210.0],[165.0,189.9],[179.1,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[213.4,210.0],[199.3,210.0],[179.1,189.9],[193.3,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[227.6,210.0],[213.4,210.0],[193.3,189.9],[207.4,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[241.7,210.0],[227.6,210.0],[207.4,189.9],[221.6,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[255.9,210.0],[241.7,210.0],[221.6,189.9],[235.7,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[270.0,210.0],[255.9,210.0],[235.7,189.9],[249.9,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[284.1,210.0],[270.0,210.0],[249.9,189.9],[264.0,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[298.3,210.0],[284.1,210.0],[264.0,189.9],[278.1,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[312.4,210.0],[298.3,210.0],[278.1,189.9],[292.3,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":284.9,"kept_share":0.475,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[326.6,210.0],[312.4,210.0],[292.3,189.9],[306.4,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":227.6,"kept_share":0.379,"small_cut":false,"walls":["right","bottom"],"kept_shape_cm":[[[330.0,199.3],[330.0,210.0],[326.6,210.0],[306.4,189.9],[320.6,189.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":44.5,"kept_share":0.074,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,199.3],[320.6,189.9],[330.0,189.9]]]}
  ]
}
```
