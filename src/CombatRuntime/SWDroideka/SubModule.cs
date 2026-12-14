// SWDroideka - module entry point and the one public hook an integrator needs.
// Standalone: SubModule.xml names SWDroideka.SubModule, which adds the droideka behaviour to every mission.
// Merged into another module: do NOT load this SubModule; call DroidekaFeature.AddTo(mission) from that module's own
// MBSubModuleBase.OnMissionBehaviorInitialize(Mission) instead (INTEGRATE.md).
using System;
using TaleWorlds.MountAndBlade;

namespace SWDroideka
{
    public static class DroidekaFeature
    {
        public const string ModuleId = "SWDroideka";
        public const string SettingsFile = "dka_droideka.txt";
        public const string LogFile = "dka_droideka.log";

        private static DkFeature _feature;

        // Adds the droideka behaviour to the mission when ModuleData/dka_droideka.txt exists and does not say enabled = 0.
        // Returns a short status text for the caller's own log. Never throws.
        public static string AddTo(Mission mission)
        {
            try
            {
                if (_feature == null) _feature = new DkFeature("droideka", System.IO.Path.Combine(DkPaths.ModuleDir, LogFile));
                if (_feature.Off) return "off: " + _feature.OffReason;
                if (mission == null) return "no mission";
                DkSettings s = DkPaths.ReadSettings(SettingsFile);
                if (s == null) return "off (no ModuleData/" + SettingsFile + ")";
                if (!s.B("enabled", true)) return "off (enabled = 0)";
                mission.AddMissionBehavior(new DroidekaBehavior(_feature, s));
                return "on";
            }
            catch (Exception e)
            {
                if (_feature != null) _feature.Fail("DroidekaFeature.AddTo", e);
                return "error: " + e.Message;
            }
        }
    }

    public class SubModule : MBSubModuleBase
    {
        public override void OnMissionBehaviorInitialize(Mission mission)
        {
            base.OnMissionBehaviorInitialize(mission);
            DroidekaFeature.AddTo(mission);
        }
    }
}
