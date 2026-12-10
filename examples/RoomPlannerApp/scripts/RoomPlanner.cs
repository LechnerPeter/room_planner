using Godot;
using RoomPlanning;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Tilings;
using Tilings.Penrose;
using Pattern = RoomPlanning.PatternKind;

// Room Planner - an app of its own (Room Planner.exe, once exported), the example
// that comes with the Tilings and RoomPlanning packages: it takes its patterns and
// tilings from them, converting between their System.Numerics vectors and Godot's
// where the two meet (see TilingBridge). Lays a real floor of one or two tile
// types - oak and walnut to start with, or any of ten woods (photos of real wood, in
// colors of your choosing) - into a room, in centimetres (1 world unit = 1 cm): a
// rectangle of a given size, or any outline of straight walls, drawn and edited with
// the mouse (see Room outline).
// The pattern - Penrose's rhombi, or his kites and darts, Ammann-Beenker's squares
// and rhombi, the "hat" einstein, or one of parquet's classic lays: herringbone,
// chevron, straight, basket weave, ladder or windmill (see FloorPatterns) - covers
// the room plus a margin of padding all round, and can be slid and turned under the
// room's walls to choose where it gets cut; every change updates what it takes:
// whole tiles, tiles that need cutting to fit along a wall - or short of it, by an
// expansion gap - and awkwardly small cut pieces. The planner can look for where to
// slide it for the fewest of those (see Finding a good position), and reckons the
// skirting boards, too.
//
// Unlike the game's boards, the Penrose rhombi are a true Penrose tiling (see
// PenroseGenerator.GenuineGamma), so every tile can be turned to obey the matching
// rules (see PenroseTileRules). The automatic orientation now and then leaves a few
// that don't; they're outlined, and can be fixed by hand just as in the game's
// Penrose View. Each fix is kept as a change to the endless pattern itself (see
// TileEdit), so it survives the pattern being slid, turned or rebuilt - and the
// planner being closed. A whole plan can be saved under a name, to load back
// exactly as it was (see Saved layouts).
//
// A plan can have several rooms side by side on one canvas, each with a pattern,
// tiles and everything of its own - one worked on at a time, a click away (see
// Rooms) - and what they all take, added up. The window has a bar of menus and the
// rooms along its top, what makes the floor in a panel at the left, what it takes at
// the right (see Panel).
public partial class RoomPlanner : Node2D {
	private const string ConfigPath = "user://room_planner.cfg";
	private const string ExportDir = "user://room_plans";
	private const string LayoutsDir = "user://room_layouts";
	private const string AppName = "Room Planner";

	// The panels round the floor: the bar along the top, the design panel at the left
	// and the shopping panel at the right, and the floor's room left between them.
	private const float TopBarHeight = 44.0f;
	private const float LeftWidth = 330.0f;
	private const float RightWidth = 300.0f;
	private const float StatusBarHeight = 30.0f; // what the bar over the floor's foot takes, about

	// This app's user:// folder is named after the project ("Room Planner"), but the
	// planner began life inside the game "Squidy Defence", and its rooms, saved layouts
	// and exported plans still lie in that game's folder. On the first start here they're
	// copied over (see MigrateLegacyData). The game's folder is a sibling of this one;
	// its name is a project setting, so a test can point it at a sandbox.
	private const string LegacyDirSetting = "room_planner/legacy_user_dir_name";
	private const string LegacyDirDefault = "Squidy Defence";

	// A press that moves less than this far on screen before it's released is a click.
	private const float ClickSlop = 5.0f;

	private const float MinZoom = 0.1f;
	private const float MaxZoom = 12.0f;
	private const float ZoomStep = 1.1f;

	// Drawing and editing the room's outline: how near (on screen) the pointer has to
	// be to grab a corner, or to close the outline on its first corner, and to line a
	// corner up with another's x or y. Walls within AngleSnap degrees of a multiple of
	// 45 are snapped to it.
	private const float GrabPixels = 10.0f;
	private const float AlignPixels = 8.0f;
	private const float AngleSnap = 5.0f;

	private static readonly Color Background = new Color(0.08f, 0.1f, 0.14f);
	private static readonly Color PaddingBackground = new Color(0.12f, 0.14f, 0.19f);
	private static readonly Color Oak = new Color(0.84f, 0.67f, 0.44f);    // the thick tiles' starting color
	private static readonly Color Walnut = new Color(0.38f, 0.25f, 0.17f); // the thin tiles'
	private static readonly Color Joint = new Color(0.1f, 0.07f, 0.05f, 0.9f);
	private static readonly Color Wall = new Color(0.95f, 0.95f, 0.97f);
	private static readonly Color SmallCutTint = new Color(1.0f, 0.25f, 0.2f, 0.55f);
	private static readonly Color HoverOutline = new Color(1.0f, 0.85f, 0.3f);
	private static readonly Color RuleBreakerOutline = new Color(1.0f, 1.0f, 0.0f, 0.95f); // as in the game's Penrose View
	private static readonly Color ArcRed = new Color(1.0f, 0.25f, 0.25f, 0.8f);
	private static readonly Color ArcBlue = new Color(0.35f, 0.5f, 1.0f, 0.8f);
	private static readonly Color Draft = new Color(1.0f, 0.8f, 0.25f); // an outline being drawn, and the handles of one being edited

	// The panels' colors (see UiTheme): darker than the floor's background along the
	// top, a shade lighter at the sides, each section a card lighter again - and a
	// warm wood tone for titles and what's picked.
	private static readonly Color UiBar = new Color(0.06f, 0.075f, 0.105f);
	private static readonly Color UiPanel = new Color(0.1f, 0.118f, 0.158f);
	private static readonly Color UiCard = new Color(0.135f, 0.155f, 0.2f);
	private static readonly Color UiCardTitle = new Color(0.163f, 0.187f, 0.24f);
	private static readonly Color UiLine = new Color(0.22f, 0.25f, 0.32f);
	private static readonly Color UiField = new Color(0.07f, 0.085f, 0.115f);
	private static readonly Color UiButton = new Color(0.2f, 0.228f, 0.29f);
	private static readonly Color UiText = new Color(0.9f, 0.91f, 0.94f);
	private static readonly Color UiMuted = new Color(0.64f, 0.67f, 0.75f);
	private static readonly Color Accent = new Color(0.96f, 0.72f, 0.4f);

	// How much darker than its wood's color a tile can come out - no two pieces of
	// wood are quite alike.
	private const float WoodShadeSpread = 0.08f;

	// Where a wood photo's colors start easing towards white rather than going on
	// growing (see Shoulder).
	private const float ShoulderStart = 0.8f;

	// What the mouse does to the room, if anything (see Room outline, and Moving a room
	// on the canvas).
	private enum RoomTool {
		None,
		Draw, // clicks out a new outline, corner by corner
		Edit, // drags the outline's corners, adds and takes them away
		Move, // drags the room about the canvas
	}

	// One tile as laid on the floor, in world space.
	private sealed class FloorTile {
		public int BoardId;                                         // its tile in _planner.Board.Tiles
		public int Type;                                            // 0 or 1 (see Pattern)
		public Vector2[] Corners;
		public Placement Placement;
		public Vector2[][] InsideParts = Array.Empty<Vector2[]>(); // a cut tile's piece(s) inside the room
		public float Area;
		public float InsideArea;
		public bool IsSmallCut => Placement == Placement.Cut && InsideArea < Area * PlanLimits.SmallCutShare;
		public Vector2 PatternCenter;    // where it is in the endless pattern (see RoomPlan.ToPattern)
		public Transform2D WoodUv;       // takes a world point to its spot on the wood photo (see LayWood)
		public float WoodShade = 1.0f;
	}

	// A wood on offer: a photo of real veneer (see res://textures/wood/CREDITS.txt),
	// and the wood's own color, finished - which a tile type takes on when it's made of
	// the wood, to shade as it likes after.
	private sealed class Species {
		public string Key;     // in settings and the export
		public string Name;    // in the panel's lists - and, once chosen, the tile type's material
		public string Path;    // the photo
		public float SizeCm;   // the width of wood the photo shows - they're square
		public bool GrainDown; // the grain runs down the photo, else across it
		public Color Color;
	}

	private static readonly Species[] Woods = {
		new Species { Key = "ash", Name = "Ash", Path = "res://textures/wood/ash.jpg", SizeCm = 100.0f, Color = new Color(0.8f, 0.7f, 0.54f) },
		new Species { Key = "bamboo", Name = "Bamboo", Path = "res://textures/wood/bamboo.jpg", SizeCm = 100.0f, Color = new Color(0.85f, 0.71f, 0.48f) },
		new Species { Key = "cherry", Name = "Cherry", Path = "res://textures/wood/cherry.jpg", SizeCm = 100.0f, Color = new Color(0.72f, 0.45f, 0.3f) },
		new Species { Key = "maple", Name = "Maple", Path = "res://textures/wood/maple.jpg", SizeCm = 100.0f, Color = new Color(0.89f, 0.8f, 0.64f) },
		new Species { Key = "oak", Name = "Oak", Path = "res://textures/wood/oak.jpg", SizeCm = 183.0f, GrainDown = true, Color = Oak },
		new Species { Key = "olive", Name = "Olive", Path = "res://textures/wood/olive.jpg", SizeCm = 100.0f, Color = new Color(0.83f, 0.7f, 0.52f) },
		new Species { Key = "rosewood", Name = "Rosewood", Path = "res://textures/wood/rosewood.jpg", SizeCm = 100.0f, Color = new Color(0.45f, 0.25f, 0.16f) },
		new Species { Key = "sapele", Name = "Sapele", Path = "res://textures/wood/sapele.jpg", SizeCm = 100.0f, Color = new Color(0.58f, 0.34f, 0.22f) },
		new Species { Key = "teak", Name = "Teak", Path = "res://textures/wood/teak.jpg", SizeCm = 100.0f, Color = new Color(0.66f, 0.47f, 0.29f) },
		new Species { Key = "walnut", Name = "Walnut", Path = "res://textures/wood/walnut.jpg", SizeCm = 100.0f, Color = Walnut },
	};

	// Each tile type's wood to start with - and in plans from before there was a
	// choice.
	private static readonly string[] StartingWoods = { "oak", "walnut" };

	// The wood of that key - or the type's starting wood, if there's none.
	private static Species WoodNamed(string key, int type) =>
		Woods.FirstOrDefault(species => species.Key == key) ?? Woods.First(species => species.Key == StartingWoods[type]);

	// A wood's photo, loaded (see LoadPhoto).
	private sealed class Photo {
		public int Width, Height; // in pixels
		public byte[] Pixels;     // 3 bytes a pixel (red, green, blue), then its mipmaps
		public long[][] Counts;   // for each channel, how many of the photo's pixels have each value
	}

	// A tile type's wood as drawn: its species' photo, shaded to the type's color.
	private sealed class Wood {
		public Species Species;
		public byte[] Shaded;       // Tinted's work space, kept rather than made anew for every color
		public ImageTexture Texture;
		public Photo TexturePhoto;  // the photo Texture was made from,
		public Color TextureColor;  // and the color it was made in
	}

	// Which way the grain runs on each tile.
	private enum Grain {
		Sides,        // along a pair of sides - how tiles cut from a plank come out
		LongDiagonal, // from one sharp corner to the other
	}

	// One room of the plan (see Rooms), where it is on the canvas. The room being worked
	// on has its plan in the settings below; the others keep theirs here, as WriteState
	// writes it, with how a search for a good position left it - and what they're drawn
	// from meanwhile (see DrawRoomView): their floor as laid, their walls, their woods.
	private sealed class Room {
		public string Name;
		public string LayoutName = ""; // the saved layout it was last saved as or loaded from
		public ConfigFile State;       // its plan, while another room is worked on
		public Vector2 Position;       // its frame's origin on the canvas, in cm
		public Vector2? SearchedFrom;
		public string SearchMessage = SearchHint;
		public RoomSummary Summary;    // what it takes, for the shopping panel's All rooms
		public Wood[] Woods;           // its tile types' woods, tinted its colors - each room has its own
		public Node2D View;            // draws it while another room is worked on
		public FloorTile[] Floor = Array.Empty<FloorTile>(); // its tiles inside the walls, as last laid
		public Vector2[] Outline = Array.Empty<Vector2>();
		public Color[] TileColors = { Oak, Walnut };
		public bool ShowWood = true;
	}

	// The plan, in cm and degrees - kept between sessions (see LoadSettings) - and what
	// lays it out: the room's outlines, the pattern and the floor (see FloorPlanner). The
	// plan's Vector2s are System.Numerics': the Godot-typed views below (PatternOffset
	// and the like) are what the rest of this class works with.
	private RoomPlan _plan = new RoomPlan();
	private FloorPlanner _planner;

	public RoomPlanner() {
		_planner = new FloorPlanner(_plan);
	}

	// Where in the endless pattern the room's Anchor sits - PenroseGenerator's
	// cutoutCenter. Sliding the pattern moves this.
	private Vector2 PatternOffset {
		get => _plan.PatternOffset.ToGodot();
		set => _plan.PatternOffset = value.ToNumerics();
	}

	// The outline drawn, kept while the room's a rectangle, too, for switching back; and
	// the point of it the pattern is laid from (see Anchor).
	private Vector2[] DrawnCorners {
		get => _plan.DrawnCorners.ToGodot();
		set => _plan.DrawnCorners = value.ToNumerics();
	}

	private Vector2 DrawnAnchor {
		get => _plan.DrawnAnchor.ToGodot();
		set => _plan.DrawnAnchor = value.ToNumerics();
	}

	// Each tile type's color, as Godot has it.
	private Color[] TypeColors => _plan.Tiles.Select(tile => new Color(tile.Color.R, tile.Color.G, tile.Color.B, tile.Color.A)).ToArray();

	private void SetColor(int type, Color color) => _plan.Tiles[type].Color = new TileColor(color.R, color.G, color.B, color.A);

	// What each tile type is made of - for the export's shopping data.
	private string[] Materials => _plan.Tiles.Select(tile => tile.Name).ToArray();

	private bool _showRules = true;
	private bool _showWood = true;
	private Grain _grain = Grain.Sides;

	// The room being worked on's woods - its Room's.
	private Wood[] _woods = NewWoods();

	// Each wood's photo once it's been wanted - null if it couldn't be loaded.
	private readonly Dictionary<Species, Photo> _photos = new Dictionary<Species, Photo>();

	// The saved layout last saved or loaded ("" for none) - see Saved layouts.
	private string _layoutName = "";

	// The plan's rooms, and which of them is being worked on (see Rooms) - at least one.
	private readonly List<Room> _rooms = new List<Room>();
	private int _current;
	private int _hoveredRoom = -1; // another room, under the pointer

	// The canvas the rooms are on: the planner itself sits at the room being worked
	// on's Position, and draws it; _world, at the canvas's origin, holds the nodes that
	// draw the others (see DrawRoomView); _paddingLayer, under them, draws what's past
	// the walls of the room being worked on (see DrawPadding).
	private Node2D _world;
	private Node2D _paddingLayer;
	private float _viewsZoom; // the zoom the other rooms were last drawn at

	// Moving the room being worked on (RoomTool.Move): where it was, and the pointer, as
	// the drag began.
	private bool _movingRoom;
	private Vector2 _moveFrom;
	private Vector2 _movePointer;

	// A new room's plan: the planner's own, as it starts before any plan's loaded.
	private ConfigFile _defaultState;

	private readonly List<FloorTile> _floor = new List<FloorTile>();
	private bool _dirty = true;
	private int _hovered = -1; // _floor index

	// The room as last laid out (see UpdateRoomGeometry, the planner's Geometry in Godot's
	// vectors): its outline, the outline the
	// floor is laid to - the room's, pulled in by the expansion gap - and the room's
	// grown by the padding; their bounds and areas.
	private Vector2[] _roomOutline = Array.Empty<Vector2>();
	private Vector2[] _layOutline = Array.Empty<Vector2>();
	private Vector2[] _paddedOutline = Array.Empty<Vector2>();
	private Rect2 _roomBounds, _layBounds, _paddedBounds;
	private float _roomArea, _layArea, _paddedArea;

	// Finding a good position (see Finding a good position): the search under way, if
	// any; where the last search that moved the pattern moved it from, for Put back;
	// and a word on how it went.
	private PositionSearch _search;
	private Vector2? _searchedFrom;
	private string _searchMessage = SearchHint;

	// Drawing and editing the outline (see Room outline).
	private RoomTool _roomTool = RoomTool.None;
	private readonly List<Vector2> _draft = new List<Vector2>(); // the corners clicked so far while drawing
	private string _typedLength = "";                             // a wall's length being typed while drawing
	private Vector2 _draftPoint;                                  // where the next corner would go
	private int _grabbed = -1;                                    // the corner being dragged
	private int _hoveredHandle = -1;                              // a corner (0 to n - 1), or a wall's middle (n to 2n - 1)

	private Camera2D _camera;
	private MouseButton _pressedButton = MouseButton.None;
	private Vector2 _pressPosition;
	private bool _pressMoved;
	private int _pressedRoom = -1; // another room the press began on

	private CanvasLayer _panelLayer;
	private Control _leftPanel;
	private Control _rightPanel;
	private ScrollContainer _leftScroll;
	private ScrollContainer _rightScroll;
	private Control _canvasArea; // the floor's room between the panels, for what's shown over it
	private TabBar _tabs;
	private bool _syncingTabs;   // while _tabs is made to match the rooms, rather than picked from
	private PopupMenu _roomMenu;
	private PopupMenu _savedMenu;
	private PopupMenu _openMenu;
	private PopupMenu _deleteMenu;
	private PopupMenu _viewMenu;
	private readonly List<string> _savedPaths = new List<string>(); // the file behind each of _openMenu's and _deleteMenu's items
	private LineEdit _roomNameField;
	private CheckBox _showWoodBox;
	private CheckBox _showRulesBox;
	private VBoxContainer _allRoomsBox;
	private string _allRoomsShown = ""; // what _allRoomsBox shows, to make it afresh only when that changes
	private Label _message;             // over the floor's foot: how the last thing done went
	private string _lastMessage = "";
	private bool _leftShown = true;
	private bool _rightShown = true;
	private readonly HashSet<string> _folded = new HashSet<string>(); // the panels' cards folded away, by title
	private Label _toolHint;
	private ConfirmationDialog _confirm;
	private Action _confirmed; // what _confirm's OK does
	private Label _shapeInfo;
	private Button _searchButton;
	private Button _putBackButton;
	private Label _searchInfo;
	private readonly ColorPickerButton[] _colorPickers = new ColorPickerButton[2];
	private readonly LineEdit[] _materialFields = new LineEdit[2];
	private Label _woodNote;
	private Label _skirtingInfo;
	private readonly ColorRect[] _swatches = new ColorRect[2];
	private Button _drawButton;
	private Button _editButton;
	private Button _moveButton;
	private readonly SpinBox[] _positionFields = new SpinBox[2]; // where the room is on the canvas: x and y
	private GridContainer _cornerGrid;
	private Label _roomInfo;
	private Label _rotationLabel;
	private HSlider _rotationSlider;
	private Label _ruleInfo;
	private Label _status;
	private readonly Dictionary<string, Label> _countLabels = new Dictionary<string, Label>();
	private Label _ratioInfo;
	private Label _summary;
	private Label _hoverInfo; // over the floor's foot: the tile under the pointer, or what the mouse does

	public override void _Ready() {
		TilingBridge.Init();
		GetWindow().Title = AppName;
		// Rooms from the game's folder, if this is the first start here - before the
		// settings are read, as they may be what's copied.
		string migrated = MigrateLegacyData();
		// A new room starts as the planner does before any plan's loaded.
		_defaultState = new ConfigFile();
		WriteState(_defaultState);
		LoadSettings();
		// The wood photos are drawn mipmapped, so they don't shimmer zoomed out, and
		// repeat past their edges - they tile seamlessly. Each is loaded when it's
		// first wanted (see PhotoOf).
		TextureFilter = TextureFilterEnum.LinearWithMipmaps;
		TextureRepeat = TextureRepeatEnum.Enabled;
		// The canvas's background, behind everything, wherever the view goes.
		var backdrop = new CanvasLayer { Layer = -1 };
		AddChild(backdrop);
		var background = new ColorRect { Color = Background, MouseFilter = Control.MouseFilterEnum.Ignore };
		background.SetAnchorsPreset(Control.LayoutPreset.FullRect);
		backdrop.AddChild(background);
		_paddingLayer = new Node2D { ZIndex = -6 };
		_paddingLayer.Draw += DrawPadding;
		AddChild(_paddingLayer);
		_world = new Node2D();
		AddChild(_world);
		_camera = new Camera2D();
		AddChild(_camera);
		_camera.MakeCurrent();
		PlaceRoom(CurrentRoom.Position, keepView: false);
		_confirm = new ConfirmationDialog { Title = AppName, DialogAutowrap = true, MinSize = new Vector2I(380, 0) };
		_confirm.Confirmed += () => {
			Action confirmed = _confirmed;
			_confirmed = null;
			confirmed?.Invoke();
		};
		_confirm.Canceled += () => _confirmed = null;
		_confirm.Theme = UiTheme();
		AddChild(_confirm);
		BuildPanel();
		Regenerate();
		PrepareRooms();
		FitAll();
		Resettle(); // what's to undo starts here
		if (migrated != null)
			ShowStatus(migrated);
	}

	public override void _ExitTree() => SaveSettings();

	public override void _Process(double delta) {
		// A search for a good position is for the plan as it was when it started.
		if (_dirty && _search != null)
			StopSearch("Stopped: the plan changed while searching.");
		if (_dirty)
			Regenerate();
		if (_search != null)
			StepSearch();
		if (_showWood) {
			for (int type = 0; type < 2; type++)
				UpdateWood(_woods[type], TypeColors[type]);
		}
		// The other rooms' lines and names are kept a fixed size on screen.
		if (_camera.Zoom.X != _viewsZoom) {
			_viewsZoom = _camera.Zoom.X;
			UpdateRoomViews();
		}
		// What's changed lately, kept as a step to undo (see Undo and redo).
		_sinceSettled += delta;
		if (_sinceSettled >= SettleSeconds) {
			_sinceSettled = 0.0;
			SettleStep();
		}
	}

	private void UpdateRoomGeometry() {
		_planner.UpdateGeometry();
		SyncGeometry();
	}

	// The room's outlines as the planner has worked them out, in Godot's vectors.
	private void SyncGeometry() {
		RoomGeometry geometry = _planner.Geometry;
		_roomOutline = geometry.Room.ToGodot();
		_roomArea = geometry.RoomArea;
		_roomBounds = geometry.Bounds.ToGodot();
		// With no gap the floor is laid to the walls themselves: the very same outline,
		// which the code can tell by it being one array (the package hands back the room's
		// own when there is no gap to take off it).
		_layOutline = ReferenceEquals(geometry.Lay, geometry.Room) ? _roomOutline : geometry.Lay.ToGodot();
		_layArea = geometry.LayArea;
		_layBounds = geometry.LayBounds.ToGodot();
		_paddedOutline = geometry.Padded.ToGodot();
		_paddedArea = geometry.PaddedArea;
		_paddedBounds = geometry.PaddedBounds.ToGodot();
	}

	private static Vector2 Average(Vector2[] points) => FloorPlanner.Average(points.ToNumerics()).ToGodot();

	// --- The pattern ----------------------------------------------------------------

	// Rebuilds everything from the settings.
	private void Regenerate() {
		_dirty = false;
		_planner.Regenerate();
		SyncGeometry();
		Refresh();
	}

	// After the planner has laid the floor afresh: it's shown - with the wood cut for it,
	// what it takes and the rest.
	private void Refresh() {
		SyncFloor();
		LayWood();
		UpdateCounts();
		UpdateRuleInfo();
		UpdateHover();
		UpdateAllRooms();
		UpdatePositionFields(); // its edges move as its walls do
		Redraw();
	}

	// The planner's floor as the tiles this class draws: the same, in Godot's vectors, and
	// with a place for each one's wood.
	private void SyncFloor() {
		_floor.Clear();
		_hovered = -1;
		foreach (LaidTile laid in _planner.Floor.Tiles)
			_floor.Add(Shown(laid));
	}

	private static FloorTile Shown(LaidTile laid) => new FloorTile {
		BoardId = laid.BoardId,
		Type = laid.Type,
		Corners = laid.Corners.ToGodot(),
		Placement = laid.Placement,
		InsideParts = laid.InsideParts.Select(part => part.ToGodot()).ToArray(),
		Area = laid.Area,
		InsideArea = laid.InsideArea,
		PatternCenter = laid.PatternCenter.ToGodot(),
	};

	// The box round some corners.
	private static Rect2 BoundsOf(Vector2[] corners) => RoomOutline.BoundsOf(corners.ToNumerics()).ToGodot();

	// --- Wood -----------------------------------------------------------------------

	// Cuts each tile's piece of wood: from a random spot on its type's photo, with the
	// grain running the chosen way - either way round - and a slightly random shade.
	// The randomness comes from where the tile is in the pattern, so a tile keeps its
	// piece of wood as the pattern is slid or turned.
	private void LayWood() {
		foreach (FloorTile tile in _floor) {
			Species wood = _woods[tile.Type].Species;
			uint random = Seed(tile.PatternCenter);
			Vector2 grain = GrainDirection(tile.Corners);
			if (NextRandom(ref random) < 0.5f)
				grain = -grain;
			// Turns the tile's grain onto the photo's, and scales centimetres to the
			// photo's width (texture coordinates run 0-1 across it).
			float turn = (wood.GrainDown ? Mathf.Pi / 2.0f : 0.0f) - grain.Angle();
			Vector2 x = Vector2.FromAngle(turn) / wood.SizeCm;
			Vector2 y = new Vector2(-x.Y, x.X);
			Vector2 spot = new Vector2(NextRandom(ref random), NextRandom(ref random));
			Vector2 center = Average(tile.Corners);
			tile.WoodUv = new Transform2D(x, y, spot - x * center.X - y * center.Y);
			tile.WoodShade = 1.0f - WoodShadeSpread * NextRandom(ref random);
		}
	}

