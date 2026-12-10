# Golden: floor plan and shopping data - Penrose kites and darts

Exported from the Room Planner (Squidy Defence) on 2025-01-15 10:30. Lengths in cm, areas in m² unless marked cm², angles in degrees.

## Room

- 330 × 210 cm, floor area 6.93 m².
- Tiled with a Penrose kite and dart tiling (P2): kites and darts with 25 cm long sides and 15.45 cm short sides, laid edge to edge.

## Tile types

| Tile | Material | Color | Shape | Sides, going round | Corner angles, going round | Area each |
|---|---|---|---|---|---|---|
| Kite | Cherry | #4C8C33 | kite | 25, 15.45, 15.45, 25 cm | 72°, 72°, 144°, 72° | 367.4 cm² |
| Dart | Maple | #E6D91A | dart (an arrowhead: a quadrilateral with one inward corner) | 25, 15.45, 15.45, 25 cm | 72°, 36°, 216°, 36° | 227.0 cm² |

Each tile type's exact outline is `outline_cm` in its `tile_types` entry in the data below.

## Quantities

| Tile | Whole tiles | Tiles to cut | Tiles to buy | Floor covered | Tile area bought | Off-cut waste | Small cuts |
|---|---|---|---|---|---|---|---|
| Kite (Cherry) | 118 | 49 | **167** | 5.00 m² | 6.14 m² | 1.14 m² | 18 |
| Dart (Maple) | 70 | 38 | **108** | 1.93 m² | 2.45 m² | 0.52 m² | 16 |
| All | 188 | 87 | **275** | 6.93 m² | 8.59 m² | 1.66 m² | 34 |

## Skirting

- 10.80 m of skirting: 10.80 m of wall, no doorways entered.
- **5** boards of 240 cm, with 10% added for the cuts.
- 4 inside corners and 0 outside corners (jutting into the room), each a mitre cut or a corner piece.

## Assumptions

- Every tile that has to be cut is counted as one whole tile to buy; off-cuts are not reused anywhere else.
- No spare tiles and no allowance for breakage or cutting mistakes are included.
- Tiles are cut exactly at the wall lines: no expansion gap or joint width between tiles is modeled.
- A small cut keeps less than 20% of its tile - fiddly to cut and easy to break.
- Across a large floor kites outnumber darts by the golden ratio (about 1.618 : 1); one room deviates a little from it.

## Cut pieces

87 tiles have to be cut to fit along the walls. Each is listed in `cut_pieces` in the data below: its tile type, how much of it stays on the floor, which walls it is cut along, and the shape that stays - corners in cm from the room's top-left corner as drawn, x along the 330 cm width and y along the 210 cm depth.

## Data

