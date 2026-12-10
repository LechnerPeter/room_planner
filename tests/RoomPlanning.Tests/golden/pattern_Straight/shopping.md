# Golden: floor plan and shopping data - Straight planks

Exported from the Room Planner (Squidy Defence) on 2025-01-15 10:30. Lengths in cm, areas in m² unless marked cm², angles in degrees.

## Room

- 330 × 210 cm, floor area 6.93 m².
- The floor stops 0.8 cm short of the walls - an expansion gap, under the skirting - so 6.84 m² of it is laid.
- Laid straight: 10 × 60 cm planks end to end in rows, each row's joints on from the last's by anything from a quarter to three quarters of a plank, at random.

## Tile types

| Tile | Material | Color | Shape | Sides, going round | Corner angles, going round | Area each |
|---|---|---|---|---|---|---|
| Plank | Oak | #D6AB70 | rectangle | 60, 10, 60, 10 cm | 90°, 90°, 90°, 90° | 600.0 cm² |

Each tile type's exact outline is `outline_cm` in its `tile_types` entry in the data below.

## Quantities

| Tile | Whole tiles | Tiles to cut | Tiles to buy | Floor covered | Tile area bought | Off-cut waste | Small cuts |
|---|---|---|---|---|---|---|---|
| Plank (Oak) | 91 | 53 | **144** | 6.84 m² | 8.64 m² | 1.80 m² | 11 |

## Skirting

- 10.80 m of skirting: 10.80 m of wall, no doorways entered.
- **5** boards of 240 cm, with 10% added for the cuts.
- 4 inside corners and 0 outside corners (jutting into the room), each a mitre cut or a corner piece.

## Assumptions

- Every tile that has to be cut is counted as one whole tile to buy; off-cuts are not reused anywhere else.
- No spare tiles and no allowance for breakage or cutting mistakes are included.
- The floor stops 0.8 cm short of every wall - an expansion gap, hidden under the skirting - and tiles are cut along that line; no joint width between tiles is modeled.
- A small cut keeps less than 20% of its tile - fiddly to cut and easy to break.
- All the planks are the same, laid end to end in rows, each row's joints on from the last's by anything from a quarter to three quarters of a plank, at random.
- In a straight lay the off-cut from the end of one row usually starts another, so fewer planks are needed than counted here: flooring for a straight lay is usually reckoned as the floor area plus 5-10% for cutting.

## Cut pieces