	// The way the grain runs on a tile with these corners, as a unit vector: along its
	// longest side - and where it has several that aren't parallel (a rhombus's four,
	// a kite's two long ones), the one that leaves its sharpest corner on the same
	// hand every time, as when all the tiles are cut from planks alike; on a square,
	// whichever is nearest the pattern's own x axis - or along its long diagonal,
	// joining its two corners furthest apart.
	private Vector2 GrainDirection(Vector2[] corners) {
		int n = corners.Length;
		if (_grain == Grain.LongDiagonal) {
			Vector2 farthest = corners[1] - corners[0];
			for (int i = 0; i < n; i++) {
				for (int j = i + 1; j < n; j++) {
					if ((corners[j] - corners[i]).Length() > farthest.Length() + 0.001f)
						farthest = corners[j] - corners[i];
				}
			}
			return farthest.Normalized();
		}
		var sides = new Vector2[n];
		float longest = 0.0f;
		for (int i = 0; i < n; i++) {
			sides[i] = corners[(i + 1) % n] - corners[i];
			longest = Mathf.Max(longest, sides[i].Length());
		}
		bool IsLongest(int side) => sides[(side + n) % n].Length() > longest * 0.999f;
		Vector2 first = sides[Enumerable.Range(0, n).First(IsLongest)];
		if (Enumerable.Range(0, n).Where(IsLongest).All(i => Mathf.Abs(sides[i].Normalized().Cross(first.Normalized())) < 0.001f))
			return first.Normalized();

		// The sharpest corner between two longest sides - the first, where it has two
		// alike (a rhombus) - and the side leaving it on the same hand every time.
		int sharp = -1, between = 0;
		float sharpest = float.PositiveInfinity;
		bool alike = true;
		for (int i = 0; i < n; i++) {
			if (!IsLongest(i - 1) || !IsLongest(i))
				continue;
			between++;
			float angle = Mathf.Pi - sides[(i + n - 1) % n].AngleTo(sides[i]);
			if (sharp >= 0 && Mathf.Abs(angle - sharpest) > 0.001f)
				alike = false;
			if (angle < sharpest - 0.001f) {
				sharp = i;
				sharpest = angle;
			}
		}
		if (alike && between == n) {
			// Every corner alike: the side nearest the pattern's x axis (either way
			// along it), the one at 45 rather than 135 degrees on a square turned so.
			float axis = Mathf.DegToRad(_plan.RotationDegrees);
			return sides.OrderBy(side => Mathf.PosMod(side.Angle() - axis + 0.0001f, Mathf.Pi)).First().Normalized();
		}
		Vector2 next = sides[sharp];
		Vector2 previous = -sides[(sharp + n - 1) % n];
		return (next.Cross(previous) > 0.0f ? next : previous).Normalized();
	}

	// A tile's own random numbers, from where it is in the pattern - snapped to a
	// twentieth of an edge (tiles' centers are over half an edge apart) so that the
	// rounding as the pattern is slid doesn't change them.
	private static uint Seed(Vector2 patternPoint) {
		uint x = (uint)Mathf.RoundToInt(patternPoint.X * 20.0f);
		uint y = (uint)Mathf.RoundToInt(patternPoint.Y * 20.0f);
		return Mix(x * 0x9E3779B1u ^ Mix(y + 0x632BE5ABu));
	}

	// A random number in [0, 1), moving `state` on.
	private static float NextRandom(ref uint state) {
		state = Mix(state + 0x9E3779B9u);
		return (state >> 8) / 16777216.0f;
	}

	// Scrambles the bits of a number (a hash finalizer).
	private static uint Mix(uint value) {
		value ^= value >> 16;
		value *= 0x7FEB352Du;
		value ^= value >> 15;
		value *= 0x846CA68Bu;
		value ^= value >> 16;
		return value;
	}

	// A wood's photo, loaded the first time it's wanted; null if it can't be.
	private Photo PhotoOf(Species wood) {
		if (!_photos.TryGetValue(wood, out Photo photo))
			_photos[wood] = photo = LoadPhoto(wood.Path);
		return photo;
	}

	// Straight from the file, which is kept as it is rather than imported (see
	// res://textures/wood/CREDITS.txt) - the planner makes its own textures from it.
	private static Photo LoadPhoto(string path) {
		byte[] bytes = FileAccess.GetFileAsBytes(path);
		var image = new Image();
		if (bytes.Length == 0 || image.LoadJpgFromBuffer(bytes) != Error.Ok) {
			GD.PushWarning($"Room Planner: couldn't load the wood photo {path} - its tiles keep their plain color.");
			return null;
		}
		image.Convert(Image.Format.Rgb8);
		// The mipmaps are made once, here, and shaded along with the photo (see
		// Tinted) - near enough the same as making them from each shaded photo, and
		// quicker while a color is being dragged.
		image.GenerateMipmaps();
		var photo = new Photo {
			Width = image.GetWidth(),
			Height = image.GetHeight(),
			Pixels = image.GetData(),
			Counts = new[] { new long[256], new long[256], new long[256] },
		};
		for (int i = 0; i < 3 * photo.Width * photo.Height; i += 3) {
			photo.Counts[0][photo.Pixels[i]]++;
			photo.Counts[1][photo.Pixels[i + 1]]++;
			photo.Counts[2][photo.Pixels[i + 2]]++;
		}
		return photo;
	}

	// Remakes a tile type's wood texture if its wood or its color has changed since it
	// was made - or drops it, for a wood whose photo can't be loaded.
	private void UpdateWood(Wood wood, Color color) {
		Photo photo = PhotoOf(wood.Species);
		if (photo == wood.TexturePhoto && (photo == null || wood.TextureColor == color))
			return;
		if (photo == null) {
			wood.Texture = null;
		}
		else {
			if (wood.Shaded?.Length != photo.Pixels.Length)
				wood.Shaded = new byte[photo.Pixels.Length];
			Image image = Tinted(photo, color, wood.Shaded);
			// A texture only takes an image of its own size.
			if (wood.Texture == null || wood.TexturePhoto == null || wood.TexturePhoto.Width != photo.Width || wood.TexturePhoto.Height != photo.Height)
				wood.Texture = ImageTexture.CreateFromImage(image);
			else
				wood.Texture.Update(image);
		}
		wood.TexturePhoto = photo;
		wood.TextureColor = color;
		Redraw();
	}

	// The photo in another color, made in `shaded` (as big as the photo's pixels):
	// each channel scaled up or down until its average is the color's, easing off
	// towards white rather than clipping - like the same wood stained darker or
	// bleached lighter, its grain kept.
	private static Image Tinted(Photo photo, Color color, byte[] shaded) {
		double total = (double)photo.Width * photo.Height;
		var levels = new byte[3][];
		for (int channel = 0; channel < 3; channel++) {
			long[] counts = photo.Counts[channel];
			float Mean(float scale) {
				double sum = 0.0;
				for (int value = 0; value < 256; value++)
					sum += counts[value] * Shoulder(value / 255.0f * scale);
				return (float)(sum / total);
			}
			// The average only grows with the scale, so halve the range it's in
			// until it's found.
			float target = Mathf.Clamp(color[channel], 0.0f, 1.0f);
			float low = 0.0f, high = 64.0f;
			for (int step = 0; step < 32; step++) {
				float middle = (low + high) / 2.0f;
				if (Mean(middle) < target)
					low = middle;
				else
					high = middle;
			}
			float found = (low + high) / 2.0f;
			levels[channel] = new byte[256];
			for (int value = 0; value < 256; value++)
				levels[channel][value] = (byte)Mathf.RoundToInt(255.0f * Shoulder(value / 255.0f * found));
		}
		byte[] pixels = photo.Pixels;
		byte[] red = levels[0], green = levels[1], blue = levels[2];
		for (int i = 0; i < pixels.Length; i += 3) {
			shaded[i] = red[pixels[i]];
			shaded[i + 1] = green[pixels[i + 1]];
			shaded[i + 2] = blue[pixels[i + 2]];
		}
		return Image.CreateFromData(photo.Width, photo.Height, true, Image.Format.Rgb8, shaded);
	}

	// Leaves a color value alone up to ShoulderStart, then eases it towards 1 without
	// ever getting there.
	private static float Shoulder(float value) =>
		value <= ShoulderStart ? value : ShoulderStart + (1.0f - ShoulderStart) * (1.0f - Mathf.Exp(-(value - ShoulderStart) / (1.0f - ShoulderStart)));

	// --- Hand fixes -----------------------------------------------------------------

	// Penrose View's left click: turns the tile round (180 degrees) - same shape, same
	// place, but its two decorated corners swap, and so do the rules its sides follow.
	private void TurnTileAt(Vector2 world) {
		int id = BoardTileAt(world);
		if (id < 0)
			return;
		if (_planner.TurnTile(id))
			Refresh();
		ShowStatus($"Turned the tile round - {RuleBreakersOnShow()} tile(s) break the rules.");
	}

	// Penrose View's right click: rotates the circle of three tiles (two thin, one
	// thick) at one of the clicked tile's corners - re-lays them the other way round in
	// the hexagon they fill (see PenroseTiling.TryFlipCircleTriplet).
	private void RotateCircleAt(Vector2 world) {
		int id = BoardTileAt(world);
		if (id < 0)
			return;
		bool rotated = _planner.RotateCircle(id);
		if (rotated)
			Refresh();
		ShowStatus(rotated
			? $"Rotated the circle - {RuleBreakersOnShow()} tile(s) break the rules."
			: "No circle of three tiles to rotate at that tile.");
	}

	// Penrose View's "try every" buttons, tried only where tiles break the rules (see
	// PenroseTiling.TryFlipAllCircleTriplets' onlyTouching).
	private void RunPass(Func<HashSet<int>, int> pass, string done) {
		int changed = _planner.RunPass(pass);
		if (changed > 0)
			Refresh();
		ShowStatus($"{string.Format(done, changed)} - {RuleBreakersOnShow()} tile(s) still break the rules.");
	}

	private void UndoFix() {
		if (!_planner.UndoLastFix())
			return;
		_dirty = true;
		ShowStatus("Took back the last fix.");
	}

	// --- Drawing ------------------------------------------------------------------

	// The room being worked on, over the other rooms: its floor inside the walls, the
	// walls, and what's being done to it. What's past its walls is drawn under the
	// other rooms (see DrawPadding), so that it never hides one alongside.
	public override void _Draw() {
		float pixel = 1.0f / _camera.Zoom.X;
		Color[] colors = TypeColors;
		foreach (FloorTile tile in _floor) {
			if (tile.Placement == Placement.Whole)
				DrawPiece(this, tile, tile.Corners, 1.0f, Vector2.Zero, _woods, colors, _showWood);
			else if (tile.Placement == Placement.Cut)
				DrawInside(this, tile, _woods, colors, _showWood, tintSmallCuts: true);
		}
		DrawJoints(this, _floor);

		if (ShowingRules) {
			foreach (FloorTile tile in _floor) {
				if (tile.Placement != Placement.Outside)
					DrawArcs(this, tile, pixel);
			}
			foreach (FloorTile tile in _floor) {
				if (tile.Placement != Placement.Outside && _planner.Board.RuleBreakers.Contains(tile.BoardId))
					DrawClosed(this, tile.Corners, RuleBreakerOutline, 3.0f * pixel);
			}
		}

		DrawClosed(this, _roomOutline, Wall, 3.0f * pixel);
		DrawDimensions(pixel);

		if (_hovered >= 0 && _roomTool == RoomTool.None)
			DrawClosed(this, _floor[_hovered].Corners, HoverOutline, 2.5f * pixel);
		DrawRoomTool(pixel);
		// With other rooms about, which room this is - over its top-left corner, out of
		// the way of its floor and its walls' lengths.
		if (_rooms.Count > 1 && _roomTool is RoomTool.None or RoomTool.Move && _roomOutline.Length >= 3)
			DrawRoomName(this, _roomBounds.Position - new Vector2(0.0f, 34.0f * pixel), new Vector2(0.0f, 1.0f), CurrentRoom.Name, $"{_roomArea / 10000.0f:0.00} m²", pixel, lit: true);
	}

	// What's past the walls of the room being worked on, under the other rooms: the
	// padding, its tiles and the cut tiles' off-cuts drawn faded - they only show how
	// the pattern carries on.
	private void DrawPadding() {
		float pixel = 1.0f / _camera.Zoom.X;
		CanvasItem canvas = _paddingLayer;
		if (_paddedOutline.Length >= 3)
			canvas.DrawColoredPolygon(_paddedOutline, PaddingBackground);
		Color[] colors = TypeColors;
		foreach (FloorTile tile in _floor) {
			if (tile.Placement != Placement.Whole)
				DrawPiece(canvas, tile, tile.Corners, 0.28f, Vector2.Zero, _woods, colors, _showWood);
		}
		var faded = new Color(Joint, 0.4f);
		foreach (FloorTile tile in _floor) {
			if (tile.Placement != Placement.Whole)
				DrawClosed(canvas, tile.Corners, faded, -1.0f);
		}
		if (!ShowingRules)
			return;
		foreach (FloorTile tile in _floor) {
			if (tile.Placement == Placement.Outside)
				DrawArcs(canvas, tile, pixel);
		}
		foreach (FloorTile tile in _floor) {
			if (tile.Placement == Placement.Outside && _planner.Board.RuleBreakers.Contains(tile.BoardId))
				DrawClosed(canvas, tile.Corners, RuleBreakerOutline, 3.0f * pixel);
		}
	}

	// The room being worked on drawn afresh - inside its walls and past them.
	private void Redraw() {
		QueueRedraw();
		_paddingLayer?.QueueRedraw();
	}

	// The matching rules only come with the Penrose rhombi.
	private bool ShowingRules => _showRules && _plan.Pattern == Pattern.PenroseRhombs;

	// Some or all of a tile - its wood, or with the wood hidden, its plain color - at
	// points relative to `origin`.
	private static void DrawPiece(CanvasItem canvas, FloorTile tile, Vector2[] points, float alpha, Vector2 origin, Wood[] woods, Color[] colors, bool showWood) {
		Texture2D wood = showWood ? woods[tile.Type].Texture : null;
		if (wood == null) {
			canvas.DrawColoredPolygon(points, new Color(colors[tile.Type], alpha));
			return;
		}
		var uvs = new Vector2[points.Length];
		for (int i = 0; i < points.Length; i++)
			uvs[i] = tile.WoodUv * (points[i] + origin);
		canvas.DrawPolygon(points, new[] { new Color(tile.WoodShade, tile.WoodShade, tile.WoodShade, alpha) }, uvs, wood);
	}

	// A cut tile's pieces inside the room - each drawn from its own first corner:
	// Godot triangulates in floats, and far from the origin a thin piece would get lost
	// in their rounding.
	private static void DrawInside(CanvasItem canvas, FloorTile tile, Wood[] woods, Color[] colors, bool showWood, bool tintSmallCuts) {
		foreach (Vector2[] part in tile.InsideParts) {
			var local = new Vector2[part.Length];
			for (int i = 0; i < part.Length; i++)
				local[i] = part[i] - part[0];
			canvas.DrawSetTransform(part[0]);
			DrawPiece(canvas, tile, local, 1.0f, part[0], woods, colors, showWood);
			if (tintSmallCuts && tile.IsSmallCut)
				canvas.DrawColoredPolygon(local, SmallCutTint);
			canvas.DrawSetTransform(Vector2.Zero);
		}
	}

	// The joints between the tiles inside the walls: round whole tiles, and round the
	// pieces of cut ones.
	private static void DrawJoints(CanvasItem canvas, IEnumerable<FloorTile> floor) {
		foreach (FloorTile tile in floor) {
			if (tile.Placement == Placement.Whole) {
				DrawClosed(canvas, tile.Corners, Joint, -1.0f);
			}
			else if (tile.Placement == Placement.Cut) {
				foreach (Vector2[] part in tile.InsideParts)
					DrawClosed(canvas, part, Joint, -1.0f);
			}
		}
	}

	// The matching-rule arcs, as drawn on the game's boards (see Main.DrawMatchingRuleArcs).
	private void DrawArcs(CanvasItem canvas, FloorTile tile, float pixel) {
		var instance = new PenroseTileInstance { Kind = tile.Type == 1 ? TileKind.Thin : TileKind.Thick, Corners = tile.Corners.ToNumerics() };
		foreach (ArcGeometry arc in PenroseTileRules.GetArcs(instance, _plan.Edge)) {
			float from = (arc.EndpointTowardPrev - arc.Center).Angle();
			float to = (arc.EndpointTowardNext - arc.Center).Angle();
			float sweep = Mathf.Wrap(to - from, -Mathf.Pi, Mathf.Pi);
			Color color = arc.Color == ArcColor.Red ? ArcRed : ArcBlue;
			if (tile.Placement == Placement.Outside)
				color.A *= 0.4f;
			canvas.DrawArc(arc.Center.ToGodot(), arc.Radius, from, from + sweep, 12, color, 2.0f * pixel, true);
		}
	}

	private static void DrawClosed(CanvasItem canvas, Vector2[] points, Color color, float width) {
		if (points.Length < 2)
			return;
		var closed = new Vector2[points.Length + 1];
		Array.Copy(points, closed, points.Length);
		closed[points.Length] = points[0];
		canvas.DrawPolyline(closed, color, width);
	}

	// The walls' lengths, sized to stay readable at any zoom: a rectangle's width
	// along its top wall and depth along its left one; a drawn room's every wall,
	// outside it along the wall.
	private void DrawDimensions(float pixel) {
		Font font = ThemeDB.FallbackFont;
		int size = Mathf.Max(1, Mathf.RoundToInt(14.0f * pixel));
		float gap = 10.0f * pixel;
		if (_plan.IsDrawn) {
			for (int i = 0; i < _roomOutline.Length; i++) {
				Vector2 a = _roomOutline[i], b = _roomOutline[(i + 1) % _roomOutline.Length];
				DrawAlongWall(a, b, $"{a.DistanceTo(b):0.#} cm", font, size, gap, Wall);
			}
			return;
		}
		var room = new Rect2(0.0f, 0.0f, _plan.RoomWidth, _plan.RoomDepth);
		DrawString(font, new Vector2(room.Position.X, room.Position.Y - gap), $"{_plan.RoomWidth:0.#} cm", HorizontalAlignment.Center, room.Size.X, size, Wall);
		DrawSetTransform(new Vector2(room.Position.X - gap, room.End.Y), -Mathf.Pi / 2.0f, Vector2.One);
		DrawString(font, Vector2.Zero, $"{_plan.RoomDepth:0.#} cm", HorizontalAlignment.Center, room.Size.Y, size, Wall);
		DrawSetTransform(Vector2.Zero, 0.0f, Vector2.One);
	}

	// Text along the wall from a to b, on its outside, the right way up.
	private void DrawAlongWall(Vector2 a, Vector2 b, string text, Font font, int size, float gap, Color color) {
		Vector2 along = b - a;
		Vector2 middle = (a + b) / 2.0f;
		Vector2 outward = new Vector2(along.Y, -along.X).Normalized();
		if (PolygonMath.Contains(_roomOutline, middle + outward * 0.1f))
			outward = -outward;
		float angle = along.Angle();
		if (angle > Mathf.Pi / 2.0f + 0.001f)
			angle -= Mathf.Pi;
		else if (angle <= -Mathf.Pi / 2.0f + 0.001f)
			angle += Mathf.Pi;
		// Above the wall, as the text reads, if that's outside; else below it.
		float baseline = outward.Rotated(-angle).Y < 0.0f ? -gap : gap + font.GetAscent(size);
		float width = Mathf.Max(along.Length(), font.GetStringSize(text, HorizontalAlignment.Left, -1, size).X);
		DrawSetTransform(middle, angle, Vector2.One);
		DrawString(font, new Vector2(-width / 2.0f, baseline), text, HorizontalAlignment.Center, width, size, color);
		DrawSetTransform(Vector2.Zero, 0.0f, Vector2.One);
	}

	// The outline being drawn, or the handles of the one being edited.
	private void DrawRoomTool(float pixel) {
		if (_roomTool == RoomTool.Draw) {
			Font font = ThemeDB.FallbackFont;
			int size = Mathf.Max(1, Mathf.RoundToInt(14.0f * pixel));
			var points = new List<Vector2>(_draft) { _draftPoint };
			if (points.Count >= 2)
				DrawPolyline(points.ToArray(), Draft, 2.0f * pixel);
			foreach (Vector2 corner in _draft)
				DrawCircle(corner, 4.0f * pixel, Draft);
			if (_draft.Count >= 3)
				DrawArc(_draft[0], GrabPixels * pixel, 0.0f, Mathf.Tau, 24, IsClosing ? Draft : new Color(Draft, 0.45f), 2.0f * pixel);
			DrawCircle(_draftPoint, 3.0f * pixel, Wall);
			if (_draft.Count > 0) {
				string length = _typedLength != "" ? $"{_typedLength}_ cm" : $"{_draft[^1].DistanceTo(_draftPoint):0.#} cm";
				DrawString(font, _draftPoint + new Vector2(12.0f, -12.0f) * pixel, length, HorizontalAlignment.Left, -1, size, Draft);
			}
		}
		else if (_roomTool == RoomTool.Edit) {
			int n = _roomOutline.Length;
			for (int i = 0; i < n; i++) {
				Vector2 middle = (_roomOutline[i] + _roomOutline[(i + 1) % n]) / 2.0f;
				bool hot = _hoveredHandle == n + i;
				DrawCircle(middle, (hot ? 7.0f : 5.0f) * pixel, hot ? Draft : new Color(Draft, 0.55f));
				DrawLine(middle - new Vector2(3.0f, 0.0f) * pixel, middle + new Vector2(3.0f, 0.0f) * pixel, Background, 1.5f * pixel);
				DrawLine(middle - new Vector2(0.0f, 3.0f) * pixel, middle + new Vector2(0.0f, 3.0f) * pixel, Background, 1.5f * pixel);
			}
			for (int i = 0; i < n; i++) {
				bool hot = _hoveredHandle == i || _grabbed == i;
				float r = (hot ? 7.0f : 5.5f) * pixel;
				var square = new Rect2(_roomOutline[i] - new Vector2(r, r), new Vector2(2.0f * r, 2.0f * r));
				DrawRect(square, hot ? Draft : Wall);
				DrawRect(square, Background, false, 1.5f * pixel);
			}
		}
	}

	// --- Input ----------------------------------------------------------------------

	// Left drag slides the pattern, right or middle drag pans, the wheel zooms - and
	// with the rules showing, a left click turns a tile round and a right click
	// rotates a circle, as in the game's Penrose View. A click on another room puts it
	// to work; a left drag starting on one pans. While the room's outline is being
	// drawn or edited, clicks work on that instead (see Room outline), and while it's
	// being moved, a left drag moves it (see Moving a room on the canvas).
	public override void _UnhandledInput(InputEvent @event) {
		if (@event is InputEventMouseButton button) {
			if (button.Pressed && button.ButtonIndex == MouseButton.WheelUp) {
				ZoomAt(ZoomStep);
			}
			else if (button.Pressed && button.ButtonIndex == MouseButton.WheelDown) {
				ZoomAt(1.0f / ZoomStep);
			}
			else if (button.ButtonIndex is MouseButton.Left or MouseButton.Right or MouseButton.Middle) {
				if (button.Pressed) {
					// Typing goes to the floor again (a length while drawing, say).
					GetViewport().GuiReleaseFocus();
					_pressedButton = button.ButtonIndex;
					_pressPosition = button.Position;
					_pressMoved = false;
					_pressedRoom = _roomTool is RoomTool.None or RoomTool.Move ? RoomAt(GetGlobalMousePosition()) : -1;
					_movingRoom = false;
					if (_roomTool == RoomTool.Edit && button.ButtonIndex == MouseButton.Left)
						GrabHandle();
					if (_roomTool == RoomTool.Move && button.ButtonIndex == MouseButton.Left) {
						// A room pressed on is moved - another one put to work first.
						if (_pressedRoom >= 0) {
							SwitchRoom(_pressedRoom, reveal: false);
							SetRoomTool(RoomTool.Move);
							_pressedRoom = -1;
							StartMovingRoom();
						}
						else if (_roomOutline.Length >= 3 && PolygonMath.Contains(_roomOutline, GetLocalMousePosition())) {
							StartMovingRoom();
						}
					}
				}
				else if (button.ButtonIndex == _pressedButton) {
					if (_grabbed >= 0)
						DropCorner();
					else if (!_pressMoved)
						Click(button.ButtonIndex);
					_pressedButton = MouseButton.None;
					_movingRoom = false;
				}
			}
		}
		else if (@event is InputEventMouseMotion motion) {
			PointerMoved(motion);
		}
		else if (@event is InputEventKey key && key.Pressed && !key.Echo) {
			// While typing in a field, Escape just leaves the field.
			Control focused = GetViewport().GuiGetFocusOwner();
			if (key.Keycode == Key.Escape && focused != null)
				focused.ReleaseFocus();
			else if (_roomTool == RoomTool.Draw && DraftKey(key))
				return;
			else if (key.Keycode == Key.Escape && _roomTool != RoomTool.None)
				SetRoomTool(RoomTool.None);
			else if (IsRedoKey(key))
				Redo();
			else if (key.Keycode == Key.Z && key.CtrlPressed && !key.AltPressed)
				Undo();
			else if (key.Keycode == Key.S && key.CtrlPressed)
				SaveRoom();
		}
	}

	// Ctrl+Y, or Ctrl+Shift+Z.
	private static bool IsRedoKey(InputEventKey key) =>
		key.CtrlPressed && !key.AltPressed && (key.Keycode == Key.Y || (key.Keycode == Key.Z && key.ShiftPressed));

	// A drag that started on the floor goes on over the panels on either side, which
	// take no notice of it meanwhile.
	public override void _Input(InputEvent @event) {
		if (@event is InputEventMouseMotion motion && _pressedButton != MouseButton.None) {
			PointerMoved(motion);
			if (_pressedButton != MouseButton.None)
				GetViewport().SetInputAsHandled();
		}
		// Whatever was done before a press or a key is a step of its own, before
		// anything the press or key does (see Undo and redo).
		else if (@event is InputEventMouseButton { Pressed: true } button && button.ButtonIndex is MouseButton.Left or MouseButton.Right or MouseButton.Middle) {
			// Not another button pressed in the middle of a drag, though.
			if (!new[] { MouseButton.Left, MouseButton.Right, MouseButton.Middle }.Any(other => other != button.ButtonIndex && Input.IsMouseButtonPressed(other)))
				SettleStep(force: true);
		}
		else if (@event is InputEventKey { Pressed: true, Echo: false } key && !Gesturing) {
			SettleStep(force: true);
			// A number field keeps the focus after its arrows are clicked, and would take
			// Ctrl+Z for its own: what's typed in it is entered, and the plan's undone.
			if ((IsRedoKey(key) || (key.Keycode == Key.Z && key.CtrlPressed && !key.AltPressed))
				&& GetViewport().GuiGetFocusOwner() is LineEdit field && field.GetParent() is SpinBox)
				field.ReleaseFocus();
		}
	}

	private void PointerMoved(InputEventMouseMotion motion) {
		// A release over a panel may never arrive, so check the button too.
		if (_pressedButton != MouseButton.None && !Input.IsMouseButtonPressed(_pressedButton)) {
			if (_grabbed >= 0)
				DropCorner();
			_pressedButton = MouseButton.None;
			_movingRoom = false;
		}
		if (_pressedButton != MouseButton.None) {
			_pressMoved |= motion.Position.DistanceTo(_pressPosition) > ClickSlop;
			if (_grabbed >= 0)
				DragCorner(motion.ShiftPressed);
			else if (_movingRoom && _pressMoved)
				DragRoom(motion.ShiftPressed);
			else if (_pressMoved && _pressedButton == MouseButton.Left && _roomTool is not (RoomTool.Draw or RoomTool.Move) && _pressedRoom < 0)
				SlidePattern(motion.Relative / _camera.Zoom);
			else if (_pressMoved)
				_camera.Position -= motion.Relative / _camera.Zoom;
		}
		UpdatePointer(motion.ShiftPressed);
	}

