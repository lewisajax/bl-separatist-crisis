// SWTC.Sound - shared plumbing for every feature in this DLL: module folder, settings files, per-feature logs and the
// "fail soft" switch. One DLL, one SubModule class (BlasterSound.cs), one build (build.bat).
//
// Fail-soft rule used by the features added in the 2026-12-01 integration (bridge, droideka, faction voices):
//   * a feature only starts when its settings file exists in ModuleData and does not say "enabled = 0";
//   * every entry point the game calls is wrapped; the first exception is written to that feature's own log and the
//     feature switches itself off until the game is restarted. The battle (and every other feature) keeps running.
// The four blaster features that were already live (sounds, hold, effects, explosives) keep their own, already tested
// error handling; only their registration in the SubModule is now wrapped one by one.
// perf_v1 (AGENT-WRITTEN PROPOSAL, 2026-12-02): every log line of the DLL now goes through SwtcLog below: the line is
// appended to an in-memory buffer and a background timer writes the buffers to disk every 0.5 s, so no log write
// (file open/append/close, virus-scanner check on close) happens on the game thread any more. Lines are flushed at once
// on Feature.Fail, at mission end (SwtcPerf) and when the process exits.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace SWTC.Sound
{
    internal static class Swtc
    {
        private static string _module;

        // <game>\Modules\SeparatistCrisis.Core (the DLL sits in <module>\bin\Win64_Shipping_Client).
        public static string ModuleDir
        {
            get
            {
                if (_module == null)
                {
                    try
                    {
                        string dll = System.Reflection.Assembly.GetExecutingAssembly().Location;
                        _module = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(dll), "..", ".."));
                    }
                    catch (Exception)
                    {
                        // assembly loaded without a file location: fall back to <game>\Modules\SeparatistCrisis.Core from the game's bin folder
                        _module = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Modules", "SeparatistCrisis.Core"));
                    }
                }
                return _module;
            }
        }

        // True when the DLL was loaded by the Modding Kit (bin\Win64_Shipping_wEditor) instead of the game.
        public static bool InEditor()
        {
            try
            {
                string dir = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                return dir.EndsWith("wEditor", StringComparison.OrdinalIgnoreCase);
            }
            catch (Exception) { return false; }
        }

        public static string DataPath(string file)
        {
            return Path.Combine(Path.Combine(ModuleDir, "ModuleData"), file);
        }

        // Reads ModuleData/<file> in the "key = value" style of sw_blaster_fx.txt ('#' starts a comment, also after a
        // value). Returns null when the file does not exist. Later lines win for a repeated key; Order keeps first order.
        public static Settings ReadSettings(string file)
        {
            string path = DataPath(file);
            if (!File.Exists(path)) return null;
            Settings s = new Settings();
            s.Path = path;
            foreach (string raw in File.ReadAllLines(path))
            {
                int hash = raw.IndexOf('#');
                string line = (hash >= 0 ? raw.Substring(0, hash) : raw).Trim();
                if (line.Length == 0) continue;
                int eq = line.IndexOf('=');
                if (eq <= 0) { s.Bad.Add(line); continue; }
                string key = line.Substring(0, eq).Trim();
                string val = line.Substring(eq + 1).Trim();
                if (!s.Values.ContainsKey(key)) s.Order.Add(key);
                s.Values[key] = val;
            }
            return s;
        }

        // True when another DLL in the game process already has this assembly name (e.g. an old SWTC.Bridge.dll that is
        // still listed in SubModule.xml). Used so a feature never runs twice.
        public static bool OtherAssemblyLoaded(string name)
        {
            try
            {
                foreach (System.Reflection.Assembly a in AppDomain.CurrentDomain.GetAssemblies())
                    if (string.Equals(a.GetName().Name, name, StringComparison.OrdinalIgnoreCase)) return true;
            }
            catch (Exception) { }
            return false;
        }
    }

    // perf_v1: buffered log writer. Append() only copies the text into a per-file buffer (lock, no I/O); a
    // System.Threading.Timer on a thread-pool thread writes all buffers every FlushMs. FlushNow() writes at once on the
    // calling thread (used for errors and at mission end). Directories are created on the timer thread.
    internal static class SwtcLog
    {
        private const int FlushMs = 500;
        private const int MaxBuffered = 1 << 20;   // 1 MB per file at most between two flushes; beyond that lines are dropped
        private static readonly object Lock = new object();
        private static readonly Dictionary<string, System.Text.StringBuilder> Buffers = new Dictionary<string, System.Text.StringBuilder>(StringComparer.OrdinalIgnoreCase);
        private static readonly object WriteLock = new object();
        private static System.Threading.Timer _timer;
        private static bool _exitHooked;
        private static int _dropped;

        public static void Append(string path, string text)
        {
            if (string.IsNullOrEmpty(path) || text == null) return;
            lock (Lock)
            {
                System.Text.StringBuilder sb;
                if (!Buffers.TryGetValue(path, out sb)) { sb = new System.Text.StringBuilder(256); Buffers[path] = sb; }
                if (sb.Length + text.Length > MaxBuffered) { _dropped++; return; }
                sb.Append(text);
                if (_timer == null)
                {
                    try { _timer = new System.Threading.Timer(Tick, null, FlushMs, FlushMs); }
                    catch (Exception) { _timer = null; }
                }
                if (!_exitHooked)
                {
                    _exitHooked = true;
                    try { AppDomain.CurrentDomain.ProcessExit += delegate { FlushNow(); }; } catch (Exception) { }
                    try { AppDomain.CurrentDomain.DomainUnload += delegate { FlushNow(); }; } catch (Exception) { }
                }
            }
            if (_timer == null) FlushNow();   // no timer available: fall back to the old synchronous write
        }

        private static void Tick(object state)
        {
            try { FlushNow(); } catch (Exception) { }
        }

        public static void FlushNow()
        {
            List<KeyValuePair<string, string>> work = null;
            int dropped = 0;
            lock (Lock)
            {
                foreach (KeyValuePair<string, System.Text.StringBuilder> kv in Buffers)
                {
                    if (kv.Value.Length == 0) continue;
                    if (work == null) work = new List<KeyValuePair<string, string>>();
                    work.Add(new KeyValuePair<string, string>(kv.Key, kv.Value.ToString()));
                    kv.Value.Length = 0;
                }
                dropped = _dropped;
                _dropped = 0;
            }
            if (work == null) return;
            lock (WriteLock)   // timer thread and game thread never write the same file at the same time
            {
                for (int i = 0; i < work.Count; i++)
                {
                    try
                    {
                        string dir = Path.GetDirectoryName(work[i].Key);
                        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
                        string text = work[i].Value;
                        if (dropped > 0 && i == 0) text += "(" + dropped + " log line(s) dropped: more than 1 MB buffered between two writes)\r\n";
                        File.AppendAllText(work[i].Key, text);
                    }
                    catch (Exception) { }
                }
            }
        }
    }

    internal sealed class Settings
    {
        public string Path;
        public readonly Dictionary<string, string> Values = new Dictionary<string, string>();
        public readonly List<string> Order = new List<string>();
        public readonly List<string> Bad = new List<string>();

        public string Str(string key, string def)
        {
            string v;
            return Values.TryGetValue(key, out v) && v.Length > 0 ? v : def;
        }

        public float F(string key, float def)
        {
            string v;
            float f;
            if (Values.TryGetValue(key, out v) && float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out f)) return f;
            return def;
        }

        public bool B(string key, bool def)
        {
            string v;
            if (!Values.TryGetValue(key, out v)) return def;
            v = v.Trim().ToLowerInvariant();
            if (v == "1" || v == "true" || v == "on" || v == "yes") return true;
            if (v == "0" || v == "false" || v == "off" || v == "no") return false;
            return def;
        }
    }

    // One per feature. Holds the on/off state for this game session and writes the feature's own log file
    // (in the module folder unless a full path is given).
    internal sealed class Feature
    {
        public readonly string Name;
        public readonly string LogPath;
        public bool Off;
        public string OffReason;
        private int _lines;
        private const int MaxLines = 3000;

        public Feature(string name, string logPath)
        {
            Name = name;
            LogPath = logPath;
        }

        public void Log(string text)
        {
            if (!text.StartsWith("ERROR", StringComparison.OrdinalIgnoreCase) && text.IndexOf(" OFF:", StringComparison.OrdinalIgnoreCase)<0 && text.IndexOf("FAIL",StringComparison.OrdinalIgnoreCase)<0 && text.IndexOf("RESCUE",StringComparison.OrdinalIgnoreCase)<0) return; if (_lines >= MaxLines) return;
            _lines++;
            try
            {
                string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) + " " + text;
                if (_lines == MaxLines) line += "  (log line limit reached; nothing more is written this session)";
                SwtcLog.Append(LogPath, line + "\r\n");   // perf_v1: buffered, written by a background timer (was File.AppendAllText on the game thread)
            }
            catch (Exception) { }
        }

        // Switch the feature off for the rest of this game session, with the reason in its log.
        public void SwitchOff(string reason)
        {
            if (Off) return;
            Off = true;
            OffReason = reason;
            Log(Name + " OFF: " + reason);
        }

        // Called from every catch block of the feature's entry points.
        public void Fail(string where, Exception e)
        {
            if (Off) return;
            Log("ERROR in " + where + ": " + e);
            SwitchOff("exception in " + where + " (see the ERROR line above). The feature stays off until the game is restarted; the battle continues.");
            SwtcLog.FlushNow();   // perf_v1: an error is written at once (rare), so it survives a crash that follows
        }
    }
}

