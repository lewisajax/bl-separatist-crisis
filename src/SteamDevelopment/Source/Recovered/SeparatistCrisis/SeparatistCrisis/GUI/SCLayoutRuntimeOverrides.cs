#define TRACE
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;

namespace SeparatistCrisis.GUI;

internal static class SCLayoutRuntimeOverrides
{
	[DataContract]
	internal sealed class Entry
	{
		[DataMember]
		public string screen;

		[DataMember]
		public string movie;

		[DataMember]
		public string path;

		[DataMember]
		public string widgetType;

		[DataMember]
		public string widgetId;

		[DataMember]
		public string parentType;

		[DataMember]
		public string parentId;

		[DataMember]
		public bool hasGeometry;

		[DataMember]
		public bool hasVisibility;

		[DataMember]
		public bool visible;

		[DataMember(EmitDefaultValue = false)]
		public bool hasX;

		[DataMember(EmitDefaultValue = false)]
		public bool hasY;

		[DataMember(EmitDefaultValue = false)]
		public bool hasWidth;

		[DataMember(EmitDefaultValue = false)]
		public bool hasHeight;

		[DataMember]
		public float x;

		[DataMember]
		public float y;

		[DataMember]
		public float width;

		[DataMember]
		public float height;
	}

	[DataContract]
	internal sealed class Document
	{
		[DataMember]
		public int schema = 1;

		[DataMember]
		public List<Entry> entries = new List<Entry>();
	}

	[DataContract]
	private sealed class RuntimeReport
	{
		[DataMember]
		public string utc;

		[DataMember]
		public string status;

		[DataMember]
		public string screen;

		[DataMember]
		public string detail;

		[DataMember]
		public int loadedEntries;

		[DataMember]
		public int screenEntries;

		[DataMember]
		public int matchedWidgets;

		[DataMember]
		public int successfulProperties;

		[DataMember]
		public int failedProperties;
	}

	private static int _matchedWidgets;

	private static int _successfulProperties;

	private static int _failedProperties;

	private static string _loadStatus = "Not loaded";

	private static string _lastReportFingerprint;

	private static DateTime _lastReportTime = DateTime.MinValue;

	private static readonly HashSet<string> _matchedPaths = new HashSet<string>(StringComparer.Ordinal);

	private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

	private static Document _data;

	private static bool _loaded;

	private static string _overrideFile;

	private static DateTime _overrideWriteUtc = DateTime.MinValue;

	private static long _overrideLength = -1L;

	private static bool _previouslyPaused;

	private static readonly string _editorLease = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GauntletStudio", "RuntimeBridge", "edits", "core-edit-authority.lease");

	private static float _elapsed;

	private static string _lastWarning;

	internal static void Tick(float dt)
	{
		try
		{
			if (!_loaded)
			{
				_loaded = true;
				Load();
			}
			_elapsed += dt;
			if (_elapsed < 0.2f)
			{
				return;
			}
			_elapsed = 0f;
			ReloadIfChanged();
			if (EditorHasAuthority())
			{
				_previouslyPaused = true;
				_matchedWidgets = (_successfulProperties = (_failedProperties = 0));
				Report("(editing)", new List<Entry>(), "Enforcement suspended: Gauntlet Studio has active edit authority");
				return;
			}
			if (_previouslyPaused)
			{
				_previouslyPaused = false;
				_lastReportFingerprint = null;
			}
			Type obj = FindType("TaleWorlds.ScreenSystem.ScreenManager");
			object obj2 = Member(obj, "TopScreen");
			string screenName = ((obj2 == null) ? "(no screen)" : obj2.GetType().Name);
			List<Entry> list = ((_data == null || _data.entries == null) ? new List<Entry>() : _data.entries.Where((Entry e) => e.screen == screenName).ToList());
			_matchedWidgets = (_successfulProperties = (_failedProperties = 0));
			_matchedPaths.Clear();
			if (obj2 == null || list.Count == 0)
			{
				Report(screenName, list, (obj2 == null) ? "No TopScreen" : "No overrides for screen");
				return;
			}
			Dictionary<string, List<Entry>> map = (from e in list
				group e by e.path).ToDictionary((IGrouping<string, Entry> g) => g.Key, (IGrouping<string, Entry> g) => g.ToList(), StringComparer.Ordinal);
			int num = 0;
			foreach (object item in Sequence(Member(obj2, "Layers", "_layers"), 64))
			{
				int num2 = 0;
				object obj3 = Member(item, "_movieIdentifiers", "MovieIdentifiers", "MoviesAndDataSources", "_moviesAndDatasources");
				foreach (object item2 in Sequence(obj3, 64))
				{
					object obj4 = Member(item2, "Movie", "Item1") ?? item2;
					string name = Convert.ToString(Member(item2, "MovieName", "Name") ?? Member(obj4, "Name", "MovieName")) ?? "unknown";
					object obj5 = Member(obj4, "RootWidget", "Root");
					if (obj5 != null && list.Any((Entry e) => e.movie == name))
					{
						Walk(obj5, null, screenName + "/layer[" + num + "]/movie[" + num2 + "]:" + name, 0, map);
					}
					num2++;
				}
				num++;
			}
			string[] array = (from e in list.Where((Entry e) => !_matchedPaths.Contains(e.path)).Take(4)
				select e.path).ToArray();
			Report(screenName, list, (array.Length == 0) ? "All paths matched" : ("Unmatched example paths: " + string.Join(" | ", array)));
		}
		catch (Exception ex)
		{
			Warn("Runtime overrides: " + ex.GetType().Name + ": " + ex.Message);
			_loadStatus = "Runtime error: " + ex.Message;
			Report("(exception)", new List<Entry>(), _loadStatus);
		}
	}

