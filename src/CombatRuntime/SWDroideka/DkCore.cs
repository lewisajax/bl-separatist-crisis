// SWDroideka - shared plumbing: module folder, the "key = value" settings file, a buffered log writer and the fail-soft feature switch.
// C# 5, .NET Framework 4.7.2, Bannerlord v1.5.7.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace SWDroideka
{
    internal static class DkPaths
    {
        private static string _module;

        // <game>\Modules\<this module> (the DLL sits in <module>\bin\Win64_Shipping_Client).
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
                        _module = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Modules", DroidekaFeature.ModuleId));
                    }
                }
                return _module;
            }
        }

        public static string DataPath(string file) { return Path.Combine(Path.Combine(ModuleDir, "ModuleData"), file); }

        // ModuleData/<file> in "key = value" style ('#' starts a comment, also after a value). Null when the file does not exist.
        public static DkSettings ReadSettings(string file)
        {
            string path = DataPath(file);
            if (!File.Exists(path)) return null;
            DkSettings s = new DkSettings();
            s.Path = path;
            foreach (string raw in File.ReadAllLines(path))
            {
                int hash = raw.IndexOf('#');
                string line = (hash >= 0 ? raw.Substring(0, hash) : raw).Trim();
                if (line.Length == 0) continue;
                int eq = line.IndexOf('=');
                if (eq <= 0) { s.Bad.Add(line); continue; }
                s.Values[line.Substring(0, eq).Trim()] = line.Substring(eq + 1).Trim();
            }
            return s;
        }
    }

    internal sealed class DkSettings
    {
        public string Path;
        public readonly Dictionary<string, string> Values = new Dictionary<string, string>();
        public readonly List<string> Bad = new List<string>();

        public string Str(string key, string def) { string v; return Values.TryGetValue(key, out v) && v.Length > 0 ? v : def; }

        public float F(string key, float def)
        {
            string v; float f;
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

    // Buffered log: Append() only copies text into memory; a thread-pool timer writes it every 0.5 s, so no file I/O happens on the
    // game thread. FlushNow() writes at once (errors, mission end, process exit).
    internal static class DkLog
    {
        private const int FlushMs = 500;
        private const int MaxBuffered = 1 << 20;
        private static readonly object Lock = new object();
        private static readonly object WriteLock = new object();
        private static readonly Dictionary<string, System.Text.StringBuilder> Buffers = new Dictionary<string, System.Text.StringBuilder>(StringComparer.OrdinalIgnoreCase);
        private static System.Threading.Timer _timer;
        private static bool _exitHooked;

        public static void Append(string path, string text)
        {
            if (string.IsNullOrEmpty(path) || text == null) return;
            lock (Lock)
            {
                System.Text.StringBuilder sb;
                if (!Buffers.TryGetValue(path, out sb)) { sb = new System.Text.StringBuilder(256); Buffers[path] = sb; }
                if (sb.Length + text.Length > MaxBuffered) return;
                sb.Append(text);
                if (_timer == null) { try { _timer = new System.Threading.Timer(Tick, null, FlushMs, FlushMs); } catch (Exception) { _timer = null; } }
                if (!_exitHooked)
                {
                    _exitHooked = true;
                    try { AppDomain.CurrentDomain.ProcessExit += delegate { FlushNow(); }; } catch (Exception) { }
                }
            }
            if (_timer == null) FlushNow();
        }

        private static void Tick(object state) { try { FlushNow(); } catch (Exception) { } }

        public static void FlushNow()
        {
            List<KeyValuePair<string, string>> work = null;
            lock (Lock)
            {
                foreach (KeyValuePair<string, System.Text.StringBuilder> kv in Buffers)
                {
                    if (kv.Value.Length == 0) continue;
                    if (work == null) work = new List<KeyValuePair<string, string>>();
                    work.Add(new KeyValuePair<string, string>(kv.Key, kv.Value.ToString()));
                    kv.Value.Length = 0;
                }
            }
            if (work == null) return;
            lock (WriteLock)
            {
                for (int i = 0; i < work.Count; i++)
                {
                    try { File.AppendAllText(work[i].Key, work[i].Value); } catch (Exception) { }
                }
            }
        }
    }

    // On/off state for this game session plus the feature's own log file.
    internal sealed class DkFeature
    {
        public readonly string Name;
        public readonly string LogPath;
        public bool Off;
        public string OffReason;
        private int _lines;
        private const int MaxLines = 3000;

        public DkFeature(string name, string logPath) { Name = name; LogPath = logPath; }

        public void Log(string text)
        {
            if (_lines >= MaxLines) return;
            _lines++;
            try
            {
                string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) + " " + text;
                if (_lines == MaxLines) line += "  (log line limit reached)";
                DkLog.Append(LogPath, line + "\r\n");
            }
            catch (Exception) { }
        }

        public void SwitchOff(string reason)
        {
            if (Off) return;
            Off = true; OffReason = reason;
            Log(Name + " OFF: " + reason);
        }

        public void Fail(string where, Exception e)
        {
            if (Off) return;
            Log("ERROR in " + where + ": " + e);
            SwitchOff("exception in " + where + " (see the ERROR line above). Off until the game is restarted; the battle continues.");
            DkLog.FlushNow();
        }
    }
}
