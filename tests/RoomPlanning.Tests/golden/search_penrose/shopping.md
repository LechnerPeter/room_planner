# Golden: Penrose floor - plan and shopping data

Exported from the Room Planner (Squidy Defence) on 2025-01-15 10:30. Lengths in cm, areas in m² unless marked cm², angles in degrees.

## Room

- 160 × 120 cm, floor area 1.92 m².
- Tiled with a true Penrose rhombus tiling (P3): two rhombus tile types with 20 cm edges, laid edge to edge.

## Tile types

| Tile | Material | Color | Angles | Height | Diagonals (long × short) | Area each |
|---|---|---|---|---|---|---|
| Thick rhombus | Oak | #D6AB70 | 72° / 108° | 19.02 cm | 32.36 × 23.51 cm | 380.4 cm² |
| Thin rhombus | Walnut | #61402B | 36° / 144° | 11.76 cm | 38.04 × 12.36 cm | 235.1 cm² |

## Quantities

| Tile | Whole tiles | Tiles to cut | Tiles to buy | Floor covered | Tile area bought | Off-cut waste | Small cuts |
|---|---|---|---|---|---|---|---|
| Thick rhombus (Oak) | 21 | 24 | **45** | 1.37 m² | 1.71 m² | 0.34 m² | 2 |
| Thin rhombus (Walnut) | 13 | 16 | **29** | 0.55 m² | 0.68 m² | 0.13 m² | 2 |
| All | 34 | 40 | **74** | 1.92 m² | 2.39 m² | 0.47 m² | 4 |

## Skirting

- 5.60 m of skirting: 5.60 m of wall, no doorways entered.
- **3** boards of 240 cm, with 10% added for the cuts.
- 4 inside corners and 0 outside corners (jutting into the room), each a mitre cut or a corner piece.

## Assumptions

- Every tile that has to be cut is counted as one whole tile to buy; off-cuts are not reused anywhere else.
- No spare tiles and no allowance for breakage or cutting mistakes are included.
- Tiles are cut exactly at the wall lines: no expansion gap or joint width between tiles is modeled.
- A small cut keeps less than 20% of its tile - fiddly to cut and easy to break.
- Across a large Penrose floor thick and thin tiles occur in the golden ratio (about 1.618 : 1); one room deviates a little from it.

## Cut pieces

