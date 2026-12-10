# Golden: floor plan and shopping data - Ammann-Beenker

Exported from the Room Planner (Squidy Defence) on 2025-01-15 10:30. Lengths in cm, areas in m² unless marked cm², angles in degrees.

## Room

- 330 × 210 cm, floor area 6.93 m².
- Tiled with an Ammann-Beenker tiling: squares and 45° rhombi with 20 cm sides, laid edge to edge.

## Tile types

| Tile | Material | Color | Shape | Sides, going round | Corner angles, going round | Area each |
|---|---|---|---|---|---|---|
| Square | Oak | #D6AB70 | square | 20, 20, 20, 20 cm | 90°, 90°, 90°, 90° | 400.0 cm² |
| Rhombus (45°) | Walnut | #61402B | rhombus | 20, 20, 20, 20 cm | 45°, 135°, 45°, 135° | 282.8 cm² |

Each tile type's exact outline is `outline_cm` in its `tile_types` entry in the data below.

## Quantities

| Tile | Whole tiles | Tiles to cut | Tiles to buy | Floor covered | Tile area bought | Off-cut waste | Small cuts |
|---|---|---|---|---|---|---|---|
| Square (Oak) | 73 | 40 | **113** | 3.55 m² | 4.52 m² | 0.97 m² | 14 |
| Rhombus (45°) (Walnut) | 116 | 39 | **155** | 3.38 m² | 4.38 m² | 1.00 m² | 38 |
| All | 189 | 79 | **268** | 6.93 m² | 8.90 m² | 1.97 m² | 52 |

## Skirting

- 10.80 m of skirting: 10.80 m of wall, no doorways entered.
- **5** boards of 240 cm, with 10% added for the cuts.
- 4 inside corners and 0 outside corners (jutting into the room), each a mitre cut or a corner piece.

## Assumptions

- Every tile that has to be cut is counted as one whole tile to buy; off-cuts are not reused anywhere else.
- No spare tiles and no allowance for breakage or cutting mistakes are included.
- Tiles are cut exactly at the wall lines: no expansion gap or joint width between tiles is modeled.
- A small cut keeps less than 20% of its tile - fiddly to cut and easy to break.
- Across a large floor there are about 0.707 squares to each rhombus (1 : √2), the two covering equal areas; one room deviates a little from it.

## Cut pieces

79 tiles have to be cut to fit along the walls. Each is listed in `cut_pieces` in the data below: its tile type, how much of it stays on the floor, which walls it is cut along, and the shape that stays - corners in cm from the room's top-left corner as drawn, x along the 330 cm width and y along the 210 cm depth.

## Data

