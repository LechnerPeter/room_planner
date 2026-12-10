using System;
using System.Diagnostics;

namespace Tilings {
	// Where the packages report things worth a developer's attention (a tiling that
	// fails its own validation, say). The old code called Godot's GD.PushWarning; a
	// Godot host points Warning at that, anything else gets Debug output.
	public static class TilingLog {
		public static Action<string> Warning = message => Debug.WriteLine(message);

		// Some warnings were only ever raised in Godot debug builds (OS.IsDebugBuild).
		// A host that cares sets this to false in release builds.
		public static bool DebugWarnings = true;
	}
}