40 tiles have to be cut to fit along the walls. Each is listed in `cut_pieces` in the data below: its tile type, how much of it stays on the floor, which walls it is cut along, and the shape that stays - corners in cm from the room's top-left corner as drawn, x along the 160 cm width and y along the 120 cm depth.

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
    "width_cm": 160.0,
    "depth_cm": 120.0,
    "floor_area_m2": 1.92,
    "perimeter_cm": 560.0,
    "expansion_gap_cm": 0.0,
    "laid_floor_area_m2": 1.92,
    "corners_cm": [[0.0,0.0],[160.0,0.0],[160.0,120.0],[0.0,120.0]],
    "walls": [
      {"wall":"top","from_cm":[0.0,0.0],"to_cm":[160.0,0.0],"length_cm":160.0},
      {"wall":"right","from_cm":[160.0,0.0],"to_cm":[160.0,120.0],"length_cm":120.0},
      {"wall":"bottom","from_cm":[160.0,120.0],"to_cm":[0.0,120.0],"length_cm":160.0},
      {"wall":"left","from_cm":[0.0,120.0],"to_cm":[0.0,0.0],"length_cm":120.0}
    ],
    "expansion_gap_note": "The floor stops expansion_gap_cm short of every wall (0: it reaches the walls); laid_floor_area_m2 is the area inside that line, which the tiles cover."
  },
  "layout": {
    "pattern": "true Penrose rhombus tiling (P3), every tile edge to edge",
    "pattern_id": "penrose_rhombs",
    "tile_edge_cm": 20.0,
    "pattern_rotation_deg": 0.0,
    "pattern_offset_cm": [12.22,5.56]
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
      "whole_tiles": 21,
      "tiles_to_cut": 24,
      "tiles_to_buy": 45,
      "small_cuts": 2,
      "floor_area_covered_m2": 1.369,
      "tile_area_bought_m2": 1.712,
      "offcut_waste_m2": 0.343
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
      "whole_tiles": 13,
      "tiles_to_cut": 16,
      "tiles_to_buy": 29,
      "small_cuts": 2,
      "floor_area_covered_m2": 0.551,
      "tile_area_bought_m2": 0.682,
      "offcut_waste_m2": 0.13
    }
  ],
  "totals": {
    "whole_tiles": 34,
    "tiles_to_cut": 40,
    "tiles_to_buy": 74,
    "small_cuts": 4,
    "floor_area_covered_m2": 1.92,
    "tile_area_bought_m2": 2.394,
    "offcut_waste_m2": 0.474,
    "offcut_waste_share": 0.198
  },
  "skirting": {
    "wall_length_cm": 560.0,
    "doorways_cm": 0.0,
    "skirting_length_cm": 560.0,
    "board_length_cm": 240.0,
    "cutting_allowance_share": 0.1,
    "boards_to_buy": 3,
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
    "Tiles are cut exactly at the wall lines: no expansion gap or joint width between tiles is modeled.",
    "A small cut keeps less than 20% of its tile - fiddly to cut and easy to break.",
    "Across a large Penrose floor thick and thin tiles occur in the golden ratio (about 1.618 : 1); one room deviates a little from it."
  ],
  "cut_pieces": [
    {"tile_type":"thick","kept_area_cm2":234.5,"kept_share":0.616,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[15.4,92.5],[0.0,92.5],[0.0,73.5],[9.2,73.5]]]},
    {"tile_type":"thick","kept_area_cm2":315.2,"kept_share":0.828,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[56.7,120.0],[36.7,120.0],[31.6,104.2],[51.6,104.2]]]},
    {"tile_type":"thick","kept_area_cm2":238.2,"kept_share":0.626,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[94.0,11.9],[74.0,11.9],[70.1,0.0],[90.1,0.0]]]},
    {"tile_type":"thick","kept_area_cm2":315.2,"kept_share":0.828,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[109.1,120.0],[89.1,120.0],[84.0,104.2],[104.0,104.2]]]},
    {"tile_type":"thick","kept_area_cm2":274.1,"kept_share":0.721,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[160.0,42.7],[148.7,42.7],[142.5,23.7],[160.0,23.7]]]},
    {"tile_type":"thin","kept_area_cm2":31.0,"kept_share":0.132,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[0.0,18.6],[0.0,11.9],[9.2,11.9]]]},
    {"tile_type":"thin","kept_area_cm2":86.3,"kept_share":0.367,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[0.0,103.7],[0.0,92.5],[15.4,92.5]]]},
    {"tile_type":"thin","kept_area_cm2":92.9,"kept_share":0.395,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[51.6,4.6],[31.6,4.6],[38.0,0.0],[58.0,0.0]]]},
    {"tile_type":"thin","kept_area_cm2":207.7,"kept_share":0.884,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[160.0,49.0],[152.5,54.4],[132.5,54.4],[148.7,42.7],[160.0,42.7]]]},
    {"tile_type":"thin","kept_area_cm2":86.3,"kept_share":0.367,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[15.4,54.4],[0.0,54.4],[0.0,43.2]]]},
    {"tile_type":"thin","kept_area_cm2":207.7,"kept_share":0.884,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[160.0,97.9],[160.0,104.2],[148.7,104.2],[132.5,92.5],[152.5,92.5]]]},
    {"tile_type":"thin","kept_area_cm2":232.8,"kept_share":0.99,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[160.0,21.9],[160.0,23.7],[142.5,23.7],[126.3,11.9],[146.3,11.9]]]},
    {"tile_type":"thick","kept_area_cm2":234.5,"kept_share":0.616,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[9.2,73.5],[0.0,73.5],[0.0,54.4],[15.4,54.4]]]},
    {"tile_type":"thick","kept_area_cm2":133.1,"kept_share":0.35,"small_cut":false,"walls":["top","left"],"kept_shape_cm":[[[9.2,11.9],[0.0,11.9],[0.0,0.0],[13.1,0.0]]]},
    {"tile_type":"thick","kept_area_cm2":218.7,"kept_share":0.575,"small_cut":false,"walls":["right","bottom"],"kept_shape_cm":[[[160.0,120.0],[143.6,120.0],[148.7,104.2],[160.0,104.2]]]},
    {"tile_type":"thick","kept_area_cm2":238.2,"kept_share":0.626,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[146.3,11.9],[126.3,11.9],[130.2,0.0],[150.2,0.0]]]},
    {"tile_type":"thick","kept_area_cm2":337.4,"kept_share":0.887,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[126.3,11.9],[110.1,23.7],[104.0,4.6],[110.4,0.0],[122.4,0.0]]]},
    {"tile_type":"thick","kept_area_cm2":337.4,"kept_share":0.887,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[74.0,11.9],[57.8,23.7],[51.6,4.6],[58.0,0.0],[70.1,0.0]]]},
    {"tile_type":"thick","kept_area_cm2":289.8,"kept_share":0.762,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[15.4,30.9],[0.0,42.1],[0.0,18.6],[9.2,11.9]]]},
    {"tile_type":"thick","kept_area_cm2":371.4,"kept_share":0.976,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[74.0,111.5],[62.3,120.0],[56.7,120.0],[51.6,104.2],[67.8,92.5]]]},
    {"tile_type":"thin","kept_area_cm2":208.5,"kept_share":0.887,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[104.0,4.6],[110.1,23.7],[94.0,11.9],[90.1,0.0],[97.6,0.0]]]},
    {"tile_type":"thin","kept_area_cm2":153.9,"kept_share":0.655,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[160.0,83.4],[160.0,97.9],[152.5,92.5],[146.3,73.5]]]},
    {"tile_type":"thin","kept_area_cm2":229.5,"kept_share":0.976,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[84.0,104.2],[89.1,120.0],[85.6,120.0],[74.0,111.5],[67.8,92.5]]]},
    {"tile_type":"thin","kept_area_cm2":46.1,"kept_share":0.196,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[126.3,11.9],[122.4,0.0],[130.2,0.0]]]},
    {"tile_type":"thin","kept_area_cm2":80.7,"kept_share":0.343,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[36.7,120.0],[26.5,120.0],[31.6,104.2]]]},
    {"tile_type":"thin","kept_area_cm2":231.7,"kept_share":0.985,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[116.3,104.2],[111.2,120.0],[109.1,120.0],[104.0,104.2],[110.1,85.2]]]},
    {"tile_type":"thick","kept_area_cm2":136.0,"kept_share":0.357,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[160.0,83.4],[146.3,73.5],[160.0,63.5]]]},
    {"tile_type":"thick","kept_area_cm2":29.7,"kept_share":0.078,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[104.0,4.6],[97.6,0.0],[110.4,0.0]]]},
    {"tile_type":"thick","kept_area_cm2":99.3,"kept_share":0.261,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[138.0,120.0],[114.6,120.0],[126.3,111.5]]]},
    {"tile_type":"thick","kept_area_cm2":29.7,"kept_share":0.078,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[31.6,4.6],[25.2,0.0],[38.0,0.0]]]},
    {"tile_type":"thick","kept_area_cm2":99.3,"kept_share":0.261,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[85.6,120.0],[62.3,120.0],[74.0,111.5]]]},
    {"tile_type":"thick","kept_area_cm2":380.0,"kept_share":0.999,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[31.6,42.7],[15.4,54.4],[0.0,43.2],[0.0,42.1],[15.4,30.9]]]},
    {"tile_type":"thick","kept_area_cm2":97.1,"kept_share":0.255,"small_cut":false,"walls":["bottom","left"],"kept_shape_cm":[[[20.9,120.0],[0.0,120.0],[0.0,118.2],[9.2,111.5]]]},
    {"tile_type":"thin","kept_area_cm2":153.9,"kept_share":0.655,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[160.0,63.5],[146.3,73.5],[152.5,54.4],[160.0,49.0]]]},
    {"tile_type":"thin","kept_area_cm2":229.5,"kept_share":0.976,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[126.3,111.5],[114.6,120.0],[111.2,120.0],[116.3,104.2],[132.5,92.5]]]},
    {"tile_type":"thin","kept_area_cm2":179.1,"kept_share":0.762,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[9.2,111.5],[0.0,118.2],[0.0,103.7],[15.4,92.5]]]},
    {"tile_type":"thick","kept_area_cm2":371.4,"kept_share":0.976,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[148.7,104.2],[143.6,120.0],[138.0,120.0],[126.3,111.5],[132.5,92.5]]]},
    {"tile_type":"thick","kept_area_cm2":207.9,"kept_share":0.547,"small_cut":false,"walls":["top","right"],"kept_shape_cm":[[[160.0,21.9],[146.3,11.9],[150.2,0.0],[160.0,0.0]]]},
    {"tile_type":"thick","kept_area_cm2":371.4,"kept_share":0.976,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[31.6,104.2],[26.5,120.0],[20.9,120.0],[9.2,111.5],[15.4,92.5]]]},
    {"tile_type":"thick","kept_area_cm2":337.4,"kept_share":0.887,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[31.6,4.6],[25.4,23.7],[9.2,11.9],[13.1,0.0],[25.2,0.0]]]}
  ]
}
```