	// A press and release without a drag.
	private void Click(MouseButton button) {
		Vector2 world = GetLocalMousePosition();
		if (_pressedRoom >= 0 && button == MouseButton.Left) {
			SwitchRoom(_pressedRoom, reveal: false);
			return;
		}
		if (_roomTool == RoomTool.Draw) {
			if (button == MouseButton.Left)
				PlaceDraftCorner();
			else if (button == MouseButton.Right)
				TakeBackDraftCorner();
		}
		else if (_roomTool == RoomTool.Edit) {
			if (button == MouseButton.Right)
				RemoveCornerAt(world);
		}
		else if (_roomTool == RoomTool.None && ShowingRules) {
			if (button == MouseButton.Left)
				TurnTileAt(world);
			else if (button == MouseButton.Right)
				RotateCircleAt(world);
		}
	}

	private void UpdatePointer(bool free) {
		if (_roomTool == RoomTool.Draw) {
			UpdateDraftPoint(free);
			Redraw();
		}
		else if (_roomTool == RoomTool.Edit && _grabbed < 0) {
			int handle = HandleAt(GetLocalMousePosition());
			if (handle != _hoveredHandle) {
				_hoveredHandle = handle;
				Redraw();
			}
		}
		// Another room under the pointer lights up, to be clicked on - not while a
		// room's being dragged about.
		bool dragging = _pressedButton != MouseButton.None && _pressMoved;
		SetHoveredRoom(_roomTool is RoomTool.None or RoomTool.Move && !dragging ? RoomAt(GetGlobalMousePosition()) : -1);
		UpdateHover();
	}

	// Moves the pattern by `delta` (world space) under the room, which stays put.
	private void SlidePattern(Vector2 delta) {
		_plan.Slide(delta.ToNumerics());
		_dirty = true;
	}

	private void ZoomAt(float factor) {
		Vector2 before = GetGlobalMousePosition();
		float zoom = Mathf.Clamp(_camera.Zoom.X * factor, MinZoom, MaxZoom);
		_camera.Zoom = new Vector2(zoom, zoom);
		_camera.Position += before - GetGlobalMousePosition();
		Redraw(); // line widths and labels are kept a fixed size on screen
	}

	// The part of the window the floor shows in: between the panels, under the top bar,
	// above the bar along its foot.
	private Rect2 FloorArea() {
		Vector2 view = GetViewportRect().Size;
		float left = _leftShown ? LeftWidth : 0.0f, right = _rightShown ? RightWidth : 0.0f;
		return new Rect2(left, TopBarHeight, Mathf.Max(1.0f, view.X - left - right), Mathf.Max(1.0f, view.Y - TopBarHeight - StatusBarHeight));
	}

	// Frames the padded room in the floor's part of the window.
	private void FitView() {
		Rect2 area = FloorArea();
		Vector2 free = (area.Size - new Vector2(80.0f, 80.0f)).Max(new Vector2(40.0f, 40.0f));
		Rect2 padded = _paddedBounds;
		float zoom = Mathf.Clamp(Mathf.Min(free.X / padded.Size.X, free.Y / padded.Size.Y), MinZoom, MaxZoom);
		_camera.Zoom = new Vector2(zoom, zoom);
		// The camera's middle is the window's: the room's middle goes to the area's.
		_camera.Position = padded.GetCenter() + (GetViewportRect().Size / 2.0f - area.GetCenter()) / zoom;
		Redraw();
	}

	// After the room's changed size or shape: framed afresh - but with other rooms
	// about, only brought into view, so they don't all jump about on screen.
	private void FrameRoom() {
		if (_rooms.Count > 1)
			Reveal();
		else
			FitView();
	}

	private int FloorTileAt(Vector2 world) {
		for (int i = 0; i < _floor.Count; i++) {
			if (PolygonMath.Contains(_floor[i].Corners, world))
				return i;
		}
		return -1;
	}

	private int BoardTileAt(Vector2 world) {
		int floorIndex = FloorTileAt(world);
		return floorIndex < 0 ? -1 : _floor[floorIndex].BoardId;
	}

	private string MouseHelp => "Left-drag slides the pattern under the room  ·  right- or middle-drag pans  ·  the wheel zooms"
		+ (_rooms.Count > 1 ? "  ·  click another room to work on it" : "");

	private void UpdateHover() {
		int hovered = _hoveredRoom >= 0 ? -1 : FloorTileAt(GetLocalMousePosition());
		if (hovered != _hovered) {
			_hovered = hovered;
			Redraw();
		}
		ShowHover();
	}

	// The tile or other room under the pointer, over the floor's foot - or with
	// neither, what the mouse does.
	private void ShowHover() {
		if (_hoverInfo == null || !IsInstanceValid(_hoverInfo))
			return;
		// Not from a floor about to be laid afresh - another pattern's or room's, maybe.
		bool onTile = !_dirty && _hovered >= 0 && _hovered < _floor.Count;
		bool onRoom = _hoveredRoom >= 0 && _hoveredRoom < _rooms.Count;
		_hoverInfo.Text = onRoom ? $"{_rooms[_hoveredRoom].Name}: click to work on it{(_roomTool == RoomTool.Move ? ", or drag it to move it" : "")}."
			: onTile ? Describe(_floor[_hovered])
			: _roomTool == RoomTool.Move ? MoveHelp
			: MouseHelp;
		_hoverInfo.AddThemeColorOverride("font_color", onRoom ? Accent : onTile ? HoverOutline : UiMuted);
	}

	private const string MoveHelp = "Moving the room: left-drag moves it  ·  right- or middle-drag pans  ·  the wheel zooms";

	private string Describe(FloorTile tile) {
		string kind = _plan.Info.Names[tile.Type];
		string where = tile.Placement switch {
			Placement.Whole => $"whole tile, {tile.Area:0} cm²",
			Placement.Cut => $"cut at the wall - {tile.InsideArea:0} of {tile.Area:0} cm² stays ({100.0f * tile.InsideArea / tile.Area:0}%){(tile.IsSmallCut ? ", a small cut" : "")}",
			_ => "outside the room",
		};
		string rules = _planner.Board.RuleBreakers.Contains(tile.BoardId) ? " Breaks the matching rules." : "";
		return $"{kind}: {where}.{rules}";
	}

	// --- Room outline ---------------------------------------------------------------

	// A drawn room's outline is drawn corner by corner - each click puts the next
	// corner down, and a click on the first one (or Enter) closes it - then edited by
	// dragging its corners about, dragging the middle of a wall to put a new corner in
	// it, and right-clicking a corner to take it out. Corners go on whole centimetres;
	// a wall that's nearly level, upright or at 45 degrees is made exactly so, and a
	// corner nearly in line with another's x or y is put in line with it - unless Shift
	// is held. While drawing, typing a length and pressing Enter puts the next corner
	// exactly that far on. Walls are never let cross.

	private void SetRoomTool(RoomTool tool) {
		_roomTool = tool;
		_draft.Clear();
		_typedLength = "";
		_grabbed = -1;
		_hoveredHandle = -1;
		_movingRoom = false;
		_roomMessage = "";
		// A button keeping the focus would take Enter for itself.
		GetViewport().GuiReleaseFocus();
		UpdateRoomPanel();
		UpdatePointer(Input.IsKeyPressed(Key.Shift));
		Redraw();
	}

	// Switching shape keeps both: the rectangle's size, and any outline drawn. The
	// first switch to a drawn room starts it as the rectangle, ready to edit.
	private void SetRoomShape(RoomShape shape) {
		bool fresh = shape == RoomShape.Drawn && DrawnCorners.Length < 3;
		if (fresh) {
			DrawnCorners = _plan.RoomCorners.ToGodot();
			DrawnAnchor = _plan.Anchor.ToGodot();
		}
		_plan.RoomShape = shape;
		_dirty = true;
		UpdateRoomGeometry();
		RebuildPanel();
		SetRoomTool(fresh ? RoomTool.Edit : RoomTool.None);
		FrameRoom();
	}

	private string _roomMessage = ""; // a word on the last thing tried, under the tool's hint

	private void RoomMessage(string message) {
		_roomMessage = message;
		UpdateRoomPanel();
	}

	private bool IsClosing => _draft.Count >= 3 && _draftPoint == _draft[0];

	// Where the next corner would go, for the pointer where it is.
	private void UpdateDraftPoint(bool free) {
		Vector2 pointer = GetLocalMousePosition();
		if (_typedLength != "" && _draft.Count > 0) {
			_draftPoint = TypedCorner(pointer, free);
			if (_draft.Count >= 3 && _draftPoint.DistanceTo(_draft[0]) < 0.05f)
				_draftPoint = _draft[0];
		}
		else if (_draft.Count >= 3 && pointer.DistanceTo(_draft[0]) * _camera.Zoom.X <= GrabPixels) {
			_draftPoint = _draft[0];
		}
		else {
			_draftPoint = Snapped(pointer, _draft.Count > 0 ? _draft[^1] : null, _draft, free);
		}
	}

	// A corner for the pointer at `point`: on whole centimetres, and unless `free`,
	// with the wall to it from `from` made level, upright or diagonal if it nearly is,
	// and lined up with any of `others` it's nearly in line with.
	private Vector2 Snapped(Vector2 point, Vector2? from, IReadOnlyList<Vector2> others, bool free) {
		Vector2 snapped = point.Round();
		if (free)
			return snapped;
		float near = AlignPixels / _camera.Zoom.X;
		if (from is Vector2 start && SnappedStep(point - start) is Vector2 step) {
			snapped = start + step * Mathf.Round((point - start).Dot(step) / step.LengthSquared());
			if (step.X == 0.0f)
				snapped.Y = LinedUp(snapped.Y, point.Y, others.Select(other => other.Y), near);
			else if (step.Y == 0.0f)
				snapped.X = LinedUp(snapped.X, point.X, others.Select(other => other.X), near);
			return snapped;
		}
		snapped.X = LinedUp(snapped.X, point.X, others.Select(other => other.X), near);
		snapped.Y = LinedUp(snapped.Y, point.Y, others.Select(other => other.Y), near);
		return snapped;
	}

	// A wall's way as a whole step - (±1, 0), (0, ±1) or (±1, ±1) - if it's within
	// AngleSnap of being level, upright or diagonal.
	private static Vector2? SnappedStep(Vector2 wall) {
		if (wall.Length() < 0.5f)
			return null;
		float degrees = Mathf.RadToDeg(wall.Angle());
		float eighths = Mathf.Round(degrees / 45.0f);
		if (Mathf.Abs(degrees - eighths * 45.0f) > AngleSnap)
			return null;
		Vector2 way = Vector2.FromAngle(Mathf.DegToRad(eighths * 45.0f));
		return new Vector2(Mathf.Round(way.X), Mathf.Round(way.Y));
	}

	// `value` moved onto whichever of `lines` the pointer is nearest, within `near`.
	private static float LinedUp(float value, float pointer, IEnumerable<float> lines, float near) {
		float best = value, nearest = near;
		foreach (float line in lines) {
			float distance = Mathf.Abs(line - pointer);
			if (distance <= nearest) {
				best = line;
				nearest = distance;
			}
		}
		return best;
	}

	// The next corner exactly the typed length on from the last, towards the pointer -
	// level, upright or diagonal if it's nearly so.
	private Vector2 TypedCorner(Vector2 pointer, bool free) {
		Vector2 from = _draft[^1];
		Vector2 way = !free && SnappedStep(pointer - from) is Vector2 step ? step.Normalized() : (pointer - from).Normalized();
		if (way == Vector2.Zero)
			way = Vector2.Right;
		return from + way * TypedLength;
	}

	private float TypedLength => float.TryParse(_typedLength.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out float length) ? length : 0.0f;

	private void PlaceDraftCorner() {
		if (IsClosing) {
			FinishDrawing();
			return;
		}
		Vector2 corner = _draftPoint;
		if (_draft.Count > 0 && corner.DistanceTo(_draft[^1]) < 1.0f)
			return;
		if (CrossesDraft(corner)) {
			RoomMessage("Walls can't cross - put that corner somewhere else.");
			return;
		}
		_draft.Add(corner);
		_typedLength = "";
		_roomMessage = "";
		UpdateDraftPoint(Input.IsKeyPressed(Key.Shift));
		UpdateRoomPanel();
		Redraw();
	}

	// Whether a wall from the last corner drawn to `corner` would meet the walls drawn
	// before it, or turn right back along the last.
	private bool CrossesDraft(Vector2 corner) {
		if (_draft.Count < 2)
			return false;
		Vector2 from = _draft[^1];
		for (int i = 0; i + 2 < _draft.Count; i++) {
			if (SegmentsMeet(_draft[i], _draft[i + 1], from, corner))
				return true;
		}
		return FoldsBack(_draft[^2], from, corner);
	}

	private void TakeBackDraftCorner() {
		if (_typedLength != "")
			_typedLength = "";
		else if (_draft.Count > 0)
			_draft.RemoveAt(_draft.Count - 1);
		_roomMessage = "";
		UpdateDraftPoint(Input.IsKeyPressed(Key.Shift));
		UpdateRoomPanel();
		Redraw();
	}

	// Keys while drawing: a length to type, Enter, Backspace - whether it took the key.
	private bool DraftKey(InputEventKey key) {
		char typed = (char)key.Unicode;
		if (_draft.Count > 0 && !key.CtrlPressed && (char.IsDigit(typed) || typed == '.' || typed == ',')) {
			if (_typedLength.Length < 8)
				_typedLength += typed;
		}
		else if (key.Keycode == Key.Backspace) {
			if (_typedLength != "")
				_typedLength = _typedLength[..^1];
			else
				TakeBackDraftCorner();
		}
		else if (key.Keycode is Key.Enter or Key.KpEnter) {
			if (_typedLength != "") {
				UpdateDraftPoint(key.ShiftPressed);
				if (TypedLength >= 1.0f)
					PlaceDraftCorner();
				else
					_typedLength = "";
			}
			else if (_draft.Count >= 3) {
				FinishDrawing();
				return true;
			}
		}
		else if (key.Keycode == Key.Z && key.CtrlPressed && !key.ShiftPressed) {
			TakeBackDraftCorner();
		}
		else {
			return false;
		}
		if (_roomTool == RoomTool.Draw) {
			UpdateDraftPoint(key.ShiftPressed);
			UpdateRoomPanel();
			Redraw();
		}
		return true;
	}

	private void FinishDrawing() {
		if (!IsProperOutline(_draft)) {
			RoomMessage("That outline doesn't make a room - its walls meet, or it's too small.");
			return;
		}
		// The room's top-left goes to 0, 0 in its own frame - and the pattern along with
		// it, and the frame the other way on the canvas, so nothing moves on screen - and
		// the pattern's anchor to the room's middle, the pattern staying put.
		Rect2 bounds = BoundsOf(_draft.ToArray());
		Vector2 shift = -bounds.Position;
		DrawnAnchor = _plan.Anchor.ToGodot() + shift;
		DrawnCorners = _draft.Select(corner => corner + shift).ToArray();
		PlaceRoom(CurrentRoom.Position - shift);
		_plan.RoomShape = RoomShape.Drawn;
		MoveAnchor(bounds.Size / 2.0f);
		_dirty = true;
		UpdateRoomGeometry();
		RebuildPanel();
		SetRoomTool(RoomTool.None);
	}

	// Moves a drawn room's anchor, and the pattern's offset with it, so the pattern
	// stays where it is on the floor (see RoomPlan.MoveAnchor).
	private void MoveAnchor(Vector2 anchor) {
		_plan.MoveAnchor(anchor.ToNumerics());
		_dirty = true;
	}

	// Once a drawn room's corners have moved off far enough to leave its anchor
	// outside it, the anchor goes back to the room's middle (see RoomPlan.KeepAnchorNear).
	private void KeepAnchorNear() {
		if (_plan.KeepAnchorNear())
			_dirty = true;
	}

	// Whether an outline makes a room (see RoomOutline.IsProper).
	private static bool IsProperOutline(IReadOnlyList<Vector2> outline) =>
		RoomOutline.IsProper(outline.Select(corner => corner.ToNumerics()).ToArray());

	// Whether the walls a-b and b-c run back along each other.
	private static bool FoldsBack(Vector2 a, Vector2 b, Vector2 c) =>
		RoomOutline.FoldsBack(a.ToNumerics(), b.ToNumerics(), c.ToNumerics());

	// Whether two segments have any point in common, or nearly.
	private static bool SegmentsMeet(Vector2 a, Vector2 b, Vector2 c, Vector2 d) =>
		RoomOutline.SegmentsMeet(a.ToNumerics(), b.ToNumerics(), c.ToNumerics(), d.ToNumerics());

	// The handle under the pointer at `world`: a corner (0 to n - 1), a wall's middle
	// (n to 2n - 1), or none (-1).
	private int HandleAt(Vector2 world) {
		int n = DrawnCorners.Length;
		float reach = GrabPixels / _camera.Zoom.X;
		int best = -1;
		for (int i = 0; i < n; i++) {
			float distance = world.DistanceTo(DrawnCorners[i]);
			if (distance <= reach) {
				best = i;
				reach = distance;
			}
		}
		if (best >= 0)
			return best;
		for (int i = 0; i < n; i++) {
			float distance = world.DistanceTo((DrawnCorners[i] + DrawnCorners[(i + 1) % n]) / 2.0f);
			if (distance <= reach) {
				best = n + i;
				reach = distance;
			}
		}
		return best;
	}

	// A press on a corner grabs it; on a wall's middle, puts a new corner there to drag.
	private void GrabHandle() {
		int handle = HandleAt(GetLocalMousePosition());
		if (handle < 0)
			return;
		int n = DrawnCorners.Length;
		if (handle >= n) {
			int wall = handle - n;
			var corners = DrawnCorners.ToList();
			corners.Insert(wall + 1, (corners[wall] + corners[(wall + 1) % n]) / 2.0f);
			DrawnCorners = corners.ToArray();
			handle = wall + 1;
			_dirty = true;
			UpdateCornerFields();
		}
		_grabbed = _hoveredHandle = handle;
		Redraw();
	}

	// Moves the grabbed corner to the pointer - as long as the walls still make a room.
	private void DragCorner(bool free) {
		Vector2[] corners = (Vector2[])DrawnCorners.Clone();
		Vector2[] others = corners.Where((_, i) => i != _grabbed).ToArray();
		Vector2 moved = Snapped(GetLocalMousePosition(), null, others, free);
		if (moved == corners[_grabbed])
			return;
		corners[_grabbed] = moved;
		if (!IsProperOutline(corners))
			return;
		DrawnCorners = corners;
		_dirty = true;
		UpdateCornerFields();
	}

	private void DropCorner() {
		_grabbed = -1;
		KeepAnchorNear();
		_hoveredHandle = HandleAt(GetLocalMousePosition());
		UpdateRoomPanel();
		Redraw();
	}

	private void RemoveCornerAt(Vector2 world) {
		int corner = HandleAt(world);
		if (corner < 0 || corner >= DrawnCorners.Length)
			return;
		if (DrawnCorners.Length <= 3) {
			RoomMessage("A room needs three corners at least.");
			return;
		}
		Vector2[] corners = DrawnCorners.Where((_, i) => i != corner).ToArray();
		if (!IsProperOutline(corners)) {
			RoomMessage("Taking that corner out would make walls cross.");
			return;
		}
		DrawnCorners = corners;
		_dirty = true;
		_hoveredHandle = -1;
		_roomMessage = "";
		KeepAnchorNear();
		UpdateCornerFields();
		UpdateRoomPanel();
	}

	// A corner typed into the panel - taken if the walls still make a room.
	private void MoveCorner(int corner, Vector2 to) {
		if (corner >= DrawnCorners.Length)
			return;
		var corners = (Vector2[])DrawnCorners.Clone();
		corners[corner] = to;
		if (!IsProperOutline(corners)) {
			RoomMessage($"Corner {corner + 1} can't go there - walls would meet.");
			UpdateCornerFields();
			return;
		}
		DrawnCorners = corners;
		_dirty = true;
		_roomMessage = "";
		KeepAnchorNear();
		UpdateRoomPanel();
	}

	// The drawn outline's corners as numbers to type over, a row of x and y each -
	// made afresh when corners come or go, else just updated.
	private void UpdateCornerFields() {
		if (_cornerGrid == null || !IsInstanceValid(_cornerGrid))
			return;
		int n = DrawnCorners.Length;
		if (_cornerGrid.GetChildCount() != 3 * (n + 1)) {
			foreach (Node child in _cornerGrid.GetChildren()) {
				_cornerGrid.RemoveChild(child);
				child.QueueFree();
			}
			foreach (string header in new[] { "", "x", "y" })
				_cornerGrid.AddChild(new Label { Text = header, HorizontalAlignment = HorizontalAlignment.Center });
			for (int i = 0; i < n; i++) {
				int corner = i;
				_cornerGrid.AddChild(new Label { Text = $"{i + 1}" });
				_cornerGrid.AddChild(CornerField(value => MoveCorner(corner, new Vector2(value, DrawnCorners[corner].Y))));
				_cornerGrid.AddChild(CornerField(value => MoveCorner(corner, new Vector2(DrawnCorners[corner].X, value))));
			}
		}
		for (int i = 0; i < n; i++) {
			((SpinBox)_cornerGrid.GetChild(3 * (i + 1) + 1)).SetValueNoSignal(DrawnCorners[i].X);
			((SpinBox)_cornerGrid.GetChild(3 * (i + 1) + 2)).SetValueNoSignal(DrawnCorners[i].Y);
		}
	}

	private static SpinBox CornerField(Action<float> changed) {
		var field = new SpinBox {
			MinValue = -10000.0,
			MaxValue = 10000.0,
			Step = 0.1,
			Suffix = "cm",
			SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
		};
		field.ValueChanged += value => changed((float)value);
		LetGoOnEnter(field);
		return field;
	}

	// The Room section's buttons and notes, and the hint over the floor, as things are.
	private void UpdateRoomPanel() {
		if (_drawButton != null && IsInstanceValid(_drawButton))
			_drawButton.Text = _roomTool == RoomTool.Draw ? "Stop drawing" : "Draw new";
		if (_editButton != null && IsInstanceValid(_editButton))
			_editButton.Text = _roomTool == RoomTool.Edit ? "Done editing" : "Edit corners";
		if (_moveButton != null && IsInstanceValid(_moveButton))
			_moveButton.Text = _roomTool == RoomTool.Move ? "Done moving" : "Move on the plan";
		string hint = _roomTool switch {
			RoomTool.Move => "Moving rooms: drag a room to move it - its corners line up with other rooms' corners nearby; hold Shift to place it freely. "
				+ "Or type where it goes, under Place. Escape when done.",
			RoomTool.Draw when _draft.Count == 0 => "Drawing the room: click its first corner.",
			RoomTool.Draw => "Click the next corner - or type a wall's length and press Enter. "
				+ (_draft.Count >= 3 ? "Click the first corner, or press Enter, to close the outline. " : "")
				+ "Walls snap level, upright and to 45°, and corners line up with others; hold Shift to place freely. Right-click or Backspace takes a corner back, Escape stops.",
			RoomTool.Edit => "Editing the room: drag a corner to move it, drag the + in a wall's middle to add a corner, right-click a corner to take it out. Corners line up with others; hold Shift to place freely. Escape when done.",
			_ => "",
		};
		if (_toolHint != null && IsInstanceValid(_toolHint)) {
			_toolHint.Text = _roomMessage == "" ? hint : $"{hint}\n{_roomMessage}";
			_toolHint.Visible = _roomTool != RoomTool.None;
			_toolHint.ResetSize(); // to fit the text - shorter text doesn't shrink a label by itself
		}
		if (_roomInfo != null && IsInstanceValid(_roomInfo)) {
			Vector2[] corners = _plan.RoomCorners.ToGodot();
			float around = 0.0f;
			for (int i = 0; i < corners.Length; i++)
				around += corners[i].DistanceTo(corners[(i + 1) % corners.Length]);
			_roomInfo.Text = $"Floor {Mathf.Abs(PolygonMath.SignedArea(corners)) / 10000.0f:0.00} m², {corners.Length} walls, {around / 100.0f:0.00} m all round."
				+ (_roomTool == RoomTool.None && _roomMessage != "" ? $"\n{_roomMessage}" : "");
		}
		UpdateSkirtingInfo();
	}

	// --- Skirting -------------------------------------------------------------------

	// The skirting runs along every wall but across the doorways, in boards of a
	// length, with corners that turn it (see RoomPlanning.Skirting).
	private (float Walls, float Length, int Boards) Skirting() {
		RoomPlanning.Skirting skirting = RoomPlanning.Skirting.Of(_plan);
		return (skirting.Walls, skirting.Length, skirting.Boards);
	}

	// The corners the skirting turns: inside ones, outside ones (jutting into the room).
	private (int Inside, int Outside) SkirtingCorners() {
		RoomPlanning.Skirting skirting = RoomPlanning.Skirting.Of(_plan);
		return (skirting.InsideCorners, skirting.OutsideCorners);
	}

	// The Skirting card's reckoning - and the rooms' totals, which count its boards.
	private void UpdateSkirtingInfo() {
		if (_skirtingInfo == null || !IsInstanceValid(_skirtingInfo))
			return;
		(float walls, float length, int boards) = Skirting();
		(int inside, int outside) = SkirtingCorners();
		string along = _plan.Doorways > 0.0f
			? $"{walls / 100.0f:0.00} m of wall less {Mathf.Min(_plan.Doorways, walls) / 100.0f:0.00} m of doorways"
			: "all round the walls";
		_skirtingInfo.Text = $"{length / 100.0f:0.00} m of skirting, {along}: {boards} board(s) of {_plan.BoardLength:0.#} cm, with a tenth more for the cuts.\n"
			+ $"{inside} inside corner(s), {outside} outside (jutting into the room).";
		UpdateAllRooms();
	}

	// --- Panel ----------------------------------------------------------------------

	// Round the floor: a bar along the top - the planner's menus, and the rooms as
	// tabs - with a panel at the left of what makes the floor (the room, the pattern,
	// the tiles and their wood, the matching rules) and one at the right of what it
	// takes (the tiles, the skirting, all the rooms together, and the shopping data to
	// export); and over the floor's foot, the tile under the pointer and how the last
	// thing done went. Each panel is a column of cards, each folding away by its title.

	private const int MenuNewRoom = 1, MenuDuplicateRoom = 2, MenuRenameRoom = 3, MenuCloseRoom = 4, MenuMoveRooms = 5;
	private const int MenuSaveRoom = 10, MenuOpenFolder = 11;
	private const int MenuFitView = 20, MenuShowWood = 21, MenuShowRules = 22, MenuLeftPanel = 23, MenuRightPanel = 24, MenuFitAll = 25;
	private const int MenuExportRoom = 30, MenuExportAll = 31;
	private const int MenuOpenSaved = 1000, MenuDeleteSaved = 2000; // and on, one for each saved room

	// Makes the panels afresh - for another pattern or room shape, another room, or a
	// loaded layout - scrolled where they were.
	private void RebuildPanel() {
		int left = _leftScroll != null && IsInstanceValid(_leftScroll) ? _leftScroll.ScrollVertical : 0;
		int right = _rightScroll != null && IsInstanceValid(_rightScroll) ? _rightScroll.ScrollVertical : 0;
		_panelLayer.QueueFree();
		BuildPanel();
		ScrollContainer leftScroll = _leftScroll, rightScroll = _rightScroll;
		Callable.From(() => {
			leftScroll.ScrollVertical = left;
			rightScroll.ScrollVertical = right;
		}).CallDeferred();
	}

