# Golden: floor plan and shopping data - Herringbone

Exported from the Room Planner (Squidy Defence) on 2025-01-15 10:30. Lengths in cm, areas in m² unless marked cm², angles in degrees.

## Room

- 330 × 210 cm, floor area 6.93 m².
- The floor stops 1.5 cm short of the walls - an expansion gap, under the skirting - so 6.77 m² of it is laid.
- Laid in herringbone: 7 × 42 cm planks, A and B, each at right angles to the ones it meets end on, 2 side by side (double herringbone).

## Tile types

| Tile | Material | Color | Shape | Sides, going round | Corner angles, going round | Area each |
|---|---|---|---|---|---|---|
| Plank A | Oak | #D6AB70 | rectangle | 42, 7, 42, 7 cm | 90°, 90°, 90°, 90° | 294.0 cm² |
| Plank B | Walnut | #61402B | rectangle | 42, 7, 42, 7 cm | 90°, 90°, 90°, 90° | 294.0 cm² |

Each tile type's exact outline is `outline_cm` in its `tile_types` entry in the data below.

## Quantities

| Tile | Whole tiles | Tiles to cut | Tiles to buy | Floor covered | Tile area bought | Off-cut waste | Small cuts |
|---|---|---|---|---|---|---|---|
| Plank A (Oak) | 86 | 60 | **146** | 3.34 m² | 4.29 m² | 0.95 m² | 16 |
| Plank B (Walnut) | 84 | 63 | **147** | 3.43 m² | 4.32 m² | 0.89 m² | 16 |
| All | 170 | 123 | **293** | 6.77 m² | 8.61 m² | 1.85 m² | 32 |

## Skirting

- 10.80 m of skirting: 10.80 m of wall, no doorways entered.
- **5** boards of 240 cm, with 10% added for the cuts.
- 4 inside corners and 0 outside corners (jutting into the room), each a mitre cut or a corner piece.

## Assumptions

- Every tile that has to be cut is counted as one whole tile to buy; off-cuts are not reused anywhere else.
- No spare tiles and no allowance for breakage or cutting mistakes are included.
- The floor stops 1.5 cm short of every wall - an expansion gap, hidden under the skirting - and tiles are cut along that line; no joint width between tiles is modeled.
- A small cut keeps less than 20% of its tile - fiddly to cut and easy to break.
- A and B planks are the same size, laid at right angles to each other. In tongue-and-groove herringbone parquet they are the left- and right-handed planks sold as A and B; plain planks or tiles serve as both. There are as many of each, give or take a few along the walls. They are laid 2 side by side (double herringbone).

## Cut pieces