53 tiles have to be cut to fit along the walls. Each is listed in `cut_pieces` in the data below: its tile type, how much of it stays on the floor, which walls it is cut along, and the shape that stays - corners in cm from the room's top-left corner as drawn, x along the 330 cm width and y along the 210 cm depth.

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
    "width_cm": 330.0,
    "depth_cm": 210.0,
    "floor_area_m2": 6.93,
    "perimeter_cm": 1080.0,
    "expansion_gap_cm": 0.8,
    "laid_floor_area_m2": 6.844,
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
    "pattern": "a straight lay: planks end to end in rows along the pattern's x axis, each row's joints staggered from the last's",
    "pattern_id": "straight",
    "plank_width_cm": 10.0,
    "plank_length_cm": 60.0,
    "joint_stagger": "wild",
    "joint_stagger_note": "Rows run along the pattern's x axis, each row's joints on from the last's by anything from a quarter to three quarters of a plank, at random.",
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
      "width_cm": 10.0,
      "length_cm": 60.0,
      "sides_cm": [60.0,10.0,60.0,10.0],
      "corner_angles_deg": [90.0,90.0,90.0,90.0],
      "outline_cm": [[0.0,0.0],[60.0,0.0],[60.0,10.0],[0.0,10.0]],
      "outline_note": "One tile's corners going round, as cut: sides_cm[i] runs from corner i to the next, corner_angles_deg[i] is the angle inside corner i.",
      "area_cm2": 600.0,
      "whole_tiles": 91,
      "tiles_to_cut": 53,
      "tiles_to_buy": 144,
      "small_cuts": 11,
      "floor_area_covered_m2": 6.844,
      "tile_area_bought_m2": 8.64,
      "offcut_waste_m2": 1.796
    }
  ],
  "totals": {
    "whole_tiles": 91,
    "tiles_to_cut": 53,
    "tiles_to_buy": 144,
    "small_cuts": 11,
    "floor_area_covered_m2": 6.844,
    "tile_area_bought_m2": 8.64,
    "offcut_waste_m2": 1.796,
    "offcut_waste_share": 0.208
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
    "The floor stops 0.8 cm short of every wall - an expansion gap, hidden under the skirting - and tiles are cut along that line; no joint width between tiles is modeled.",
    "A small cut keeps less than 20% of its tile - fiddly to cut and easy to break.",
    "All the planks are the same, laid end to end in rows, each row's joints on from the last's by anything from a quarter to three quarters of a plank, at random.",
    "In a straight lay the off-cut from the end of one row usually starts another, so fewer planks are needed than counted here: flooring for a straight lay is usually reckoned as the floor area plus 5-10% for cutting."
  ],
  "cut_pieces": [
    {"tile_type":"plank","kept_area_cm2":216.4,"kept_share":0.361,"small_cut":false,"walls":["top","left"],"kept_shape_cm":[[[52.3,5.0],[0.8,5.0],[0.8,0.8],[52.3,0.8]]]},
    {"tile_type":"plank","kept_area_cm2":252.0,"kept_share":0.42,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[112.3,5.0],[52.3,5.0],[52.3,0.8],[112.3,0.8]]]},
    {"tile_type":"plank","kept_area_cm2":252.0,"kept_share":0.42,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[172.3,5.0],[112.3,5.0],[112.3,0.8],[172.3,0.8]]]},
    {"tile_type":"plank","kept_area_cm2":252.0,"kept_share":0.42,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[232.3,5.0],[172.3,5.0],[172.3,0.8],[232.3,0.8]]]},
    {"tile_type":"plank","kept_area_cm2":252.0,"kept_share":0.42,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[292.3,5.0],[232.3,5.0],[232.3,0.8],[292.3,0.8]]]},
    {"tile_type":"plank","kept_area_cm2":154.9,"kept_share":0.258,"small_cut":false,"walls":["top","right"],"kept_shape_cm":[[[329.2,5.0],[292.3,5.0],[292.3,0.8],[329.2,0.8]]]},
    {"tile_type":"plank","kept_area_cm2":301.7,"kept_share":0.503,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[31.0,15.0],[0.8,15.0],[0.8,5.0],[31.0,5.0]]]},
    {"tile_type":"plank","kept_area_cm2":582.3,"kept_share":0.97,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[329.2,15.0],[271.0,15.0],[271.0,5.0],[329.2,5.0]]]},
    {"tile_type":"plank","kept_area_cm2":118.1,"kept_share":0.197,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[12.6,25.0],[0.8,25.0],[0.8,15.0],[12.6,15.0]]]},
    {"tile_type":"plank","kept_area_cm2":165.9,"kept_share":0.276,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[329.2,25.0],[312.6,25.0],[312.6,15.0],[329.2,15.0]]]},
    {"tile_type":"plank","kept_area_cm2":425.2,"kept_share":0.709,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[43.3,35.0],[0.8,35.0],[0.8,25.0],[43.3,25.0]]]},
    {"tile_type":"plank","kept_area_cm2":458.8,"kept_share":0.765,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[329.2,35.0],[283.3,35.0],[283.3,25.0],[329.2,25.0]]]},
    {"tile_type":"plank","kept_area_cm2":209.7,"kept_share":0.349,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[21.8,45.0],[0.8,45.0],[0.8,35.0],[21.8,35.0]]]},
    {"tile_type":"plank","kept_area_cm2":74.3,"kept_share":0.124,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[329.2,45.0],[321.8,45.0],[321.8,35.0],[329.2,35.0]]]},
    {"tile_type":"plank","kept_area_cm2":31.6,"kept_share":0.053,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[4.0,55.0],[0.8,55.0],[0.8,45.0],[4.0,45.0]]]},
    {"tile_type":"plank","kept_area_cm2":252.4,"kept_share":0.421,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[329.2,55.0],[304.0,55.0],[304.0,45.0],[329.2,45.0]]]},
    {"tile_type":"plank","kept_area_cm2":305.1,"kept_share":0.508,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[31.3,65.0],[0.8,65.0],[0.8,55.0],[31.3,55.0]]]},
    {"tile_type":"plank","kept_area_cm2":578.9,"kept_share":0.965,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[329.2,65.0],[271.3,65.0],[271.3,55.0],[329.2,55.0]]]},
    {"tile_type":"plank","kept_area_cm2":147.7,"kept_share":0.246,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[15.6,75.0],[0.8,75.0],[0.8,65.0],[15.6,65.0]]]},
    {"tile_type":"plank","kept_area_cm2":136.3,"kept_share":0.227,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[329.2,75.0],[315.6,75.0],[315.6,65.0],[329.2,65.0]]]},
    {"tile_type":"plank","kept_area_cm2":435.0,"kept_share":0.725,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[44.3,85.0],[0.8,85.0],[0.8,75.0],[44.3,75.0]]]},
    {"tile_type":"plank","kept_area_cm2":449.0,"kept_share":0.748,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[329.2,85.0],[284.3,85.0],[284.3,75.0],[329.2,75.0]]]},
    {"tile_type":"plank","kept_area_cm2":599.0,"kept_share":0.998,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[60.7,95.0],[0.8,95.0],[0.8,85.0],[60.7,85.0]]]},
    {"tile_type":"plank","kept_area_cm2":285.0,"kept_share":0.475,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[329.2,95.0],[300.7,95.0],[300.7,85.0],[329.2,85.0]]]},
    {"tile_type":"plank","kept_area_cm2":272.8,"kept_share":0.455,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[28.1,105.0],[0.8,105.0],[0.8,95.0],[28.1,95.0]]]},
    {"tile_type":"plank","kept_area_cm2":11.2,"kept_share":0.019,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[329.2,105.0],[328.1,105.0],[328.1,95.0],[329.2,95.0]]]},
    {"tile_type":"plank","kept_area_cm2":442.0,"kept_share":0.737,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[45.0,115.0],[0.8,115.0],[0.8,105.0],[45.0,105.0]]]},
    {"tile_type":"plank","kept_area_cm2":442.0,"kept_share":0.737,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[329.2,115.0],[285.0,115.0],[285.0,105.0],[329.2,105.0]]]},
    {"tile_type":"plank","kept_area_cm2":100.7,"kept_share":0.168,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[10.9,125.0],[0.8,125.0],[0.8,115.0],[10.9,115.0]]]},
    {"tile_type":"plank","kept_area_cm2":183.3,"kept_share":0.305,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[329.2,125.0],[310.9,125.0],[310.9,115.0],[329.2,115.0]]]},
    {"tile_type":"plank","kept_area_cm2":270.5,"kept_share":0.451,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[27.9,135.0],[0.8,135.0],[0.8,125.0],[27.9,125.0]]]},
    {"tile_type":"plank","kept_area_cm2":13.5,"kept_share":0.022,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[329.2,135.0],[327.9,135.0],[327.9,125.0],[329.2,125.0]]]},
    {"tile_type":"plank","kept_area_cm2":8.3,"kept_share":0.014,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[1.6,145.0],[0.8,145.0],[0.8,135.0],[1.6,135.0]]]},
    {"tile_type":"plank","kept_area_cm2":275.7,"kept_share":0.459,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[329.2,145.0],[301.6,145.0],[301.6,135.0],[329.2,135.0]]]},
    {"tile_type":"plank","kept_area_cm2":407.7,"kept_share":0.679,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[41.6,155.0],[0.8,155.0],[0.8,145.0],[41.6,145.0]]]},
    {"tile_type":"plank","kept_area_cm2":476.3,"kept_share":0.794,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[329.2,155.0],[281.6,155.0],[281.6,145.0],[329.2,145.0]]]},
    {"tile_type":"plank","kept_area_cm2":144.0,"kept_share":0.24,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[15.2,165.0],[0.8,165.0],[0.8,155.0],[15.2,155.0]]]},
    {"tile_type":"plank","kept_area_cm2":140.0,"kept_share":0.233,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[329.2,165.0],[315.2,165.0],[315.2,155.0],[329.2,155.0]]]},
    {"tile_type":"plank","kept_area_cm2":538.5,"kept_share":0.898,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[54.7,175.0],[0.8,175.0],[0.8,165.0],[54.7,165.0]]]},
    {"tile_type":"plank","kept_area_cm2":345.5,"kept_share":0.576,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[329.2,175.0],[294.7,175.0],[294.7,165.0],[329.2,165.0]]]},
    {"tile_type":"plank","kept_area_cm2":273.0,"kept_share":0.455,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[28.1,185.0],[0.8,185.0],[0.8,175.0],[28.1,175.0]]]},
    {"tile_type":"plank","kept_area_cm2":11.0,"kept_share":0.018,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[329.2,185.0],[328.1,185.0],[328.1,175.0],[329.2,175.0]]]},
    {"tile_type":"plank","kept_area_cm2":71.3,"kept_share":0.119,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[7.9,195.0],[0.8,195.0],[0.8,185.0],[7.9,185.0]]]},
    {"tile_type":"plank","kept_area_cm2":212.7,"kept_share":0.354,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[329.2,195.0],[307.9,195.0],[307.9,185.0],[329.2,185.0]]]},
    {"tile_type":"plank","kept_area_cm2":408.5,"kept_share":0.681,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[41.6,205.0],[0.8,205.0],[0.8,195.0],[41.6,195.0]]]},
    {"tile_type":"plank","kept_area_cm2":475.5,"kept_share":0.793,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[329.2,205.0],[281.6,205.0],[281.6,195.0],[329.2,195.0]]]},
    {"tile_type":"plank","kept_area_cm2":73.1,"kept_share":0.122,"small_cut":true,"walls":["bottom","left"],"kept_shape_cm":[[[18.2,209.2],[0.8,209.2],[0.8,205.0],[18.2,205.0]]]},
    {"tile_type":"plank","kept_area_cm2":252.0,"kept_share":0.42,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[78.2,209.2],[18.2,209.2],[18.2,205.0],[78.2,205.0]]]},
    {"tile_type":"plank","kept_area_cm2":252.0,"kept_share":0.42,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[138.2,209.2],[78.2,209.2],[78.2,205.0],[138.2,205.0]]]},
    {"tile_type":"plank","kept_area_cm2":252.0,"kept_share":0.42,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[198.2,209.2],[138.2,209.2],[138.2,205.0],[198.2,205.0]]]},
    {"tile_type":"plank","kept_area_cm2":252.0,"kept_share":0.42,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[258.2,209.2],[198.2,209.2],[198.2,205.0],[258.2,205.0]]]},
    {"tile_type":"plank","kept_area_cm2":252.0,"kept_share":0.42,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[318.2,209.2],[258.2,209.2],[258.2,205.0],[318.2,205.0]]]},
    {"tile_type":"plank","kept_area_cm2":46.2,"kept_share":0.077,"small_cut":true,"walls":["right","bottom"],"kept_shape_cm":[[[329.2,209.2],[318.2,209.2],[318.2,205.0],[329.2,205.0]]]}
  ]
}
```