	private void BuildPanel() {
		// Whatever this pattern and room shape don't have stays null.
		_countLabels.Clear();
		_swatches[0] = _swatches[1] = null;
		_colorPickers[0] = _colorPickers[1] = null;
		_materialFields[0] = _materialFields[1] = null;
		_drawButton = _editButton = _moveButton = null;
		_positionFields[0] = _positionFields[1] = null;
		_cornerGrid = null;
		_ruleInfo = _status = null;
		_showRulesBox = null;
		// Not the old panel's, on its way out - it'd be filled in, and the new one left
		// empty (see UpdateAllRooms).
		_allRoomsBox = null;
		_allRoomsShown = "";

		_panelLayer = new CanvasLayer();
		AddChild(_panelLayer);
		// All of it hangs from one control, for the look (see UiTheme) - which lets the
		// mouse through to the floor wherever there's no panel.
		var root = new Control { Theme = UiTheme(), MouseFilter = Control.MouseFilterEnum.Ignore };
		root.SetAnchorsPreset(Control.LayoutPreset.FullRect);
		_panelLayer.AddChild(root);
		BuildFloorOverlay(root);
		BuildLeftPanel(root);
		BuildRightPanel(root);
		BuildTopBar(root);
		LayOutPanels();

		UpdateRoomPanel();
		UpdateCounts();
		UpdateRuleInfo();
		UpdateAllRooms();
		ShowHover();
		ShowMessage(_lastMessage);
	}

	// The bar along the top: the planner's name and menus, then the rooms - a tab each,
	// and + for a new one - and in the game, the way back to its title screen.
	private void BuildTopBar(Control root) {
		var bar = new PanelContainer { ThemeTypeVariation = "TopBar" };
		bar.SetAnchorsPreset(Control.LayoutPreset.TopWide);
		bar.OffsetBottom = TopBarHeight;
		root.AddChild(bar);
		var row = new HBoxContainer();
		row.AddThemeConstantOverride("separation", 10);
		bar.AddChild(row);
		row.AddChild(new Label { Text = AppName, ThemeTypeVariation = "AppTitle", VerticalAlignment = VerticalAlignment.Center });

		var menus = new MenuBar { SizeFlagsVertical = Control.SizeFlags.ShrinkCenter, FocusMode = Control.FocusModeEnum.None };
		row.AddChild(menus);
		_roomMenu = AddMenu(menus, "Room");
		_roomMenu.AboutToPopup += FillRoomMenu;
		FillRoomMenu();
		_savedMenu = AddMenu(menus, "Saved");
		_openMenu = new PopupMenu { Name = "OpenSaved" };
		_openMenu.IdPressed += MenuPressed;
		_savedMenu.AddChild(_openMenu);
		_deleteMenu = new PopupMenu { Name = "DeleteSaved" };
		_deleteMenu.IdPressed += MenuPressed;
		_savedMenu.AddChild(_deleteMenu);
		_savedMenu.AboutToPopup += FillSavedMenu;
		FillSavedMenu();
		_editMenu = AddMenu(menus, "Edit");
		_editMenu.AboutToPopup += () => {
			SettleStep(force: true);
			FillEditMenu();
		};
		FillEditMenu();
		_viewMenu = AddMenu(menus, "View");
		_viewMenu.AboutToPopup += FillViewMenu;
		FillViewMenu();
		PopupMenu export = AddMenu(menus, "Export");
		export.AddItem("This room's shopping data", MenuExportRoom);
		export.AddItem("All rooms' shopping data", MenuExportAll);

		row.AddChild(new VSeparator());
		// The rooms' tabs, with + for a new one just past the last (see FitTabs).
		var tabSlot = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
		tabSlot.AddThemeConstantOverride("separation", 6);
		row.AddChild(tabSlot);
		_tabs = new TabBar {
			SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
			SizeFlagsVertical = Control.SizeFlags.ShrinkEnd, // the tabs stand on the bar's foot
			ClipTabs = true,
			DragToRearrangeEnabled = true,
			MaxTabWidth = 220,
			FocusMode = Control.FocusModeEnum.None,
		};
		_tabs.TabChanged += tab => {
			if (!_syncingTabs)
				SwitchRoom((int)tab);
		};
		_tabs.TabClosePressed += tab => CloseRoom((int)tab);
		_tabs.ActiveTabRearranged += to => MoveRoom((int)to);
		tabSlot.AddChild(_tabs);
		var add = new Button {
			Text = "+",
			TooltipText = "A new room, beside the others",
			CustomMinimumSize = new Vector2(34.0f, 30.0f),
			SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
			FocusMode = Control.FocusModeEnum.None,
		};
		add.Pressed += NewRoom;
		tabSlot.AddChild(add);
		tabSlot.Resized += FitTabs;
		UpdateTabs();
	}

	private PopupMenu AddMenu(MenuBar bar, string title) {
		var menu = new PopupMenu { Name = title };
		menu.IdPressed += MenuPressed;
		bar.AddChild(menu);
		return menu;
	}

	private void FillRoomMenu() {
		_roomMenu.Clear();
		_roomMenu.AddItem("New room", MenuNewRoom);
		_roomMenu.AddItem("Duplicate this room", MenuDuplicateRoom);
		_roomMenu.AddItem("Rename this room", MenuRenameRoom);
		_roomMenu.AddCheckItem("Move rooms on the plan", MenuMoveRooms);
		_roomMenu.SetItemChecked(_roomMenu.GetItemIndex(MenuMoveRooms), _roomTool == RoomTool.Move);
		_roomMenu.SetItemDisabled(_roomMenu.GetItemIndex(MenuMoveRooms), _rooms.Count <= 1);
		_roomMenu.AddSeparator();
		_roomMenu.AddItem("Close this room", MenuCloseRoom);
		_roomMenu.SetItemDisabled(_roomMenu.GetItemIndex(MenuCloseRoom), _rooms.Count <= 1);
	}

	// The saved rooms (see Saved layouts), newest first, to open or delete.
	private void FillSavedMenu() {
		_savedMenu.Clear();
		_openMenu.Clear();
		_deleteMenu.Clear();
		_savedMenu.AddItem($"Save \"{CurrentRoom.Name}\"", MenuSaveRoom);
		_savedMenu.SetItemAccelerator(0, (Key)((long)KeyModifierMask.MaskCtrl | (long)Key.S));
		_savedMenu.AddSeparator();
		_savedMenu.AddSubmenuNodeItem("Open a saved room", _openMenu);
		_savedMenu.AddSubmenuNodeItem("Delete a saved room", _deleteMenu);
		_savedMenu.AddSeparator();
		_savedMenu.AddItem("Open the folder", MenuOpenFolder);
		_savedPaths.Clear();
		foreach ((string path, string name, string savedAt) in SavedLayouts()) {
			string when = savedAt.Length >= 16 ? $"   {savedAt.Substring(0, 10)} {savedAt.Substring(11, 5)}" : "";
			_openMenu.AddItem(name + when, MenuOpenSaved + _savedPaths.Count);
			_deleteMenu.AddItem(name + when, MenuDeleteSaved + _savedPaths.Count);
			_savedPaths.Add(path);
		}
		if (_savedPaths.Count == 0) {
			foreach (PopupMenu menu in new[] { _openMenu, _deleteMenu }) {
				menu.AddItem("No saved rooms yet");
				menu.SetItemDisabled(0, true);
			}
		}
	}

	private void FillViewMenu() {
		_viewMenu.Clear();
		_viewMenu.AddItem("Fit this room in view", MenuFitView);
		_viewMenu.AddItem("Fit all rooms in view", MenuFitAll);
		_viewMenu.SetItemDisabled(_viewMenu.GetItemIndex(MenuFitAll), _rooms.Count <= 1);
		_viewMenu.AddSeparator();
		_viewMenu.AddCheckItem("Show the wood", MenuShowWood);
		_viewMenu.SetItemChecked(_viewMenu.GetItemIndex(MenuShowWood), _showWood);
		_viewMenu.AddCheckItem("Show the matching rules", MenuShowRules);
		_viewMenu.SetItemChecked(_viewMenu.GetItemIndex(MenuShowRules), ShowingRules);
		_viewMenu.SetItemDisabled(_viewMenu.GetItemIndex(MenuShowRules), _plan.Pattern != Pattern.PenroseRhombs);
		_viewMenu.AddSeparator();
		_viewMenu.AddCheckItem("The floor's panel, at the left", MenuLeftPanel);
		_viewMenu.SetItemChecked(_viewMenu.GetItemIndex(MenuLeftPanel), _leftShown);
		_viewMenu.AddCheckItem("What it takes, at the right", MenuRightPanel);
		_viewMenu.SetItemChecked(_viewMenu.GetItemIndex(MenuRightPanel), _rightShown);
	}

	private void MenuPressed(long id) {
		switch (id) {
			case MenuNewRoom:
				NewRoom();
				break;
			case MenuDuplicateRoom:
				DuplicateRoom();
				break;
			case MenuRenameRoom:
				if (_roomNameField != null && IsInstanceValid(_roomNameField)) {
					// Its card unfolded, and its panel shown.
					for (Node node = _roomNameField.GetParent(); node != null; node = node.GetParent()) {
						if (node is FoldableContainer card)
							card.Folded = false;
					}
					_leftShown = true;
					LayOutPanels();
					_roomNameField.GrabFocus();
					_roomNameField.SelectAll();
				}
				break;
			case MenuCloseRoom:
				CloseRoom(_current);
				break;
			case MenuMoveRooms:
				SetRoomTool(_roomTool == RoomTool.Move ? RoomTool.None : RoomTool.Move);
				break;
			case MenuSaveRoom:
				SaveRoom();
				break;
			case MenuOpenFolder:
				DirAccess.MakeDirRecursiveAbsolute(LayoutsDir);
				OS.ShellOpen(ProjectSettings.GlobalizePath(LayoutsDir));
				break;
			case MenuFitView:
				FitView();
				break;
			case MenuFitAll:
				FitAll();
				break;
			case MenuShowWood:
				SetShowWood(!_showWood);
				break;
			case MenuShowRules:
				SetShowRules(!_showRules);
				break;
			case MenuLeftPanel:
				_leftShown = !_leftShown;
				LayOutPanels();
				break;
			case MenuRightPanel:
				_rightShown = !_rightShown;
				LayOutPanels();
				break;
			case MenuExportRoom:
				ExportPlan();
				break;
			case MenuExportAll:
				ExportAllRooms();
				break;
			case MenuUndo:
				Undo();
				break;
			case MenuRedo:
				Redo();
				break;
			case >= MenuDeleteSaved:
				if (id - MenuDeleteSaved < _savedPaths.Count)
					DeleteSavedRoom(_savedPaths[(int)(id - MenuDeleteSaved)]);
				break;
			case >= MenuOpenSaved:
				if (id - MenuOpenSaved < _savedPaths.Count)
					OpenSavedRoom(_savedPaths[(int)(id - MenuOpenSaved)]);
				break;
		}
	}

	// The panels shown or hidden, and the floor's room between them.
	private void LayOutPanels() {
		if (_leftPanel == null || !IsInstanceValid(_leftPanel))
			return;
		_leftPanel.Visible = _leftShown;
		_rightPanel.Visible = _rightShown;
		_canvasArea.OffsetLeft = _leftShown ? LeftWidth : 0.0f;
		_canvasArea.OffsetRight = _rightShown ? -RightWidth : 0.0f;
		_canvasArea.OffsetTop = TopBarHeight;
	}

