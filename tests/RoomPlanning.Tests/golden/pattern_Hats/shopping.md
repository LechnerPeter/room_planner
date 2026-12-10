# Golden: floor plan and shopping data - Einstein hats

Exported from the Room Planner (Squidy Defence) on 2025-01-15 10:30. Lengths in cm, areas in m² unless marked cm², angles in degrees.

## Room

- 330 × 210 cm, floor area 6.93 m².
- Tiled with the "hat" aperiodic monotile: 13-sided hats and mirrored hats, with sides of 6, 10.39 and 12 cm.

## Tile types

| Tile | Material | Color | Shape | Sides, going round | Corner angles, going round | Area each |
|---|---|---|---|---|---|---|
| Hat | Oak | #D6AB70 | hat (13 sides) | 12, 6, 10.39, 10.39, 6, 6, 10.39, 10.39, 6, 6, 10.39, 10.39, 6 cm | 120°, 120°, 90°, 240°, 90°, 240°, 90°, 120°, 270°, 120°, 90°, 120°, 270° | 498.8 cm² |
| Mirrored hat | Walnut | #61402B | hat (13 sides), mirror image | 12, 6, 10.39, 10.39, 6, 6, 10.39, 10.39, 6, 6, 10.39, 10.39, 6 cm | 120°, 120°, 270°, 120°, 90°, 120°, 270°, 120°, 90°, 240°, 90°, 240°, 90° | 498.8 cm² |

Each tile type's exact outline is `outline_cm` in its `tile_types` entry in the data below.

## Quantities

| Tile | Whole tiles | Tiles to cut | Tiles to buy | Floor covered | Tile area bought | Off-cut waste | Small cuts |
|---|---|---|---|---|---|---|---|
| Hat (Oak) | 98 | 51 | **149** | 6.00 m² | 7.43 m² | 1.43 m² | 19 |
| Mirrored hat (Walnut) | 14 | 8 | **22** | 0.93 m² | 1.10 m² | 0.17 m² | 2 |
| All | 112 | 59 | **171** | 6.93 m² | 8.53 m² | 1.60 m² | 21 |

## Skirting

- 10.80 m of skirting: 10.80 m of wall, no doorways entered.
- **5** boards of 240 cm, with 10% added for the cuts.
- 4 inside corners and 0 outside corners (jutting into the room), each a mitre cut or a corner piece.

## Assumptions

- Every tile that has to be cut is counted as one whole tile to buy; off-cuts are not reused anywhere else.
- No spare tiles and no allowance for breakage or cutting mistakes are included.
- Tiles are cut exactly at the wall lines: no expansion gap or joint width between tiles is modeled.
- A small cut keeps less than 20% of its tile - fiddly to cut and easy to break.
- Across a large floor about one hat in eight is mirrored (hats to mirrored hats about 6.854 : 1); one room deviates from it.
- A mirrored hat is a hat turned over. Tiles with a distinct top face, such as wood, can't be turned over, so mirrored hats have to be cut as mirror images - a tile shape of their own.

## Cut pieces

59 tiles have to be cut to fit along the walls. Each is listed in `cut_pieces` in the data below: its tile type, how much of it stays on the floor, which walls it is cut along, and the shape that stays - corners in cm from the room's top-left corner as drawn, x along the 330 cm width and y along the 210 cm depth.

## Data