```json
{
  "about": "A floor plan of the room \"Golden\" from the Room Planner in Squidy Defence: a rectangular room, tiled with a Penrose kite and dart tiling (P2), every tile edge to edge. For a shopping list use tile_types (what each tile is, and how many to buy), totals, and skirting (the boards along the walls); cut_pieces lists every tile that has to be cut to fit along the walls.",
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
    "pattern": "a Penrose kite and dart tiling (P2), every tile edge to edge",
    "pattern_id": "kites_darts",
    "kite_long_side_cm": 25.0,
    "kite_short_side_cm": 15.45,
    "pattern_rotation_deg": 0.0,
    "pattern_offset_cm": [0.0,0.0]
  },
  "tile_types": [
    {
      "id": "kite",
      "name": "Kite",
      "material": "Cherry",
      "wood_species": "cherry",
      "color_hex": "#4C8C33",
      "shape": "kite",
      "sides_cm": [25.0,15.45,15.45,25.0],
      "corner_angles_deg": [72.0,72.0,144.0,72.0],
      "outline_cm": [[0.0,0.0],[25.0,0.0],[20.23,14.69],[7.73,23.78]],
      "outline_note": "One tile's corners going round, as cut: sides_cm[i] runs from corner i to the next, corner_angles_deg[i] is the angle inside corner i.",
      "area_cm2": 367.4,
      "whole_tiles": 118,
      "tiles_to_cut": 49,
      "tiles_to_buy": 167,
      "small_cuts": 18,
      "floor_area_covered_m2": 4.997,
      "tile_area_bought_m2": 6.135,
      "offcut_waste_m2": 1.138
    },
    {
      "id": "dart",
      "name": "Dart",
      "material": "Maple",
      "wood_species": "maple",
      "color_hex": "#E6D91A",
      "shape": "dart (an arrowhead: a quadrilateral with one inward corner)",
      "sides_cm": [25.0,15.45,15.45,25.0],
      "corner_angles_deg": [72.0,36.0,216.0,36.0],
      "outline_cm": [[0.0,0.0],[25.0,0.0],[12.5,9.08],[7.73,23.78]],
      "outline_note": "One tile's corners going round, as cut: sides_cm[i] runs from corner i to the next, corner_angles_deg[i] is the angle inside corner i.",
      "area_cm2": 227.0,
      "whole_tiles": 70,
      "tiles_to_cut": 38,
      "tiles_to_buy": 108,
      "small_cuts": 16,
      "floor_area_covered_m2": 1.933,
      "tile_area_bought_m2": 2.452,
      "offcut_waste_m2": 0.519
    }
  ],
  "totals": {
    "whole_tiles": 188,
    "tiles_to_cut": 87,
    "tiles_to_buy": 275,
    "small_cuts": 34,
    "floor_area_covered_m2": 6.93,
    "tile_area_bought_m2": 8.587,
    "offcut_waste_m2": 1.657,
    "offcut_waste_share": 0.193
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
    "Across a large floor kites outnumber darts by the golden ratio (about 1.618 : 1); one room deviates a little from it."
  ],
  "cut_pieces": [
    {"tile_type":"kite","kept_area_cm2":18.5,"kept_share":0.05,"small_cut":true,"walls":["top","right"],"kept_shape_cm":[[[330.0,4.3],[328.6,4.3],[322.7,0.0],[330.0,0.0]]]},
    {"tile_type":"kite","kept_area_cm2":139.1,"kept_share":0.379,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,23.4],[316.1,13.4],[328.6,4.3],[330.0,4.3]]]},
    {"tile_type":"kite","kept_area_cm2":123.8,"kept_share":0.337,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,80.2],[328.6,81.2],[320.9,57.4],[330.0,57.4]]]},
    {"tile_type":"dart","kept_area_cm2":212.4,"kept_share":0.935,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,52.8],[330.0,57.4],[320.9,57.4],[308.4,66.5],[316.1,42.8]]]},
    {"tile_type":"kite","kept_area_cm2":139.1,"kept_share":0.379,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,100.4],[316.1,90.3],[328.6,81.2],[330.0,81.2]]]},
    {"tile_type":"dart","kept_area_cm2":0.7,"kept_share":0.003,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,81.2],[328.6,81.2],[330.0,80.2]]]},
    {"tile_type":"kite","kept_area_cm2":338.0,"kept_share":0.92,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,23.4],[330.0,32.7],[316.1,42.8],[311.4,28.1],[316.1,13.4]]]},
    {"tile_type":"dart","kept_area_cm2":139.8,"kept_share":0.616,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,52.8],[316.1,42.8],[330.0,32.7]]]},
    {"tile_type":"kite","kept_area_cm2":338.0,"kept_share":0.92,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,100.4],[330.0,109.6],[316.1,119.7],[311.4,105.0],[316.1,90.3]]]},
    {"tile_type":"kite","kept_area_cm2":18.5,"kept_share":0.05,"small_cut":true,"walls":["right","bottom"],"kept_shape_cm":[[[330.0,210.0],[322.7,210.0],[328.6,205.7],[330.0,205.7]]]},
    {"tile_type":"kite","kept_area_cm2":139.1,"kept_share":0.379,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,205.7],[328.6,205.7],[316.1,196.6],[330.0,186.6]]]},
    {"tile_type":"kite","kept_area_cm2":123.8,"kept_share":0.337,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,129.8],[330.0,152.6],[320.9,152.6],[328.6,128.8]]]},
    {"tile_type":"dart","kept_area_cm2":212.4,"kept_share":0.935,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[320.9,152.6],[330.0,152.6],[330.0,157.2],[316.1,167.2],[308.4,143.5]]]},
    {"tile_type":"kite","kept_area_cm2":139.1,"kept_share":0.379,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,128.8],[328.6,128.8],[316.1,119.7],[330.0,109.6]]]},
    {"tile_type":"dart","kept_area_cm2":0.7,"kept_share":0.003,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,129.8],[328.6,128.8],[330.0,128.8]]]},
    {"tile_type":"kite","kept_area_cm2":338.0,"kept_share":0.92,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,177.3],[330.0,186.6],[316.1,196.6],[311.4,181.9],[316.1,167.2]]]},
    {"tile_type":"dart","kept_area_cm2":139.8,"kept_share":0.616,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,177.3],[316.1,167.2],[330.0,157.2]]]},
    {"tile_type":"kite","kept_area_cm2":101.1,"kept_share":0.275,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[236.8,210.0],[214.6,210.0],[213.2,205.7],[238.2,205.7]]]},
    {"tile_type":"kite","kept_area_cm2":15.6,"kept_share":0.042,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[244.1,210.0],[236.8,210.0],[238.2,205.7]]]},
    {"tile_type":"kite","kept_area_cm2":101.1,"kept_share":0.275,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[286.8,210.0],[264.6,210.0],[263.2,205.7],[288.2,205.7]]]},
    {"tile_type":"dart","kept_area_cm2":6.0,"kept_share":0.026,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[264.6,210.0],[261.8,210.0],[263.2,205.7]]]},
    {"tile_type":"dart","kept_area_cm2":170.0,"kept_share":0.749,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[213.2,205.7],[214.6,210.0],[203.6,210.0],[197.7,205.7],[218.0,191.0]]]},
    {"tile_type":"dart","kept_area_cm2":170.0,"kept_share":0.749,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[303.6,205.7],[297.7,210.0],[286.8,210.0],[288.2,205.7],[283.4,191.0]]]},
    {"tile_type":"kite","kept_area_cm2":275.1,"kept_share":0.749,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[263.2,205.7],[261.8,210.0],[244.1,210.0],[238.2,205.7],[258.4,191.0]]]},
    {"tile_type":"dart","kept_area_cm2":91.4,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[322.7,210.0],[305.0,210.0],[303.6,205.7],[328.6,205.7]]]},
    {"tile_type":"dart","kept_area_cm2":15.6,"kept_share":0.069,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[305.0,210.0],[297.7,210.0],[303.6,205.7]]]},
    {"tile_type":"dart","kept_area_cm2":15.6,"kept_share":0.069,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[203.6,210.0],[196.3,210.0],[197.7,205.7]]]},
    {"tile_type":"kite","kept_area_cm2":75.8,"kept_share":0.206,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[178.6,210.0],[158.7,210.0],[157.3,205.7],[172.7,205.7]]]},
    {"tile_type":"dart","kept_area_cm2":91.4,"kept_share":0.403,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[196.3,210.0],[178.6,210.0],[172.7,205.7],[197.7,205.7]]]},
    {"tile_type":"kite","kept_area_cm2":15.6,"kept_share":0.042,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[158.7,210.0],[151.4,210.0],[157.3,205.7]]]},
    {"tile_type":"kite","kept_area_cm2":281.1,"kept_share":0.765,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[157.3,205.7],[151.4,210.0],[130.9,210.0],[137.0,191.0]]]},
    {"tile_type":"kite","kept_area_cm2":15.6,"kept_share":0.042,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[27.8,210.0],[20.5,210.0],[26.4,205.7]]]},
    {"tile_type":"kite","kept_area_cm2":101.1,"kept_share":0.275,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[90.4,210.0],[68.2,210.0],[66.8,205.7],[91.8,205.7]]]},
    {"tile_type":"kite","kept_area_cm2":15.6,"kept_share":0.042,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[68.2,210.0],[60.9,210.0],[66.8,205.7]]]},
    {"tile_type":"dart","kept_area_cm2":170.0,"kept_share":0.749,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[66.8,205.7],[60.9,210.0],[50.0,210.0],[51.4,205.7],[46.6,191.0]]]},
    {"tile_type":"kite","kept_area_cm2":275.1,"kept_share":0.749,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[116.8,205.7],[115.4,210.0],[97.7,210.0],[91.8,205.7],[112.0,191.0]]]},
    {"tile_type":"kite","kept_area_cm2":347.8,"kept_share":0.947,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[130.9,210.0],[122.7,210.0],[116.8,205.7],[112.0,191.0],[137.0,191.0]]]},
    {"tile_type":"dart","kept_area_cm2":9.6,"kept_share":0.042,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[122.7,210.0],[118.2,210.0],[116.8,205.7]]]},
    {"tile_type":"kite","kept_area_cm2":15.6,"kept_share":0.042,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[97.7,210.0],[90.4,210.0],[91.8,205.7]]]},
    {"tile_type":"dart","kept_area_cm2":6.0,"kept_share":0.026,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[118.2,210.0],[115.4,210.0],[116.8,205.7]]]},
    {"tile_type":"kite","kept_area_cm2":101.1,"kept_share":0.275,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[50.0,210.0],[27.8,210.0],[26.4,205.7],[51.4,205.7]]]},
    {"tile_type":"kite","kept_area_cm2":2.9,"kept_share":0.008,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[1.4,205.7],[0.0,205.7],[0.0,201.5]]]},
    {"tile_type":"kite","kept_area_cm2":2.9,"kept_share":0.008,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[0.0,209.9],[0.0,205.7],[1.4,205.7]]]},
    {"tile_type":"kite","kept_area_cm2":275.1,"kept_share":0.749,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[26.4,205.7],[20.5,210.0],[2.8,210.0],[1.4,205.7],[6.1,191.0]]]},
    {"tile_type":"dart","kept_area_cm2":6.0,"kept_share":0.026,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[2.8,210.0],[0.0,210.0],[0.0,209.9],[1.4,205.7]]]},
    {"tile_type":"dart","kept_area_cm2":164.9,"kept_share":0.726,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[6.1,114.1],[1.4,128.8],[0.0,124.6],[0.0,105.0],[18.6,105.0]]]},
    {"tile_type":"kite","kept_area_cm2":308.2,"kept_share":0.839,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[18.6,181.9],[0.0,181.9],[0.0,166.1],[10.9,158.2]]]},
    {"tile_type":"dart","kept_area_cm2":224.1,"kept_share":0.987,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[26.4,158.2],[10.9,158.2],[0.0,166.1],[0.0,162.4],[6.1,143.5]]]},
    {"tile_type":"dart","kept_area_cm2":164.9,"kept_share":0.726,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[6.1,191.0],[1.4,205.7],[0.0,201.5],[0.0,181.9],[18.6,181.9]]]},
    {"tile_type":"kite","kept_area_cm2":55.9,"kept_share":0.152,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[1.4,128.8],[6.1,143.5],[0.0,143.5],[0.0,127.8]]]},
    {"tile_type":"dart","kept_area_cm2":2.2,"kept_share":0.01,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[1.4,128.8],[0.0,127.8],[0.0,124.6]]]},
    {"tile_type":"dart","kept_area_cm2":58.2,"kept_share":0.256,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[0.0,162.4],[0.0,143.5],[6.1,143.5]]]},
    {"tile_type":"kite","kept_area_cm2":2.9,"kept_share":0.008,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[0.0,8.5],[0.0,4.3],[1.4,4.3]]]},
    {"tile_type":"kite","kept_area_cm2":2.9,"kept_share":0.008,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[1.4,4.3],[0.0,4.3],[0.0,0.1]]]},
    {"tile_type":"kite","kept_area_cm2":275.1,"kept_share":0.749,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[26.4,4.3],[6.1,19.0],[1.4,4.3],[2.8,0.0],[20.5,0.0]]]},
    {"tile_type":"dart","kept_area_cm2":164.9,"kept_share":0.726,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[6.1,95.9],[18.6,105.0],[0.0,105.0],[0.0,85.4],[1.4,81.2]]]},
    {"tile_type":"kite","kept_area_cm2":308.2,"kept_share":0.839,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[10.9,51.8],[0.0,43.9],[0.0,28.1],[18.6,28.1]]]},
    {"tile_type":"dart","kept_area_cm2":224.1,"kept_share":0.987,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[10.9,51.8],[26.4,51.8],[6.1,66.5],[0.0,47.6],[0.0,43.9]]]},
    {"tile_type":"dart","kept_area_cm2":164.9,"kept_share":0.726,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[6.1,19.0],[18.6,28.1],[0.0,28.1],[0.0,8.5],[1.4,4.3]]]},
    {"tile_type":"kite","kept_area_cm2":55.9,"kept_share":0.152,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[1.4,81.2],[0.0,82.2],[0.0,66.5],[6.1,66.5]]]},
    {"tile_type":"dart","kept_area_cm2":2.2,"kept_share":0.01,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[0.0,85.4],[0.0,82.2],[1.4,81.2]]]},
    {"tile_type":"dart","kept_area_cm2":58.2,"kept_share":0.256,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[6.1,66.5],[0.0,66.5],[0.0,47.6]]]},
    {"tile_type":"kite","kept_area_cm2":15.6,"kept_share":0.042,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[26.4,4.3],[20.5,0.0],[27.8,0.0]]]},
    {"tile_type":"dart","kept_area_cm2":6.0,"kept_share":0.026,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[1.4,4.3],[0.0,0.1],[0.0,0.0],[2.8,0.0]]]},
    {"tile_type":"kite","kept_area_cm2":101.1,"kept_share":0.275,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[91.8,4.3],[66.8,4.3],[68.2,0.0],[90.4,0.0]]]},
    {"tile_type":"kite","kept_area_cm2":15.6,"kept_share":0.042,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[66.8,4.3],[60.9,0.0],[68.2,0.0]]]},
    {"tile_type":"dart","kept_area_cm2":170.0,"kept_share":0.749,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[66.8,4.3],[46.6,19.0],[51.4,4.3],[50.0,0.0],[60.9,0.0]]]},
    {"tile_type":"kite","kept_area_cm2":275.1,"kept_share":0.749,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[116.8,4.3],[112.0,19.0],[91.8,4.3],[97.7,0.0],[115.4,0.0]]]},
    {"tile_type":"kite","kept_area_cm2":347.8,"kept_share":0.947,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[137.0,19.0],[112.0,19.0],[116.8,4.3],[122.7,0.0],[130.9,0.0]]]},
    {"tile_type":"kite","kept_area_cm2":15.6,"kept_share":0.042,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[91.8,4.3],[90.4,0.0],[97.7,0.0]]]},
    {"tile_type":"dart","kept_area_cm2":6.0,"kept_share":0.026,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[116.8,4.3],[115.4,0.0],[118.2,0.0]]]},
    {"tile_type":"kite","kept_area_cm2":101.1,"kept_share":0.275,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[51.4,4.3],[26.4,4.3],[27.8,0.0],[50.0,0.0]]]},
    {"tile_type":"kite","kept_area_cm2":75.8,"kept_share":0.206,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[172.7,4.3],[157.3,4.3],[158.7,0.0],[178.6,0.0]]]},
    {"tile_type":"dart","kept_area_cm2":91.4,"kept_share":0.403,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[197.7,4.3],[172.7,4.3],[178.6,0.0],[196.3,0.0]]]},
    {"tile_type":"kite","kept_area_cm2":15.6,"kept_share":0.042,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[157.3,4.3],[151.4,0.0],[158.7,0.0]]]},
    {"tile_type":"kite","kept_area_cm2":281.1,"kept_share":0.765,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[157.3,4.3],[137.0,19.0],[130.9,0.0],[151.4,0.0]]]},
    {"tile_type":"dart","kept_area_cm2":9.6,"kept_share":0.042,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[116.8,4.3],[118.2,0.0],[122.7,0.0]]]},
    {"tile_type":"kite","kept_area_cm2":101.1,"kept_share":0.275,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[238.2,4.3],[213.2,4.3],[214.6,0.0],[236.8,0.0]]]},
    {"tile_type":"dart","kept_area_cm2":15.6,"kept_share":0.069,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[197.7,4.3],[196.3,0.0],[203.6,0.0]]]},
    {"tile_type":"kite","kept_area_cm2":15.6,"kept_share":0.042,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[238.2,4.3],[236.8,0.0],[244.1,0.0]]]},
    {"tile_type":"kite","kept_area_cm2":101.1,"kept_share":0.275,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[288.2,4.3],[263.2,4.3],[264.6,0.0],[286.8,0.0]]]},
    {"tile_type":"dart","kept_area_cm2":6.0,"kept_share":0.026,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[263.2,4.3],[261.8,0.0],[264.6,0.0]]]},
    {"tile_type":"dart","kept_area_cm2":170.0,"kept_share":0.749,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[213.2,4.3],[218.0,19.0],[197.7,4.3],[203.6,0.0],[214.6,0.0]]]},
    {"tile_type":"dart","kept_area_cm2":170.0,"kept_share":0.749,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[303.6,4.3],[283.4,19.0],[288.2,4.3],[286.8,0.0],[297.7,0.0]]]},
    {"tile_type":"kite","kept_area_cm2":275.1,"kept_share":0.749,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[263.2,4.3],[258.4,19.0],[238.2,4.3],[244.1,0.0],[261.8,0.0]]]},
    {"tile_type":"dart","kept_area_cm2":91.4,"kept_share":0.403,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[328.6,4.3],[303.6,4.3],[305.0,0.0],[322.7,0.0]]]},
    {"tile_type":"dart","kept_area_cm2":15.6,"kept_share":0.069,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[303.6,4.3],[297.7,0.0],[305.0,0.0]]]}
  ]
}
```