	// A panel down one side, under the top bar: a column of cards, scrolling.
	private VBoxContainer AddSidePanel(Control root, bool left, string heading) {
		var panel = new PanelContainer { ThemeTypeVariation = left ? "LeftPanel" : "RightPanel" };
		panel.AnchorTop = 0.0f;
		panel.AnchorBottom = 1.0f;
		panel.AnchorLeft = panel.AnchorRight = left ? 0.0f : 1.0f;
		panel.OffsetTop = TopBarHeight;
		if (left)
			panel.OffsetRight = LeftWidth;
		else
			panel.OffsetLeft = -RightWidth;
		root.AddChild(panel);
		var scroll = new ScrollContainer { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
		panel.AddChild(scroll);
		var column = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
		column.AddThemeConstantOverride("separation", 10);
		scroll.AddChild(column);
		column.AddChild(new Label { Text = heading, ThemeTypeVariation = "PanelHeading" });
		if (left) {
			_leftPanel = panel;
			_leftScroll = scroll;
		}
		else {
			_rightPanel = panel;
			_rightScroll = scroll;
		}
		return column;
	}

	// A card of a panel, under a title it folds away by - folded or not, as last left.
	private VBoxContainer AddCard(VBoxContainer column, string title) {
		var card = new FoldableContainer { Title = title, Folded = _folded.Contains(title), FocusMode = Control.FocusModeEnum.None };
		card.FoldingChanged += folded => {
			if (folded)
				_folded.Add(title);
			else
				_folded.Remove(title);
		};
		column.AddChild(card);
		var box = new VBoxContainer();
		box.AddThemeConstantOverride("separation", 8);
		card.AddChild(box);
		return box;
	}

	// --- The left panel: what makes the floor

	private void BuildLeftPanel(Control root) {
		VBoxContainer column = AddSidePanel(root, left: true, "THE FLOOR");
		BuildRoomCard(column);
		BuildPatternCard(column);
		BuildTilesCard(column);
		// The matching rules come with the Penrose rhombi only.
		if (_plan.Pattern == Pattern.PenroseRhombs)
			BuildRulesCard(column);
	}

	private void BuildRoomCard(VBoxContainer column) {
		VBoxContainer box = AddCard(column, "Room");
		GridContainer grid = AddFieldGrid(box);
		grid.AddChild(FieldLabel("Name", "What the room's called: its tab, and the name it's saved under."));
		_roomNameField = new LineEdit { Text = CurrentRoom.Name, PlaceholderText = "Name this room", SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
		LineEdit nameField = _roomNameField;
		nameField.TextChanged += RenameRoom;
		nameField.TextSubmitted += _ => nameField.ReleaseFocus();
		// A name can't be left empty: it goes back to the room's.
		nameField.FocusExited += () => {
			if (nameField.Text.Trim() == "")
				nameField.Text = CurrentRoom.Name;
		};
		grid.AddChild(nameField);
		AddChoiceField(grid, "Shape", new[] { "Rectangle", "Drawn outline" }, (int)_plan.RoomShape, index => SetRoomShape((RoomShape)index));
		if (_plan.RoomShape == RoomShape.Rectangle) {
			AddNumberField(grid, "Width", _plan.RoomWidth, 20.0f, 5000.0f, 1.0f, value => ChangeRoom(() => _plan.RoomWidth = value));
			AddNumberField(grid, "Depth", _plan.RoomDepth, 20.0f, 5000.0f, 1.0f, value => ChangeRoom(() => _plan.RoomDepth = value));
		}
		AddNumberField(grid, "Padding", _plan.Padding, 0.0f, 500.0f, 1.0f, value => ChangeRoom(() => _plan.Padding = value),
			"How far past the walls the pattern is shown, faded - to see how it carries on.");
		// The view stays as it is: the gap's worth zooming in on.
		AddNumberField(grid, "Expansion gap", _plan.WallGap, 0.0f, PlanLimits.MaxWallGap, 0.1f, value => {
			_plan.WallGap = value;
			_dirty = true;
		}, "How far short of the walls the floor stops - usually 1 to 1.5 cm, hidden by the skirting. The tiles are cut to it.");
		if (_plan.RoomShape == RoomShape.Drawn) {
			HBoxContainer tools = AddButtonRow(box);
			_drawButton = AddButton(tools, "Draw new", () => SetRoomTool(_roomTool == RoomTool.Draw ? RoomTool.None : RoomTool.Draw));
			_editButton = AddButton(tools, "Edit corners", () => SetRoomTool(_roomTool == RoomTool.Edit ? RoomTool.None : RoomTool.Edit));
			// Kept from taking the focus, which would let Enter press them.
			_drawButton.FocusMode = _editButton.FocusMode = Control.FocusModeEnum.None;
			AddNote(box, "The corners, in cm - type over one to move it exactly.");
			_cornerGrid = new GridContainer { Columns = 3 };
			_cornerGrid.AddThemeConstantOverride("h_separation", 8);
			box.AddChild(_cornerGrid);
			UpdateCornerFields();
		}
		// With other rooms on the plan: where this one is among them.
		if (_rooms.Count > 1) {
			box.AddChild(new Label { Text = "Place on the plan", ThemeTypeVariation = "SubHeading" });
			GridContainer place = AddFieldGrid(box);
			_positionFields[0] = AddNumberField(place, "Left edge", 0.0f, -100000.0f, 100000.0f, 1.0f, value => PlaceRoomEdge(0, value),
				"Where the room's leftmost wall is on the plan, in cm. Every room's place is measured alike, so this sets the gaps between them - the walls' thickness, say.");
			_positionFields[1] = AddNumberField(place, "Top edge", 0.0f, -100000.0f, 100000.0f, 1.0f, value => PlaceRoomEdge(1, value),
				"Where the room's topmost wall is on the plan, in cm.");
			UpdatePositionFields();
			HBoxContainer moveRow = AddButtonRow(box);
			_moveButton = AddButton(moveRow, "Move on the plan", () => SetRoomTool(_roomTool == RoomTool.Move ? RoomTool.None : RoomTool.Move),
				"Drag the rooms about the plan with the mouse - their corners line up with other rooms' nearby.");
			_moveButton.FocusMode = Control.FocusModeEnum.None;
		}
		_roomInfo = AddNote(box, "");
	}

	private void BuildPatternCard(VBoxContainer column) {
		VBoxContainer box = AddCard(column, "Pattern");
		var patterns = new OptionButton {
			ClipText = true,
			FitToLongestItem = false,
			FocusMode = Control.FocusModeEnum.None,
			SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
		};
		foreach (Pattern pattern in Enum.GetValues<Pattern>())
			patterns.AddItem(PatternCatalog.Of(pattern).Name, (int)pattern);
		patterns.Selected = patterns.GetItemIndex((int)_plan.Pattern);
		patterns.ItemSelected += index => SetPattern((Pattern)patterns.GetItemId((int)index));
		box.AddChild(patterns);
		GridContainer sizeGrid = AddFieldGrid(box);
		switch (_plan.Pattern) {
			case Pattern.KitesAndDarts:
				AddNumberField(sizeGrid, "Long side", _plan.KiteSide, 5.0f, 200.0f, 0.5f, value => ChangeTileSize(() => _plan.KiteSide = value));
				break;
			case Pattern.AmmannBeenker:
				AddNumberField(sizeGrid, "Edge length", _plan.SquareEdge, 5.0f, 200.0f, 0.5f, value => ChangeTileSize(() => _plan.SquareEdge = value));
				break;
			case Pattern.Hats:
				AddNumberField(sizeGrid, "Short side", _plan.HatSide, 2.0f, 60.0f, 0.5f, value => ChangeTileSize(() => _plan.HatSide = value));
				break;
			case Pattern.BasketWeave:
				AddNumberField(sizeGrid, "Plank width", _plan.BasketWidth, 2.0f, 60.0f, 0.5f, value => ChangeTileSize(() => _plan.BasketWidth = value));
				AddChoiceField(sizeGrid, "Planks per square", Enumerable.Range(PlanLimits.MinBasketPlanks, PlanLimits.MaxBasketPlanks - PlanLimits.MinBasketPlanks + 1).Select(n => n.ToString()).ToArray(),
					_plan.BasketPlanks - PlanLimits.MinBasketPlanks, index => ChangeTileSize(() => _plan.BasketPlanks = PlanLimits.MinBasketPlanks + index));
				break;
			case Pattern.PenroseRhombs:
				AddNumberField(sizeGrid, "Edge length", _plan.Edge, 5.0f, 200.0f, 0.5f, value => ChangeTileSize(() => _plan.Edge = value));
				break;
			default: // the plank patterns, which share their planks' size
				AddNumberField(sizeGrid, "Plank width", _plan.PlankWidth, 2.0f, 100.0f, 0.5f, value => ChangeTileSize(() => _plan.PlankWidth = value));
				AddNumberField(sizeGrid, "Plank length", _plan.PlankLength, 5.0f, 400.0f, 0.5f, value => ChangeTileSize(() => _plan.PlankLength = value));
				if (_plan.Pattern == Pattern.Herringbone) {
					AddChoiceField(sizeGrid, "Side by side", new[] { "1 plank (single)", "2 planks (double)", "3 planks (triple)" },
						_plan.HerringboneCourses - 1, index => ChangeTileSize(() => _plan.HerringboneCourses = index + 1));
				}
				else if (_plan.Pattern == Pattern.Chevron) {
					AddChoiceField(sizeGrid, "Ends cut at", PatternCatalog.ChevronAngles.Select(angle => $"{angle:0}° - points {2.0f * angle:0}°").ToArray(),
						Math.Max(0, Array.IndexOf(PatternCatalog.ChevronAngles, _plan.ChevronAngle)), index => ChangeTileSize(() => _plan.ChevronAngle = PatternCatalog.ChevronAngles[index]));
				}
				else if (_plan.Pattern == Pattern.Straight) {
					AddChoiceField(sizeGrid, "Row offset", PatternCatalog.StaggerNames, (int)_plan.Stagger, index => ChangeTileSize(() => _plan.Stagger = (Stagger)index));
				}
				break;
		}
		// The pattern's turn: a slider, and the angle it's at.
		sizeGrid.AddChild(FieldLabel("Rotation", "The pattern turned under the room, about the room's middle."));
		var turn = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
		turn.AddThemeConstantOverride("separation", 8);
		sizeGrid.AddChild(turn);
		_rotationSlider = new HSlider {
			MinValue = 0.0,
			MaxValue = 360.0,
			Step = 0.5,
			Value = _plan.RotationDegrees,
			FocusMode = Control.FocusModeEnum.None,
			SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
			SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
		};
		_rotationSlider.ValueChanged += value => {
			_plan.RotationDegrees = (float)value;
			UpdateRotationLabel();
			_dirty = true;
		};
		turn.AddChild(_rotationSlider);
		_rotationLabel = new Label { HorizontalAlignment = HorizontalAlignment.Right, CustomMinimumSize = new Vector2(48.0f, 0.0f) };
		turn.AddChild(_rotationLabel);
		UpdateRotationLabel();
		_shapeInfo = AddNote(box, "");
		UpdateShapeInfo();
		HBoxContainer patternButtons = AddButtonRow(box);
		AddButton(patternButtons, "Reset pattern", () => {
			PatternOffset = Vector2.Zero;
			_rotationSlider.Value = 0.0;
			_dirty = true;
		}, "Puts the pattern back where it starts, unturned.");
		AddButton(patternButtons, "Fit view", FitView, "Frames the room in view.");
		HBoxContainer searchButtons = AddButtonRow(box);
		_searchButton = AddButton(searchButtons, "", () => {
			if (_search != null)
				StopSearch("Stopped - the pattern stays where it was.");
			else
				StartSearch();
		});
		_searchButton.SizeFlagsStretchRatio = 2.0f;
		_putBackButton = AddButton(searchButtons, "Put back", PutBack, "Slides the pattern back to where it lay before the search.");
		_searchInfo = AddNote(box, "");
		UpdateSearchPanel();
	}

	private void BuildTilesCard(VBoxContainer column) {
		VBoxContainer box = AddCard(column, "Tiles and wood");
		string[] woodNames = Woods.Select(wood => wood.Name).ToArray();
		for (int type = 0; type < _plan.TypeCount; type++) {
			int of = type;
			box.AddChild(new Label { Text = _plan.Info.Names[of], ThemeTypeVariation = "SubHeading" });
			GridContainer grid = AddFieldGrid(box);
			AddChoiceField(grid, "Wood", woodNames, Array.IndexOf(Woods, _woods[of].Species), index => ChooseWood(of, Woods[index]),
				"A photo of real wood on the tiles. Choosing a wood gives the tiles its own color, and its name as their material - change either after as you like.");
			grid.AddChild(FieldLabel("Color"));
			var picker = new ColorPickerButton {
				Color = TypeColors[of],
				EditAlpha = false,
				CustomMinimumSize = new Vector2(0.0f, 28.0f),
				SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
			};
			picker.ColorChanged += color => {
				SetColor(of, color);
				if (_swatches[of] != null)
					_swatches[of].Color = color;
				Redraw();
			};
			grid.AddChild(picker);
			_colorPickers[of] = picker;
			grid.AddChild(FieldLabel("Material", "What the tiles are made of - their name on the shopping list."));
			var material = new LineEdit { Text = _plan.Tiles[of].Name, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
			material.TextChanged += text => {
				_plan.Tiles[of].Name = text.Trim();
				UpdateAllRooms();
			};
			material.TextSubmitted += _ => material.ReleaseFocus();
			grid.AddChild(material);
			_materialFields[of] = material;
		}
		GridContainer grainGrid = AddFieldGrid(box);
		AddChoiceField(grainGrid, "Grain", new[] { "Along a side", "Along the long diagonal" }, (int)_grain, index => {
			_grain = (Grain)index;
			LayWood();
			Redraw();
		}, "Along a side, the grain follows each tile's longest side - as tiles cut from a plank come out.");
		_showWoodBox = new CheckBox { Text = "Show the wood", ButtonPressed = _showWood, FocusMode = Control.FocusModeEnum.None };
		_showWoodBox.Toggled += SetShowWood;
		box.AddChild(_showWoodBox);
		_woodNote = AddNote(box, WoodNote());
	}

	private void BuildRulesCard(VBoxContainer column) {
		VBoxContainer box = AddCard(column, "Matching rules");
		_showRulesBox = new CheckBox { Text = "Show the rules", ButtonPressed = _showRules, FocusMode = Control.FocusModeEnum.None };
		_showRulesBox.Toggled += SetShowRules;
		box.AddChild(_showRulesBox);
		_ruleInfo = AddNote(box, "");
		AddNote(box, "Red arcs only ever meet red, and blue only blue; tiles outlined yellow break that. With the rules showing, left-click a tile to turn it round, right-click to rotate the circle of three tiles at it - or let the buttons try every such fix. Ctrl+Z takes back the last thing done, a fix too.");
		var fixes = new GridContainer { Columns = 2 };
		fixes.AddThemeConstantOverride("h_separation", 8);
		fixes.AddThemeConstantOverride("v_separation", 8);
		box.AddChild(fixes);
		AddButton(fixes, "Flip tiles", () => RunPass(breakers => PenroseTiling.TryFlipAllSingleTiles(_planner.Board.Tiles, _plan.Edge, breakers), "Turned {0} tile(s)"),
			"Turns round every tile that breaks the rules, where that mends it.");
		AddButton(fixes, "Flip stars", () => RunPass(breakers => PenroseTiling.TryFlipAllStarsInsideOut(_planner.Board.Tiles, _planner.Board.Vertices, _plan.Edge, breakers), "Turned {0} star(s)"),
			"Turns stars of tiles inside out, where that mends them.");
		AddButton(fixes, "Rotate circles", () => RunPass(breakers => PenroseTiling.TryFlipAllCircleTriplets(_planner.Board.Tiles, _planner.Board.Vertices, _plan.Edge, breakers), "Rotated {0} circle(s)"),
			"Rotates circles of three tiles, where that mends them.");
		AddButton(fixes, "Undo fix", UndoFix, "Takes back the last fix - even with other things done since.");
		AddButton(fixes, "Undo all fixes", () => {
			_plan.Fixes.Clear();
			_dirty = true;
			ShowStatus("Took back every fix.");
		});
		_status = AddNote(box, "");
	}

	private void SetShowWood(bool on) {
		_showWood = on;
		if (_showWoodBox != null && IsInstanceValid(_showWoodBox))
			_showWoodBox.SetPressedNoSignal(on);
		Redraw();
	}

	private void SetShowRules(bool on) {
		_showRules = on;
		if (_showRulesBox != null && IsInstanceValid(_showRulesBox))
			_showRulesBox.SetPressedNoSignal(on);
		UpdateRuleInfo();
		Redraw();
	}

	// --- The right panel: what it takes

	private void BuildRightPanel(Control root) {
		VBoxContainer column = AddSidePanel(root, left: false, "WHAT IT TAKES");

		VBoxContainer needed = AddCard(column, "Tiles needed");
		var counts = new GridContainer { Columns = 4 };
		counts.AddThemeConstantOverride("h_separation", 14);
		needed.AddChild(counts);
		foreach (string header in new[] { "", "Whole", "Cut", "Total" })
			counts.AddChild(new Label { Text = header, ThemeTypeVariation = "FieldLabel", HorizontalAlignment = HorizontalAlignment.Right });
		// A pattern of one tile type has just its row.
		foreach (string row in _plan.TypeCount == 1 ? new[] { "0" } : new[] { "0", "1", "All" }) {
			var name = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
			name.AddThemeConstantOverride("separation", 6);
			if (row != "All") {
				int type = row == "0" ? 0 : 1;
				_swatches[type] = new ColorRect {
					Color = TypeColors[type],
					CustomMinimumSize = new Vector2(14.0f, 14.0f),
					SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
				};
				name.AddChild(_swatches[type]);
				name.AddChild(new Label { Text = _plan.Info.Rows[type] });
			}
			else {
				name.AddChild(new Label { Text = "All" });
			}
			counts.AddChild(name);
			foreach (string countColumn in new[] { "Whole", "Cut", "Total" }) {
				var label = new Label { HorizontalAlignment = HorizontalAlignment.Right };
				counts.AddChild(label);
				_countLabels[$"{row}{countColumn}"] = label;
			}
		}
		_ratioInfo = new Label { ThemeTypeVariation = "FieldLabel" };
		needed.AddChild(_ratioInfo);
		_summary = AddNote(needed, "");

		VBoxContainer skirting = AddCard(column, "Skirting");
		GridContainer skirtingGrid = AddFieldGrid(skirting);
		AddNumberField(skirtingGrid, "Doorways", _plan.Doorways, 0.0f, 10000.0f, 1.0f, value => {
			_plan.Doorways = value;
			UpdateSkirtingInfo();
		}, "The door openings' widths, added up - no skirting goes across them.");
		AddNumberField(skirtingGrid, "Board length", _plan.BoardLength, 30.0f, 600.0f, 1.0f, value => {
			_plan.BoardLength = value;
			UpdateSkirtingInfo();
		}, "How long the skirting boards come.");
		_skirtingInfo = AddNote(skirting, "");
		UpdateSkirtingInfo();

		_allRoomsBox = AddCard(column, "All rooms");

		VBoxContainer export = AddCard(column, "Shopping data");
		Button exportRoom = AddButton(export, "Export this room", ExportPlan);
		exportRoom.ThemeTypeVariation = "AccentButton";
		AddButton(export, "Export all rooms", ExportAllRooms);
		AddNote(export, "Copies the shopping data to the clipboard - ready to paste into an AI prompt - and saves it, with every tile of the layout, in the plans folder.");
	}

	// --- Over the floor

	// What's shown over the floor, in its part of the window: at its top left, what the
	// mouse does while the room's outline is being drawn or edited; along its foot, the
	// tile under the pointer and how the last thing done went. None of it stops the
	// mouse from reaching the floor.
	private void BuildFloorOverlay(Control root) {
		_canvasArea = new Control { MouseFilter = Control.MouseFilterEnum.Ignore };
		_canvasArea.SetAnchorsPreset(Control.LayoutPreset.FullRect);
		root.AddChild(_canvasArea);

		_toolHint = new Label {
			Position = new Vector2(12.0f, 12.0f),
			AutowrapMode = TextServer.AutowrapMode.WordSmart,
			CustomMinimumSize = new Vector2(520.0f, 0.0f),
			Visible = false,
		};
		var hintStyle = new StyleBoxFlat {
			BgColor = new Color(0.05f, 0.06f, 0.09f, 0.9f),
			ContentMarginLeft = 12.0f,
			ContentMarginRight = 12.0f,
			ContentMarginTop = 8.0f,
			ContentMarginBottom = 8.0f,
		};
		hintStyle.SetCornerRadiusAll(6);
		_toolHint.AddThemeStyleboxOverride("normal", hintStyle);
		_toolHint.AddThemeFontSizeOverride("font_size", 13);
		_toolHint.AddThemeColorOverride("font_color", Draft);
		_canvasArea.AddChild(_toolHint);

		var bar = new PanelContainer { ThemeTypeVariation = "StatusBar", MouseFilter = Control.MouseFilterEnum.Ignore };
		bar.AnchorLeft = 0.0f;
		bar.AnchorRight = 1.0f;
		bar.AnchorTop = bar.AnchorBottom = 1.0f;
		bar.GrowVertical = Control.GrowDirection.Begin;
		_canvasArea.AddChild(bar);
		var lines = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
		lines.AddThemeConstantOverride("separation", 2);
		bar.AddChild(lines);
		_message = new Label { ThemeTypeVariation = "StatusLabel", AutowrapMode = TextServer.AutowrapMode.WordSmart, Visible = false };
		lines.AddChild(_message);
		_hoverInfo = new Label { ThemeTypeVariation = "StatusLabel", AutowrapMode = TextServer.AutowrapMode.WordSmart };
		lines.AddChild(_hoverInfo);
	}

	// How the last thing done went, over the floor's foot until the next.
	private void ShowMessage(string text) {
		_lastMessage = text;
		if (_message == null || !IsInstanceValid(_message))
			return;
		_message.Text = text;
		_message.Visible = text != "";
	}

	private void SetPattern(Pattern pattern) {
		if (pattern == _plan.Pattern)
			return;
		_plan.Pattern = pattern;
		_dirty = true;
		ForgetSearch();
		RebuildPanel();
	}

	// A tile type made of another wood: its photo, and the wood's own color and its
	// name as the material - either to change after as you like.
	private void ChooseWood(int type, Species wood) {
		_woods[type].Species = wood;
		SetColor(type, wood.Color);
		_plan.Tiles[type].Name = wood.Name;
		// Setting them here doesn't call back.
		if (_colorPickers[type] != null)
			_colorPickers[type].Color = wood.Color;
		if (_materialFields[type] != null)
			_materialFields[type].Text = wood.Name;
		if (_swatches[type] != null)
			_swatches[type].Color = wood.Color;
		_woodNote.Text = WoodNote();
		LayWood(); // the photo's size, and which way its grain runs
		UpdateAllRooms();
		Redraw();
	}

	// What the wood section says about the photos.
	private string WoodNote() {
		Species[] used = _woods.Take(_plan.TypeCount).Select(wood => wood.Species).Distinct().ToArray();
		string[] missing = used.Where(wood => PhotoOf(wood) == null).Select(wood => wood.Name.ToLowerInvariant()).ToArray();
		if (missing.Length > 0)
			return $"The photo of {string.Join(" and ", missing)} (res://textures/wood) couldn't be loaded - its tiles show their plain color.";
		string photos = used.Length == 1
			? $"A photo of real {used[0].Name.ToLowerInvariant()}, shaded to the color{(_plan.TypeCount == 1 ? "" : "s")} above"
			: $"Photos of real {used[0].Name.ToLowerInvariant()} ({_plan.Info.Words[0]}) and {used[1].Name.ToLowerInvariant()} ({_plan.Info.Words[1]}), shaded to the colors above";
		return $"{photos}.";
	}

	private void ChangeTileSize(Action change) {
		change();
		UpdateShapeInfo();
		_dirty = true;
	}

	private void ChangeRoom(Action change) {
		change();
		_dirty = true;
		UpdateRoomGeometry();
		UpdateRoomPanel();
		FrameRoom();
	}

	private void UpdateShapeInfo() {
		float root2 = Mathf.Sqrt(2.0f), root3 = Mathf.Sqrt(3.0f);
		switch (_plan.Pattern) {
			case Pattern.KitesAndDarts:
				_shapeInfo.Text = $"Kite: two sides of {_plan.KiteSide:0.##} cm and two of {_plan.KiteSide / RoomPlan.Phi:0.##} cm, corners 72°, 72°, 72° and 144°, {_plan.TypeArea(0):0} cm²\n"
					+ $"Dart: two sides of {_plan.KiteSide:0.##} cm and two of {_plan.KiteSide / RoomPlan.Phi:0.##} cm, corners 72°, 36°, 36° and 216° (the inward one), {_plan.TypeArea(1):0} cm²";
				break;
			case Pattern.AmmannBeenker:
				_shapeInfo.Text = $"Square: {_plan.SquareEdge:0.##} cm sides, {_plan.TypeArea(0):0} cm²\n"
					+ $"Rhombus: {_plan.SquareEdge:0.##} cm sides, corners 45° and 135°, height {_plan.SquareEdge / root2:0.0} cm, {_plan.TypeArea(1):0} cm²";
				break;
			case Pattern.Hats:
				_shapeInfo.Text = $"Hat: 13 sides, {_plan.HatSide:0.##}, {_plan.HatSide * root3:0.##} and {2.0f * _plan.HatSide:0.##} cm long, {_plan.TypeArea(0):0} cm²\n"
					+ "Mirrored hat: the same, turned over - tiles with a top face (wood, say) need cutting as a mirror image.";
				break;
			case Pattern.Herringbone:
				string courses = _plan.HerringboneCourses switch { 2 => " - two side by side", 3 => " - three side by side", _ => "" };
				_shapeInfo.Text = $"Planks {_plan.PlankShort:0.##} × {_plan.PlankLong:0.##} cm, {_plan.TypeArea(0):0} cm²{courses}: the A planks run one way, the B planks the other.";
				if (_plan.HerringboneCourses * _plan.PlankShort >= _plan.PlankLong) {
					_shapeInfo.Text += _plan.HerringboneCourses == 1
						? "\nSquare planks make no herringbone - make them longer than they're wide."
						: $"\n{_plan.HerringboneCourses} planks side by side are as wide as they're long, or wider - herringbone wants them over {_plan.HerringboneCourses} times as long as wide.";
				}
				break;
			case Pattern.Chevron:
				_shapeInfo.Text = $"Planks {_plan.PlankShort:0.##} cm wide, parallelograms {_plan.PlankLong:0.##} cm along their long sides, ends {_plan.ChevronEnd:0.##} cm cut at {_plan.ChevronAngle:0}°, {_plan.TypeArea(0):0} cm²\n"
					+ $"The B planks are A's mirror image - they meet in points of {2.0f * _plan.ChevronAngle:0}°.";
				break;
			case Pattern.Straight:
				_shapeInfo.Text = $"Planks {_plan.PlankShort:0.##} × {_plan.PlankLong:0.##} cm, {_plan.TypeArea(0):0} cm², {JointsText}.";
				break;
			case Pattern.BasketWeave:
				_shapeInfo.Text = $"Planks {_plan.BasketWidth:0.##} × {_plan.BasketLength:0.##} cm, {_plan.TypeArea(0):0} cm², {_plan.BasketPlanks} side by side to each {_plan.BasketLength:0.##} cm square: the A planks run one way, the B planks the other.";
				break;
			case Pattern.Ladder:
				_shapeInfo.Text = $"Planks {_plan.PlankShort:0.##} × {_plan.PlankLong:0.##} cm, {_plan.TypeArea(0):0} cm², for rails and rungs alike: the rails run end to end, the rungs across between them.";
				break;
			case Pattern.Windmill:
				_shapeInfo.Text = _plan.HasNoInserts
					? $"Square planks, {_plan.PlankShort:0.##} cm, {_plan.TypeArea(0):0} cm², leave no room for inserts - make the planks longer than they're wide."
					: $"Planks {_plan.PlankShort:0.##} × {_plan.PlankLong:0.##} cm, {_plan.TypeArea(0):0} cm², four round each insert\nInsert: {_plan.InsertSide:0.##} cm square, {_plan.TypeArea(1):0} cm²";
				break;
			default:
				// A rhombus's height - the distance between its parallel sides - is its
				// edge times the sine of its corner angle.
				float thickHeight = _plan.Edge * Mathf.Sin(Mathf.DegToRad(72.0f));
				float thinHeight = _plan.Edge * Mathf.Sin(Mathf.DegToRad(36.0f));
				_shapeInfo.Text = $"Thick: 72°/108°, height {thickHeight:0.0} cm, {_plan.Edge * thickHeight:0} cm²\nThin: 36°/144°, height {thinHeight:0.0} cm, {_plan.Edge * thinHeight:0} cm²";
				break;
		}
	}

	private void UpdateRotationLabel() => _rotationLabel.Text = $"{_plan.RotationDegrees:0.0}°";

	// Rule-breaking tiles that are on show - on the floor or in the padding. Ones
	// further out, in the margin the pattern is generated with, don't count.
	private int RuleBreakersOnShow() {
		int count = 0;
		foreach (FloorTile tile in _floor) {
			if (_planner.Board.RuleBreakers.Contains(tile.BoardId))
				count++;
		}
		return count;
	}

	private void UpdateRuleInfo() {
		if (_ruleInfo == null)
			return;
		if (_planner.Board.TooManyTiles) {
			_ruleInfo.Text = "";
			return;
		}
		int onFloor = 0, inPadding = 0;
		foreach (FloorTile tile in _floor) {
			if (!_planner.Board.RuleBreakers.Contains(tile.BoardId))
				continue;
			if (tile.Placement == Placement.Outside)
				inPadding++;
			else
				onFloor++;
		}
		string fixes = _plan.Fixes.Count == 0 ? "" : $" {_plan.Fixes.Count} fix(es) applied.";
		_ruleInfo.Text = onFloor + inPadding == 0
			? $"Every tile obeys the matching rules.{fixes}"
			: $"{onFloor + inPadding} tile(s) break the rules: {onFloor} on the floor, {inPadding} in the padding.{fixes}";
	}

	private void ShowStatus(string text) {
		if (_status != null)
			_status.Text = text;
	}

	private void UpdateCounts() {
		FloorReport report = FloorReport.Of(_plan, _planner.Floor);
		// A pattern of one tile type has none of a second.
		TypeTotals Totals(int type) => type < report.Totals.Length ? report.Totals[type] : new TypeTotals();
		var whole = new[] { Totals(0).Whole, Totals(1).Whole };
		var cut = new[] { Totals(0).Cut, Totals(1).Cut };
		var laid = new[] { Totals(0).LaidArea, Totals(1).LaidArea }; // cm² of floor each type covers
		int smallCuts = report.SmallCuts;
		void Row(string row, int wholeTiles, int cutTiles) {
			// A pattern of one tile type has no rows for a second, or for all.
			if (!_countLabels.ContainsKey($"{row}Whole"))
				return;
			_countLabels[$"{row}Whole"].Text = wholeTiles.ToString();
			_countLabels[$"{row}Cut"].Text = cutTiles.ToString();
			_countLabels[$"{row}Total"].Text = (wholeTiles + cutTiles).ToString();
		}
		Row("0", whole[0], cut[0]);
		Row("1", whole[1], cut[1]);
		Row("All", whole[0] + whole[1], cut[0] + cut[1]);
		int total0 = whole[0] + cut[0], total1 = whole[1] + cut[1];
		_ratioInfo.Text = total1 > 0 ? $"{_plan.Info.RatioName} = {(float)total0 / total1:0.00} : 1 by count" : "";
		_ratioInfo.Visible = total1 > 0;

		if (_planner.Board.TooManyTiles) {
			_summary.Text = $"Too many tiles to lay out (over {PlanLimits.MaxTiles}) - try bigger tiles or a smaller room.";
			return;
		}
		string areaRatio = laid[1] > 0.0f ? $" - {laid[0] / laid[1]:0.00} : 1 by area" : "";
		string covered = _plan.TypeCount == 1
			? $"{_plan.Info.Words[0]} {laid[0] / 10000.0f:0.00} m²"
			: $"{_plan.Info.Words[0]} {laid[0] / 10000.0f:0.00} m², {_plan.Info.Words[1]} {laid[1] / 10000.0f:0.00} m²{areaRatio}";
		string floor = _plan.WallGap > 0.0f
			? $"Floor {_roomArea / 10000.0f:0.00} m², {_layArea / 10000.0f:0.00} m² of it inside the {_plan.WallGap:0.#} cm expansion gap"
			: $"Floor {_roomArea / 10000.0f:0.00} m²";
		_summary.Text = $"{floor}: {covered}.\n"
			+ $"{LongRunNote}\n"
			+ $"Small cuts (under {PlanLimits.SmallCutShare * 100.0f:0}% of a tile, shown red): {smallCuts}.\n"
			+ "Every cut piece is counted as a whole tile; off-cuts aren't reused.";
	}

	// How the two tile types work out over a floor far bigger than any room.
	private string LongRunNote => _plan.Pattern switch {
		// Kites are the golden ratio times as big as darts, as thick rhombi are thin
		// ones, so where they outnumber them by the golden ratio they cover its square
		// times the area.
		Pattern.KitesAndDarts => $"On a big floor kite : dart tends to the golden ratio, {RoomPlan.Phi:0.000} : 1 ({RoomPlan.Phi * RoomPlan.Phi:0.000} : 1 by area).",
		Pattern.AmmannBeenker => $"On a big floor square : rhombus tends to 1 : √2, {1.0f / Mathf.Sqrt(2.0f):0.000} : 1 - the same area of each.",
		Pattern.Hats => $"On a big floor hat : mirrored tends to φ⁴, {Mathf.Pow(RoomPlan.Phi, 4.0f):0.000} : 1 - about one hat in eight is mirrored.",
		Pattern.Herringbone or Pattern.Chevron or Pattern.BasketWeave => $"{_plan.Info.Name} takes as many A planks as B planks, give or take a few along the walls.",
		Pattern.Straight => _plan.Stagger == Stagger.Wild
			? "Laid wild, the cut-off end of each row usually starts the next - so fewer planks are needed than counted here."
			: "Off-cuts from the row ends can often be used at other row ends - so fewer planks may be needed than counted here.",
		Pattern.Ladder => $"On a big floor rails : rungs tends to the planks' width : length, {_plan.LongRunRatio:0.000} : 1, by count and by area alike.",
		Pattern.Windmill => _plan.HasNoInserts
			? "Square planks leave no inserts."
			: $"Four planks to each insert - planks : inserts by area {4.0f * _plan.TypeArea(0) / _plan.TypeArea(1):0.00} : 1.",
		_ => $"On a big Penrose floor thick : thin tends to the golden ratio, {RoomPlan.Phi:0.000} : 1 ({RoomPlan.Phi * RoomPlan.Phi:0.000} : 1 by area).",
	};

	// --- Fields

	private static Label AddNote(VBoxContainer box, string text) {
		var label = new Label {
			Text = text,
			ThemeTypeVariation = "Note",
			AutowrapMode = TextServer.AutowrapMode.WordSmart,
			SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
		};
		box.AddChild(label);
		return label;
	}

	private static GridContainer AddFieldGrid(VBoxContainer box) {
		var grid = new GridContainer { Columns = 2 };
		grid.AddThemeConstantOverride("h_separation", 12);
		grid.AddThemeConstantOverride("v_separation", 6);
		box.AddChild(grid);
		return grid;
	}

	private static HBoxContainer AddButtonRow(VBoxContainer box) {
		var row = new HBoxContainer();
		row.AddThemeConstantOverride("separation", 8);
		box.AddChild(row);
		return row;
	}

	// A field's name, before it in a grid - telling more when the pointer's on it, if
	// there's more to tell.
	private static Label FieldLabel(string text, string tip = null) {
		var label = new Label {
			Text = text,
			ThemeTypeVariation = "FieldLabel",
			VerticalAlignment = VerticalAlignment.Center,
			CustomMinimumSize = new Vector2(96.0f, 0.0f),
		};
		if (tip != null) {
			label.TooltipText = Wrapped(tip);
			label.MouseFilter = Control.MouseFilterEnum.Pass; // a label takes no notice of the mouse, else
		}
		return label;
	}

	private static SpinBox AddNumberField(GridContainer grid, string label, float value, float min, float max, float step, Action<float> changed, string tip = null) {
		grid.AddChild(FieldLabel(label, tip));
		var spin = new SpinBox {
			MinValue = min,
			MaxValue = max,
			Step = step,
			Value = value,
			Suffix = "cm",
			SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
			TooltipText = tip == null ? "" : Wrapped(tip),
		};
		spin.ValueChanged += v => changed((float)v);
		LetGoOnEnter(spin);
		grid.AddChild(spin);
		return spin;
	}

	// Enter leaves a number field as well as entering what's typed - so that Ctrl+Z
	// after it undoes the change, not the typing.
	private static void LetGoOnEnter(SpinBox spin) {
		LineEdit line = spin.GetLineEdit();
		line.TextSubmitted += _ => line.ReleaseFocus();
	}

	private static void AddChoiceField(GridContainer grid, string label, string[] choices, int selected, Action<int> changed, string tip = null) {
		grid.AddChild(FieldLabel(label, tip));
		var options = new OptionButton {
			ClipText = true,
			FitToLongestItem = false,
			SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
			FocusMode = Control.FocusModeEnum.None,
			TooltipText = tip == null ? "" : Wrapped(tip),
		};
		foreach (string choice in choices)
			options.AddItem(choice);
		options.Selected = selected;
		options.ItemSelected += index => changed((int)index);
		grid.AddChild(options);
	}

	private static Button AddButton(Container parent, string text, Action pressed, string tip = null) {
		var button = new Button {
			Text = text,
			CustomMinimumSize = new Vector2(0.0f, 32.0f),
			SizeFlagsHorizontal = parent is HBoxContainer or GridContainer ? Control.SizeFlags.ExpandFill : Control.SizeFlags.Fill,
			ClipText = true,
			TooltipText = tip == null ? "" : Wrapped(tip),
		};
		button.Pressed += pressed;
		parent.AddChild(button);
		return button;
	}

	// Text broken into lines of about `width` characters: a tooltip doesn't wrap by
	// itself.
	private static string Wrapped(string text, int width = 56) {
		var wrapped = new StringBuilder();
		foreach (string paragraph in text.Split('\n')) {
			if (wrapped.Length > 0)
				wrapped.Append('\n');
			int length = 0;
			foreach (string word in paragraph.Split(' ')) {
				if (length > 0 && length + 1 + word.Length > width) {
					wrapped.Append('\n');
					length = 0;
				}
				else if (length > 0) {
					wrapped.Append(' ');
					length++;
				}
				wrapped.Append(word);
				length += word.Length;
			}
		}
		return wrapped.ToString();
	}

	// --- The look

	private static Theme _uiTheme;

	// The panels' look: dark like the floor's background, the bars darker and the
	// cards lighter, with the warm wood tone (Accent) for titles and what's picked.
	private static Theme UiTheme() {
		if (_uiTheme != null)
			return _uiTheme;
		var theme = new Theme { DefaultFontSize = 14 };
		StyleBoxFlat Box(Color color, int radius = 0, float x = 0.0f, float y = 0.0f) {
			var box = new StyleBoxFlat { BgColor = color, ContentMarginLeft = x, ContentMarginRight = x, ContentMarginTop = y, ContentMarginBottom = y };
			box.SetCornerRadiusAll(radius);
			return box;
		}
		StyleBoxEmpty Empty(float x = 0.0f, float y = 0.0f) =>
			new StyleBoxEmpty { ContentMarginLeft = x, ContentMarginRight = x, ContentMarginTop = y, ContentMarginBottom = y };
		void Variation(string name, string basis) => theme.SetTypeVariation(name, basis);

		// Text.
		theme.SetColor("font_color", "Label", UiText);
		Variation("Note", "Label");
		theme.SetFontSize("font_size", "Note", 12);
		theme.SetColor("font_color", "Note", UiMuted);
		Variation("FieldLabel", "Label");
		theme.SetFontSize("font_size", "FieldLabel", 13);
		theme.SetColor("font_color", "FieldLabel", new Color(0.78f, 0.8f, 0.86f));
		Variation("SubHeading", "Label");
		theme.SetFontSize("font_size", "SubHeading", 13);
		theme.SetColor("font_color", "SubHeading", Accent);
		Variation("PanelHeading", "Label");
		theme.SetFontSize("font_size", "PanelHeading", 11);
		theme.SetColor("font_color", "PanelHeading", UiMuted);
		Variation("AppTitle", "Label");
		theme.SetFontSize("font_size", "AppTitle", 17);
		theme.SetColor("font_color", "AppTitle", Accent);
		Variation("StatusLabel", "Label");
		theme.SetFontSize("font_size", "StatusLabel", 13);

		// The bars and panels.
		theme.SetStylebox("panel", "PanelContainer", Box(UiPanel));
		StyleBoxFlat top = Box(UiBar, 0, 12.0f, 0.0f);
		top.BorderColor = UiLine;
		top.BorderWidthBottom = 1;
		Variation("TopBar", "PanelContainer");
		theme.SetStylebox("panel", "TopBar", top);
		StyleBoxFlat left = Box(UiPanel, 0, 10.0f, 10.0f);
		left.BorderColor = UiLine;
		left.BorderWidthRight = 1;
		Variation("LeftPanel", "PanelContainer");
		theme.SetStylebox("panel", "LeftPanel", left);
		StyleBoxFlat right = Box(UiPanel, 0, 10.0f, 10.0f);
		right.BorderColor = UiLine;
		right.BorderWidthLeft = 1;
		Variation("RightPanel", "PanelContainer");
		theme.SetStylebox("panel", "RightPanel", right);
		StyleBoxFlat status = Box(new Color(UiBar, 0.88f), 0, 12.0f, 5.0f);
		status.BorderColor = UiLine;
		status.BorderWidthTop = 1;
		Variation("StatusBar", "PanelContainer");
		theme.SetStylebox("panel", "StatusBar", status);
		theme.SetStylebox("panel", "ScrollContainer", Empty());
		theme.SetStylebox("focus", "ScrollContainer", Empty());
		theme.SetStylebox("scroll", "VScrollBar", Box(new Color(0.0f, 0.0f, 0.0f, 0.18f), 4, 4.0f, 0.0f));
		theme.SetStylebox("grabber", "VScrollBar", Box(new Color(0.3f, 0.34f, 0.42f), 4, 4.0f, 0.0f));
		theme.SetStylebox("grabber_highlight", "VScrollBar", Box(new Color(0.4f, 0.44f, 0.53f), 4, 4.0f, 0.0f));
		theme.SetStylebox("grabber_pressed", "VScrollBar", Box(Accent, 4, 4.0f, 0.0f));

		// The cards: a title to fold them by, over what's in them.
		StyleBoxFlat Title(Color color, bool folded) {
			StyleBoxFlat box = Box(color, 0, 10.0f, 7.0f);
			box.CornerRadiusTopLeft = box.CornerRadiusTopRight = 7;
			if (folded)
				box.CornerRadiusBottomLeft = box.CornerRadiusBottomRight = 7;
			return box;
		}
		Color titleHover = UiCardTitle.Lightened(0.07f);
		theme.SetStylebox("title_panel", "FoldableContainer", Title(UiCardTitle, false));
		theme.SetStylebox("title_hover_panel", "FoldableContainer", Title(titleHover, false));
		theme.SetStylebox("title_collapsed_panel", "FoldableContainer", Title(UiCardTitle, true));
		theme.SetStylebox("title_collapsed_hover_panel", "FoldableContainer", Title(titleHover, true));
		StyleBoxFlat card = Box(UiCard, 0, 12.0f, 10.0f);
		card.CornerRadiusBottomLeft = card.CornerRadiusBottomRight = 7;
		theme.SetStylebox("panel", "FoldableContainer", card);
		theme.SetStylebox("focus", "FoldableContainer", Empty());
		theme.SetColor("font_color", "FoldableContainer", Accent);
		theme.SetColor("hover_font_color", "FoldableContainer", Accent.Lightened(0.25f));
		theme.SetColor("collapsed_font_color", "FoldableContainer", UiText);
		theme.SetFontSize("font_size", "FoldableContainer", 14);

		// Buttons, and lists to choose from, which look alike.
		foreach (string type in new[] { "Button", "OptionButton" }) {
			theme.SetStylebox("normal", type, Box(UiButton, 5, 10.0f, 5.0f));
			theme.SetStylebox("hover", type, Box(UiButton.Lightened(0.1f), 5, 10.0f, 5.0f));
			theme.SetStylebox("pressed", type, Box(UiButton.Darkened(0.25f), 5, 10.0f, 5.0f));
			theme.SetStylebox("disabled", type, Box(new Color(UiButton, 0.45f), 5, 10.0f, 5.0f));
			theme.SetStylebox("focus", type, Empty());
			theme.SetColor("font_color", type, UiText);
			theme.SetColor("font_focus_color", type, UiText);
			theme.SetColor("font_hover_color", type, Colors.White);
			theme.SetColor("font_pressed_color", type, Accent);
			theme.SetColor("font_hover_pressed_color", type, Accent);
			theme.SetColor("font_disabled_color", type, new Color(UiMuted, 0.55f));
		}
		// The button that does what the planner is for.
		Variation("AccentButton", "Button");
		theme.SetStylebox("normal", "AccentButton", Box(Accent.Darkened(0.06f), 5, 10.0f, 5.0f));
		theme.SetStylebox("hover", "AccentButton", Box(Accent.Lightened(0.08f), 5, 10.0f, 5.0f));
		theme.SetStylebox("pressed", "AccentButton", Box(Accent.Darkened(0.25f), 5, 10.0f, 5.0f));
		Color onAccent = new Color(0.14f, 0.1f, 0.06f);
		foreach (string font in new[] { "font_color", "font_focus_color", "font_hover_color", "font_pressed_color", "font_hover_pressed_color" })
			theme.SetColor(font, "AccentButton", onAccent);
		// A room in the shopping panel's list: plain text till the pointer's on it.
		Variation("RoomButton", "Button");
		theme.SetStylebox("normal", "RoomButton", Empty(6.0f, 3.0f));
		theme.SetStylebox("hover", "RoomButton", Box(UiButton, 4, 6.0f, 3.0f));
		theme.SetStylebox("pressed", "RoomButton", Box(UiButton.Darkened(0.2f), 4, 6.0f, 3.0f));
		Variation("CurrentRoomButton", "RoomButton");
		theme.SetStylebox("normal", "CurrentRoomButton", Box(new Color(Accent, 0.16f), 4, 6.0f, 3.0f));
		theme.SetStylebox("hover", "CurrentRoomButton", Box(new Color(Accent, 0.24f), 4, 6.0f, 3.0f));
		theme.SetColor("font_color", "CurrentRoomButton", Accent);
		theme.SetColor("font_hover_color", "CurrentRoomButton", Accent.Lightened(0.2f));
		// Check boxes have no box round them - else they'd take the buttons' look.
		foreach (string style in new[] { "normal", "pressed", "hover", "hover_pressed", "disabled", "focus" })
			theme.SetStylebox(style, "CheckBox", Empty(2.0f, 2.0f));
		theme.SetColor("font_color", "CheckBox", UiText);
		theme.SetColor("font_pressed_color", "CheckBox", UiText);
		theme.SetColor("font_focus_color", "CheckBox", UiText);
		theme.SetColor("font_hover_color", "CheckBox", Colors.White);
		theme.SetColor("font_hover_pressed_color", "CheckBox", Colors.White);

		// Typing in - the number fields too.
		StyleBoxFlat field = Box(UiField, 4, 8.0f, 4.0f);
		field.BorderColor = UiLine;
		field.SetBorderWidthAll(1);
		StyleBoxFlat focused = Box(new Color(0.0f, 0.0f, 0.0f, 0.0f), 4);
		focused.DrawCenter = false;
		focused.BorderColor = Accent;
		focused.SetBorderWidthAll(1);
		theme.SetStylebox("normal", "LineEdit", field);
		theme.SetStylebox("read_only", "LineEdit", field);
		theme.SetStylebox("focus", "LineEdit", focused);
		theme.SetColor("font_color", "LineEdit", UiText);
		theme.SetColor("font_placeholder_color", "LineEdit", new Color(UiMuted, 0.6f));
		theme.SetColor("caret_color", "LineEdit", Accent);
		theme.SetColor("selection_color", "LineEdit", new Color(Accent, 0.35f));
		theme.SetStylebox("slider", "HSlider", Box(UiField, 3, 0.0f, 2.0f));
		theme.SetStylebox("grabber_area", "HSlider", Box(new Color(Accent, 0.55f), 3, 0.0f, 2.0f));
		theme.SetStylebox("grabber_area_highlight", "HSlider", Box(Accent, 3, 0.0f, 2.0f));

		// The rooms' tabs: the one on show lit along its top.
		StyleBoxFlat Tab(Color color, int accentLine) {
			StyleBoxFlat box = Box(color, 0, 14.0f, 6.0f);
			box.CornerRadiusTopLeft = box.CornerRadiusTopRight = 6;
			box.BorderColor = Accent;
			box.BorderWidthTop = accentLine;
			return box;
		}
		theme.SetStylebox("tab_selected", "TabBar", Tab(UiCard, 2));
		theme.SetStylebox("tab_unselected", "TabBar", Tab(new Color(UiPanel, 0.7f), 0));
		theme.SetStylebox("tab_hovered", "TabBar", Tab(UiPanel.Lightened(0.06f), 0));
		theme.SetStylebox("tab_disabled", "TabBar", Tab(new Color(UiPanel, 0.4f), 0));
		theme.SetStylebox("tab_focus", "TabBar", Empty());
		theme.SetColor("font_selected_color", "TabBar", UiText);
		theme.SetColor("font_unselected_color", "TabBar", UiMuted);
		theme.SetColor("font_hovered_color", "TabBar", UiText);
		theme.SetColor("drop_mark_color", "TabBar", Accent);

		// The menus.
		theme.SetStylebox("normal", "MenuBar", Empty(9.0f, 5.0f));
		theme.SetStylebox("disabled", "MenuBar", Empty(9.0f, 5.0f));
		theme.SetStylebox("hover", "MenuBar", Box(UiButton, 4, 9.0f, 5.0f));
		theme.SetStylebox("pressed", "MenuBar", Box(UiButton.Darkened(0.15f), 4, 9.0f, 5.0f));
		theme.SetColor("font_color", "MenuBar", UiText);
		theme.SetColor("font_focus_color", "MenuBar", UiText);
		theme.SetColor("font_hover_color", "MenuBar", Colors.White);
		theme.SetColor("font_pressed_color", "MenuBar", Accent);
		theme.SetColor("font_hover_pressed_color", "MenuBar", Accent);
		StyleBoxFlat popup = Box(new Color(0.11f, 0.13f, 0.17f), 6, 6.0f, 6.0f);
		popup.BorderColor = UiLine;
		popup.SetBorderWidthAll(1);
		theme.SetStylebox("panel", "PopupMenu", popup);
		theme.SetStylebox("hover", "PopupMenu", Box(new Color(Accent, 0.22f), 4, 6.0f, 3.0f));
		theme.SetColor("font_color", "PopupMenu", UiText);
		theme.SetColor("font_hover_color", "PopupMenu", Colors.White);
		theme.SetColor("font_accelerator_color", "PopupMenu", UiMuted);
		theme.SetColor("font_disabled_color", "PopupMenu", new Color(UiMuted, 0.55f));
		theme.SetColor("font_separator_color", "PopupMenu", UiMuted);
		theme.SetConstant("v_separation", "PopupMenu", 6);

		// Tooltips, and the dialog that asks before anything's lost.
		StyleBoxFlat tooltip = Box(new Color(0.05f, 0.06f, 0.085f, 0.97f), 5, 10.0f, 7.0f);
		tooltip.BorderColor = UiLine;
		tooltip.SetBorderWidthAll(1);
		theme.SetStylebox("panel", "TooltipPanel", tooltip);
		theme.SetColor("font_color", "TooltipLabel", UiText);
		theme.SetFontSize("font_size", "TooltipLabel", 13);
		theme.SetStylebox("panel", "AcceptDialog", Box(UiPanel, 0, 14.0f, 12.0f));

		_uiTheme = theme;
		return theme;
	}

	// --- Finding a good position -----------------------------------------------------

	// Where the pattern lies under the room decides what's cut along the walls. The
	// search tries it slid to a grid of places round where it lies, a tile's reach
	// either way, then to a finer grid round the best of those - turned as it is - and
	// slides it to the best of all: the fewest small cuts; of places alike in that, the
	// fewest tiles on the floor breaking the matching rules (if they're showing), then
	// the fewest tiles to buy, then the biggest smallest cut piece. The pattern's
	// generated once, far enough out for every place - each place is that stretch of it
	// moved, much quicker than generating it there afresh (the Penrose rhombi's take a
	// while, far out in the pattern). It tries places for a share of each frame, so the
	// planner keeps responding, and stops if the plan changes.

	private const ulong SearchFrameUsec = 25000; // a frame's share of the searching

	private const string SearchHint = "Find a good position tries the pattern slid to a couple of hundred places near where it lies, turned as it is, and slides it to where it leaves the fewest small cuts - then the fewest tiles to buy.";

	// The search itself is the package's (see PositionSearch); this gives it its share
	// of each frame and words what it finds.
	private void StartSearch() {
		// From the plan as it is this moment.
		if (_dirty)
			Regenerate();
		PositionSearch search = PositionSearch.Start(_planner, ShowingRules);
		if (search == null) {
			_searchMessage = "Nothing to search - no tiles are laid.";
			UpdateSearchPanel();
			return;
		}
		_search = search;
		_searchMessage = "Trying places...";
		UpdateSearchPanel();
	}

	private void StepSearch() {
		PositionSearch search = _search;
		ulong start = Time.GetTicksUsec();
		if (search.Step(() => Time.GetTicksUsec() - start >= SearchFrameUsec)) {
			FinishSearch();
			return;
		}
		_searchMessage = $"Trying places: {search.Tried} of {search.Total}. Best so far: {search.BestScore.Text(search.CountRules)}.";
		UpdateSearchPanel();
	}

	// How the floor comes out with the pattern slid to `place`, and with it as it lies.
	private PositionScore ScoreAt(PositionSearch search, Vector2 place) => search.ScoreAt(place.ToNumerics());

	private PositionScore ScoreFloor(bool countRules) => PositionSearch.ScoreFloor(_planner, countRules);

	// The pattern's slid to the best place found - laid out there afresh, which is
	// what's reported - and stays there only if that's better than where it lay.
	private void FinishSearch() {
		PositionSearch search = _search;
		_search = null;
		SearchResult result = search.Finish();
		if (search.BestScore.Beats(search.FromScore)) {
			// The planner has laid the floor out afresh, where the pattern is left.
			_dirty = false;
			SyncGeometry();
			Refresh();
		}
		if (result.Moved) {
			PositionScore from = result.FromScore, to = result.ToScore;
			Vector2 was = result.From.ToGodot();
			_searchedFrom = was;
			var changes = new List<string> { $"small cuts {from.SmallCuts} → {to.SmallCuts}" };
			if (search.CountRules)
				changes.Add($"tiles breaking the rules {from.RuleBreakers} → {to.RuleBreakers}");
			changes.Add($"tiles to buy {from.ToBuy} → {to.ToBuy}");
			if (from.SmallCuts == to.SmallCuts && from.RuleBreakers == to.RuleBreakers && from.ToBuy == to.ToBuy)
				changes.Add($"the smallest cut piece {100.0f * from.Thinnest:0}% → {100.0f * to.Thinnest:0}% of its tile");
			_searchMessage = $"Slid the pattern {was.DistanceTo(result.Best.ToGodot()):0.#} cm: {string.Join(", ", changes)}. Put back takes it back.";
			UpdateSearchPanel();
			return;
		}
		_searchMessage = $"Nowhere near does better than where it lies: {search.FromScore.Text(search.CountRules)}.";
		UpdateSearchPanel();
	}

	private void StopSearch(string message) {
		_search = null;
		_searchMessage = message;
		UpdateSearchPanel();
	}

	// Slides the pattern back to where it lay before the search slid it.
	private void PutBack() {
		if (_searchedFrom == null || _search != null)
			return;
		PatternOffset = _searchedFrom.Value;
		_searchedFrom = null;
		_dirty = true;
		_searchMessage = "Put the pattern back where it lay before the search.";
		UpdateSearchPanel();
	}

	// Another pattern, or another plan: the search, and where it started, are of
	// another plan.
	private void ForgetSearch() {
		_search = null;
		_searchedFrom = null;
		_searchMessage = SearchHint;
	}

	private void UpdateSearchPanel() {
		if (_searchButton == null || !IsInstanceValid(_searchButton))
			return;
		_searchButton.Text = _search == null ? "Find a good position" : $"Stop searching ({100 * _search.Tried / _search.Total}%)";
		_putBackButton.Disabled = _search != null || _searchedFrom == null;
		_searchInfo.Text = _searchMessage;
	}

	// --- Export ---------------------------------------------------------------------

	// What the export says about itself (see ExportOptions): its text goes by the default
	// app name, "Squidy Defence", and stays as it was, for what it's handed to.
	private static readonly ExportOptions ExportText = new ExportOptions();

	// The woods of the plan's tile types, by key - the plan itself only knows their
	// material's name.
	private string[] WoodKeys => _woods.Select(wood => wood.Species.Key).ToArray();

	// The room's plan and what it takes, as the export has them (see PlanExport) - where
	// it is on the plan too, for the export of all rooms - and the shopping data as
	// Markdown; the tests ask for both by these names.
	private JObject PlanData(bool withLayout, string roomName, Vector2? planPosition = null) =>
		PlanExport.PlanData(_planner, withLayout, roomName, planPosition?.ToNumerics(), WoodKeys, ExportText);

	private static string ToJson(JsonNode value) => JsonText.Layout(value);

	private string ShoppingMarkdown(JObject data, string roomName) => PlanExport.ShoppingMarkdown(_planner, data, roomName, ExportText);

	// How a straight lay's joints are staggered, in a sentence.
	private string JointsText => PlanExport.JointsText(_plan);

	// Export this room: the room's shopping data as Markdown - a short explanation,
	// tables, the assumptions behind the counts, and the same data again as JSON -
	// copied to the clipboard and saved, next to a JSON file with every tile of the
	// layout. Written to be read by people and handed to an AI alike: every number
	// says its unit, and numbers always use a decimal point.
	private void ExportPlan() {
		if (_dirty)
			Regenerate();
		if (_planner.Board.TooManyTiles || _floor.Count == 0) {
			ShowMessage("Nothing to export - no tiles are laid.");
			return;
		}
		string name = CurrentRoom.Name;
		string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture);
		string markdown = ShoppingMarkdown(PlanData(withLayout: false, name), name);
		string layout = ToJson(PlanData(withLayout: true, name));
		DirAccess.MakeDirRecursiveAbsolute(ExportDir);
		if (!WriteText($"{ExportDir}/room_plan_{stamp}.md", markdown) || !WriteText($"{ExportDir}/room_plan_{stamp}_layout.json", layout)) {
			ShowMessage($"Export failed: {FileAccess.GetOpenError()}");
			return;
		}
		DisplayServer.ClipboardSet(markdown);
		ShowMessage($"\"{name}\"'s shopping data is copied to the clipboard, and saved in {ProjectSettings.GlobalizePath(ExportDir)}: room_plan_{stamp}.md (shopping data) and room_plan_{stamp}_layout.json (every tile).");
	}

	// Export all rooms: every room's shopping data in one go, headed by what they all
	// take together - tiles alike in every way added up, and the skirting boards of
	// each length - copied and saved as for one room, next to a JSON file with every
	// tile of every room. A room with no tiles laid is left out, and said so.
	private void ExportAllRooms() {
		if (_dirty)
			Regenerate();
		var rooms = new JArray();
		var layouts = new JArray();
		var summaries = new List<(string Name, RoomSummary Summary)>();
		var sections = new StringBuilder();
		var leftOut = new List<string>();
		foreach (Room room in _rooms) {
			bool exported = InRoom(room, () => {
				if (_planner.Board.TooManyTiles || _floor.Count == 0)
					return false;
				JObject layout = PlanData(withLayout: true, room.Name, room.Position);
				JObject data = layout.Duplicate();
				data.Remove("floor_tiles");
				rooms.Add(data);
				layouts.Add(layout);
				summaries.Add((room.Name, Summarize()));
				sections.AppendLine($"## {room.Name}");
				sections.AppendLine();
				PlanExport.AppendRoomMarkdown(sections, _planner, "###", "`cut_pieces` in its entry in `rooms` in the data below");
				return true;
			});
			if (!exported)
				leftOut.Add(room.Name);
		}
		if (rooms.Count == 0) {
			ShowMessage("Nothing to export - no room has tiles laid.");
			return;
		}
		string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture);
		JObject all = PlanExport.AllRoomsData(summaries, leftOut, ExportText);
		all["rooms"] = rooms;
		string markdown = PlanExport.AllRoomsMarkdown(all, summaries, leftOut, sections.ToString(), ExportText);
		all["rooms"] = layouts;
		string layoutJson = ToJson(all);
		DirAccess.MakeDirRecursiveAbsolute(ExportDir);
		if (!WriteText($"{ExportDir}/all_rooms_{stamp}.md", markdown) || !WriteText($"{ExportDir}/all_rooms_{stamp}_layout.json", layoutJson)) {
			ShowMessage($"Export failed: {FileAccess.GetOpenError()}");
			return;
		}
		DisplayServer.ClipboardSet(markdown);
		string left = leftOut.Count == 0 ? "" : $" Left out, with no tiles laid: {string.Join(", ", leftOut.Select(name => $"\"{name}\""))}.";
		ShowMessage($"The shopping data of {rooms.Count} room(s) is copied to the clipboard, and saved in {ProjectSettings.GlobalizePath(ExportDir)}: all_rooms_{stamp}.md (shopping data) and all_rooms_{stamp}_layout.json (every tile).{left}");
	}

	private static bool WriteText(string path, string text) {
		FileAccess file = FileAccess.Open(path, FileAccess.ModeFlags.Write);
		if (file == null)
			return false;
		file.StoreString(text);
		file.Close();
		return true;
	}

	// --- Rooms ----------------------------------------------------------------------

	// A plan can have several rooms, side by side on one canvas, each with a plan of
	// its own - its outline, its pattern, its tiles and woods, everything. One at a time
	// is worked on: its plan is in the settings, and it's drawn by the planner itself,
	// which sits at the room's Position on the canvas - so all of the planner's work
	// goes on in the room's own frame, in its own cm. The others are drawn as they were
	// left, each by a node of its own (see DrawRoomView), from what was kept of them:
	// their plan, as WriteState writes it, their floor as laid, and their woods. A click
	// on one puts it to work (see SwitchRoom) - its plan taken from its Room (see
	// ReadState), so it comes back exactly as it was left. What each room takes is
	// kept too (see Summarize), for the shopping panel to add them all up. Every room
	// is kept in room_planner.cfg between sessions (see Settings), and each can be
	// saved as a layout of its own (see Saved layouts).

	private const float RoomGap = 50.0f; // cm between a new room and the others, to the right of them

	private static readonly Color OtherWall = new Color(0.72f, 0.74f, 0.8f);
	private static readonly Color OtherRoomTint = new Color(0.78f, 0.78f, 0.82f); // a room not being worked on

	private Room CurrentRoom => _rooms[_current];

	private static Wood[] NewWoods() => new[] {
		new Wood { Species = WoodNamed(StartingWoods[0], 0) },
		new Wood { Species = WoodNamed(StartingWoods[1], 1) },
	};

	// Puts another room to work - brought into view if `reveal` and it isn't.
	private void SwitchRoom(int index, bool reveal = true) {
		if (index == _current || index < 0 || index >= _rooms.Count) {
			UpdateTabs();
			return;
		}
		LeaveRoom();
		_current = index;
		ShowRoom();
		if (reveal)
			Reveal();
	}

	// Before another room's put to work: the one being worked on, kept in its Room as
	// it is, with what it's drawn from and what it takes.
	private void LeaveRoom() {
		SettleStep(force: true); // what was done to it, a step of its own
		if (_search != null)
			StopSearch("Stopped - another room was put to work.");
		if (_dirty)
			Regenerate();
		SetRoomTool(RoomTool.None);
		KeepRoom();
		CacheRoom(CurrentRoom);
		CurrentRoom.Woods = _woods;
	}

	// The plan being worked on, kept in its Room.
	private void KeepRoom() {
		Room room = CurrentRoom;
		room.State = new ConfigFile();
		WriteState(room.State);
		room.LayoutName = _layoutName;
		room.SearchedFrom = _searchedFrom;
		room.SearchMessage = _searchMessage;
	}

	// What a room's drawn from while it's not being worked on - its floor as laid now,
	// in the settings - and what it takes.
	private void CacheRoom(Room room) {
		room.Floor = _floor.Where(tile => tile.Placement != Placement.Outside).ToArray();
		room.Outline = _roomOutline;
		room.TileColors = (Color[])TypeColors.Clone();
		room.ShowWood = _showWood;
		room.Summary = Summarize();
	}

	// Puts the room picked (_current) to work, as it was left, where it is on the
	// canvas - the view staying put.
	private void ShowRoom() {
		Room room = CurrentRoom;
		_woods = room.Woods ??= NewWoods();
		ReadState(room.State);
		_layoutName = room.LayoutName;
		_search = null;
		_searchedFrom = room.SearchedFrom;
		_searchMessage = room.SearchMessage;
		_dirty = true;
		UpdateRoomGeometry();
		PlaceRoom(room.Position);
		RebuildPanel();
		SetRoomTool(RoomTool.None);
		_hoveredRoom = -1;
		UpdateRoomViews();
		Redraw();
		Resettle();
	}

	// The room being worked on put at `origin` on the canvas - the planner, which draws
	// it, with it. Unless `keepView` is false, the view stays where it is.
	private void PlaceRoom(Vector2 origin, bool keepView = true) {
		Vector2 view = _camera.GlobalPosition;
		Position = origin;
		CurrentRoom.Position = origin;
		_world.Position = -origin;
		if (keepView)
			_camera.GlobalPosition = view;
		UpdatePositionFields();
	}

	// A room as the planner starts out, before any plan's loaded - to the right of the
	// others.
	private void NewRoom() {
		var room = new Room { Name = FreeRoomName("Room", copy: false), State = Copied(_defaultState), Position = FreeSpot() };
		AddRoom(room, $"Made \"{room.Name}\" - beside the others. Move it where it goes with Move on the plan, in its Room card.", $"adding \"{room.Name}\"");
	}

	// A room just like the one being worked on - to try something else in it, say.
	private void DuplicateRoom() {
		if (_dirty)
			Regenerate();
		var state = new ConfigFile();
		WriteState(state);
		string name = FreeRoomName(CurrentRoom.Name, copy: true);
		AddRoom(new Room { Name = name, State = state, Position = FreeSpot() }, $"Made \"{name}\", a copy of \"{CurrentRoom.Name}\".", $"copying \"{CurrentRoom.Name}\"");
	}

	// Where a new room goes: to the right of all the others, its top in line with
	// theirs - its frame's origin, for a room whose outline starts there.
	private Vector2 FreeSpot() {
		Rect2? all = RoomsBounds(padded: false);
		return all is Rect2 bounds ? new Vector2(Mathf.Round(bounds.End.X + RoomGap), Mathf.Round(bounds.Position.Y)) : Vector2.Zero;
	}

	// All the rooms' outlines on the canvas, together - grown by their padding if
	// `padded`; null if none has an outline yet.
	private Rect2? RoomsBounds(bool padded) {
		Rect2? all = null;
		for (int i = 0; i < _rooms.Count; i++) {
			Room room = _rooms[i];
			Vector2[] outline = i == _current ? (padded ? _paddedOutline : _roomOutline) : room.Outline;
			if (outline.Length < 3)
				continue;
			Rect2 bounds = BoundsOf(outline);
			bounds.Position += room.Position;
			if (padded && i != _current)
				bounds = bounds.Grow(_plan.Padding);
			all = all is Rect2 so_far ? so_far.Merge(bounds) : bounds;
		}
		return all;
	}

	// A room added to the plan, and put to work - all the rooms framed, to show where
	// it went. `words` say what it was, to undo: "adding \"Room 2\"", say.
	private void AddRoom(Room room, string message, string words) {
		Room previous = CurrentRoom;
		LeaveRoom();
		_rooms.Add(room);
		_current = _rooms.Count - 1;
		ShowRoom();
		FitAll();
		AddStep(new Step { Kind = StepKind.Added, Room = room, Index = _current, Previous = previous, Words = words });
		ShowMessage(message);
	}

	// A name no room has yet: "Room 2" and so on for a new room, "Eltern (copy)" for a
	// copy.
	private string FreeRoomName(string basis, bool copy) {
		bool Taken(string name) => _rooms.Any(room => string.Equals(room.Name, name, StringComparison.OrdinalIgnoreCase));
		if (copy) {
			string name = $"{basis} (copy)";
			for (int n = 2; Taken(name); n++)
				name = $"{basis} (copy {n})";
			return name;
		}
		int number = _rooms.Count + 1;
		while (Taken($"{basis} {number}"))
			number++;
		return $"{basis} {number}";
	}

	// Closing a room that isn't saved as it is asks first. The last room stays.
	private void CloseRoom(int index) {
		if (_rooms.Count <= 1 || index < 0 || index >= _rooms.Count) {
			UpdateTabs();
			return;
		}
		Room room = _rooms[index];
		if (RoomUnsaved(index))
			Confirm($"Close \"{room.Name}\"? It isn't saved as it is - its plan will be gone.", "Close", () => RemoveRoom(room));
		else
			RemoveRoom(room);
	}

	// A room taken off the plan - kept as it is, to come back as it was if that's
	// undone. If it's being worked on, `then` is put to work instead, or else the room
	// next along.
	private void RemoveRoom(Room room, Room then = null) {
		int index = _rooms.IndexOf(room);
		if (index < 0 || _rooms.Count <= 1)
			return;
		bool working = index == _current;
		if (working)
			LeaveRoom();
		else
			SettleStep(force: true);
		if (room.View != null && IsInstanceValid(room.View))
			room.View.QueueFree();
		room.View = null;
		_rooms.RemoveAt(index);
		_hoveredRoom = -1;
		if (working) {
			int next = then == null ? -1 : _rooms.IndexOf(then);
			_current = next >= 0 ? next : Math.Min(index, _rooms.Count - 1);
			ShowRoom();
		}
		else {
			if (index < _current)
				_current--;
			UpdateTabs();
			UpdateRoomViews();
			UpdateAllRooms();
			RebuildPanel(); // the Room card's place on the canvas goes with one room left
		}
		AddStep(new Step { Kind = StepKind.Closed, Room = room, Index = index, Words = $"closing \"{room.Name}\"" });
		ShowMessage($"Closed \"{room.Name}\".");
	}

	// The name typed in for the room being worked on - kept as it was while there's
	// none.
	private void RenameRoom(string name) {
		name = name.Trim();
		if (name == "")
			return;
		CurrentRoom.Name = name;
		UpdateTabs();
		UpdateAllRooms();
		UpdateRoomViews();
		Redraw(); // its name on the canvas
	}

	// The room being worked on, its tab dragged along to `to`.
	private void MoveRoom(int to) {
		to = Math.Clamp(to, 0, _rooms.Count - 1);
		if (to == _current) {
			UpdateTabs();
			return;
		}
		SettleStep(force: true);
		int from = _current;
		Room room = CurrentRoom;
		_rooms.RemoveAt(_current);
		_rooms.Insert(to, room);
		_current = to;
		UpdateTabs();
		UpdateAllRooms();
		AddStep(new Step { Kind = StepKind.Moved, Room = room, Index = from, To = to, Words = "reordering the rooms" });
	}

	// Whether closing a room would lose anything: it differs from the layout it was
	// last saved as or loaded from (see IsUnsaved), and it isn't a new room nothing's
	// been done with.
	private bool RoomUnsaved(int index) {
		if (index == _current)
			return IsUnsaved() && !IsPristine();
		Room room = _rooms[index];
		return DiffersFromSaved(room.State, room.LayoutName) && !IsPristine(room.Name, room.LayoutName, room.State);
	}

	// Whether the room being worked on is a new one, untouched - not saved, still
	// called what it was made as, its plan a new room's.
	private bool IsPristine() {
		var state = new ConfigFile();
		WriteState(state);
		return IsPristine(CurrentRoom.Name, _layoutName, state);
	}

	private bool IsPristine(string name, string layoutName, ConfigFile state) =>
		layoutName == "" && System.Text.RegularExpressions.Regex.IsMatch(name, @"^Room \d+$") && state.EncodeToText() == _defaultState.EncodeToText();

	private static ConfigFile Copied(ConfigFile config) {
		var copy = new ConfigFile();
		copy.Parse(config.EncodeToText());
		return copy;
	}

	// Does `work` with `room`'s plan laid out. For a room not being worked on, its plan
	// is taken on, its pattern generated and its floor laid - in its own frame, none of
	// it drawn - then the plan being worked on, and its floor, are put back just as they
	// were.
	private T InRoom<T>(Room room, Func<T> work) {
		if (room == CurrentRoom) {
			if (_dirty)
				Regenerate();
			return work();
		}
		var shown = new ConfigFile();
		WriteState(shown);
		Wood[] woods = _woods;
		FloorPlanner planner = _planner; // keeps what it laid, to come back to
		FloorTile[] floor = _floor.ToArray();
		bool dirty = _dirty;
		int hovered = _hovered;
		try {
			_woods = room.Woods ??= NewWoods();
			ReadState(room.State);
			_planner = new FloorPlanner(_plan);
			_planner.Regenerate();
			SyncGeometry();
			SyncFloor();
			return work();
		}
		finally {
			_woods = woods;
			ReadState(shown);
			_planner = planner;
			UpdateRoomGeometry();
			_floor.Clear();
			_floor.AddRange(floor);
			_dirty = dirty;
			_hovered = hovered;
		}
	}

	// When the planner starts: each room not being worked on laid out once, to draw it
	// and count what it takes - nothing in it changes until it's worked on again.
	private void PrepareRooms() {
		foreach (Room room in _rooms) {
			if (room == CurrentRoom || room.State == null)
				continue;
			InRoom(room, () => {
				LayWood();
				CacheRoom(room);
				return true;
			});
			if (room.ShowWood) {
				for (int type = 0; type < 2; type++)
					UpdateWood(room.Woods[type], room.TileColors[type]);
			}
		}
		UpdateRoomViews();
		UpdateAllRooms();
	}

	// What the plan laid out takes.
	private RoomSummary Summarize() => RoomSummary.Of(_planner, WoodKeys, CultureInfo.CurrentCulture);

	// --- The other rooms, on the canvas

	// Each room not being worked on gets a node of its own to be drawn by - under the
	// room being worked on, but over the padding round it - and loses it when it's put
	// to work.
	private void UpdateRoomViews() {
		for (int i = 0; i < _rooms.Count; i++) {
			Room room = _rooms[i];
			if (i == _current) {
				if (room.View != null && IsInstanceValid(room.View))
					room.View.QueueFree();
				room.View = null;
				continue;
			}
			if (room.View == null || !IsInstanceValid(room.View)) {
				var view = new Node2D { ZIndex = -5 };
				view.Draw += () => DrawRoomView(room);
				_world.AddChild(view);
				room.View = view;
			}
			room.View.Position = room.Position;
			room.View.Modulate = i == _hoveredRoom ? Colors.White : OtherRoomTint;
			room.View.QueueRedraw();
		}
	}

	// A room not being worked on, as it was left: its floor - only what's inside its
	// walls - its walls, and over its middle its name and its floor's area.
	private void DrawRoomView(Room room) {
		Node2D view = room.View;
		if (view == null || room.Outline.Length < 3)
			return;
		float pixel = 1.0f / _camera.Zoom.X;
		foreach (FloorTile tile in room.Floor) {
			if (tile.Placement == Placement.Whole)
				DrawPiece(view, tile, tile.Corners, 1.0f, Vector2.Zero, room.Woods, room.TileColors, room.ShowWood);
			else
				DrawInside(view, tile, room.Woods, room.TileColors, room.ShowWood, tintSmallCuts: false);
		}
		DrawJoints(view, room.Floor);
		bool hot = _rooms.IndexOf(room) == _hoveredRoom;
		DrawClosed(view, room.Outline, hot ? Accent : OtherWall, (hot ? 3.0f : 2.0f) * pixel);
		string area = room.Summary == null ? "" : $"{room.Summary.FloorArea / 10000.0f:0.00} m²";
		DrawRoomName(view, LabelPoint(room.Outline), new Vector2(0.5f, 0.5f), room.Name, area, pixel, hot);
	}

	// A room's name on a dark tag - with a line under it, if there's one - the same
	// size on screen at any zoom: the tag's `pivot` (0 to 1, across and down it) at
	// `at`.
	private static void DrawRoomName(CanvasItem canvas, Vector2 at, Vector2 pivot, string name, string under, float pixel, bool lit) {
		Font font = ThemeDB.FallbackFont;
		const int NameSize = 15, UnderSize = 12;
		Vector2 nameSize = font.GetStringSize(name, HorizontalAlignment.Left, -1, NameSize);
		Vector2 underSize = under == "" ? Vector2.Zero : font.GetStringSize(under, HorizontalAlignment.Left, -1, UnderSize);
		Vector2 size = new Vector2(Mathf.Max(nameSize.X, underSize.X), nameSize.Y + underSize.Y) + new Vector2(20.0f, 10.0f);
		var tag = new Rect2(-size * pivot, size);
		var style = new StyleBoxFlat { BgColor = new Color(0.05f, 0.06f, 0.09f, 0.8f) };
		style.SetCornerRadiusAll(6);
		if (lit) {
			style.BorderColor = Accent;
			style.SetBorderWidthAll(1);
		}
		canvas.DrawSetTransform(at, 0.0f, new Vector2(pixel, pixel));
		canvas.DrawStyleBox(style, tag);
		Vector2 text = tag.Position + new Vector2(10.0f, 5.0f);
		canvas.DrawString(font, text + new Vector2(0.0f, font.GetAscent(NameSize)), name, HorizontalAlignment.Left, -1, NameSize, lit ? Accent : UiText);
		if (under != "")
			canvas.DrawString(font, text + new Vector2(0.0f, nameSize.Y + font.GetAscent(UnderSize)), under, HorizontalAlignment.Left, -1, UnderSize, UiMuted);
		canvas.DrawSetTransform(Vector2.Zero);
	}

	// Where in a room its name goes: its middle - its centroid, or if that's outside it
	// (an L, say) the middle of its box, or of its corners.
	private static Vector2 LabelPoint(Vector2[] outline) {
		float area = 0.0f;
		Vector2 sum = Vector2.Zero;
		for (int i = 0; i < outline.Length; i++) {
			Vector2 a = outline[i] - outline[0], b = outline[(i + 1) % outline.Length] - outline[0];
			float cross = a.Cross(b);
			area += cross;
			sum += (a + b) * cross;
		}
		if (Mathf.Abs(area) > 0.0001f) {
			Vector2 centroid = outline[0] + sum / (3.0f * area);
			if (PolygonMath.Contains(outline, centroid))
				return centroid;
		}
		Vector2 middle = BoundsOf(outline).GetCenter();
		return PolygonMath.Contains(outline, middle) ? middle : Average(outline);
	}

	// The room not being worked on that's under the pointer at `canvasPoint` - none
	// (-1) where the room being worked on is.
	private int RoomAt(Vector2 canvasPoint) {
		if (_roomOutline.Length >= 3 && PolygonMath.Contains(_roomOutline, canvasPoint - Position))
			return -1;
		for (int i = _rooms.Count - 1; i >= 0; i--) {
			Room room = _rooms[i];
			if (i != _current && room.Outline.Length >= 3 && PolygonMath.Contains(room.Outline, canvasPoint - room.Position))
				return i;
		}
		return -1;
	}

	private void SetHoveredRoom(int index) {
		if (index == _hoveredRoom)
			return;
		_hoveredRoom = index;
		UpdateRoomViews();
	}

	// The room being worked on, brought into view if it isn't: slid to the middle at
	// the zoom as it is, or framed if it doesn't fit.
	private void Reveal() {
		UpdateRoomGeometry();
		Rect2 area = FloorArea();
		Vector2 view = GetViewportRect().Size;
		float zoom = _camera.Zoom.X;
		Rect2 room = _paddedBounds;
		room.Position += Position;
		Vector2 ScreenOf(Vector2 point) => (point - _camera.GlobalPosition) * zoom + view / 2.0f;
		var onScreen = new Rect2(ScreenOf(room.Position), room.Size * zoom);
		if (area.Encloses(onScreen))
			return;
		if (room.Size.X * zoom > area.Size.X || room.Size.Y * zoom > area.Size.Y) {
			FitView();
			return;
		}
		_camera.GlobalPosition = room.GetCenter() + (view / 2.0f - area.GetCenter()) / zoom;
		Redraw();
	}

	// Frames every room in the floor's part of the window.
	private void FitAll() {
		if (_rooms.Count <= 1 || RoomsBounds(padded: true) is not Rect2 all) {
			FitView();
			return;
		}
		Rect2 area = FloorArea();
		Vector2 free = (area.Size - new Vector2(80.0f, 80.0f)).Max(new Vector2(40.0f, 40.0f));
		float zoom = Mathf.Clamp(Mathf.Min(free.X / all.Size.X, free.Y / all.Size.Y), MinZoom, MaxZoom);
		_camera.Zoom = new Vector2(zoom, zoom);
		_camera.GlobalPosition = all.GetCenter() + (GetViewportRect().Size / 2.0f - area.GetCenter()) / zoom;
		Redraw();
	}

	// --- Moving a room on the canvas

	// While moving (RoomTool.Move), a drag that starts on the room being worked on takes
	// it along - its corners lining up with other rooms' corners nearby, so their walls
	// meet, unless Shift is held - and one that starts on another room puts that one to
	// work first, to move it. A drag anywhere else pans.

	private void StartMovingRoom() {
		_movingRoom = true;
		_moveFrom = CurrentRoom.Position;
		_movePointer = GetGlobalMousePosition();
	}

	private void DragRoom(bool free) {
		Vector2 origin = (_moveFrom + GetGlobalMousePosition() - _movePointer).Round();
		if (!free)
			origin = LinedUpRoom(origin);
		if (origin != CurrentRoom.Position)
			PlaceRoom(origin);
	}

	// The room at `origin` moved onto the nearest line of another room's corners, each
	// way - within AlignPixels on screen.
	private Vector2 LinedUpRoom(Vector2 origin) {
		float nearX = AlignPixels / _camera.Zoom.X, nearY = nearX;
		Vector2 lined = origin;
		for (int i = 0; i < _rooms.Count; i++) {
			if (i == _current)
				continue;
			foreach (Vector2 corner in _rooms[i].Outline) {
				Vector2 theirs = corner + _rooms[i].Position;
				foreach (Vector2 mine in _roomOutline) {
					Vector2 off = theirs - (mine + origin);
					if (Mathf.Abs(off.X) < nearX) {
						nearX = Mathf.Abs(off.X);
						lined.X = origin.X + off.X;
					}
					if (Mathf.Abs(off.Y) < nearY) {
						nearY = Mathf.Abs(off.Y);
						lined.Y = origin.Y + off.Y;
					}
				}
			}
		}
		return lined;
	}

	// The Room card's place on the plan: where the room's left and top edges are.
	private void UpdatePositionFields() {
		Vector2 edges = CurrentRoom.Position + _roomBounds.Position;
		for (int axis = 0; axis < 2; axis++) {
			if (_positionFields[axis] != null && IsInstanceValid(_positionFields[axis]))
				_positionFields[axis].SetValueNoSignal(edges[axis]);
		}
	}

	// The room moved to put its left (axis 0) or top (1) edge at `edge` on the plan.
	private void PlaceRoomEdge(int axis, float edge) {
		Vector2 origin = CurrentRoom.Position;
		origin[axis] = edge - _roomBounds.Position[axis];
		PlaceRoom(origin);
	}

	// --- The rooms in the panels

	// The tabs along the top, one for each room, the one being worked on picked.
	private void UpdateTabs() {
		if (_tabs == null || !IsInstanceValid(_tabs))
			return;
		_syncingTabs = true;
		while (_tabs.TabCount > _rooms.Count)
			_tabs.RemoveTab(_tabs.TabCount - 1);
		while (_tabs.TabCount < _rooms.Count)
			_tabs.AddTab("");
		for (int i = 0; i < _rooms.Count; i++)
			_tabs.SetTabTitle(i, _rooms[i].Name);
		_tabs.CurrentTab = _current;
		_tabs.TabCloseDisplayPolicy = _rooms.Count > 1 ? TabBar.CloseButtonDisplayPolicy.ShowAlways : TabBar.CloseButtonDisplayPolicy.ShowNever;
		_syncingTabs = false;
		FitTabs();
	}

	// While every tab fits, they take just their width, so + comes right after the last;
	// with more than fit, they scroll in all the room there is, + at its end.
	private void FitTabs() {
		if (_tabs == null || !IsInstanceValid(_tabs) || _tabs.GetParent() is not Control slot)
			return;
		_tabs.ClipTabs = false;
		float tabs = _tabs.GetMinimumSize().X; // every tab, side by side
		float rest = 0.0f;
		foreach (Node child in slot.GetChildren()) {
			if (child != _tabs && child is Control control)
				rest += control.GetCombinedMinimumSize().X + slot.GetThemeConstant("separation");
		}
		bool fit = slot.Size.X > 0.0f && tabs + rest <= slot.Size.X;
		_tabs.ClipTabs = !fit;
		_tabs.SizeFlagsHorizontal = fit ? Control.SizeFlags.Fill : Control.SizeFlags.ExpandFill;
	}

	// The shopping panel's All rooms: each room, with what it takes - a click puts it to
	// work - and what they all take together.
	private void UpdateAllRooms() {
		if (_rooms.Count == 0)
			return;
		if (!_dirty)
			CurrentRoom.Summary = Summarize();
		if (_allRoomsBox == null || !IsInstanceValid(_allRoomsBox))
			return;
		var lines = new List<string>();
		foreach (Room room in _rooms) {
			RoomSummary summary = room.Summary;
			lines.Add(summary == null ? "..."
				: summary.TooManyTiles ? "too many tiles"
				: $"{summary.Tiles.Sum(line => line.ToBuy)} tiles · {summary.Boards} boards");
		}
		List<(string Label, int Count)> together = Together();
		string shown = $"{_current}\n{string.Join("\n", _rooms.Select((room, i) => $"{room.Name}: {lines[i]}"))}\n{string.Join("\n", together.Select(line => $"{line.Label}: {line.Count}"))}";
		if (shown == _allRoomsShown)
			return;
		_allRoomsShown = shown;
		foreach (Node child in _allRoomsBox.GetChildren()) {
			_allRoomsBox.RemoveChild(child);
			child.QueueFree();
		}
		var rooms = new GridContainer { Columns = 2 };
		rooms.AddThemeConstantOverride("h_separation", 8);
		rooms.AddThemeConstantOverride("v_separation", 2);
		_allRoomsBox.AddChild(rooms);
		for (int i = 0; i < _rooms.Count; i++) {
			int index = i;
			var button = new Button {
				Text = _rooms[i].Name,
				ThemeTypeVariation = i == _current ? "CurrentRoomButton" : "RoomButton",
				Alignment = HorizontalAlignment.Left,
				ClipText = true,
				SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
				FocusMode = Control.FocusModeEnum.None,
				TooltipText = i == _current ? "Being worked on" : "Work on this room",
			};
			button.Pressed += () => SwitchRoom(index);
			rooms.AddChild(button);
			rooms.AddChild(new Label { Text = lines[i], ThemeTypeVariation = "Note", HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center });
		}
		if (_rooms.Count == 1) {
			AddNote(_allRoomsBox, "Only this room so far. Add more with the + by the rooms' tabs, and this adds up what they all take.");
			return;
		}
		_allRoomsBox.AddChild(new HSeparator());
		_allRoomsBox.AddChild(new Label { Text = "To buy, all rooms together", ThemeTypeVariation = "SubHeading" });
		var totals = new GridContainer { Columns = 2 };
		totals.AddThemeConstantOverride("h_separation", 10);
		_allRoomsBox.AddChild(totals);
		foreach ((string label, int count) in together) {
			totals.AddChild(new Label { Text = label, ThemeTypeVariation = "FieldLabel", AutowrapMode = TextServer.AutowrapMode.WordSmart, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill });
			totals.AddChild(new Label { Text = count.ToString(), HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center });
		}
		AddNote(_allRoomsBox, "Tiles of the same pattern, size and material are added up. Each room counts its cut tiles whole - off-cuts aren't carried from room to room.");
	}

	// What all the rooms take together: tiles alike in every way added up, then the
	// skirting boards of each length (see ShoppingList.Together).
	private List<(string Label, int Count)> Together() => ShoppingList.Together(_rooms.Select(room => room.Summary));

	// --- Undo and redo --------------------------------------------------------------

	// Ctrl+Z takes back the last change to the plan and Ctrl+Y (or Ctrl+Shift+Z) makes it
	// again - across all the rooms, in the order the changes were made: a change to a
	// room not being worked on puts it back to work, to show it. Adding, closing and
	// reordering rooms are steps too. A change becomes a step once it's settled: a drag
	// when the mouse lets go, typing in a name or material for as long as its field
	// keeps the focus. What's shown of a plan (its wood, the matching rules), the view
	// and the panels aren't the plan, and stay as they are.

	private enum StepKind {
		Edit,   // Room's plan, name or place changed, from Before to After
		Added,  // Room added, at Index - Previous being worked on before
		Closed, // Room closed, from Index
		Moved,  // Room's tab moved from Index to To
	}

	private sealed class Step {
		public StepKind Kind;
		public Room Room;
		public RoomSnap Before, After;
		public Room Previous;
		public int Index, To;
		public string Words; // what it did, as in "Undo resizing the room"
	}

	// A room as a step leaves it: its plan as WriteState writes it (but for what's shown
	// of it), its name, the layout it's saved as, and its place on the canvas.
	private sealed record RoomSnap(string Name, string LayoutName, string State, Vector2 Position) {
		// Saving it under a name of its own changes nothing to undo.
		public bool SamePlan(RoomSnap other) => Name == other.Name && State == other.State && Position == other.Position;
	}

	private const int MaxSteps = 200;
	private const double SettleSeconds = 0.25; // how often what's changed is looked for
	private const int MenuUndo = 40, MenuRedo = 41;

	private readonly List<Step> _undo = new List<Step>(); // oldest first
	private readonly List<Step> _redo = new List<Step>(); // the last undone last
	private Room _settledRoom; // the room being worked on, as the last step left it
	private RoomSnap _settled;
	private double _sinceSettled;
	private bool _replaying;   // while a step's undone or redone: no new steps
	private Step _typingStep;  // the step being typed, and the field it's typed in
	private Control _typingField;
	private PopupMenu _editMenu;

	// A mouse button held: a drag going on, or a press on a slider, a color picker and
	// the like - what it does is a step once it lets go.
	private static bool Gesturing => Input.IsMouseButtonPressed(MouseButton.Left)
		|| Input.IsMouseButtonPressed(MouseButton.Right) || Input.IsMouseButtonPressed(MouseButton.Middle);

	private RoomSnap SnapRoom() {
		var state = new ConfigFile();
		WriteState(state);
		state.EraseSectionKey("rules", "show");
		state.EraseSectionKey("wood", "show");
		return new RoomSnap(CurrentRoom.Name, _layoutName, state.EncodeToText(), CurrentRoom.Position);
	}

	// From here on, changes are to the room being worked on as it is now.
	private void Resettle() {
		_settledRoom = CurrentRoom;
		_settled = SnapRoom();
		_typingStep = null;
		_typingField = null;
	}

	// What's changed since the last step, made a step of its own - once it's settled,
	// or now if `force`. `words` say what it was, if not what changed.
	private void SettleStep(bool force = false, string words = null) {
		if (_replaying || _rooms.Count == 0 || (!force && Gesturing))
			return;
		if (_settledRoom != CurrentRoom || _settled == null) {
			Resettle();
			return;
		}
		// Typing in a name or a material - not a number, entered all at once - is one
		// step for as long as its field keeps the focus.
		Control typing = words == null && GetViewport().GuiGetFocusOwner() is LineEdit field && field.GetParent() is not SpinBox ? field : null;
		if (typing != _typingField) {
			_typingStep = null;
			_typingField = typing;
		}
		RoomSnap now = SnapRoom();
		if (now.SamePlan(_settled)) {
			_settled = now; // saved, say
			return;
		}
		words ??= StepWords(_settled, now);
		if (_typingStep != null && _undo.Count > 0 && _undo[^1] == _typingStep && words == _typingStep.Words) {
			if (_typingStep.Before.SamePlan(now))
				_undo.RemoveAt(_undo.Count - 1); // typed back as it was
			else
				_typingStep.After = now;
		}
		else {
			var step = new Step { Kind = StepKind.Edit, Room = CurrentRoom, Before = _settled, After = now, Words = words };
			AddStep(step);
			_typingStep = typing != null ? step : null;
			_typingField = typing;
		}
		_settled = now;
		FillEditMenu();
	}

	private void AddStep(Step step) {
		if (_replaying)
			return;
		_undo.Add(step);
		if (_undo.Count > MaxSteps)
			_undo.RemoveAt(0);
		_redo.Clear();
		_typingStep = null;
		_typingField = null;
		FillEditMenu();
	}

	private void Undo() {
		// While drawing, the last corner drawn.
		if (_roomTool == RoomTool.Draw) {
			TakeBackDraftCorner();
			return;
		}
		if (Gesturing)
			return;
		SettleStep(force: true);
		if (_undo.Count == 0) {
			ShowMessage("Nothing to undo.");
			return;
		}
		Step step = _undo[^1];
		_undo.RemoveAt(_undo.Count - 1);
		Room was = CurrentRoom;
		Replay(step, back: true);
		_redo.Add(step);
		FillEditMenu();
		ShowMessage($"Undid {step.Words}{Elsewhere(step, was)}.");
	}

	private void Redo() {
		if (_roomTool == RoomTool.Draw || Gesturing)
			return;
		SettleStep(force: true);
		if (_redo.Count == 0) {
			ShowMessage("Nothing to redo.");
			return;
		}
		Step step = _redo[^1];
		_redo.RemoveAt(_redo.Count - 1);
		Room was = CurrentRoom;
		Replay(step, back: false);
		_undo.Add(step);
		FillEditMenu();
		ShowMessage($"Redid {step.Words}{Elsewhere(step, was)}.");
	}

	// Which room a step was in, if another's being worked on.
	private static string Elsewhere(Step step, Room working) => step.Kind == StepKind.Edit && step.Room != working ? $" in \"{step.Room.Name}\"" : "";

	// A step taken back (`back`) or made again.
	private void Replay(Step step, bool back) {
		_replaying = true;
		try {
			switch (step.Kind) {
				case StepKind.Edit:
					int index = _rooms.IndexOf(step.Room);
					if (index < 0)
						break;
					// Moving rooms about goes on, whichever room's put to work.
					RoomTool tool = _roomTool;
					SwitchRoom(index);
					if (tool == RoomTool.Move && _roomTool != RoomTool.Move)
						SetRoomTool(RoomTool.Move);
					RoomSnap snap = back ? step.Before : step.After;
					// The layout the room's saved as stays, saved since - unless the step
					// was loading one.
					ApplySnap(snap, step.Before.LayoutName != step.After.LayoutName ? snap.LayoutName : _layoutName);
					break;
				case StepKind.Added when back:
					RemoveRoom(step.Room, then: step.Previous);
					break;
				case StepKind.Closed when !back:
					RemoveRoom(step.Room);
					break;
				case StepKind.Added:
				case StepKind.Closed:
					InsertRoom(step.Room, step.Index);
					break;
				case StepKind.Moved:
					PlaceTab(step.Room, back ? step.Index : step.To);
					break;
			}
		}
		finally {
			_replaying = false;
		}
		Resettle();
	}

	// The room being worked on made as `snap` has it, saved as `layoutName` - the view
	// staying put, and what's shown of it (see SnapRoom).
	private void ApplySnap(RoomSnap snap, string layoutName) {
		var state = new ConfigFile();
		state.Parse(snap.State);
		_grabbed = -1;
		_hoveredHandle = -1;
		ReadState(state);
		ForgetSearch();
		_layoutName = layoutName;
		CurrentRoom.Name = snap.Name;
		_dirty = true;
		UpdateRoomGeometry();
		if (CurrentRoom.Position != snap.Position)
			PlaceRoom(snap.Position);
		if (_roomTool == RoomTool.Edit && !_plan.IsDrawn)
			SetRoomTool(RoomTool.None);
		RebuildPanel();
		Redraw();
	}

	// A room put back on the plan at `index` - its closing undone, or its adding
	// redone - and put to work.
	private void InsertRoom(Room room, int index) {
		LeaveRoom();
		_rooms.Insert(Math.Clamp(index, 0, _rooms.Count), room);
		_current = _rooms.IndexOf(room);
		ShowRoom();
		Reveal();
	}

	// A room's tab moved to `to` - the room being worked on staying so.
	private void PlaceTab(Room room, int to) {
		int from = _rooms.IndexOf(room);
		if (from < 0)
			return;
		Room working = CurrentRoom;
		_rooms.RemoveAt(from);
		_rooms.Insert(Math.Clamp(to, 0, _rooms.Count), room);
		_current = _rooms.IndexOf(working);
		UpdateTabs();
		UpdateAllRooms();
	}

	// Undo and Redo in the Edit menu, saying what they'd take back or make again.
	private void FillEditMenu() {
		if (_editMenu == null || !IsInstanceValid(_editMenu) || _rooms.Count == 0)
			return;
		_editMenu.Clear();
		_editMenu.AddItem(_undo.Count > 0 ? $"Undo {_undo[^1].Words}{Elsewhere(_undo[^1], CurrentRoom)}" : "Undo", MenuUndo);
		_editMenu.SetItemAccelerator(0, (Key)((long)KeyModifierMask.MaskCtrl | (long)Key.Z));
		_editMenu.SetItemDisabled(0, _undo.Count == 0);
		_editMenu.AddItem(_redo.Count > 0 ? $"Redo {_redo[^1].Words}{Elsewhere(_redo[^1], CurrentRoom)}" : "Redo", MenuRedo);
		_editMenu.SetItemAccelerator(1, (Key)((long)KeyModifierMask.MaskCtrl | (long)Key.Y));
		_editMenu.SetItemDisabled(1, _redo.Count == 0);
	}

	// What a change to a room did, in a few words: "resizing the room", say.
	private static string StepWords(RoomSnap before, RoomSnap after) {
		var words = new List<string>();
		if (before.State != after.State) {
			var was = new ConfigFile();
			was.Parse(before.State);
			var now = new ConfigFile();
			now.Parse(after.State);
			bool reshaped = false;
			foreach (string section in now.GetSections()) {
				foreach (string key in now.GetSectionKeys(section)) {
					Variant value = now.GetValue(section, key);
					if (was.HasSectionKey(section, key) && GD.VarToStr(was.GetValue(section, key)) == GD.VarToStr(value))
						continue;
					reshaped |= section == "room" && key is "shape" or "corners";
					string what = (section, key) switch {
						("room", "width" or "depth") => "resizing the room",
						("room", "shape" or "corners" or "anchor") => "reshaping the room",
						("room", "padding") => "changing the padding",
						("room", "expansion_gap") => "changing the expansion gap",
						("room", "edge") or ("pattern", "kite_long_side" or "ammann_beenker_edge" or "hat_short_side" or "plank_width" or "plank_length" or "basket_plank_width") => "changing the tile size",
						("pattern", "kind") => "changing the pattern",
						("pattern", "rotation") => "turning the pattern",
						("pattern", "offset") => "sliding the pattern",
						("pattern", _) => "changing how the pattern's laid",
						("colors", _) => "changing a color",
						("materials", _) => "changing a material",
						("wood", "grain_along") => "changing the grain",
						("wood", _) => "changing a wood",
						("skirting", _) => "changing the skirting",
						("rules", "fixes") => was.GetValue(section, key, new Godot.Collections.Array()).AsGodotArray().Count < value.AsGodotArray().Count ? "fixing tiles" : "taking back fixes",
						_ => "changing the plan",
					};
					if (!words.Contains(what))
						words.Add(what);
				}
			}
			// A new outline takes the pattern's anchor, and the room's frame, along; a
			// wood brings its color and its name as the material.
			if (reshaped)
				return "reshaping the room";
			if (words.Contains("changing a wood"))
				words.RemoveAll(what => what is "changing a color" or "changing a material");
		}
		if (before.Name != after.Name)
			words.Add("renaming the room");
		if (before.Position != after.Position)
			words.Add("moving the room");
		return words.Count switch {
			0 => "a change",
			1 => words[0],
			_ => $"{string.Join(", ", words.Take(words.Count - 1))} and {words[^1]}",
		};
	}

	// --- Settings -------------------------------------------------------------------

	// Brings the rooms over from the game's user folder, once: if this app has no
	// settings of its own yet and the game's folder has some, its settings, saved layouts
	// and exported plans are COPIED - the game's folder is only ever read, never changed,
	// so the rooms stay where they were, too. Returns what to tell the user, or null when
	// nothing was copied.
	private static string MigrateLegacyData() {
		if (FileAccess.FileExists(ConfigPath))
			return null;
		string mine = ProjectSettings.GlobalizePath("user://").TrimEnd('/', '\\');
		string legacyName = (string)ProjectSettings.GetSetting(LegacyDirSetting, LegacyDirDefault);
		string legacy = mine.GetBaseDir().PathJoin(legacyName);
		if (legacy == mine || !FileAccess.FileExists(legacy.PathJoin("room_planner.cfg")))
			return null;
		DirAccess.MakeDirRecursiveAbsolute(mine);
		int copied = CopyFolder(legacy.PathJoin("room_planner.cfg"), mine.PathJoin("room_planner.cfg"));
		foreach (string folder in new[] { "room_layouts", "room_plans" })
			copied += CopyFolder(legacy.PathJoin(folder), mine.PathJoin(folder));
		return $"Copied your rooms, saved layouts and plans from \"{legacyName}\" - the originals are left where they were.";
	}

	// Copies a file, or a folder with all that's in it, and says how many files that was.
	private static int CopyFolder(string from, string to) {
		if (FileAccess.FileExists(from))
			return DirAccess.CopyAbsolute(from, to) == Error.Ok ? 1 : 0;
		if (!DirAccess.DirExistsAbsolute(from))
			return 0;
		DirAccess.MakeDirRecursiveAbsolute(to);
		int copied = 0;
		foreach (string file in DirAccess.GetFilesAt(from))
			copied += CopyFolder(from.PathJoin(file), to.PathJoin(file));
		foreach (string folder in DirAccess.GetDirectoriesAt(from))
			copied += CopyFolder(from.PathJoin(folder), to.PathJoin(folder));
		return copied;
	}

	// room_planner.cfg keeps the plan of the room being worked on as it always has -
	// what a planner from before there were rooms loads - and every room's plan, as
	// text, with its name and its place on the canvas, in [rooms]; and how the panels
	// were left, in [ui].
	private void LoadSettings() {
		var config = new ConfigFile();
		bool loaded = config.Load(ConfigPath) == Error.Ok;
		if (loaded) {
			_leftShown = (bool)config.GetValue("ui", "left_panel", true);
			_rightShown = (bool)config.GetValue("ui", "right_panel", true);
			foreach (string title in config.GetValue("ui", "folded", Array.Empty<string>()).AsStringArray())
				_folded.Add(title);
			string[] names = config.GetValue("rooms", "names", Array.Empty<string>()).AsStringArray();
			string[] layouts = config.GetValue("rooms", "layouts", Array.Empty<string>()).AsStringArray();
			string[] plans = config.GetValue("rooms", "plans", Array.Empty<string>()).AsStringArray();
			Vector2[] positions = config.GetValue("rooms", "positions", Array.Empty<Vector2>()).AsVector2Array();
			for (int i = 0; i < names.Length && i < plans.Length; i++) {
				var state = new ConfigFile();
				if (state.Parse(plans[i]) != Error.Ok)
					continue;
				string name = names[i].Trim();
				_rooms.Add(new Room {
					Name = name != "" ? name : FreeRoomName("Room", copy: false),
					LayoutName = i < layouts.Length ? layouts[i] : "",
					State = state,
					Position = i < positions.Length ? positions[i] : Vector2.Zero,
				});
			}
		}
		if (_rooms.Count > 0) {
			_current = Math.Clamp((int)config.GetValue("rooms", "current", 0), 0, _rooms.Count - 1);
			CurrentRoom.Woods = _woods;
			ReadState(CurrentRoom.State);
			_layoutName = CurrentRoom.LayoutName;
			return;
		}
		// A plan from before there were rooms - or none at all: one room, called what
		// it was saved as.
		if (loaded) {
			ReadState(config);
			_layoutName = (string)config.GetValue("layout", "name", _layoutName);
		}
		_rooms.Add(new Room { Name = _layoutName != "" ? _layoutName : "Room 1", LayoutName = _layoutName, Woods = _woods });
		_current = 0;
	}

	private void SaveSettings() {
		if (_rooms.Count == 0)
			return;
		var config = new ConfigFile();
		WriteState(config);
		config.SetValue("layout", "name", _layoutName);
		KeepRoom();
		config.SetValue("rooms", "names", _rooms.Select(room => room.Name).ToArray());
		config.SetValue("rooms", "layouts", _rooms.Select(room => room.LayoutName).ToArray());
		config.SetValue("rooms", "plans", _rooms.Select(room => room.State.EncodeToText()).ToArray());
		config.SetValue("rooms", "positions", _rooms.Select(room => room.Position).ToArray());
		config.SetValue("rooms", "current", _current);
		config.SetValue("ui", "left_panel", _leftShown);
		config.SetValue("ui", "right_panel", _rightShown);
		config.SetValue("ui", "folded", _folded.OrderBy(title => title, StringComparer.Ordinal).ToArray());
		config.Save(ConfigPath);
	}

	// Takes on a plan as WriteState writes it. Anything missing keeps its value - but
	// what plans from before there was a choice don't have is as it was then: Penrose
	// rhombi in a rectangle, single herringbone, oak and walnut, no expansion gap, and
	// no doorways in skirting of the usual boards.
	private void ReadState(ConfigFile config) {
		string kind = (string)config.GetValue("pattern", "kind", PatternCatalog.Of(Pattern.PenroseRhombs).Key);
		_plan.Pattern = PatternCatalog.FromKey(kind);
		_plan.Edge = (float)config.GetValue("room", "edge", _plan.Edge);
		_plan.KiteSide = (float)config.GetValue("pattern", "kite_long_side", _plan.KiteSide);
		_plan.SquareEdge = (float)config.GetValue("pattern", "ammann_beenker_edge", _plan.SquareEdge);
		_plan.HatSide = (float)config.GetValue("pattern", "hat_short_side", _plan.HatSide);
		_plan.PlankWidth = (float)config.GetValue("pattern", "plank_width", _plan.PlankWidth);
		_plan.PlankLength = (float)config.GetValue("pattern", "plank_length", _plan.PlankLength);
		_plan.HerringboneCourses = Math.Clamp((int)config.GetValue("pattern", "herringbone_side_by_side", 1), 1, PlanLimits.MaxCourses);
		float angle = (float)config.GetValue("pattern", "chevron_cut_angle", _plan.ChevronAngle);
		_plan.ChevronAngle = PatternCatalog.ChevronAngles.OrderBy(choice => Mathf.Abs(choice - angle)).First();
		int stagger = Array.IndexOf(PatternCatalog.StaggerKeys, (string)config.GetValue("pattern", "straight_stagger", PatternCatalog.StaggerKeys[(int)_plan.Stagger]));
		_plan.Stagger = stagger >= 0 ? (Stagger)stagger : Stagger.Wild;
		_plan.BasketWidth = (float)config.GetValue("pattern", "basket_plank_width", _plan.BasketWidth);
		_plan.BasketPlanks = Math.Clamp((int)config.GetValue("pattern", "basket_planks", _plan.BasketPlanks), PlanLimits.MinBasketPlanks, PlanLimits.MaxBasketPlanks);
		_plan.RoomShape =(string)config.GetValue("room", "shape", "rectangle") == "drawn" ? RoomShape.Drawn : RoomShape.Rectangle;
		_plan.RoomWidth = (float)config.GetValue("room", "width", _plan.RoomWidth);
		_plan.RoomDepth = (float)config.GetValue("room", "depth", _plan.RoomDepth);
		DrawnCorners = config.GetValue("room", "corners", Array.Empty<Vector2>()).AsVector2Array();
		if (DrawnCorners.Length > 0 && !IsProperOutline(DrawnCorners))
			DrawnCorners = Array.Empty<Vector2>();
		DrawnAnchor = (Vector2)config.GetValue("room", "anchor", DrawnCorners.Length > 0 ? BoundsOf(DrawnCorners).GetCenter() : Vector2.Zero);
		_plan.Padding = (float)config.GetValue("room", "padding", _plan.Padding);
		_plan.WallGap = Mathf.Clamp((float)config.GetValue("room", "expansion_gap", 0.0f), 0.0f, PlanLimits.MaxWallGap);
		_plan.Doorways = Mathf.Max(0.0f, (float)config.GetValue("skirting", "doorways", 0.0f));
		_plan.BoardLength = Mathf.Clamp((float)config.GetValue("skirting", "board_length", PlanLimits.DefaultBoardLength), 30.0f, 600.0f);
		_plan.RotationDegrees = (float)config.GetValue("pattern", "rotation", _plan.RotationDegrees);
		PatternOffset = (Vector2)config.GetValue("pattern", "offset", PatternOffset);
		// Type 0 and 1 keep the names they had when there were only thick and thin.
		SetColor(0, (Color)config.GetValue("colors", "thick", TypeColors[0]));
		SetColor(1, (Color)config.GetValue("colors", "thin", TypeColors[1]));
		_plan.Tiles[0].Name = (string)config.GetValue("materials", "thick", _plan.Tiles[0].Name);
		_plan.Tiles[1].Name = (string)config.GetValue("materials", "thin", _plan.Tiles[1].Name);
		_woods[0].Species = WoodNamed((string)config.GetValue("wood", "thick", StartingWoods[0]), 0);
		_woods[1].Species = WoodNamed((string)config.GetValue("wood", "thin", StartingWoods[1]), 1);
		_showRules = (bool)config.GetValue("rules", "show", _showRules);
		_showWood = (bool)config.GetValue("wood", "show", _showWood);
		string grain = (string)config.GetValue("wood", "grain_along", _grain == Grain.Sides ? "sides" : "long_diagonal");
		_grain = grain == "long_diagonal" ? Grain.LongDiagonal : Grain.Sides;
		_plan.Fixes.Clear();
		foreach (Variant fixData in config.GetValue("rules", "fixes", new Godot.Collections.Array()).AsGodotArray()) {
			var fix = new List<TileEdit>();
			foreach (Variant editData in fixData.AsGodotArray()) {
				Godot.Collections.Dictionary data = editData.AsGodotDictionary();
				System.Numerics.Vector2[] old = data["old"].AsVector2Array().ToNumerics();
				byte[] thin = data["thin"].AsByteArray();
				System.Numerics.Vector2[] corners = data["new"].AsVector2Array().ToNumerics();
				if (thin.Length != old.Length || corners.Length != old.Length * 4)
					continue;
				fix.Add(new TileEdit {
					OldCenters = old,
					NewThin = thin.Select(b => b != 0).ToArray(),
					NewCorners = Enumerable.Range(0, old.Length).Select(i => corners.Skip(4 * i).Take(4).ToArray()).ToArray(),
				});
			}
			if (fix.Count > 0)
				_plan.Fixes.Add(fix);
		}
	}

	// Everything that makes the plan what it is - all of it, so that a saved layout
	// comes back exactly.
	private void WriteState(ConfigFile config) {
		config.SetValue("room", "edge", _plan.Edge);
		config.SetValue("room", "width", _plan.RoomWidth);
		config.SetValue("room", "depth", _plan.RoomDepth);
		config.SetValue("room", "padding", _plan.Padding);
		config.SetValue("room", "expansion_gap", _plan.WallGap);
		config.SetValue("room", "shape", _plan.RoomShape == RoomShape.Drawn ? "drawn" : "rectangle");
		config.SetValue("room", "corners", DrawnCorners);
		config.SetValue("room", "anchor", DrawnAnchor);
		config.SetValue("pattern", "kind", _plan.Info.Key);
		config.SetValue("pattern", "rotation", _plan.RotationDegrees);
		config.SetValue("pattern", "offset", PatternOffset);
		config.SetValue("pattern", "kite_long_side", _plan.KiteSide);
		config.SetValue("pattern", "ammann_beenker_edge", _plan.SquareEdge);
		config.SetValue("pattern", "hat_short_side", _plan.HatSide);
		config.SetValue("pattern", "plank_width", _plan.PlankWidth);
		config.SetValue("pattern", "plank_length", _plan.PlankLength);
		config.SetValue("pattern", "herringbone_side_by_side", _plan.HerringboneCourses);
		config.SetValue("pattern", "chevron_cut_angle", _plan.ChevronAngle);
		config.SetValue("pattern", "straight_stagger", PatternCatalog.StaggerKeys[(int)_plan.Stagger]);
		config.SetValue("pattern", "basket_plank_width", _plan.BasketWidth);
		config.SetValue("pattern", "basket_planks", _plan.BasketPlanks);
		config.SetValue("colors", "thick", TypeColors[0]);
		config.SetValue("colors", "thin", TypeColors[1]);
		config.SetValue("materials", "thick", _plan.Tiles[0].Name);
		config.SetValue("materials", "thin", _plan.Tiles[1].Name);
		config.SetValue("rules", "show", _showRules);
		config.SetValue("wood", "show", _showWood);
		config.SetValue("wood", "grain_along", _grain == Grain.Sides ? "sides" : "long_diagonal");
		config.SetValue("wood", "thick", _woods[0].Species.Key);
		config.SetValue("wood", "thin", _woods[1].Species.Key);
		config.SetValue("skirting", "doorways", _plan.Doorways);
		config.SetValue("skirting", "board_length", _plan.BoardLength);
		var fixes = new Godot.Collections.Array();
		foreach (List<TileEdit> fix in _plan.Fixes) {
			var edits = new Godot.Collections.Array();
			foreach (TileEdit edit in fix) {
				edits.Add(new Godot.Collections.Dictionary {
					{ "old", edit.OldCenters.ToGodot() },
					{ "thin", edit.NewThin.Select(b => (byte)(b ? 1 : 0)).ToArray() },
					{ "new", edit.NewCorners.SelectMany(corners => corners).ToArray().ToGodot() },
				});
			}
			fixes.Add(edits);
		}
		config.SetValue("rules", "fixes", fixes);
	}

	// --- Saved layouts ----------------------------------------------------------------

	// Each room can be saved as a layout, a file of its own in LayoutsDir under the
	// room's name: what WriteState writes, with the name, when it was saved, and the
	// view. The Saved menu saves the room being worked on, opens a saved one as a room
	// of its own - beside the others - and deletes them.

	private static string LayoutPath(string name) {
		var file = new StringBuilder();
		foreach (char c in name)
			file.Append(c < ' ' || "\\/:*?\"<>|%".Contains(c) ? '_' : c);
		string safe = file.ToString().Trim().TrimEnd('.');
		return $"{LayoutsDir}/{(safe == "" ? "layout" : safe)}.cfg";
	}

	// The saved layouts, newest first.
	private static List<(string Path, string Name, string SavedAt)> SavedLayouts() {
		var layouts = new List<(string Path, string Name, string SavedAt)>();
		if (DirAccess.DirExistsAbsolute(LayoutsDir)) {
			foreach (string file in DirAccess.GetFilesAt(LayoutsDir)) {
				string path = $"{LayoutsDir}/{file}";
				var config = new ConfigFile();
				if (!file.EndsWith(".cfg") || config.Load(path) != Error.Ok)
					continue;
				layouts.Add((path, (string)config.GetValue("layout", "name", file.GetBaseName()), (string)config.GetValue("layout", "saved_at", "")));
			}
		}
		layouts.Sort((a, b) => string.CompareOrdinal(b.SavedAt, a.SavedAt)); // ISO times sort as text
		return layouts;
	}

	// File names don't tell case apart on Windows.
	private static bool SamePath(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

	// Saves the room being worked on under its name - asking first if that would
	// replace a layout other than the one it was loaded from or last saved as.
	private void SaveRoom() {
		string name = CurrentRoom.Name.Trim();
		if (name == "") {
			ShowMessage("Give the room a name first.");
			return;
		}
		string path = LayoutPath(name);
		bool own = _layoutName != "" && SamePath(path, LayoutPath(_layoutName));
		var existing = new ConfigFile();
		if (!own && FileAccess.FileExists(path) && existing.Load(path) == Error.Ok)
			Confirm($"Replace the saved room \"{(string)existing.GetValue("layout", "name", name)}\" with this one?", "Replace", () => WriteLayout(name, path));
		else
			WriteLayout(name, path);
	}

	private void WriteLayout(string name, string path) {
		var config = new ConfigFile();
		config.SetValue("layout", "name", name);
		config.SetValue("layout", "saved_at", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture));
		WriteState(config);
		config.SetValue("view", "position", _camera.Position);
		config.SetValue("view", "zoom", _camera.Zoom.X);
		DirAccess.MakeDirRecursiveAbsolute(LayoutsDir);
		Error error = config.Save(path);
		if (error != Error.Ok) {
			ShowMessage($"Couldn't save \"{name}\" ({error}).");
			return;
		}
		_layoutName = name;
		ShowMessage($"Saved \"{name}\".");
	}

	// A saved room, opened as a room of its own, beside the others - or, if it's open
	// already, put to work: loaded over it as saved only if asked to, when it's been
	// changed since. A new room nothing's been done with yet gives way to it.
	private void OpenSavedRoom(string path) {
		var config = new ConfigFile();
		if (config.Load(path) != Error.Ok) {
			ShowMessage("Couldn't read that saved room.");
			return;
		}
		string name = (string)config.GetValue("layout", "name", path.GetFile().GetBaseName());
		int open = _rooms.FindIndex(room => (room == CurrentRoom ? _layoutName : room.LayoutName) is string layout && layout != "" && SamePath(LayoutPath(layout), path));
		if (open >= 0) {
			SwitchRoom(open);
			if (IsUnsaved())
				Confirm($"\"{name}\" is open already, changed since it was saved. Load it as it was saved, over the changes?", "Load", () => ApplyLayout(config, name));
			else
				ShowMessage($"\"{name}\" is open already.");
			return;
		}
		if (IsPristine()) {
			ApplyLayout(config, name);
			return;
		}
		AddRoom(new Room { Name = name, LayoutName = name, State = Completed(config), Position = FreeSpot() }, $"Opened \"{name}\".", $"opening \"{name}\"");
	}

	// A layout loaded into the room being worked on, which takes its name. On its own,
	// the room's shown as it was when saved; with others about, it's brought into view.
	private void ApplyLayout(ConfigFile config, string name) {
		SettleStep(force: true);
		ReadState(Completed(config));
		ForgetSearch();
		_layoutName = name;
		CurrentRoom.Name = name;
		_dirty = true;
		UpdateRoomGeometry();
		if (_rooms.Count == 1) {
			float zoom = Mathf.Clamp((float)config.GetValue("view", "zoom", _camera.Zoom.X), MinZoom, MaxZoom);
			_camera.Zoom = new Vector2(zoom, zoom);
			_camera.Position = (Vector2)config.GetValue("view", "position", _camera.Position);
		}
		else {
			Reveal();
		}
		// Every field shows the layout's values when the panel is made afresh.
		RebuildPanel();
		SetRoomTool(RoomTool.None);
		UpdateTabs();
		SettleStep(force: true, words: $"loading \"{name}\"");
		ShowMessage($"Loaded \"{name}\".");
	}

	// A plan as `config` has it - whatever it doesn't have (it's older than that
	// setting) as a new room has it, so it comes out the same whichever room it's
	// loaded into.
	private ConfigFile Completed(ConfigFile config) {
		ConfigFile full = Copied(_defaultState);
		foreach (string section in config.GetSections()) {
			foreach (string key in config.GetSectionKeys(section))
				full.SetValue(section, key, config.GetValue(section, key));
		}
		return full;
	}

	// Deletes a saved room's file; any room open from it stays as it is, unsaved.
	private void DeleteSavedRoom(string path) {
		var config = new ConfigFile();
		string name = config.Load(path) == Error.Ok ? (string)config.GetValue("layout", "name", path.GetFile().GetBaseName()) : path.GetFile().GetBaseName();
		Confirm($"Delete the saved room \"{name}\"? A room open from it stays open, as it is.", "Delete", () => {
			if (DirAccess.RemoveAbsolute(path) != Error.Ok) {
				ShowMessage($"Couldn't delete \"{name}\".");
				return;
			}
			if (_layoutName != "" && SamePath(path, LayoutPath(_layoutName)))
				_layoutName = "";
			foreach (Room room in _rooms) {
				if (room != CurrentRoom && room.LayoutName != "" && SamePath(path, LayoutPath(room.LayoutName)))
					room.LayoutName = "";
			}
			ShowMessage($"Deleted the saved room \"{name}\".");
		});
	}

	// Whether the plan being worked on differs from the layout last saved or loaded - or
	// there isn't one, as when the planner's still on the plan it kept from last time.
	private bool IsUnsaved() {
		var current = new ConfigFile();
		WriteState(current);
		return DiffersFromSaved(current, _layoutName);
	}

	// Whether a plan differs from the layout of that name, or there's none. A setting
	// the saved layout doesn't have (it's older than the setting) counts as what
	// loading it would leave (see ReadState).
	private static bool DiffersFromSaved(ConfigFile current, string layoutName) {
		var saved = new ConfigFile();
		if (layoutName == "" || saved.Load(LayoutPath(layoutName)) != Error.Ok)
			return true;
		foreach (string section in current.GetSections()) {
			// Not the plan, but what's kept with it in a layout.
			if (section is "layout" or "view")
				continue;
			foreach (string key in current.GetSectionKeys(section)) {
				Variant mine = current.GetValue(section, key);
				Variant theirs = saved.HasSectionKey(section, key) ? saved.GetValue(section, key) : (section, key) switch {
					("pattern", "kind") => (Variant)PatternCatalog.Of(Pattern.PenroseRhombs).Key,
					("room", "shape") => (Variant)"rectangle",
					("room", "corners") => (Variant)Array.Empty<Vector2>(),
					("room", "anchor") => (Variant)Vector2.Zero,
					("pattern", "herringbone_side_by_side") => (Variant)1,
					("room", "expansion_gap") => (Variant)0.0f,
					("wood", "thick") => (Variant)StartingWoods[0],
					("wood", "thin") => (Variant)StartingWoods[1],
					("skirting", "doorways") => (Variant)0.0f,
					("skirting", "board_length") => (Variant)PlanLimits.DefaultBoardLength,
					_ => mine,
				};
				if (GD.VarToStr(mine) != GD.VarToStr(theirs))
					return true;
			}
		}
		return false;
	}

	private void Confirm(string question, string action, Action confirmed) {
		_confirm.DialogText = question;
		_confirm.OkButtonText = action;
		_confirmed = confirmed;
		_confirm.PopupCentered();
	}
}
