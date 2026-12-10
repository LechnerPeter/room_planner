# Golden: floor plan and shopping data - Chevron

Exported from the Room Planner (Squidy Defence) on 2025-01-15 10:30. Lengths in cm, areas in m² unless marked cm², angles in degrees.

## Room

- 330 × 210 cm, floor area 6.93 m².
- Laid in chevron (French herringbone): parallelogram planks 10 cm wide with 60 cm long sides, their ends cut at 60° - A planks and their mirror image, B planks - meeting in 120° points.

## Tile types

| Tile | Material | Color | Shape | Sides, going round | Corner angles, going round | Area each |
|---|---|---|---|---|---|---|
| Plank A | Oak | #D6AB70 | parallelogram | 60, 11.55, 60, 11.55 cm | 120°, 60°, 120°, 60° | 600.0 cm² |
| Plank B | Walnut | #61402B | parallelogram, the mirror image of plank A | 60, 11.55, 60, 11.55 cm | 60°, 120°, 60°, 120° | 600.0 cm² |

Each tile type's exact outline is `outline_cm` in its `tile_types` entry in the data below.

## Quantities

| Tile | Whole tiles | Tiles to cut | Tiles to buy | Floor covered | Tile area bought | Off-cut waste | Small cuts |
|---|---|---|---|---|---|---|---|
| Plank A (Oak) | 50 | 44 | **94** | 3.47 m² | 5.64 m² | 2.17 m² | 34 |
| Plank B (Walnut) | 50 | 44 | **94** | 3.47 m² | 5.64 m² | 2.18 m² | 34 |
| All | 100 | 88 | **188** | 6.93 m² | 11.28 m² | 4.35 m² | 68 |

## Skirting

- 10.80 m of skirting: 10.80 m of wall, no doorways entered.
- **5** boards of 240 cm, with 10% added for the cuts.
- 4 inside corners and 0 outside corners (jutting into the room), each a mitre cut or a corner piece.

## Assumptions

- Every tile that has to be cut is counted as one whole tile to buy; off-cuts are not reused anywhere else.
- No spare tiles and no allowance for breakage or cutting mistakes are included.
- Tiles are cut exactly at the wall lines: no expansion gap or joint width between tiles is modeled.
- A small cut keeps less than 20% of its tile - fiddly to cut and easy to break.
- Chevron planks are parallelograms, their ends cut at 60° to their long sides, so the chevrons' points are 120°. The B planks are the A planks' mirror image: chevron parquet is sold as A and B planks, ready cut; plain planks would need their ends cut at 60°, for B planks the other way.
- There are as many A planks as B planks, give or take a few along the walls.

## Cut pieces