	private static void Walk(object widget, object parent, string path, int depth, Dictionary<string, List<Entry>> map)
	{
		if (depth > 32)
		{
			return;
		}
		if (map.TryGetValue(path, out List<Entry> value))
		{
			foreach (Entry item in value)
			{
				if (widget.GetType().FullName != item.widgetType || item.widgetId != (Convert.ToString(Member(widget, "Id", "Name")) ?? "") || (!string.IsNullOrEmpty(item.parentType) && (parent == null || parent.GetType().FullName != item.parentType)) || (!string.IsNullOrEmpty(item.parentId) && (parent == null || Convert.ToString(Member(parent, "Id", "Name")) != item.parentId)))
				{
					continue;
				}
				_matchedWidgets++;
				_matchedPaths.Add(item.path);
				if (item.hasGeometry)
				{
					bool flag = !item.hasX && !item.hasY && !item.hasWidth && !item.hasHeight;
					if (item.hasX | flag)
					{
						SetFloatIfChanged(widget, "PositionXOffset", item.x);
					}
					if (item.hasY | flag)
					{
						SetFloatIfChanged(widget, "PositionYOffset", item.y);
					}
					if (item.hasWidth | flag)
					{
						SetFloatIfChanged(widget, "SuggestedWidth", item.width);
					}
					if (item.hasHeight | flag)
					{
						SetFloatIfChanged(widget, "SuggestedHeight", item.height);
					}
				}
				if (item.hasVisibility)
				{
					SetBoolIfChanged(widget, "IsVisible", item.visible);
				}
			}
		}
		int num = 0;
		foreach (object item2 in Sequence(Member(widget, "Children", "_children"), 2000))
		{
			Walk(item2, widget, path + "/child[" + num + "]", depth + 1, map);
			num++;
		}
	}