```json
{
  "about": "A floor plan of the room \"Golden\" from the Room Planner in Squidy Defence: a rectangular room, tiled with the \"hat\" aperiodic monotile (Smith, Myers, Kaplan and Goodman-Strauss, 2023): one 13-sided tile and its mirror image, never repeating. For a shopping list use tile_types (what each tile is, and how many to buy), totals, and skirting (the boards along the walls); cut_pieces lists every tile that has to be cut to fit along the walls.",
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
    "pattern": "the \"hat\" aperiodic monotile (Smith, Myers, Kaplan and Goodman-Strauss, 2023): one 13-sided tile and its mirror image, never repeating",
    "pattern_id": "hats",
    "hat_short_side_cm": 6.0,
    "hat_long_side_cm": 10.39,
    "pattern_rotation_deg": 0.0,
    "pattern_offset_cm": [0.0,0.0]
  },
  "tile_types": [
    {
      "id": "hat",
      "name": "Hat",
      "material": "Oak",
      "wood_species": "oak",
      "color_hex": "#D6AB70",
      "shape": "hat (13 sides)",
      "sides_cm": [12.0,6.0,10.39,10.39,6.0,6.0,10.39,10.39,6.0,6.0,10.39,10.39,6.0],
      "corner_angles_deg": [120.0,120.0,90.0,240.0,90.0,240.0,90.0,120.0,270.0,120.0,90.0,120.0,270.0],
      "outline_cm": [[21.0,0.0],[33.0,0.0],[36.0,5.2],[27.0,10.39],[27.0,20.78],[21.0,20.78],[18.0,25.98],[9.0,20.78],[9.0,10.39],[3.0,10.39],[0.0,5.2],[9.0,0.0],[18.0,5.2]],
      "outline_note": "One tile's corners going round, as cut: sides_cm[i] runs from corner i to the next, corner_angles_deg[i] is the angle inside corner i.",
      "area_cm2": 498.8,
      "whole_tiles": 98,
      "tiles_to_cut": 51,
      "tiles_to_buy": 149,
      "small_cuts": 19,
      "floor_area_covered_m2": 5.998,
      "tile_area_bought_m2": 7.433,
      "offcut_waste_m2": 1.435
    },
    {
      "id": "mirrored_hat",
      "name": "Mirrored hat",
      "material": "Walnut",
      "wood_species": "walnut",
      "color_hex": "#61402B",
      "shape": "hat (13 sides), mirror image",
      "sides_cm": [12.0,6.0,10.39,10.39,6.0,6.0,10.39,10.39,6.0,6.0,10.39,10.39,6.0],
      "corner_angles_deg": [120.0,120.0,270.0,120.0,90.0,120.0,270.0,120.0,90.0,240.0,90.0,240.0,90.0],
      "outline_cm": [[3.0,0.0],[15.0,0.0],[18.0,5.2],[27.0,0.0],[36.0,5.2],[33.0,10.39],[27.0,10.39],[27.0,20.78],[18.0,25.98],[15.0,20.78],[9.0,20.78],[9.0,10.39],[0.0,5.2]],
      "outline_note": "One tile's corners going round, as cut: sides_cm[i] runs from corner i to the next, corner_angles_deg[i] is the angle inside corner i.",
      "area_cm2": 498.8,
      "whole_tiles": 14,
      "tiles_to_cut": 8,
      "tiles_to_buy": 22,
      "small_cuts": 2,
      "floor_area_covered_m2": 0.932,
      "tile_area_bought_m2": 1.097,
      "offcut_waste_m2": 0.165
    }
  ],
  "totals": {
    "whole_tiles": 112,
    "tiles_to_cut": 59,
    "tiles_to_buy": 171,
    "small_cuts": 21,
    "floor_area_covered_m2": 6.93,
    "tile_area_bought_m2": 8.53,
    "offcut_waste_m2": 1.6,
    "offcut_waste_share": 0.188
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
    "Across a large floor about one hat in eight is mirrored (hats to mirrored hats about 6.854 : 1); one room deviates from it.",
    "A mirrored hat is a hat turned over. Tiles with a distinct top face, such as wood, can't be turned over, so mirrored hats have to be cut as mirror images - a tile shape of their own."
  ],
  "cut_pieces": [
    {"tile_type":"hat","kept_area_cm2":13.6,"kept_share":0.027,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[321.0,1.1],[309.0,1.1],[308.4,0.0],[321.6,0.0]]]},
    {"tile_type":"hat","kept_area_cm2":43.8,"kept_share":0.088,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[309.0,1.1],[306.0,6.3],[297.0,1.1],[297.0,0.0],[308.4,0.0]]]},
    {
      "tile_type": "hat",
      "kept_area_cm2": 465.1,
      "kept_share": 0.932,
      "small_cut": false,
      "walls": ["right"],
      "kept_shape_cm": [[[327.0,32.3],[330.0,32.3],[330.0,44.4],[324.0,47.8],[327.0,53.0],[324.0,58.2],[315.0,53.0],[315.0,42.6],[309.0,42.6],[303.0,32.3],[306.0,27.1],[315.0,32.3],[324.0,27.1]]]
    },
    {"tile_type":"hat","kept_area_cm2":71.7,"kept_share":0.144,"small_cut":true,"walls":["top","right"],"kept_shape_cm":[[[330.0,11.5],[327.0,11.5],[321.0,1.1],[321.6,0.0],[330.0,0.0]]]},
    {
      "tile_type": "mirrored_hat",
      "kept_area_cm2": 374.1,
      "kept_share": 0.75,
      "small_cut": false,
      "walls": ["right"],
      "kept_shape_cm": [[[327.0,11.5],[330.0,11.5],[330.0,32.3],[327.0,32.3],[324.0,27.1],[315.0,32.3],[306.0,27.1],[309.0,21.9],[315.0,21.9],[315.0,11.5],[324.0,6.3]]]
    },
    {"tile_type":"hat","kept_area_cm2":33.8,"kept_share":0.068,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,53.0],[327.0,53.0],[324.0,47.8],[330.0,44.4]]]},
    {"tile_type":"hat","kept_area_cm2":43.8,"kept_share":0.088,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[45.0,208.9],[45.0,210.0],[33.6,210.0],[33.0,208.9],[36.0,203.7]]]},
    {"tile_type":"hat","kept_area_cm2":15.6,"kept_share":0.031,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[3.0,115.4],[0.0,120.6],[0.0,110.2]]]},
    {"tile_type":"hat","kept_area_cm2":249.4,"kept_share":0.5,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[9.0,125.8],[9.0,136.2],[15.0,136.2],[18.0,141.4],[9.0,146.6],[0.0,141.4],[0.0,120.6]]]},
    {"tile_type":"hat","kept_area_cm2":249.4,"kept_share":0.5,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[9.0,146.6],[9.0,157.0],[15.0,157.0],[18.0,162.2],[9.0,167.4],[0.0,162.2],[0.0,141.4]]]},
    {"tile_type":"mirrored_hat","kept_area_cm2":358.5,"kept_share":0.719,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[21.0,167.4],[15.0,177.7],[9.0,177.7],[9.0,188.1],[0.0,193.3],[0.0,162.2],[9.0,167.4],[18.0,162.2]]]},
    {"tile_type":"hat","kept_area_cm2":358.5,"kept_share":0.719,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[9.0,84.2],[9.0,94.6],[15.0,94.6],[21.0,105.0],[18.0,110.2],[9.0,105.0],[0.0,110.2],[0.0,79.0]]]},
    {"tile_type":"hat","kept_area_cm2":245.4,"kept_share":0.492,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[27.0,198.5],[27.0,208.9],[33.0,208.9],[33.6,210.0],[7.1,210.0],[9.0,208.9],[9.0,198.5],[15.0,198.5],[18.0,193.3]]]},
    {"tile_type":"hat","kept_area_cm2":110.0,"kept_share":0.221,"small_cut":false,"walls":["bottom","left"],"kept_shape_cm":[[[3.0,198.5],[9.0,198.5],[9.0,208.9],[7.1,210.0],[0.0,210.0],[0.0,193.3]]]},
    {"tile_type":"hat","kept_area_cm2":15.6,"kept_share":0.031,"small_cut":true,"walls":["left"],"kept_shape_cm":[[[3.0,32.3],[0.0,37.5],[0.0,27.1]]]},
    {"tile_type":"hat","kept_area_cm2":124.7,"kept_share":0.25,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[9.0,42.6],[0.0,47.8],[3.0,53.0],[0.0,58.2],[0.0,37.5],[3.0,32.3],[9.0,32.3]]]},
    {"tile_type":"hat","kept_area_cm2":306.8,"kept_share":0.615,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[45.0,1.1],[36.0,6.3],[39.0,11.5],[33.0,21.9],[27.0,21.9],[27.0,11.5],[18.0,6.3],[21.0,1.1],[20.4,0.0],[45.0,0.0]]]},
    {"tile_type":"hat","kept_area_cm2":48.7,"kept_share":0.098,"small_cut":true,"walls":["top","left"],"kept_shape_cm":[[[9.0,1.1],[0.0,6.3],[3.0,11.5],[0.0,16.7],[0.0,0.0],[9.0,0.0]]]},
    {
      "tile_type": "hat",
      "kept_area_cm2": 483.2,
      "kept_share": 0.969,
      "small_cut": false,
      "walls": ["left"],
      "kept_shape_cm": [[[21.0,21.9],[27.0,21.9],[27.0,32.3],[18.0,37.5],[21.0,42.6],[18.0,47.8],[9.0,42.6],[9.0,32.3],[3.0,32.3],[0.0,27.1],[0.0,16.7],[9.0,21.9],[18.0,16.7]]]
    },
    {
      "tile_type": "mirrored_hat",
      "kept_area_cm2": 417.9,
      "kept_share": 0.838,
      "small_cut": false,
      "walls": ["top"],
      "kept_shape_cm": [[[21.0,1.1],[18.0,6.3],[27.0,11.5],[27.0,21.9],[21.0,21.9],[18.0,16.7],[9.0,21.9],[0.0,16.7],[3.0,11.5],[0.0,6.3],[9.0,1.1],[9.0,0.0],[20.4,0.0]]]
    },
    {"tile_type":"hat","kept_area_cm2":44.7,"kept_share":0.09,"small_cut":true,"walls":["right","bottom"],"kept_shape_cm":[[[330.0,207.2],[330.0,210.0],[315.0,210.0],[315.0,208.9],[321.0,208.9],[324.0,203.7]]]},
    {"tile_type":"hat","kept_area_cm2":107.1,"kept_share":0.215,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[297.0,208.9],[298.9,210.0],[285.6,210.0],[285.0,208.9],[291.0,198.5],[297.0,198.5]]]},
    {
      "tile_type": "mirrored_hat",
      "kept_area_cm2": 361.3,
      "kept_share": 0.724,
      "small_cut": false,
      "walls": ["bottom"],
      "kept_shape_cm": [[[327.0,198.5],[321.0,208.9],[315.0,208.9],[315.0,210.0],[298.9,210.0],[297.0,208.9],[297.0,198.5],[303.0,198.5],[306.0,193.3],[315.0,198.5],[324.0,193.3]]]
    },
    {
      "tile_type": "hat",
      "kept_area_cm2": 306.6,
      "kept_share": 0.615,
      "small_cut": false,
      "walls": ["right"],
      "kept_shape_cm": [[[330.0,165.6],[330.0,189.9],[324.0,193.3],[321.0,188.1],[315.0,188.1],[315.0,177.7],[324.0,172.5],[321.0,167.4],[324.0,162.2]]]
    },
    {"tile_type":"hat","kept_area_cm2":67.5,"kept_share":0.135,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,207.2],[324.0,203.7],[327.0,198.5],[324.0,193.3],[330.0,189.9]]]},
    {
      "tile_type": "hat",
      "kept_area_cm2": 245.4,
      "kept_share": 0.492,
      "small_cut": false,
      "walls": ["bottom"],
      "kept_shape_cm": [[[279.0,198.5],[279.0,208.9],[285.0,208.9],[285.6,210.0],[259.1,210.0],[261.0,208.9],[261.0,198.5],[267.0,198.5],[270.0,193.3]]]
    },
    {
      "tile_type": "hat",
      "kept_area_cm2": 283.2,
      "kept_share": 0.568,
      "small_cut": false,
      "walls": ["right"],
      "kept_shape_cm": [[[330.0,165.6],[324.0,162.2],[321.0,167.4],[315.0,167.4],[315.0,157.0],[324.0,151.8],[321.0,146.6],[327.0,136.2],[330.0,136.2]]]
    },
    {"tile_type":"hat","kept_area_cm2":33.8,"kept_share":0.068,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,136.2],[327.0,136.2],[324.0,131.0],[330.0,127.5]]]},
    {
      "tile_type": "hat",
      "kept_area_cm2": 479.2,
      "kept_share": 0.961,
      "small_cut": false,
      "walls": ["top"],
      "kept_shape_cm": [[[153.0,1.1],[153.0,11.5],[159.0,11.5],[165.0,21.9],[162.0,27.1],[153.0,21.9],[144.0,27.1],[141.0,21.9],[135.0,21.9],[135.0,11.5],[144.0,6.3],[141.0,1.1],[141.6,0.0],[151.1,0.0]]]
    },
    {"tile_type":"hat","kept_area_cm2":245.4,"kept_share":0.492,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[81.0,1.1],[81.0,11.5],[75.0,11.5],[72.0,16.7],[63.0,11.5],[63.0,1.1],[57.0,1.1],[56.4,0.0],[82.9,0.0]]]},
    {
      "tile_type": "hat",
      "kept_area_cm2": 361.3,
      "kept_share": 0.724,
      "small_cut": false,
      "walls": ["top"],
      "kept_shape_cm": [[[99.0,1.1],[105.0,1.1],[111.0,11.5],[108.0,16.7],[99.0,11.5],[90.0,16.7],[87.0,11.5],[81.0,11.5],[81.0,1.1],[82.9,0.0],[99.0,0.0]]]
    },
    {
      "tile_type": "hat",
      "kept_area_cm2": 479.2,
      "kept_share": 0.961,
      "small_cut": false,
      "walls": ["bottom"],
      "kept_shape_cm": [[[165.0,188.1],[171.0,188.1],[171.0,198.5],[162.0,203.7],[165.0,208.9],[164.4,210.0],[154.9,210.0],[153.0,208.9],[153.0,198.5],[147.0,198.5],[141.0,188.1],[144.0,182.9],[153.0,188.1],[162.0,182.9]]]
    },
    {
      "tile_type": "hat",
      "kept_area_cm2": 479.2,
      "kept_share": 0.961,
      "small_cut": false,
      "walls": ["bottom"],
      "kept_shape_cm": [[[144.0,193.3],[135.0,198.5],[135.0,208.9],[129.0,208.9],[128.4,210.0],[118.9,210.0],[117.0,208.9],[117.0,198.5],[111.0,198.5],[108.0,193.3],[117.0,188.1],[126.0,193.3],[129.0,188.1],[141.0,188.1]]]
    },
    {
      "tile_type": "mirrored_hat",
      "kept_area_cm2": 245.4,
      "kept_share": 0.492,
      "small_cut": false,
      "walls": ["bottom"],
      "kept_shape_cm": [[[147.0,198.5],[153.0,198.5],[153.0,208.9],[154.9,210.0],[128.4,210.0],[129.0,208.9],[135.0,208.9],[135.0,198.5],[144.0,193.3]]]
    },
    {"tile_type":"hat","kept_area_cm2":107.1,"kept_share":0.215,"small_cut":false,"walls":["bottom"],"kept_shape_cm":[[[117.0,208.9],[118.9,210.0],[105.6,210.0],[105.0,208.9],[111.0,198.5],[117.0,198.5]]]},
    {
      "tile_type": "hat",
      "kept_area_cm2": 243.4,
      "kept_share": 0.488,
      "small_cut": false,
      "walls": ["bottom"],
      "kept_shape_cm": [[[189.0,208.9],[187.1,210.0],[164.4,210.0],[165.0,208.9],[162.0,203.7],[171.0,198.5],[180.0,203.7],[183.0,198.5],[189.0,198.5]]]
    },
    {
      "tile_type": "hat",
      "kept_area_cm2": 245.4,
      "kept_share": 0.492,
      "small_cut": false,
      "walls": ["bottom"],
      "kept_shape_cm": [[[207.0,198.5],[207.0,208.9],[213.0,208.9],[213.6,210.0],[187.1,210.0],[189.0,208.9],[189.0,198.5],[195.0,198.5],[198.0,193.3]]]
    },
    {
      "tile_type": "hat",
      "kept_area_cm2": 459.6,
      "kept_share": 0.921,
      "small_cut": false,
      "walls": ["bottom"],
      "kept_shape_cm": [[[225.0,188.1],[225.0,198.5],[231.0,198.5],[237.0,208.9],[236.4,210.0],[226.9,210.0],[225.0,208.9],[223.1,210.0],[213.6,210.0],[213.0,208.9],[207.0,208.9],[207.0,198.5],[216.0,193.3],[213.0,188.1],[216.0,182.9]]]
    },
    {"tile_type":"hat","kept_area_cm2":8.8,"kept_share":0.018,"small_cut":true,"walls":["bottom"],"kept_shape_cm":[[[226.9,210.0],[223.1,210.0],[225.0,208.9]],[[243.0,210.0],[236.4,210.0],[237.0,208.9],[243.0,208.9]]]},
    {
      "tile_type": "hat",
      "kept_area_cm2": 361.3,
      "kept_share": 0.724,
      "small_cut": false,
      "walls": ["bottom"],
      "kept_shape_cm": [[[255.0,198.5],[261.0,198.5],[261.0,208.9],[259.1,210.0],[243.0,210.0],[243.0,208.9],[237.0,208.9],[231.0,198.5],[234.0,193.3],[243.0,198.5],[252.0,193.3]]]
    },
    {
      "tile_type": "hat",
      "kept_area_cm2": 465.1,
      "kept_share": 0.932,
      "small_cut": false,
      "walls": ["right"],
      "kept_shape_cm": [[[330.0,127.5],[324.0,131.0],[327.0,136.2],[321.0,146.6],[315.0,146.6],[315.0,136.2],[306.0,131.0],[309.0,125.8],[306.0,120.6],[315.0,115.4],[324.0,120.6],[327.0,115.4],[330.0,115.4]]]
    },
    {
      "tile_type": "hat",
      "kept_area_cm2": 465.1,
      "kept_share": 0.932,
      "small_cut": false,
      "walls": ["right"],
      "kept_shape_cm": [[[330.0,85.9],[324.0,89.4],[327.0,94.6],[321.0,105.0],[315.0,105.0],[315.0,94.6],[306.0,89.4],[309.0,84.2],[306.0,79.0],[315.0,73.8],[324.0,79.0],[327.0,73.8],[330.0,73.8]]]
    },
    {"tile_type":"hat","kept_area_cm2":90.9,"kept_share":0.182,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,103.3],[330.0,115.4],[327.0,115.4],[321.0,105.0],[324.0,99.8]]]},
    {"tile_type":"mirrored_hat","kept_area_cm2":67.5,"kept_share":0.135,"small_cut":true,"walls":["right"],"kept_shape_cm":[[[330.0,103.3],[324.0,99.8],[327.0,94.6],[324.0,89.4],[330.0,85.9]]]},
    {
      "tile_type": "hat",
      "kept_area_cm2": 374.1,
      "kept_share": 0.75,
      "small_cut": false,
      "walls": ["right"],
      "kept_shape_cm": [[[330.0,73.8],[327.0,73.8],[324.0,79.0],[315.0,73.8],[315.0,63.4],[309.0,63.4],[306.0,58.2],[315.0,53.0],[324.0,58.2],[327.0,53.0],[330.0,53.0]]]
    },
    {"tile_type":"hat","kept_area_cm2":306.8,"kept_share":0.615,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[297.0,1.1],[288.0,6.3],[291.0,11.5],[285.0,21.9],[279.0,21.9],[279.0,11.5],[270.0,6.3],[273.0,1.1],[272.4,0.0],[297.0,0.0]]]},
    {"tile_type":"hat","kept_area_cm2":94.3,"kept_share":0.189,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[273.0,1.1],[270.0,6.3],[261.0,1.1],[252.0,6.3],[249.0,1.1],[243.0,1.1],[243.0,0.0],[272.4,0.0]]]},
    {
      "tile_type": "hat",
      "kept_area_cm2": 417.9,
      "kept_share": 0.838,
      "small_cut": false,
      "walls": ["top"],
      "kept_shape_cm": [[[225.0,1.1],[234.0,6.3],[231.0,11.5],[234.0,16.7],[225.0,21.9],[216.0,16.7],[213.0,21.9],[207.0,21.9],[207.0,11.5],[216.0,6.3],[213.0,1.1],[213.6,0.0],[225.0,0.0]]]
    },
    {"tile_type":"hat","kept_area_cm2":50.6,"kept_share":0.101,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[243.0,1.1],[237.0,1.1],[234.0,6.3],[225.0,1.1],[225.0,0.0],[243.0,0.0]]]},
    {"tile_type":"hat","kept_area_cm2":6.8,"kept_share":0.014,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[213.0,1.1],[207.0,1.1],[207.0,0.0],[213.6,0.0]]]},
    {"tile_type":"mirrored_hat","kept_area_cm2":94.3,"kept_share":0.189,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[207.0,1.1],[201.0,1.1],[198.0,6.3],[189.0,1.1],[180.0,6.3],[177.0,1.1],[177.6,0.0],[207.0,0.0]]]},
    {"tile_type":"hat","kept_area_cm2":243.4,"kept_share":0.488,"small_cut":false,"walls":["top"],"kept_shape_cm":[[[177.0,1.1],[180.0,6.3],[171.0,11.5],[162.0,6.3],[159.0,11.5],[153.0,11.5],[153.0,1.1],[154.9,0.0],[177.6,0.0]]]},
    {"tile_type":"hat","kept_area_cm2":94.3,"kept_share":0.189,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[129.0,1.1],[126.0,6.3],[117.0,1.1],[108.0,6.3],[105.0,1.1],[99.0,1.1],[99.0,0.0],[128.4,0.0]]]},
    {"tile_type":"hat","kept_area_cm2":15.6,"kept_share":0.031,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[141.0,1.1],[129.0,1.1],[128.4,0.0],[141.6,0.0]],[[153.0,1.1],[151.1,0.0],[154.9,0.0]]]},
    {"tile_type":"hat","kept_area_cm2":43.8,"kept_share":0.088,"small_cut":true,"walls":["top"],"kept_shape_cm":[[[57.0,1.1],[54.0,6.3],[45.0,1.1],[45.0,0.0],[56.4,0.0]]]},
    {"tile_type":"hat","kept_area_cm2":374.1,"kept_share":0.75,"small_cut":false,"walls":["left"],"kept_shape_cm":[[[9.0,63.4],[18.0,68.6],[15.0,73.8],[18.0,79.0],[9.0,84.2],[0.0,79.0],[0.0,58.2],[3.0,53.0],[9.0,53.0]]]},
    {
      "tile_type": "hat",
      "kept_area_cm2": 306.8,
      "kept_share": 0.615,
      "small_cut": false,
      "walls": ["bottom"],
      "kept_shape_cm": [[[63.0,198.5],[72.0,203.7],[69.0,208.9],[69.6,210.0],[45.0,210.0],[45.0,208.9],[54.0,203.7],[51.0,198.5],[57.0,188.1],[63.0,188.1]]]
    },
    {
      "tile_type": "hat",
      "kept_area_cm2": 306.8,
      "kept_share": 0.615,
      "small_cut": false,
      "walls": ["bottom"],
      "kept_shape_cm": [[[99.0,198.5],[108.0,203.7],[105.0,208.9],[105.6,210.0],[81.0,210.0],[81.0,208.9],[90.0,203.7],[87.0,198.5],[93.0,188.1],[99.0,188.1]]]
    },
    {
      "tile_type": "mirrored_hat",
      "kept_area_cm2": 417.9,
      "kept_share": 0.838,
      "small_cut": false,
      "walls": ["bottom"],
      "kept_shape_cm": [[[72.0,193.3],[81.0,188.1],[90.0,193.3],[87.0,198.5],[90.0,203.7],[81.0,208.9],[81.0,210.0],[69.6,210.0],[69.0,208.9],[72.0,203.7],[63.0,198.5],[63.0,188.1],[69.0,188.1]]]
    }
  ]
}
```