123 tiles have to be cut to fit along the walls. Each is listed in `cut_pieces` in the data below: its tile type, how much of it stays on the floor, which walls it is cut along, and the shape that stays - corners in cm from the room's top-left corner as drawn, x along the 330 cm width and y along the 210 cm depth.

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
    "expansion_gap_cm": 1.5,
    "laid_floor_area_m2": 6.769,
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
    "plank_width_cm": 7.0,
    "plank_length_cm": 42.0,
    "planks_side_by_side": 2,
    "pattern_rotation_deg": 8.0,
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
      "width_cm": 7.0,
      "length_cm": 42.0,
      "sides_cm": [42.0,7.0,42.0,7.0],
      "corner_angles_deg": [90.0,90.0,90.0,90.0],
      "outline_cm": [[0.0,0.0],[42.0,0.0],[42.0,7.0],[0.0,7.0]],
      "outline_note": "One tile's corners going round, as cut: sides_cm[i] runs from corner i to the next, corner_angles_deg[i] is the angle inside corner i.",
      "area_cm2": 294.0,
      "whole_tiles": 86,
      "tiles_to_cut": 60,
      "tiles_to_buy": 146,
      "small_cuts": 16,
      "floor_area_covered_m2": 3.339,
      "tile_area_bought_m2": 4.292,
      "offcut_waste_m2": 0.954
    },
    {
      "id": "plank_b",
      "name": "Plank B",
      "material": "Walnut",
      "wood_species": "walnut",
      "color_hex": "#61402B",
      "shape": "rectangle",
      "width_cm": 7.0,
      "length_cm": 42.0,
      "sides_cm": [42.0,7.0,42.0,7.0],
      "corner_angles_deg": [90.0,90.0,90.0,90.0],
      "outline_cm": [[0.0,0.0],[42.0,0.0],[42.0,7.0],[0.0,7.0]],
      "outline_note": "One tile's corners going round, as cut: sides_cm[i] runs from corner i to the next, corner_angles_deg[i] is the angle inside corner i.",
      "area_cm2": 294.0,
      "whole_tiles": 84,
      "tiles_to_cut": 63,
      "tiles_to_buy": 147,
      "small_cuts": 16,
      "floor_area_covered_m2": 3.43,
      "tile_area_bought_m2": 4.322,
      "offcut_waste_m2": 0.891
    }
  ],
  "totals": {
    "whole_tiles": 170,
    "tiles_to_cut": 123,
    "tiles_to_buy": 293,
    "small_cuts": 32,
    "floor_area_covered_m2": 6.769,
    "tile_area_bought_m2": 8.614,
    "offcut_waste_m2": 1.845,
    "offcut_waste_share": 0.214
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
    "The floor stops 1.5 cm short of every wall - an expansion gap, hidden under the skirting - and tiles are cut along that line; no joint width between tiles is modeled.",
    "A small cut keeps less than 20% of its tile - fiddly to cut and easy to break.",
    "A and B planks are the same size, laid at right angles to each other. In tongue-and-groove herringbone parquet they are the left- and right-handed planks sold as A and B; plain planks or tiles serve as both. There are as many of each, give or take a few along the walls. They are laid 2 side by side (double herringbone)."
  ],
  "cut_pieces": [
    {"tile_type":"plank_b","kept_area_cm2":1.0,"kept_share":0.003,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[2.5,52.2],[1.5,52.9],[1.5,50.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":38.1,"kept_share":0.13,"small_cut":true,"walls":["top","left"],"kept_shape_cm":[[[1.5,9.1],[1.5,1.5],[11.6,1.5]]]},
    {"tile_type":"plank_b","kept_area_cm2":9.6,"kept_share":0.033,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[19.2,4.5],[16.9,1.5],[23.2,1.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":129.6,"kept_share":0.441,"small_cut":false,"walls":["top","left"],"kept_shape_cm":[[[19.2,4.5],[1.5,17.8],[1.5,9.1],[11.6,1.5],[16.9,1.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":27.0,"kept_share":0.092,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[6.7,57.8],[1.5,61.7],[1.5,52.9],[2.5,52.2]]]},
    {"tile_type":"plank_b","kept_area_cm2":141.9,"kept_share":0.483,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[16.5,59.1],[10.9,63.3],[1.5,50.9],[1.5,39.2]]]},
    {"tile_type":"plank_a","kept_area_cm2":64.0,"kept_share":0.218,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[10.9,63.3],[1.5,70.4],[1.5,61.7],[6.7,57.8]]]},
    {"tile_type":"plank_b","kept_area_cm2":206.9,"kept_share":0.704,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[22.1,54.9],[16.5,59.1],[1.5,39.2],[1.5,27.6]]]},
    {"tile_type":"plank_b","kept_area_cm2":45.8,"kept_share":0.156,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[8.2,118.0],[2.6,122.2],[1.5,120.7],[1.5,109.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":1.3,"kept_share":0.005,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[2.6,122.2],[1.5,123.0],[1.5,120.7]]]},
    {"tile_type":"plank_b","kept_area_cm2":110.8,"kept_share":0.377,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[13.8,113.7],[8.2,118.0],[1.5,109.0],[1.5,97.4]]]},
    {"tile_type":"plank_b","kept_area_cm2":17.1,"kept_share":0.058,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[5.6,172.6],[1.5,175.6],[1.5,167.2]]]},
    {"tile_type":"plank_a","kept_area_cm2":241.1,"kept_share":0.82,"small_cut":false,"walls":["top","left"],"kept_shape_cm":[[[34.6,1.7],[1.5,26.6],[1.5,17.8],[23.2,1.5],[34.4,1.5]]]},
    {"tile_type":"plank_b","kept_area_cm2":32.3,"kept_share":0.11,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[44.4,3.1],[38.8,7.3],[34.4,1.5],[43.2,1.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":293.8,"kept_share":0.999,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[38.8,7.3],[5.2,32.6],[1.5,27.6],[1.5,26.6],[34.6,1.7]]]},
    {"tile_type":"plank_b","kept_area_cm2":2.6,"kept_share":0.009,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[44.4,3.1],[43.2,1.5],[46.5,1.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":198.9,"kept_share":0.677,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[26.3,60.5],[1.5,79.2],[1.5,70.4],[22.1,54.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":235.8,"kept_share":0.802,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[30.5,66.1],[1.5,88.0],[1.5,79.2],[26.3,60.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":126.4,"kept_share":0.43,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[18.0,119.3],[1.5,131.8],[1.5,123.0],[13.8,113.7]]]},
    {"tile_type":"plank_b","kept_area_cm2":272.6,"kept_share":0.927,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[27.8,120.7],[22.2,124.9],[1.5,97.4],[1.5,88.0],[2.6,87.2]]]},
    {"tile_type":"plank_a","kept_area_cm2":163.4,"kept_share":0.556,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[22.2,124.9],[1.5,140.6],[1.5,131.8],[18.0,119.3]]]},
    {"tile_type":"plank_a","kept_area_cm2":54.0,"kept_share":0.184,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[9.8,178.2],[1.5,184.4],[1.5,175.6],[5.6,172.6]]]},
    {"tile_type":"plank_b","kept_area_cm2":177.7,"kept_share":0.604,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[19.6,179.5],[14.0,183.7],[1.5,167.2],[1.5,155.6]]]},
    {"tile_type":"plank_a","kept_area_cm2":90.9,"kept_share":0.309,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[14.0,183.7],[1.5,193.1],[1.5,184.4],[9.8,178.2]]]},
    {"tile_type":"plank_b","kept_area_cm2":242.7,"kept_share":0.825,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[25.2,175.3],[19.6,179.5],[1.5,155.6],[1.5,143.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":286.8,"kept_share":0.975,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[54.2,4.5],[20.6,29.7],[16.4,24.1],[46.5,1.5],[51.9,1.5]]]},
    {"tile_type":"plank_b","kept_area_cm2":56.4,"kept_share":0.192,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[64.0,5.8],[58.4,10.0],[51.9,1.5],[60.7,1.5]]]},
    {"tile_type":"plank_b","kept_area_cm2":19.5,"kept_share":0.066,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[69.6,1.6],[64.0,5.8],[60.7,1.5],[69.5,1.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":291.3,"kept_share":0.991,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[37.6,122.1],[4.1,147.4],[1.5,143.9],[1.5,140.6],[33.4,116.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":225.8,"kept_share":0.768,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[29.4,180.9],[1.5,201.9],[1.5,193.1],[25.2,175.3]]]},
    {"tile_type":"plank_a","kept_area_cm2":259.6,"kept_share":0.883,"small_cut":false,"walls":["bottom","left"],"kept_shape_cm":[[[33.6,186.5],[4.4,208.5],[1.5,208.5],[1.5,201.9],[29.4,180.9]]]},
    {"tile_type":"plank_b","kept_area_cm2":0.9,"kept_share":0.003,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[6.3,208.5],[4.4,208.5],[5.6,207.6]]]},
    {"tile_type":"plank_b","kept_area_cm2":26.7,"kept_share":0.091,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[15.1,208.5],[6.3,208.5],[5.6,207.6],[11.2,203.3]]]},
    {"tile_type":"plank_b","kept_area_cm2":80.6,"kept_share":0.274,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[83.6,8.6],[78.0,12.8],[69.5,1.5],[78.2,1.5]]]},
    {"tile_type":"plank_b","kept_area_cm2":43.6,"kept_share":0.148,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[89.2,4.4],[83.6,8.6],[78.2,1.5],[87.0,1.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":293.8,"kept_share":0.999,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[49.0,183.7],[16.0,208.5],[15.1,208.5],[11.2,203.3],[44.8,178.1]]]},
    {"tile_type":"plank_a","kept_area_cm2":256.4,"kept_share":0.872,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[53.2,189.3],[27.7,208.5],[16.0,208.5],[49.0,183.7]]]},
    {"tile_type":"plank_b","kept_area_cm2":6.0,"kept_share":0.02,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[32.6,208.5],[27.7,208.5],[30.8,206.1]]]},
    {"tile_type":"plank_b","kept_area_cm2":104.7,"kept_share":0.356,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[103.2,11.3],[97.6,15.6],[87.0,1.5],[95.8,1.5]]]},
    {"tile_type":"plank_b","kept_area_cm2":67.8,"kept_share":0.231,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[108.8,7.1],[103.2,11.3],[95.8,1.5],[104.5,1.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":283.4,"kept_share":0.964,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[68.6,186.4],[39.3,208.5],[32.6,208.5],[30.8,206.1],[64.4,180.8]]]},
    {"tile_type":"plank_a","kept_area_cm2":224.3,"kept_share":0.763,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[72.8,192.0],[50.9,208.5],[39.3,208.5],[68.6,186.4]]]},
    {"tile_type":"plank_b","kept_area_cm2":128.9,"kept_share":0.438,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[122.8,14.1],[117.2,18.3],[104.5,1.5],[113.3,1.5]]]},
    {"tile_type":"plank_b","kept_area_cm2":91.9,"kept_share":0.313,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[128.4,9.9],[122.8,14.1],[113.3,1.5],[122.1,1.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":257.3,"kept_share":0.875,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[88.2,189.2],[62.5,208.5],[50.9,208.5],[84.0,183.6]]]},
    {"tile_type":"plank_a","kept_area_cm2":192.3,"kept_share":0.654,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[92.4,194.8],[74.2,208.5],[62.5,208.5],[88.2,189.2]]]},
    {"tile_type":"plank_b","kept_area_cm2":153.0,"kept_share":0.52,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[142.4,16.9],[136.8,21.1],[122.1,1.5],[130.8,1.5]]]},
    {"tile_type":"plank_b","kept_area_cm2":116.1,"kept_share":0.395,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[148.0,12.6],[142.4,16.9],[130.8,1.5],[139.6,1.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":225.2,"kept_share":0.766,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[107.8,191.9],[85.8,208.5],[74.2,208.5],[103.6,186.3]]]},
    {"tile_type":"plank_a","kept_area_cm2":160.2,"kept_share":0.545,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[112.0,197.5],[97.4,208.5],[85.8,208.5],[107.8,191.9]]]},
    {"tile_type":"plank_b","kept_area_cm2":177.2,"kept_share":0.603,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[162.0,19.6],[156.4,23.8],[139.6,1.5],[148.4,1.5]]]},
    {"tile_type":"plank_b","kept_area_cm2":140.2,"kept_share":0.477,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[167.6,15.4],[162.0,19.6],[148.4,1.5],[157.1,1.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":193.2,"kept_share":0.657,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[127.4,194.7],[109.1,208.5],[97.4,208.5],[123.2,189.1]]]},
    {"tile_type":"plank_a","kept_area_cm2":128.2,"kept_share":0.436,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[131.6,200.3],[120.7,208.5],[109.1,208.5],[127.4,194.7]]]},
    {"tile_type":"plank_b","kept_area_cm2":201.3,"kept_share":0.685,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[181.6,22.4],[176.0,26.6],[157.1,1.5],[165.9,1.5]]]},
    {"tile_type":"plank_b","kept_area_cm2":164.4,"kept_share":0.559,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[187.2,18.1],[181.6,22.4],[165.9,1.5],[174.7,1.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":161.1,"kept_share":0.548,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[147.0,197.4],[132.3,208.5],[120.7,208.5],[142.8,191.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":96.1,"kept_share":0.327,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[151.2,203.0],[144.0,208.5],[132.3,208.5],[147.0,197.4]]]},
    {"tile_type":"plank_b","kept_area_cm2":225.5,"kept_share":0.767,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[201.2,25.1],[195.6,29.3],[174.7,1.5],[183.4,1.5]]]},
    {"tile_type":"plank_b","kept_area_cm2":188.5,"kept_share":0.641,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[206.8,20.9],[201.2,25.1],[183.4,1.5],[192.2,1.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":129.1,"kept_share":0.439,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[166.6,200.2],[155.6,208.5],[144.0,208.5],[162.4,194.6]]]},
    {"tile_type":"plank_a","kept_area_cm2":64.1,"kept_share":0.218,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[170.8,205.8],[167.2,208.5],[155.6,208.5],[166.6,200.2]]]},
    {"tile_type":"plank_b","kept_area_cm2":249.6,"kept_share":0.849,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[220.8,27.9],[215.2,32.1],[192.2,1.5],[201.0,1.5]]]},
    {"tile_type":"plank_b","kept_area_cm2":212.7,"kept_share":0.723,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[226.4,23.7],[220.8,27.9],[201.0,1.5],[209.7,1.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":97.0,"kept_share":0.33,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[186.2,203.0],[178.9,208.5],[167.2,208.5],[182.0,197.4]]]},
    {"tile_type":"plank_a","kept_area_cm2":32.0,"kept_share":0.109,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[190.4,208.5],[178.9,208.5],[186.2,203.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":273.8,"kept_share":0.931,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[240.4,30.6],[234.8,34.8],[209.7,1.5],[218.5,1.5]]]},
    {"tile_type":"plank_b","kept_area_cm2":236.8,"kept_share":0.806,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[246.0,26.4],[240.4,30.6],[218.5,1.5],[227.2,1.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":65.0,"kept_share":0.221,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[205.8,205.7],[202.1,208.5],[190.5,208.5],[201.6,200.1]]]},
    {"tile_type":"plank_b","kept_area_cm2":285.9,"kept_share":0.972,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[215.6,207.1],[213.8,208.5],[207.9,208.5],[184.8,177.8],[190.4,173.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":8.1,"kept_share":0.028,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[207.9,208.5],[202.1,208.5],[205.8,205.7]]]},
    {"tile_type":"plank_a","kept_area_cm2":6.8,"kept_share":0.023,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[229.2,4.1],[227.2,1.5],[232.6,1.5]]]},
    {"tile_type":"plank_b","kept_area_cm2":291.1,"kept_share":0.99,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[260.0,33.4],[254.4,37.6],[229.2,4.1],[232.6,1.5],[236.0,1.5]]]},
    {"tile_type":"plank_b","kept_area_cm2":261.0,"kept_share":0.888,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[265.6,29.2],[260.0,33.4],[236.0,1.5],[244.8,1.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":32.9,"kept_share":0.112,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[225.4,208.5],[225.4,208.5],[213.8,208.5],[221.2,202.9]]]},
    {"tile_type":"plank_b","kept_area_cm2":263.8,"kept_share":0.897,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[234.2,208.5],[225.5,208.5],[204.4,180.5],[210.0,176.3]]]},
    {"tile_type":"plank_b","kept_area_cm2":292.1,"kept_share":0.994,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[240.8,205.6],[237.0,208.5],[234.2,208.5],[210.0,176.3],[215.6,172.1]]]},
    {"tile_type":"plank_a","kept_area_cm2":29.3,"kept_share":0.1,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[248.8,6.8],[244.8,1.5],[255.8,1.5]]]},
    {"tile_type":"plank_b","kept_area_cm2":283.9,"kept_share":0.966,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[285.2,31.9],[279.6,36.1],[254.4,2.6],[255.8,1.5],[262.3,1.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":8.6,"kept_share":0.029,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[243.0,208.5],[237.0,208.5],[240.8,205.6]]]},
    {"tile_type":"plank_b","kept_area_cm2":239.6,"kept_share":0.815,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[251.8,208.5],[243.0,208.5],[224.0,183.3],[229.6,179.1]]]},
    {"tile_type":"plank_b","kept_area_cm2":276.5,"kept_share":0.941,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[260.4,208.4],[260.3,208.5],[251.8,208.5],[229.6,179.1],[235.2,174.8]]]},
    {"tile_type":"plank_a","kept_area_cm2":6.4,"kept_share":0.022,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[264.2,4.0],[262.3,1.5],[267.5,1.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":61.3,"kept_share":0.208,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[268.4,9.6],[264.2,4.0],[267.5,1.5],[279.1,1.5]]]},
    {"tile_type":"plank_b","kept_area_cm2":293.9,"kept_share":1.0,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[304.8,34.7],[299.3,38.9],[274.0,5.4],[279.1,1.5],[279.8,1.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":0.0,"kept_share":0.0,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[260.5,208.5],[260.3,208.5],[260.4,208.4]]]},
    {"tile_type":"plank_b","kept_area_cm2":215.5,"kept_share":0.733,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[269.3,208.5],[260.5,208.5],[243.6,186.0],[249.2,181.8]]]},
    {"tile_type":"plank_b","kept_area_cm2":252.4,"kept_share":0.859,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[278.1,208.5],[269.3,208.5],[249.2,181.8],[254.8,177.6]]]},
    {"tile_type":"plank_a","kept_area_cm2":28.5,"kept_share":0.097,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[283.8,6.7],[279.8,1.5],[290.7,1.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":93.3,"kept_share":0.318,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[288.0,12.3],[283.8,6.7],[290.7,1.5],[302.3,1.5]]]},
    {"tile_type":"plank_b","kept_area_cm2":191.3,"kept_share":0.651,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[286.8,208.5],[278.1,208.5],[263.2,188.8],[268.8,184.6]]]},
    {"tile_type":"plank_b","kept_area_cm2":228.3,"kept_share":0.776,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[295.6,208.5],[286.8,208.5],[268.8,184.6],[274.4,180.4]]]},
    {"tile_type":"plank_a","kept_area_cm2":60.4,"kept_share":0.205,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[303.4,9.5],[299.2,3.9],[302.3,1.5],[314.0,1.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":125.4,"kept_share":0.427,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[307.6,15.1],[303.4,9.5],[314.0,1.5],[325.6,1.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":294.0,"kept_share":1.0,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[328.5,42.8],[328.5,43.1],[295.1,68.3],[290.9,62.7],[324.4,37.4]]]},
    {"tile_type":"plank_b","kept_area_cm2":210.6,"kept_share":0.716,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[328.5,31.2],[328.5,42.8],[307.6,15.1],[313.2,10.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":274.1,"kept_share":0.932,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[328.5,51.9],[299.3,73.9],[295.1,68.3],[328.5,43.1]]]},
    {"tile_type":"plank_b","kept_area_cm2":145.6,"kept_share":0.495,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[328.5,19.6],[328.5,31.2],[313.2,10.9],[318.8,6.7]]]},
    {"tile_type":"plank_b","kept_area_cm2":291.0,"kept_share":0.99,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[328.5,101.0],[328.5,104.5],[324.6,107.4],[299.3,73.9],[304.9,69.7]]]},
    {"tile_type":"plank_b","kept_area_cm2":241.8,"kept_share":0.822,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[328.5,89.3],[328.5,101.0],[304.9,69.7],[310.5,65.5]]]},
    {"tile_type":"plank_b","kept_area_cm2":167.2,"kept_share":0.569,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[304.3,208.5],[295.6,208.5],[282.8,191.5],[288.4,187.3]]]},
    {"tile_type":"plank_b","kept_area_cm2":204.1,"kept_share":0.694,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[313.1,208.5],[304.3,208.5],[288.4,187.3],[294.0,183.1]]]},
    {"tile_type":"plank_a","kept_area_cm2":63.6,"kept_share":0.216,"small_cut":false,"walls":["top","right"],"kept_shape_cm":[[[328.5,8.1],[323.0,12.2],[318.8,6.7],[325.6,1.5],[328.5,1.5]]]},
    {"tile_type":"plank_a","kept_area_cm2":29.8,"kept_share":0.101,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[328.5,16.9],[327.2,17.8],[323.0,12.2],[328.5,8.1]]]},
    {"tile_type":"plank_a","kept_area_cm2":139.2,"kept_share":0.474,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[328.5,60.7],[314.7,71.1],[310.5,65.5],[328.5,51.9]]]},
    {"tile_type":"plank_b","kept_area_cm2":1.8,"kept_share":0.006,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[328.5,19.6],[327.2,17.8],[328.5,16.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":102.3,"kept_share":0.348,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[328.5,69.4],[318.9,76.7],[314.7,71.1],[328.5,60.7]]]},
    {"tile_type":"plank_a","kept_area_cm2":211.7,"kept_share":0.72,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[328.5,113.3],[306.5,129.9],[302.2,124.3],[328.5,104.5]]]},
    {"tile_type":"plank_b","kept_area_cm2":78.7,"kept_share":0.268,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[328.5,77.7],[328.5,89.3],[318.9,76.7],[324.5,72.4]]]},
    {"tile_type":"plank_a","kept_area_cm2":174.7,"kept_share":0.594,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[328.5,122.0],[310.7,135.5],[306.5,129.9],[328.5,113.3]]]},
    {"tile_type":"plank_b","kept_area_cm2":16.4,"kept_share":0.056,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[328.5,77.7],[324.5,72.4],[328.5,69.4]]]},
    {"tile_type":"plank_a","kept_area_cm2":283.1,"kept_share":0.963,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[328.5,159.1],[328.5,165.9],[298.2,188.7],[294.0,183.1],[327.5,157.8]]]},
    {"tile_type":"plank_b","kept_area_cm2":174.9,"kept_share":0.595,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[328.5,147.5],[328.5,159.1],[310.7,135.5],[316.3,131.3]]]},
    {"tile_type":"plank_a","kept_area_cm2":247.2,"kept_share":0.841,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[328.5,174.6],[302.4,194.3],[298.2,188.7],[328.5,165.9]]]},
    {"tile_type":"plank_b","kept_area_cm2":109.9,"kept_share":0.374,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[328.5,135.9],[328.5,147.5],[316.3,131.3],[321.9,127.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":143.0,"kept_share":0.486,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[321.9,208.5],[313.1,208.5],[302.4,194.3],[308.0,190.1]]]},
    {"tile_type":"plank_b","kept_area_cm2":176.9,"kept_share":0.602,"small_cut":false,"walls":["right","bottom"],"kept_shape_cm":[[[328.5,205.7],[328.5,208.5],[321.9,208.5],[308.0,190.1],[313.6,185.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":39.8,"kept_share":0.135,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[328.5,130.8],[326.1,132.6],[321.9,127.0],[328.5,122.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":6.2,"kept_share":0.021,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[328.5,135.9],[326.1,132.6],[328.5,130.8]]]},
    {"tile_type":"plank_a","kept_area_cm2":112.3,"kept_share":0.382,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[328.5,183.4],[317.8,191.5],[313.6,185.9],[328.5,174.6]]]},
    {"tile_type":"plank_a","kept_area_cm2":75.4,"kept_share":0.256,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[328.5,192.2],[322.0,197.0],[317.8,191.5],[328.5,183.4]]]},
    {"tile_type":"plank_b","kept_area_cm2":43.0,"kept_share":0.146,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[328.5,194.0],[328.5,205.7],[322.0,197.0],[327.6,192.8]]]},
    {"tile_type":"plank_b","kept_area_cm2":0.8,"kept_share":0.003,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[328.5,194.0],[327.6,192.8],[328.5,192.2]]]}
  ]
}
```