	private static void SetFloatIfChanged(object target, string name, float value)
	{
		PropertyInfo property = target.GetType().GetProperty(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		if (property == null || !property.CanWrite)
		{
			_failedProperties++;
			return;
		}
		try
		{
			float num = Convert.ToSingle(property.GetValue(target, null));
			if (Math.Abs(num - value) >= 0.0001f)
			{
				property.SetValue(target, Convert.ChangeType(value, property.PropertyType, CultureInfo.InvariantCulture), null);
			}
			float num2 = Convert.ToSingle(property.GetValue(target, null));
			if (Math.Abs(num2 - value) < 0.0001f)
			{
				_successfulProperties++;
			}
			else
			{
				_failedProperties++;
			}
		}
		catch
		{
			_failedProperties++;
		}
	}

	private static void SetBoolIfChanged(object target, string name, bool value)
	{
		PropertyInfo property = target.GetType().GetProperty(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		if (property == null || !property.CanWrite || property.PropertyType != typeof(bool))
		{
			_failedProperties++;
			return;
		}
		try
		{
			if ((bool)property.GetValue(target, null) != value)
			{
				property.SetValue(target, value, null);
			}
			if ((bool)property.GetValue(target, null) == value)
			{
				_successfulProperties++;
			}
			else
			{
				_failedProperties++;
			}
		}
		catch
		{
			_failedProperties++;
		}
	}

	private static void Load()
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
		int num = 0;
		while (num < 10 && directoryInfo != null)
		{
			string text = Path.Combine(directoryInfo.FullName, "Modules");
			if (Directory.Exists(text))
			{
				_overrideFile = Path.Combine(text, "SeparatistCrisis.Core", "GUI", "GauntletStudio", "LayoutOverrides.json");
				ReloadIfChanged();
				return;
			}
			num++;
			directoryInfo = directoryInfo.Parent;
		}
		_loadStatus = "Bannerlord Modules directory not found";
	}

	private static void ReloadIfChanged()
	{
		if (string.IsNullOrEmpty(_overrideFile))
		{
			return;
		}
		if (!File.Exists(_overrideFile))
		{
			if (_data != null || _overrideLength != -1)
			{
				_data = null;
				_overrideLength = -1L;
				_overrideWriteUtc = DateTime.MinValue;
				_lastReportFingerprint = null;
			}
			_loadStatus = "Override file not found: " + _overrideFile;
			return;
		}
		FileInfo fileInfo = new FileInfo(_overrideFile);
		DateTime lastWriteTimeUtc = fileInfo.LastWriteTimeUtc;
		long length = fileInfo.Length;
		if (lastWriteTimeUtc == _overrideWriteUtc && length == _overrideLength)
		{
			return;
		}
		try
		{
			Document document;
			using (FileStream stream = new FileStream(_overrideFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
			{
				document = (Document)new DataContractJsonSerializer(typeof(Document)).ReadObject(stream);
			}
			if (document == null || document.schema != 1 || document.entries == null || document.entries.Count > 4000)
			{
				throw new InvalidDataException("Unsupported or invalid override document");
			}
			_data = document;
			_overrideWriteUtc = lastWriteTimeUtc;
			_overrideLength = length;
			_loadStatus = "Loaded " + document.entries.Count + " overrides from " + _overrideFile;
			_lastReportFingerprint = null;
		}
		catch (Exception ex)
		{
			_loadStatus = "Override reload failed (retaining last valid document): " + ex.Message;
			Warn(_loadStatus);
		}
	}

	private static bool EditorHasAuthority()
	{
		try
		{
			if (!File.Exists(_editorLease))
			{
				return false;
			}
			string[] array = File.ReadAllText(_editorLease).Split('|');
			if (array.Length != 3 || array[2] != "SeparatistCrisis.Core")
			{
				return false;
			}
			if (!int.TryParse(array[0], out var result) || result != Process.GetCurrentProcess().Id || !long.TryParse(array[1], out var result2))
			{
				return false;
			}
			double totalSeconds = (DateTime.UtcNow - new DateTime(result2, DateTimeKind.Utc)).TotalSeconds;
			return totalSeconds >= -1.0 && totalSeconds < 3.0;
		}
		catch
		{
			return false;
		}
	}

	private static void Report(string screen, List<Entry> active, string detail)
	{
		try
		{
			RuntimeReport runtimeReport = new RuntimeReport
			{
				utc = DateTime.UtcNow.ToString("o"),
				status = _loadStatus,
				screen = screen,
				detail = detail,
				loadedEntries = ((_data != null && _data.entries != null) ? _data.entries.Count : 0),
				screenEntries = active.Count,
				matchedWidgets = _matchedWidgets,
				successfulProperties = _successfulProperties,
				failedProperties = _failedProperties
			};
			string text = runtimeReport.status + "|" + screen + "|" + detail + "|" + active.Count + "|" + runtimeReport.matchedWidgets + "|" + runtimeReport.successfulProperties + "|" + runtimeReport.failedProperties;
			if (!(text == _lastReportFingerprint) && !((DateTime.UtcNow - _lastReportTime).TotalSeconds < 2.0))
			{
				string text2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SeparatistCrisis", "Diagnostics");
				Directory.CreateDirectory(text2);
				string text3 = Path.Combine(text2, "layout-runtime-report.json");
				string text4 = text3 + ".tmp";
				using (FileStream stream = File.Create(text4))
				{
					new DataContractJsonSerializer(typeof(RuntimeReport)).WriteObject(stream, runtimeReport);
				}
				if (File.Exists(text3))
				{
					File.Delete(text3);
				}
				File.Move(text4, text3);
				_lastReportFingerprint = text;
				_lastReportTime = DateTime.UtcNow;
			}
		}
		catch
		{
		}
	}

	private static Type FindType(string name)
	{
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		foreach (Assembly assembly in assemblies)
		{
			try
			{
				Type type = assembly.GetType(name, throwOnError: false);
				if (type != null)
				{
					return type;
				}
			}
			catch
			{
			}
		}
		return null;
	}

	private static object Member(object obj, params string[] names)
	{
		if (obj == null)
		{
			return null;
		}
		Type type = (obj as Type) ?? obj.GetType();
		object obj2 = ((obj is Type) ? null : obj);
		foreach (string name in names)
		{
			try
			{
				PropertyInfo property = type.GetProperty(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				if (property != null && property.GetIndexParameters().Length == 0)
				{
					return property.GetValue(obj2, null);
				}
			}
			catch
			{
			}
			try
			{
				FieldInfo field = type.GetField(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				if (field != null)
				{
					return field.GetValue(obj2);
				}
			}
			catch
			{
			}
		}
		return null;
	}

	private static IEnumerable<object> Sequence(object obj, int limit)
	{
		if (!(obj is IEnumerable enumerable) || obj is string)
		{
			yield break;
		}
		int i = 0;
		foreach (object item in enumerable)
		{
			if (i++ < limit)
			{
				if (item != null)
				{
					yield return item;
				}
				continue;
			}
			yield break;
		}
	}

	private static void Warn(string message)
	{
		if (_lastWarning == message)
		{
			return;
		}
		_lastWarning = message;
		try
		{
			Trace.WriteLine("[SC Layout] " + message);
		}
		catch
		{
		}
	}
}
