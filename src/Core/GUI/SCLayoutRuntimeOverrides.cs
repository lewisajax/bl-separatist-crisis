using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;

namespace SeparatistCrisis.GUI
{
    // RELEASE-RUNTIME component. Contains no references to GauntletStudio.
    // Called on the Bannerlord main/game thread from Core's OnApplicationTick.
    internal static class SCLayoutRuntimeOverrides
    {
        [DataContract] internal sealed class Entry
        {
            [DataMember] public string screen, movie, path, widgetType, widgetId, parentType, parentId;
            [DataMember] public bool hasGeometry, hasVisibility, visible;
            // Per-property persistence. Old schema-1 entries without these flags
            // continue to apply all four geometry values for compatibility.
            [DataMember(EmitDefaultValue=false)] public bool hasX, hasY, hasWidth, hasHeight;
            [DataMember] public float x, y, width, height;
        }
        [DataContract] internal sealed class Document
        {
            [DataMember] public int schema = 1;
            [DataMember] public List<Entry> entries = new List<Entry>();
        }
        [DataContract] private sealed class RuntimeReport
        {
            [DataMember] public string utc, status, screen, detail;
            [DataMember] public int loadedEntries, screenEntries, matchedWidgets, successfulProperties, failedProperties;
        }
        private static int _matchedWidgets, _successfulProperties, _failedProperties;
        private static string _loadStatus = "Not loaded";
        private static string _lastReportFingerprint;
        private static DateTime _lastReportTime = DateTime.MinValue;
        private static readonly HashSet<string> _matchedPaths = new HashSet<string>(StringComparer.Ordinal);
        private const BindingFlags Flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
        private static Document _data;
        private static bool _loaded;
        private static string _overrideFile;
        private static DateTime _overrideWriteUtc = DateTime.MinValue;
        private static long _overrideLength = -1;
        private static bool _previouslyPaused;
        private static readonly string _editorLease = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "GauntletStudio", "RuntimeBridge", "edits", "core-edit-authority.lease");
        private static float _elapsed;
        private static string _lastWarning;
        // No polling of the filesystem during gameplay; restart after changing exports.
        internal static void Tick(float dt)
        {
            try
            {
                if (!_loaded) { _loaded=true; Load(); }
                _elapsed += dt;
                if (_elapsed < .20f) return;
                _elapsed = 0f;
                ReloadIfChanged();
                if (EditorHasAuthority())
                {
                    _previouslyPaused = true;
                    _matchedWidgets = _successfulProperties = _failedProperties = 0;
                    Report("(editing)", new List<Entry>(), "Enforcement suspended: Gauntlet Studio has active edit authority");
                    return;
                }
                if (_previouslyPaused) { _previouslyPaused=false; _lastReportFingerprint=null; }
                var manager=FindType("TaleWorlds.ScreenSystem.ScreenManager");
                var screen=Member(manager,"TopScreen");
                string screenName=screen == null ? "(no screen)" : screen.GetType().Name;
                var active=_data == null || _data.entries == null ? new List<Entry>() :
                    _data.entries.Where(e => e.screen == screenName).ToList();
                _matchedWidgets = _successfulProperties = _failedProperties = 0;
                _matchedPaths.Clear();
                if (screen == null || active.Count == 0)
                {
                    Report(screenName, active, screen == null ? "No TopScreen" : "No overrides for screen");
                    return;
                }
                var byPath=active.GroupBy(e=>e.path).ToDictionary(g=>g.Key,g=>g.ToList(),StringComparer.Ordinal);
                int layerIndex=0;
                foreach (var layer in Sequence(Member(screen,"Layers","_layers"), 64))
                {
                    int movieIndex=0;
                    var ids=Member(layer,"_movieIdentifiers","MovieIdentifiers","MoviesAndDataSources","_moviesAndDatasources");
                    foreach (var id in Sequence(ids, 64))
                    {
                        object movie=Member(id,"Movie","Item1") ?? id;
                        string name=Convert.ToString(Member(id,"MovieName","Name") ?? Member(movie,"Name","MovieName")) ?? "unknown";
                        object root=Member(movie,"RootWidget","Root");
                        if (root != null && active.Any(e=>e.movie == name))
                            Walk(root,null,screenName+"/layer["+layerIndex+"]/movie["+movieIndex+"]:"+name,0,byPath);
                        movieIndex++;
                    }
                    layerIndex++;
                }
                var missed=active.Where(e=>!_matchedPaths.Contains(e.path)).Take(4).Select(e=>e.path).ToArray();
                Report(screenName, active, missed.Length == 0 ? "All paths matched" :
                    "Unmatched example paths: " + string.Join(" | ",missed));
            }
            catch(Exception ex) { Warn("Runtime overrides: " + ex.GetType().Name + ": " + ex.Message);
                _loadStatus="Runtime error: "+ex.Message;
                Report("(exception)",new List<Entry>(),_loadStatus); }
        }
        private static void Walk(object widget,object parent,string path,int depth,Dictionary<string,List<Entry>> map)
        {
            if (depth > 32) return;
            List<Entry> entries;
            if (map.TryGetValue(path,out entries))
                foreach(var e in entries)
                {
                    if (widget.GetType().FullName != e.widgetType) continue;
                    if (e.widgetId != (Convert.ToString(Member(widget,"Id","Name")) ?? "")) continue;
                    if (!string.IsNullOrEmpty(e.parentType) && (parent==null || parent.GetType().FullName != e.parentType)) continue;
                    if (!string.IsNullOrEmpty(e.parentId) && (parent==null || Convert.ToString(Member(parent,"Id","Name")) != e.parentId)) continue;
                    _matchedWidgets++;
                    _matchedPaths.Add(e.path);
                    if (e.hasGeometry)
                    {
                        bool legacy = !(e.hasX || e.hasY || e.hasWidth || e.hasHeight);
                        if (e.hasX || legacy) SetFloatIfChanged(widget,"PositionXOffset",e.x);
                        if (e.hasY || legacy) SetFloatIfChanged(widget,"PositionYOffset",e.y);
                        if (e.hasWidth || legacy) SetFloatIfChanged(widget,"SuggestedWidth",e.width);
                        if (e.hasHeight || legacy) SetFloatIfChanged(widget,"SuggestedHeight",e.height);
                    }
                    if (e.hasVisibility) SetBoolIfChanged(widget,"IsVisible",e.visible);
                }
            int i=0;
            foreach(var child in Sequence(Member(widget,"Children","_children"),2000))
            {
                Walk(child,widget,path+"/child["+i+"]",depth+1,map);
                i++;
            }
        }
        private static void SetFloatIfChanged(object target,string name,float value)
        {
            var p=target.GetType().GetProperty(name,Flags);
            if (p==null || !p.CanWrite) { _failedProperties++; return; }
            try
            {
                float current=Convert.ToSingle(p.GetValue(target,null));
                if (Math.Abs(current-value) >= .0001f)
                    p.SetValue(target,Convert.ChangeType(value,p.PropertyType,System.Globalization.CultureInfo.InvariantCulture),null);
                float actual=Convert.ToSingle(p.GetValue(target,null));
                if (Math.Abs(actual-value) < .0001f) _successfulProperties++;
                else _failedProperties++;
            }
            catch { _failedProperties++; }
        }
        private static void SetBoolIfChanged(object target,string name,bool value)
        {
            var p=target.GetType().GetProperty(name,Flags);
            if (p==null || !p.CanWrite || p.PropertyType != typeof(bool)) { _failedProperties++; return; }
            try {
                if ((bool)p.GetValue(target,null)!=value) p.SetValue(target,value,null);
                if ((bool)p.GetValue(target,null)==value) _successfulProperties++;
                else _failedProperties++;
            } catch { _failedProperties++; }
        }
        private static void Load()
        {
            var baseDir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            for (int i=0; i<10 && baseDir != null; i++, baseDir=baseDir.Parent)
            {
                string modules = Path.Combine(baseDir.FullName, "Modules");
                if (!Directory.Exists(modules)) continue;
                _overrideFile = Path.Combine(modules, "SeparatistCrisis.Core", "GUI", "GauntletStudio", "LayoutOverrides.json");
                ReloadIfChanged();
                return;
            }
            _loadStatus = "Bannerlord Modules directory not found";
        }
        // The editor writes JSON atomically. Reload after a successful Ctrl+S without
        // requiring a game restart; keep the last valid document on malformed input.
        private static void ReloadIfChanged()
        {
            if (string.IsNullOrEmpty(_overrideFile)) return;
            if (!File.Exists(_overrideFile))
            {
                if (_data != null || _overrideLength != -1)
                { _data=null; _overrideLength=-1; _overrideWriteUtc=DateTime.MinValue; _lastReportFingerprint=null; }
                _loadStatus="Override file not found: " + _overrideFile;
                return;
            }
            var info=new FileInfo(_overrideFile);
            DateTime write=info.LastWriteTimeUtc;
            long length=info.Length;
            if (write == _overrideWriteUtc && length == _overrideLength) return;
            try
            {
                Document fresh;
                using(var stream=new FileStream(_overrideFile,FileMode.Open,FileAccess.Read,FileShare.ReadWrite))
                    fresh=(Document)new DataContractJsonSerializer(typeof(Document)).ReadObject(stream);
                if (fresh==null || fresh.schema!=1 || fresh.entries==null || fresh.entries.Count>4000)
                    throw new InvalidDataException("Unsupported or invalid override document");
                _data=fresh;
                _overrideWriteUtc=write;
                _overrideLength=length;
                _loadStatus="Loaded " + fresh.entries.Count + " overrides from " + _overrideFile;
                _lastReportFingerprint=null;
            }
            catch(Exception ex)
            {
                _loadStatus="Override reload failed (retaining last valid document): " + ex.Message;
                Warn(_loadStatus);
            }
        }
        // Optional opt-in from development tooling only. A stale lease or different
        // game process cannot suppress enforcement in a released Core-only session.
        private static bool EditorHasAuthority()
        {
            try
            {
                if (!File.Exists(_editorLease)) return false;
                var parts=File.ReadAllText(_editorLease).Split('|');
                if (parts.Length!=3 || parts[2]!="SeparatistCrisis.Core") return false;
                int pid; long ticks;
                if (!int.TryParse(parts[0],out pid) || pid!=System.Diagnostics.Process.GetCurrentProcess().Id ||
                    !long.TryParse(parts[1],out ticks)) return false;
                double age=(DateTime.UtcNow-new DateTime(ticks,DateTimeKind.Utc)).TotalSeconds;
                return age >= -1 && age < 3.0;
            }
            catch { return false; }
        }
        // Diagnostics are user-local, never a release dependency and never in
        // another module. Coalesce stable status, at most once every two seconds.
        private static void Report(string screen,List<Entry> active,string detail)
        {
            try
            {
                var report=new RuntimeReport {
                    utc=DateTime.UtcNow.ToString("o"), status=_loadStatus,
                    screen=screen, detail=detail,
                    loadedEntries=_data == null || _data.entries == null ? 0 : _data.entries.Count,
                    screenEntries=active.Count, matchedWidgets=_matchedWidgets,
                    successfulProperties=_successfulProperties, failedProperties=_failedProperties
                };
                string fingerprint=report.status+"|"+screen+"|"+detail+"|"+active.Count+"|"+
                    report.matchedWidgets+"|"+report.successfulProperties+"|"+report.failedProperties;
                if (fingerprint==_lastReportFingerprint ||
                    (DateTime.UtcNow-_lastReportTime).TotalSeconds < 2) return;
                string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "SeparatistCrisis","Diagnostics");
                Directory.CreateDirectory(dir);
                string path=Path.Combine(dir,"layout-runtime-report.json");
                string temp=path+".tmp";
                using(var output=File.Create(temp))
                    new DataContractJsonSerializer(typeof(RuntimeReport)).WriteObject(output,report);
                if(File.Exists(path)) File.Delete(path);
                File.Move(temp,path);
                _lastReportFingerprint=fingerprint;
                _lastReportTime=DateTime.UtcNow;
            }
            catch { /* telemetry must never interrupt gameplay */ }
        }
        private static Type FindType(string name)
        {
            foreach(var a in AppDomain.CurrentDomain.GetAssemblies())
                try { var type=a.GetType(name,false); if (type!=null) return type; } catch { }
            return null;
        }
        private static object Member(object obj,params string[] names)
        {
            if (obj==null) return null;
            var type=obj as Type ?? obj.GetType();
            var instance=obj is Type ? null : obj;
            foreach(string name in names)
            {
                try { var p=type.GetProperty(name,Flags); if (p!=null && p.GetIndexParameters().Length==0) return p.GetValue(instance,null); } catch { }
                try { var f=type.GetField(name,Flags); if (f!=null) return f.GetValue(instance); } catch { }
            }
            return null;
        }
        private static IEnumerable<object> Sequence(object obj,int limit)
        {
            var enumerable=obj as IEnumerable;
            if (enumerable==null || obj is string) yield break;
            int i=0;
            foreach(object item in enumerable) { if (i++ >= limit) yield break; if (item!=null) yield return item; }
        }
        private static void Warn(string message)
        {
            if (_lastWarning == message) return;
            _lastWarning=message;
            try { System.Diagnostics.Trace.WriteLine("[SC Layout] " + message); } catch { }
        }
    }
}