88 tiles have to be cut to fit along the walls. Each is listed in `cut_pieces` in the data below: its tile type, how much of it stays on the floor, which walls it is cut along, and the shape that stays - corners in cm from the room's top-left corner as drawn, x along the 330 cm width and y along the 210 cm depth.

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
    "plank_end_cm": 11.55,
    "end_cut_angle_deg": 60.0,
    "point_angle_deg": 120.0,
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
      "end_cm": 11.55,
      "end_cut_angle_deg": 60.0,
      "width_note": "width_cm is measured square across the long sides; the ends are cut at end_cut_angle_deg to the long sides.",
      "sides_cm": [60.0,11.55,60.0,11.55],
      "corner_angles_deg": [120.0,60.0,120.0,60.0],
      "outline_cm": [[5.77,0.0],[65.77,0.0],[60.0,10.0],[0.0,10.0]],
      "outline_note": "One tile's corners going round, as cut: sides_cm[i] runs from corner i to the next, corner_angles_deg[i] is the angle inside corner i.",
      "area_cm2": 600.0,
      "whole_tiles": 50,
      "tiles_to_cut": 44,
      "tiles_to_buy": 94,
      "small_cuts": 34,
      "floor_area_covered_m2": 3.465,
      "tile_area_bought_m2": 5.64,
      "offcut_waste_m2": 2.175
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
      "end_cm": 11.55,
      "end_cut_angle_deg": 60.0,
      "width_note": "width_cm is measured square across the long sides; the ends are cut at end_cut_angle_deg to the long sides.",
      "sides_cm": [60.0,11.55,60.0,11.55],
      "corner_angles_deg": [60.0,120.0,60.0,120.0],
      "outline_cm": [[0.0,0.0],[60.0,0.0],[65.77,10.0],[5.77,10.0]],
      "outline_note": "One tile's corners going round, as cut: sides_cm[i] runs from corner i to the next, corner_angles_deg[i] is the angle inside corner i.",
      "area_cm2": 600.0,
      "whole_tiles": 50,
      "tiles_to_cut": 44,
      "tiles_to_buy": 94,
      "small_cuts": 34,
      "floor_area_covered_m2": 3.465,
      "tile_area_bought_m2": 5.64,
      "offcut_waste_m2": 2.175
    }
  ],
  "totals": {
    "whole_tiles": 100,
    "tiles_to_cut": 88,
    "tiles_to_buy": 188,
    "small_cuts": 68,
    "floor_area_covered_m2": 6.93,
    "tile_area_bought_m2": 11.28,
    "offcut_waste_m2": 4.35,
    "offcut_waste_share": 0.386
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
    "Chevron planks are parallelograms, their ends cut at 60° to their long sides, so the chevrons' points are 120°. The B planks are the A planks' mirror image: chevron parquet is sold as A and B planks, ready cut; plain planks would need their ends cut at 60°, for B planks the other way.",
    "There are as many A planks as B planks, give or take a few along the walls."
  ],
  "cut_pieces": [
    {"tile_type":"plank_b","kept_area_cm2":3.9,"kept_share":0.007,"small_cut":true,"walls":["top","left"],"kept_shape_cm":[[[3.3,1.1],[0.0,1.1],[0.0,0.0],[4.0,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[14.9,1.1],[3.3,1.1],[4.0,0.0],[15.5,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[26.4,1.1],[14.9,1.1],[15.5,0.0],[27.1,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[38.0,1.1],[26.4,1.1],[27.1,0.0],[38.6,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[49.5,1.1],[38.0,1.1],[38.6,0.0],[50.2,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[61.1,1.1],[49.5,1.1],[50.2,0.0],[61.7,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[72.6,1.1],[61.1,1.1],[61.7,0.0],[73.2,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[84.2,1.1],[72.6,1.1],[73.2,0.0],[84.8,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[95.7,1.1],[84.2,1.1],[84.8,0.0],[96.3,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[107.3,1.1],[95.7,1.1],[96.3,0.0],[107.9,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[118.8,1.1],[107.3,1.1],[107.9,0.0],[119.4,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[130.4,1.1],[118.8,1.1],[119.4,0.0],[131.0,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[141.9,1.1],[130.4,1.1],[131.0,0.0],[142.5,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[153.5,1.1],[141.9,1.1],[142.5,0.0],[154.1,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[165.0,1.1],[153.5,1.1],[154.1,0.0],[165.6,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[176.5,1.1],[165.0,1.1],[165.6,0.0],[177.2,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[188.1,1.1],[176.5,1.1],[177.2,0.0],[188.7,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[199.6,1.1],[188.1,1.1],[188.7,0.0],[200.3,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[211.2,1.1],[199.6,1.1],[200.3,0.0],[211.8,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[222.7,1.1],[211.2,1.1],[211.8,0.0],[223.4,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[234.3,1.1],[222.7,1.1],[223.4,0.0],[234.9,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[245.8,1.1],[234.3,1.1],[234.9,0.0],[246.5,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[257.4,1.1],[245.8,1.1],[246.5,0.0],[258.0,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[268.9,1.1],[257.4,1.1],[258.0,0.0],[269.5,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[280.5,1.1],[268.9,1.1],[269.5,0.0],[281.1,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[292.0,1.1],[280.5,1.1],[281.1,0.0],[292.6,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[303.6,1.1],[292.0,1.1],[292.6,0.0],[304.2,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[315.1,1.1],[303.6,1.1],[304.2,0.0],[315.7,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[326.7,1.1],[315.1,1.1],[315.7,0.0],[327.3,0.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":3.3,"kept_share":0.005,"small_cut":true,"walls":["top","right"],"kept_shape_cm":[[[330.0,1.1],[326.7,1.1],[327.3,0.0],[330.0,0.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":90.9,"kept_share":0.152,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[10.2,53.0],[0.0,53.0],[0.0,35.3]]]},
    {"tile_type":"plank_a","kept_area_cm2":320.4,"kept_share":0.534,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[21.8,53.0],[10.2,53.0],[0.0,35.3],[0.0,15.3]]]},
    {"tile_type":"plank_a","kept_area_cm2":541.7,"kept_share":0.903,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[33.3,53.0],[21.8,53.0],[0.0,15.3],[0.0,1.1],[3.3,1.1]]]},
    {"tile_type":"plank_a","kept_area_cm2":589.0,"kept_share":0.982,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,46.9],[330.0,53.0],[322.0,53.0],[292.0,1.1],[303.6,1.1]]]},
    {"tile_type":"plank_a","kept_area_cm2":413.2,"kept_share":0.689,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,26.9],[330.0,46.9],[303.6,1.1],[315.1,1.1]]]},
    {"tile_type":"plank_a","kept_area_cm2":182.3,"kept_share":0.304,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,6.9],[330.0,26.9],[315.1,1.1],[326.7,1.1]]]},
    {"tile_type":"plank_a","kept_area_cm2":9.7,"kept_share":0.016,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,6.9],[326.7,1.1],[330.0,1.1]]]},
    {"tile_type":"plank_b","kept_area_cm2":90.9,"kept_share":0.152,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[0.0,70.8],[0.0,53.0],[10.2,53.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":320.4,"kept_share":0.534,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[0.0,90.8],[0.0,70.8],[10.2,53.0],[21.8,53.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":541.7,"kept_share":0.903,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[3.3,105.0],[0.0,105.0],[0.0,90.8],[21.8,53.0],[33.3,53.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":589.0,"kept_share":0.982,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,59.2],[303.6,105.0],[292.0,105.0],[322.0,53.0],[330.0,53.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":413.2,"kept_share":0.689,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,79.2],[315.1,105.0],[303.6,105.0],[330.0,59.2]]]},
    {"tile_type":"plank_b","kept_area_cm2":182.3,"kept_share":0.304,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,99.2],[326.7,105.0],[315.1,105.0],[330.0,79.2]]]},
    {"tile_type":"plank_b","kept_area_cm2":9.7,"kept_share":0.016,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,105.0],[326.7,105.0],[330.0,99.2]]]},
    {"tile_type":"plank_a","kept_area_cm2":90.9,"kept_share":0.152,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[10.2,157.0],[0.0,157.0],[0.0,139.2]]]},
    {"tile_type":"plank_a","kept_area_cm2":320.4,"kept_share":0.534,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[21.8,157.0],[10.2,157.0],[0.0,139.2],[0.0,119.2]]]},
    {"tile_type":"plank_a","kept_area_cm2":541.7,"kept_share":0.903,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[33.3,157.0],[21.8,157.0],[0.0,119.2],[0.0,105.0],[3.3,105.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":589.0,"kept_share":0.982,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,150.8],[330.0,157.0],[322.0,157.0],[292.0,105.0],[303.6,105.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":413.2,"kept_share":0.689,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,130.8],[330.0,150.8],[303.6,105.0],[315.1,105.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":182.3,"kept_share":0.304,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,110.8],[330.0,130.8],[315.1,105.0],[326.7,105.0]]]},
    {"tile_type":"plank_a","kept_area_cm2":9.7,"kept_share":0.016,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,110.8],[326.7,105.0],[330.0,105.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":90.9,"kept_share":0.152,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[0.0,174.7],[0.0,157.0],[10.2,157.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":320.4,"kept_share":0.534,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[0.0,194.7],[0.0,174.7],[10.2,157.0],[21.8,157.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":541.7,"kept_share":0.903,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[3.3,208.9],[0.0,208.9],[0.0,194.7],[21.8,157.0],[33.3,157.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":589.0,"kept_share":0.982,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,163.1],[303.6,208.9],[292.0,208.9],[322.0,157.0],[330.0,157.0]]]},
    {"tile_type":"plank_b","kept_area_cm2":413.2,"kept_share":0.689,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,183.1],[315.1,208.9],[303.6,208.9],[330.0,163.1]]]},
    {"tile_type":"plank_b","kept_area_cm2":182.3,"kept_share":0.304,"small_cut":false,"walls":["right"],"kept_shape_cm":[[[330.0,203.1],[326.7,208.9],[315.1,208.9],[330.0,183.1]]]},
    {"tile_type":"plank_b","kept_area_cm2":9.7,"kept_share":0.016,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,208.9],[326.7,208.9],[330.0,203.1]]]},
    {"tile_type":"plank_a","kept_area_cm2":3.9,"kept_share":0.007,"small_cut":true,"walls":["bottom","left"],"kept_shape_cm":[[[4.0,210.0],[0.0,210.0],[0.0,208.9],[3.3,208.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[15.5,210.0],[4.0,210.0],[3.3,208.9],[14.9,208.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[27.1,210.0],[15.5,210.0],[14.9,208.9],[26.4,208.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[38.6,210.0],[27.1,210.0],[26.4,208.9],[38.0,208.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[50.2,210.0],[38.6,210.0],[38.0,208.9],[49.5,208.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[61.7,210.0],[50.2,210.0],[49.5,208.9],[61.1,208.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[73.2,210.0],[61.7,210.0],[61.1,208.9],[72.6,208.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[84.8,210.0],[73.2,210.0],[72.6,208.9],[84.2,208.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[96.3,210.0],[84.8,210.0],[84.2,208.9],[95.7,208.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[107.9,210.0],[96.3,210.0],[95.7,208.9],[107.3,208.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[119.4,210.0],[107.9,210.0],[107.3,208.9],[118.8,208.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[131.0,210.0],[119.4,210.0],[118.8,208.9],[130.4,208.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[142.5,210.0],[131.0,210.0],[130.4,208.9],[141.9,208.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[154.1,210.0],[142.5,210.0],[141.9,208.9],[153.5,208.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[165.6,210.0],[154.1,210.0],[153.5,208.9],[165.0,208.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[177.2,210.0],[165.6,210.0],[165.0,208.9],[176.5,208.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[188.7,210.0],[177.2,210.0],[176.5,208.9],[188.1,208.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[200.3,210.0],[188.7,210.0],[188.1,208.9],[199.6,208.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[211.8,210.0],[200.3,210.0],[199.6,208.9],[211.2,208.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[223.4,210.0],[211.8,210.0],[211.2,208.9],[222.7,208.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[234.9,210.0],[223.4,210.0],[222.7,208.9],[234.3,208.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[246.5,210.0],[234.9,210.0],[234.3,208.9],[245.8,208.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[258.0,210.0],[246.5,210.0],[245.8,208.9],[257.4,208.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[269.5,210.0],[258.0,210.0],[257.4,208.9],[268.9,208.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[281.1,210.0],[269.5,210.0],[268.9,208.9],[280.5,208.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[292.6,210.0],[281.1,210.0],[280.5,208.9],[292.0,208.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[304.2,210.0],[292.6,210.0],[292.0,208.9],[303.6,208.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[315.7,210.0],[304.2,210.0],[303.6,208.9],[315.1,208.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":12.4,"kept_share":0.021,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[327.3,210.0],[315.7,210.0],[315.1,208.9],[326.7,208.9]]]},
    {"tile_type":"plank_a","kept_area_cm2":3.3,"kept_share":0.005,"small_cut":true,"walls":["right","bottom"],"kept_shape_cm":[[[330.0,210.0],[327.3,210.0],[326.7,208.9],[330.0,208.9]]]}
  ]
}
```