```json
{
  "about": "A floor plan of the room \"Golden\" from the Room Planner in Squidy Defence: a rectangular room, tiled with an Ammann-Beenker tiling of squares and 45-degree rhombi, all sides equal, eightfold and never repeating, every tile edge to edge. For a shopping list use tile_types (what each tile is, and how many to buy), totals, and skirting (the boards along the walls); cut_pieces lists every tile that has to be cut to fit along the walls.",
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
    "pattern": "an Ammann-Beenker tiling of squares and 45-degree rhombi, all sides equal, eightfold and never repeating, every tile edge to edge",
    "pattern_id": "ammann_beenker",
    "tile_edge_cm": 20.0,
    "pattern_rotation_deg": 0.0,
    "pattern_offset_cm": [0.0,0.0]
  },
  "tile_types": [
    {
      "id": "square",
      "name": "Square",
      "material": "Oak",
      "wood_species": "oak",
      "color_hex": "#D6AB70",
      "shape": "square",
      "sides_cm": [20.0,20.0,20.0,20.0],
      "corner_angles_deg": [90.0,90.0,90.0,90.0],
      "outline_cm": [[0.0,0.0],[20.0,0.0],[20.0,20.0],[0.0,20.0]],
      "outline_note": "One tile's corners going round, as cut: sides_cm[i] runs from corner i to the next, corner_angles_deg[i] is the angle inside corner i.",
      "area_cm2": 400.0,
      "whole_tiles": 73,
      "tiles_to_cut": 40,
      "tiles_to_buy": 113,
      "small_cuts": 14,
      "floor_area_covered_m2": 3.547,
      "tile_area_bought_m2": 4.52,
      "offcut_waste_m2": 0.973
    },
    {
      "id": "rhombus",
      "name": "Rhombus (45°)",
      "material": "Walnut",
      "wood_species": "walnut",
      "color_hex": "#61402B",
      "shape": "rhombus",
      "sides_cm": [20.0,20.0,20.0,20.0],
      "corner_angles_deg": [45.0,135.0,45.0,135.0],
      "outline_cm": [[0.0,0.0],[20.0,0.0],[34.14,14.14],[14.14,14.14]],
      "outline_note": "One tile's corners going round, as cut: sides_cm[i] runs from corner i to the next, corner_angles_deg[i] is the angle inside corner i.",
      "area_cm2": 282.8,
      "whole_tiles": 116,
      "tiles_to_cut": 39,
      "tiles_to_buy": 155,
      "small_cuts": 38,
      "floor_area_covered_m2": 3.383,
      "tile_area_bought_m2": 4.384,
      "offcut_waste_m2": 1.001
    }
  ],
  "totals": {
    "whole_tiles": 189,
    "tiles_to_cut": 79,
    "tiles_to_buy": 268,
    "small_cuts": 52,
    "floor_area_covered_m2": 6.93,
    "tile_area_bought_m2": 8.904,
    "offcut_waste_m2": 1.974,
    "offcut_waste_share": 0.222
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
    "Across a large floor there are about 0.707 squares to each rhombus (1 : √2), the two covering equal areas; one room deviates a little from it."
  ],
  "cut_pieces": [
    {"tile_type":"rhombus","kept_area_cm2":0.0,"kept_share":0.0,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[0.1,56.7],[0.0,56.7],[0.0,56.6]]]},
    {"tile_type":"rhombus","kept_area_cm2":0.0,"kept_share":0.0,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[0.1,105.0],[0.0,105.0],[0.0,104.9]]]},
    {"tile_type":"rhombus","kept_area_cm2":0.0,"kept_share":0.0,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[0.1,173.3],[0.0,173.3],[0.0,173.1]]]},
    {"tile_type":"rhombus","kept_area_cm2":51.5,"kept_share":0.182,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[105.1,210.0],[85.1,210.0],[82.6,207.4],[102.6,207.4]]]},
    {"tile_type":"rhombus","kept_area_cm2":168.6,"kept_share":0.596,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[165.0,8.4],[145.0,8.4],[136.6,0.0],[156.6,0.0]]]},
    {"tile_type":"rhombus","kept_area_cm2":51.5,"kept_share":0.182,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[153.4,210.0],[133.4,210.0],[130.9,207.4],[150.9,207.4]]]},
    {"tile_type":"rhombus","kept_area_cm2":51.5,"kept_share":0.182,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[221.7,210.0],[201.7,210.0],[199.1,207.4],[219.1,207.4]]]},
    {"tile_type":"rhombus","kept_area_cm2":51.5,"kept_share":0.182,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[270.0,210.0],[250.0,210.0],[247.4,207.4],[267.4,207.4]]]},
    {"tile_type":"rhombus","kept_area_cm2":0.0,"kept_share":0.0,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,8.6],[329.9,8.4],[330.0,8.4]]]},
    {"tile_type":"rhombus","kept_area_cm2":0.0,"kept_share":0.0,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,76.9],[329.9,76.7],[330.0,76.7]]]},
    {"tile_type":"rhombus","kept_area_cm2":0.0,"kept_share":0.0,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,125.1],[329.9,125.0],[330.0,125.0]]]},
    {"tile_type":"rhombus","kept_area_cm2":0.0,"kept_share":0.0,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,193.4],[329.9,193.3],[330.0,193.3]]]},
    {"tile_type":"square","kept_area_cm2":1.2,"kept_share":0.003,"small_cut":true,"walls":["top","left"],"kept_shape_cm":[[[0.1,8.4],[0.0,8.4],[0.0,0.0],[0.1,0.0]]]},
    {"tile_type":"square","kept_area_cm2":2.9,"kept_share":0.007,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[0.1,125.0],[0.0,125.0],[0.0,105.0],[0.1,105.0]]]},
    {"tile_type":"square","kept_area_cm2":168.6,"kept_share":0.422,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[20.1,8.4],[0.1,8.4],[0.1,0.0],[20.1,0.0]]]},
    {"tile_type":"square","kept_area_cm2":168.6,"kept_share":0.422,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[68.4,8.4],[48.4,8.4],[48.4,0.0],[68.4,0.0]]]},
    {"tile_type":"square","kept_area_cm2":168.6,"kept_share":0.422,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[116.7,8.4],[96.7,8.4],[96.7,0.0],[116.7,0.0]]]},
    {"tile_type":"square","kept_area_cm2":168.6,"kept_share":0.422,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[185.0,8.4],[165.0,8.4],[165.0,0.0],[185.0,0.0]]]},
    {"tile_type":"square","kept_area_cm2":168.6,"kept_share":0.422,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[233.3,8.4],[213.3,8.4],[213.3,0.0],[233.3,0.0]]]},
    {"tile_type":"square","kept_area_cm2":168.6,"kept_share":0.422,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[281.6,8.4],[261.6,8.4],[261.6,0.0],[281.6,0.0]]]},
    {"tile_type":"square","kept_area_cm2":168.6,"kept_share":0.422,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[301.6,8.4],[281.6,8.4],[281.6,0.0],[301.6,0.0]]]},
    {"tile_type":"square","kept_area_cm2":1.2,"kept_share":0.003,"small_cut":true,"walls":["top","right"],"kept_shape_cm":[[[330.0,8.4],[329.9,8.4],[329.9,0.0],[330.0,0.0]]]},
    {"tile_type":"square","kept_area_cm2":2.9,"kept_share":0.007,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,56.7],[329.9,56.7],[329.9,36.7],[330.0,36.7]]]},
    {"tile_type":"square","kept_area_cm2":2.9,"kept_share":0.007,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,76.7],[329.9,76.7],[329.9,56.7],[330.0,56.7]]]},
    {"tile_type":"square","kept_area_cm2":2.9,"kept_share":0.007,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,125.0],[329.9,125.0],[329.9,105.0],[330.0,105.0]]]},
    {"tile_type":"square","kept_area_cm2":2.9,"kept_share":0.007,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,173.3],[329.9,173.3],[329.9,153.3],[330.0,153.3]]]},
    {"tile_type":"square","kept_area_cm2":2.9,"kept_share":0.007,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,193.3],[329.9,193.3],[329.9,173.3],[330.0,173.3]]]},
    {"tile_type":"rhombus","kept_area_cm2":0.0,"kept_share":0.0,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[0.0,8.6],[0.0,8.4],[0.1,8.4]]]},
    {"tile_type":"rhombus","kept_area_cm2":0.0,"kept_share":0.0,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[0.0,56.9],[0.0,56.7],[0.1,56.7]]]},
    {"tile_type":"rhombus","kept_area_cm2":0.0,"kept_share":0.0,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[0.0,125.1],[0.0,125.0],[0.1,125.0]]]},
    {"tile_type":"rhombus","kept_area_cm2":0.0,"kept_share":0.0,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[0.0,173.4],[0.0,173.3],[0.1,173.3]]]},
    {"tile_type":"rhombus","kept_area_cm2":51.5,"kept_share":0.182,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[31.7,210.0],[11.7,210.0],[14.3,207.4],[34.3,207.4]]]},
    {"tile_type":"rhombus","kept_area_cm2":51.5,"kept_share":0.182,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[80.0,210.0],[60.0,210.0],[62.6,207.4],[82.6,207.4]]]},
    {"tile_type":"rhombus","kept_area_cm2":51.5,"kept_share":0.182,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[196.6,210.0],[176.6,210.0],[179.1,207.4],[199.1,207.4]]]},
    {"tile_type":"rhombus","kept_area_cm2":51.5,"kept_share":0.182,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[313.1,210.0],[293.1,210.0],[295.7,207.4],[315.7,207.4]]]},
    {"tile_type":"rhombus","kept_area_cm2":0.0,"kept_share":0.0,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,36.7],[329.9,36.7],[330.0,36.6]]]},
    {"tile_type":"rhombus","kept_area_cm2":0.0,"kept_share":0.0,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,105.0],[329.9,105.0],[330.0,104.9]]]},
    {"tile_type":"rhombus","kept_area_cm2":0.0,"kept_share":0.0,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,153.3],[329.9,153.3],[330.0,153.1]]]},
    {"tile_type":"rhombus","kept_area_cm2":35.5,"kept_share":0.126,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[48.4,8.4],[40.0,0.0],[48.4,0.0]]]},
    {"tile_type":"rhombus","kept_area_cm2":2.9,"kept_share":0.01,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[0.1,36.7],[0.1,56.7],[0.0,56.6],[0.0,36.6]]]},
    {"tile_type":"rhombus","kept_area_cm2":35.5,"kept_share":0.126,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[96.7,8.4],[88.3,0.0],[96.7,0.0]]]},
    {"tile_type":"rhombus","kept_area_cm2":35.5,"kept_share":0.126,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[165.0,8.4],[156.6,0.0],[165.0,0.0]]]},
    {"tile_type":"rhombus","kept_area_cm2":2.9,"kept_share":0.01,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[0.1,153.3],[0.1,173.3],[0.0,173.1],[0.0,153.1]]]},
    {"tile_type":"rhombus","kept_area_cm2":35.5,"kept_share":0.126,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[213.3,8.4],[204.9,0.0],[213.3,0.0]]]},
    {"tile_type":"rhombus","kept_area_cm2":35.5,"kept_share":0.126,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[261.6,8.4],[253.1,0.0],[261.6,0.0]]]},
    {"tile_type":"rhombus","kept_area_cm2":35.5,"kept_share":0.126,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[329.9,8.4],[321.4,0.0],[329.9,0.0]]]},
    {"tile_type":"square","kept_area_cm2":367.4,"kept_share":0.918,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[48.4,8.4],[34.3,22.6],[20.1,8.4],[28.6,0.0],[40.0,0.0]]]},
    {"tile_type":"square","kept_area_cm2":204.1,"kept_share":0.51,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[14.3,22.6],[0.1,36.7],[0.0,36.6],[0.0,8.6],[0.1,8.4]]]},
    {"tile_type":"square","kept_area_cm2":367.4,"kept_share":0.918,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[96.7,8.4],[82.6,22.6],[68.4,8.4],[76.9,0.0],[88.3,0.0]]]},
    {"tile_type":"square","kept_area_cm2":204.1,"kept_share":0.51,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[14.3,90.9],[0.1,105.0],[0.0,104.9],[0.0,76.9],[0.1,76.7]]]},
    {"tile_type":"square","kept_area_cm2":367.4,"kept_share":0.918,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[145.0,8.4],[130.9,22.6],[116.7,8.4],[125.1,0.0],[136.6,0.0]]]},
    {"tile_type":"square","kept_area_cm2":204.1,"kept_share":0.51,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[14.3,139.1],[0.1,153.3],[0.0,153.1],[0.0,125.1],[0.1,125.0]]]},
    {"tile_type":"square","kept_area_cm2":367.4,"kept_share":0.918,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[213.3,8.4],[199.1,22.6],[185.0,8.4],[193.4,0.0],[204.9,0.0]]]},
    {"tile_type":"square","kept_area_cm2":135.5,"kept_share":0.339,"small_cut":false,"walls":["bottom","left"],"kept_shape_cm":[[[14.3,207.4],[11.7,210.0],[0.0,210.0],[0.0,193.4],[0.1,193.3]]]},
    {"tile_type":"square","kept_area_cm2":367.4,"kept_share":0.918,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[261.6,8.4],[247.4,22.6],[233.3,8.4],[241.7,0.0],[253.1,0.0]]]},
    {"tile_type":"square","kept_area_cm2":266.2,"kept_share":0.665,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[62.6,207.4],[60.0,210.0],[36.9,210.0],[34.3,207.4],[48.4,193.3]]]},
    {"tile_type":"square","kept_area_cm2":6.6,"kept_share":0.017,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[36.9,210.0],[31.7,210.0],[34.3,207.4]]]},
    {"tile_type":"square","kept_area_cm2":367.4,"kept_share":0.918,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[329.9,8.4],[315.7,22.6],[301.6,8.4],[310.0,0.0],[321.4,0.0]]]},
    {"tile_type":"square","kept_area_cm2":266.2,"kept_share":0.665,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[130.9,207.4],[128.3,210.0],[105.1,210.0],[102.6,207.4],[116.7,193.3]]]},
    {"tile_type":"square","kept_area_cm2":6.6,"kept_share":0.017,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[85.1,210.0],[80.0,210.0],[82.6,207.4]]]},
    {"tile_type":"square","kept_area_cm2":204.1,"kept_share":0.51,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,8.6],[330.0,36.6],[329.9,36.7],[315.7,22.6],[329.9,8.4]]]},
    {"tile_type":"square","kept_area_cm2":266.2,"kept_share":0.665,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[179.1,207.4],[176.6,210.0],[153.4,210.0],[150.9,207.4],[165.0,193.3]]]},
    {"tile_type":"square","kept_area_cm2":6.6,"kept_share":0.017,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[133.4,210.0],[128.3,210.0],[130.9,207.4]]]},
    {"tile_type":"square","kept_area_cm2":204.1,"kept_share":0.51,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,76.9],[330.0,104.9],[329.9,105.0],[315.7,90.9],[329.9,76.7]]]},
    {"tile_type":"square","kept_area_cm2":266.2,"kept_share":0.665,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[247.4,207.4],[244.9,210.0],[221.7,210.0],[219.1,207.4],[233.3,193.3]]]},
    {"tile_type":"square","kept_area_cm2":6.6,"kept_share":0.017,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[201.7,210.0],[196.6,210.0],[199.1,207.4]]]},
    {"tile_type":"square","kept_area_cm2":204.1,"kept_share":0.51,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,125.1],[330.0,153.1],[329.9,153.3],[315.7,139.1],[329.9,125.0]]]},
    {"tile_type":"square","kept_area_cm2":266.2,"kept_share":0.665,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[295.7,207.4],[293.1,210.0],[270.0,210.0],[267.4,207.4],[281.6,193.3]]]},
    {"tile_type":"square","kept_area_cm2":6.6,"kept_share":0.017,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[250.0,210.0],[244.9,210.0],[247.4,207.4]]]},
    {"tile_type":"square","kept_area_cm2":135.5,"kept_share":0.339,"small_cut":false,"walls":["right","bottom"],"kept_shape_cm":[[[330.0,193.4],[330.0,210.0],[318.3,210.0],[315.7,207.4],[329.9,193.3]]]},
    {"tile_type":"square","kept_area_cm2":6.6,"kept_share":0.017,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[318.3,210.0],[313.1,210.0],[315.7,207.4]]]},
    {"tile_type":"rhombus","kept_area_cm2":35.5,"kept_share":0.126,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[301.6,8.4],[301.6,0.0],[310.0,0.0]]]},
    {"tile_type":"rhombus","kept_area_cm2":35.5,"kept_share":0.126,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[233.3,8.4],[233.3,0.0],[241.7,0.0]]]},
    {"tile_type":"rhombus","kept_area_cm2":35.5,"kept_share":0.126,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[185.0,8.4],[185.0,0.0],[193.4,0.0]]]},
    {"tile_type":"rhombus","kept_area_cm2":35.5,"kept_share":0.126,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[116.7,8.4],[116.7,0.0],[125.1,0.0]]]},
    {"tile_type":"rhombus","kept_area_cm2":35.5,"kept_share":0.126,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[68.4,8.4],[68.4,0.0],[76.9,0.0]]]},
    {"tile_type":"rhombus","kept_area_cm2":35.5,"kept_share":0.126,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[20.1,8.4],[20.1,0.0],[28.6,0.0]]]},
    {"tile_type":"rhombus","kept_area_cm2":2.9,"kept_share":0.01,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[0.1,76.7],[0.0,76.9],[0.0,56.9],[0.1,56.7]]]},
    {"tile_type":"rhombus","kept_area_cm2":2.9,"kept_share":0.01,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[0.1,193.3],[0.0,193.4],[0.0,173.4],[0.1,173.3]]]}
  ]
}
```
