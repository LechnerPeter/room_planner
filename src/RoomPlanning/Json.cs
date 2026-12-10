using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace RoomPlanning {
	// A piece of JSON, built up in memory before it's written: an object, a list, or a
	// value. Objects keep their keys in the order they were first set - the export's
	// readers (people, and the AI the text is handed to) get its keys in a fixed order.
	// Numbers are either whole (int) or not (double), as they are written: 2 and 2.0
	// are different texts.
	public abstract class JsonNode {
		internal JsonNode() {
		}

		public static implicit operator JsonNode(string value) => new JValue(value ?? "");
		public static implicit operator JsonNode(int value) => new JValue(value);
		public static implicit operator JsonNode(long value) => new JValue(value);
		public static implicit operator JsonNode(double value) => new JValue(value);
		public static implicit operator JsonNode(bool value) => new JValue(value);
	}

	// A string, a number, true or false.
	public sealed class JValue : JsonNode {
		internal enum Kind { Null, Bool, Whole, Fractional, Text }

		internal readonly Kind Of;
		internal readonly bool Flag;
		internal readonly long WholeNumber;
		internal readonly double Number;
		internal readonly string Text;

		public JValue(string value) {
			Of = Kind.Text;
			Text = value ?? "";
		}

		public JValue(long value) {
			Of = Kind.Whole;
			WholeNumber = value;
		}

		public JValue(double value) {
			Of = Kind.Fractional;
			Number = value;
		}

		public JValue(bool value) {
			Of = Kind.Bool;
			Flag = value;
		}
	}

	// A list.
	public sealed class JArray : JsonNode, IEnumerable<JsonNode> {
		private readonly List<JsonNode> _items = new List<JsonNode>();

		public JArray() {
		}

		public JArray(IEnumerable<JsonNode> items) {
			_items.AddRange(items);
		}

		public static JArray Of(IEnumerable<string> texts) => new JArray(texts.Select(text => (JsonNode)text));

		public int Count => _items.Count;

		public JsonNode this[int index] => _items[index];

		public void Add(JsonNode item) => _items.Add(item);

		public IEnumerator<JsonNode> GetEnumerator() => _items.GetEnumerator();

		IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
	}

	// A set of keys and their values, in the order the keys were first set.
	public sealed class JObject : JsonNode, IEnumerable<KeyValuePair<string, JsonNode>> {
		private readonly List<KeyValuePair<string, JsonNode>> _entries = new List<KeyValuePair<string, JsonNode>>();

		public int Count => _entries.Count;

		public IEnumerable<string> Keys => _entries.Select(entry => entry.Key);

		public IEnumerable<JsonNode> Values => _entries.Select(entry => entry.Value);

		private int IndexOf(string key) => _entries.FindIndex(entry => entry.Key == key);

		public bool ContainsKey(string key) => IndexOf(key) >= 0;

		// Setting a key again keeps its place.
		public JsonNode this[string key] {
			get {
				int at = IndexOf(key);
				if (at < 0)
					throw new KeyNotFoundException(key);
				return _entries[at].Value;
			}
			set {
				int at = IndexOf(key);
				if (at < 0)
					_entries.Add(new KeyValuePair<string, JsonNode>(key, value));
				else
					_entries[at] = new KeyValuePair<string, JsonNode>(key, value);
			}
		}

		public void Add(string key, JsonNode value) {
			if (ContainsKey(key))
				throw new ArgumentException($"Key \"{key}\" is there already.", nameof(key));
			_entries.Add(new KeyValuePair<string, JsonNode>(key, value));
		}

		public bool Remove(string key) {
			int at = IndexOf(key);
			if (at < 0)
				return false;
			_entries.RemoveAt(at);
			return true;
		}

		// A copy of this object, holding the very same values: changing one's keys
		// doesn't change the other's, but they share what's under them.
		public JObject Duplicate() {
			var copy = new JObject();
			copy._entries.AddRange(_entries);
			return copy;
		}

		public IEnumerator<KeyValuePair<string, JsonNode>> GetEnumerator() => _entries.GetEnumerator();

		IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
	}

	// Writes JSON the way the Room Planner's export does - the same text Godot's own
	// JSON.stringify and the export's layout writer made when the export lived in a Godot
	// project, down to how each number is printed, so that the text a program hands on
	// stays the same.
	public static class JsonText {
		// A record in a list (a cut piece, a tile) stays on one line up to this long.
		public const int OneLineRecordLength = 240;

		// A list of things that aren't records stays on one line up to this long.
		private const int OneLineListLength = 100;

		// JSON laid out to read: one key per line, but a list of numbers (a point, a
		// shape) and a small record in a list (a cut piece, a tile) each on one line - so
		// hundreds of them stay hundreds of lines, rather than thousands of lines of single
		// coordinates, as an indented output of every level would have it. Indents are two
		// spaces.
		public static string Layout(JsonNode value) {
			var json = new StringBuilder();
			WriteLayout(json, value, "", inList: false);
			return json.ToString();
		}

		// All on one line, with no spaces: [1.5,2], {"a":1,"b":[1,2]}.
		public static string Compact(JsonNode value) {
			var json = new StringBuilder();
			AppendCompact(json, value, int.MaxValue);
			return json.ToString();
		}

		private static void WriteLayout(StringBuilder json, JsonNode value, string indent, bool inList) {
			// Only what the choice needs is worked out, and only as far as it matters: a
			// whole floor's tiles are never written out in full just to see they're too long.
			bool oneLine;
			switch (value) {
				case JObject record:
					oneLine = inList && !record.Values.Any(HasObject) && Fits(value, OneLineRecordLength);
					break;
				case JArray list:
					oneLine = IsNumeric(list) || (!HasObject(list) && Fits(value, OneLineListLength));
					break;
				default:
					oneLine = true;
					break;
			}
			if (oneLine) {
				AppendCompact(json, value, int.MaxValue);
				return;
			}
			string inner = indent + "  ";
			if (value is JObject dictionary) {
				json.Append("{\n");
				int written = 0;
				foreach (KeyValuePair<string, JsonNode> entry in dictionary) {
					json.Append(inner).Append(Quote(entry.Key)).Append(": ");
					WriteLayout(json, entry.Value, inner, inList: false);
					json.Append(++written < dictionary.Count ? ",\n" : "\n");
				}
				json.Append(indent).Append('}');
			}
			else {
				var array = (JArray)value;
				json.Append("[\n");
				for (int i = 0; i < array.Count; i++) {
					json.Append(inner);
					WriteLayout(json, array[i], inner, inList: true);
					json.Append(i + 1 < array.Count ? ",\n" : "\n");
				}
				json.Append(indent).Append(']');
			}
		}

		// Whether the node's compact text is at most `limit` characters long.
		private static bool Fits(JsonNode value, int limit) => AppendCompact(new StringBuilder(), value, limit);

		// Appends the compact text; false once it's longer than `limit` (what's appended
		// by then is of no use).
		private static bool AppendCompact(StringBuilder json, JsonNode value, int limit) {
			switch (value) {
				case JValue leaf:
					json.Append(Leaf(leaf));
					break;
				case JArray array:
					if (array.Count == 0) {
						json.Append("[]");
						break;
					}
					json.Append('[');
					for (int i = 0; i < array.Count; i++) {
						if (i > 0)
							json.Append(',');
						if (!AppendCompact(json, array[i], limit))
							return false;
					}
					json.Append(']');
					break;
				case JObject dictionary:
					if (dictionary.Count == 0) {
						json.Append("{}");
						break;
					}
					json.Append('{');
					int written = 0;
					foreach (KeyValuePair<string, JsonNode> entry in dictionary) {
						if (written++ > 0)
							json.Append(',');
						json.Append(Quote(entry.Key)).Append(':');
						if (!AppendCompact(json, entry.Value, limit))
							return false;
					}
					json.Append('}');
					break;
				default:
					throw new ArgumentException("Not a JSON value.", nameof(value));
			}
			return json.Length <= limit;
		}

		// A number, or a list of them to any depth - a point, or a shape.
		private static bool IsNumeric(JsonNode value) => value switch {
			JValue leaf => leaf.Of == JValue.Kind.Whole || leaf.Of == JValue.Kind.Fractional,
			JArray array => array.All(IsNumeric),
			_ => false,
		};

		private static bool HasObject(JsonNode value) => value switch {
			JObject => true,
			JArray array => array.Any(HasObject),
			_ => false,
		};

		private static string Leaf(JValue leaf) => leaf.Of switch {
			JValue.Kind.Bool => leaf.Flag ? "true" : "false",
			JValue.Kind.Whole => leaf.WholeNumber.ToString(CultureInfo.InvariantCulture),
			JValue.Kind.Fractional => Number(leaf.Number),
			JValue.Kind.Text => Quote(leaf.Text),
			_ => "null",
		};

		// A string in quotes, escaped as Godot escapes it: backslash, quote, and the
		// control characters \b \f \n \r \t and \v (the last isn't JSON, but it's what
		// Godot writes). Everything else, accents and symbols too, is written as it is.
		public static string Quote(string text) {
			var quoted = new StringBuilder(text.Length + 2);
			quoted.Append('"');
			foreach (char c in text) {
				switch (c) {
					case '\\': quoted.Append("\\\\"); break;
					case '\b': quoted.Append("\\b"); break;
					case '\f': quoted.Append("\\f"); break;
					case '\n': quoted.Append("\\n"); break;
					case '\r': quoted.Append("\\r"); break;
					case '\t': quoted.Append("\\t"); break;
					case '\v': quoted.Append("\\v"); break;
					case '"': quoted.Append("\\\""); break;
					default: quoted.Append(c); break;
				}
			}
			quoted.Append('"');
			return quoted.ToString();
		}

		// A number as Godot writes one: a point and 14 significant digits - less the
		// digits before the point - with the zeros at the end taken off, but one: 2.5,
		// 3.0, 0.1. Exactly 0 is 0.0; NaN, which JSON has no number for, is null, and
		// infinity is a number too big for anything to read: 1e99999.
		public static string Number(double number) {
			if (double.IsNaN(number))
				return "null";
			if (double.IsPositiveInfinity(number))
				return "1e99999";
			if (double.IsNegativeInfinity(number))
				return "-1e99999";
			if (number == 0.0)
				return "0.0";
			double magnitude = Math.Log10(Math.Abs(number));
			int decimals = Math.Max(1, 14 - (int)Math.Floor(magnitude));
			return Fixed(number, decimals);
		}

		// The number's first 17 significant digits, rounded to the nearest of them;
		// `exponent` is the power of ten of the first digit.
		private static string SeventeenDigits(double magnitude, out int exponent) {
			string scientific = magnitude.ToString("E16", CultureInfo.InvariantCulture); // "d.dddddddddddddddd" + "E+xxx"
			int e = scientific.IndexOf('E');
			exponent = int.Parse(scientific.Substring(e + 1), CultureInfo.InvariantCulture);
			return scientific[0] + scientific.Substring(2, e - 2);
		}

		// What Godot (on Windows, its C library) prints for "%.{decimals}f" (at most 32 of
		// them): the number's 17 significant digits, rounded half up to the decimals asked
		// for, with zeros after the 17th digit - not the exact value's digits, which .NET
		// would print. Then the zeros at the end are taken off, but one after the point.
		// Identical to Godot's for every number below 1e15 in magnitude that was tried, which
		// is every number an export holds (centimetres, to three places at most); from 1e15
		// up, a number with a fraction of exactly a quarter or three quarters can come out
		// one in the last digit apart, since which way Godot's C library rounds those isn't
		// a rule that could be found.
		private static string Fixed(double number, int decimals) {
			if (decimals > 32)
				decimals = 32;
			string digits = SeventeenDigits(Math.Abs(number), out int exponent);
			int beforePoint = exponent + 1; // how many of them lie before the decimal point (or less than 0: zeros after it first)
			int keep = beforePoint + decimals; // how many are kept
			var kept = new char[Math.Max(keep, 0)];
			for (int i = 0; i < kept.Length; i++)
				kept[i] = i < digits.Length ? digits[i] : '0';
			bool carry = keep >= 0 && keep < digits.Length && digits[keep] >= '5';
			for (int i = kept.Length - 1; carry && i >= 0; i--) {
				if (kept[i] == '9')
					kept[i] = '0';
				else {
					kept[i]++;
					carry = false;
				}
			}
			string all = new string(kept);
			if (carry) {
				// 9.99 rounded up to 10.0: one more digit before the point.
				all = "1" + all;
				beforePoint++;
			}
			// The kept digits, with the point put in: `beforePoint` digits, then `decimals`.
			var text = new StringBuilder();
			if (number < 0.0)
				text.Append('-');
			if (beforePoint <= 0)
				text.Append('0');
			else
				text.Append(all, 0, Math.Min(beforePoint, all.Length)).Append('0', Math.Max(0, beforePoint - all.Length));
			text.Append('.');
			string fraction = beforePoint <= 0
				? new string('0', Math.Min(-beforePoint, decimals)) + all
				: all.Substring(Math.Min(beforePoint, all.Length));
			text.Append(fraction.PadRight(decimals, '0'), 0, decimals);
			string result = text.ToString();
			int last = result.Length - 1;
			while (last > 0) {
				if (result[last] == '0')
					last--;
				else if (result[last] == '.')
					return result.Substring(0, last + 1) + "0";
				else
					break;
			}
			return result.Substring(0, last + 1);
		}
	}
}
