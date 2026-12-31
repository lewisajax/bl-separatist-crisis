using System;
using System.IO;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Droideka
{
	public static class DroidekaFeature
	{
		public const string ModuleId = "SWDroideka";

		public const string SettingsFile = "dka_droideka.txt";

		public const string LogFile = "dka_droideka.log";

		private static DkFeature _feature;

		public static string AddTo(Mission mission)
		{
			try
			{
				if (_feature == null)
				{
					_feature = new DkFeature("droideka", Path.Combine(DkPaths.ModuleDir, "dka_droideka.log"));
				}
				if (_feature.Off)
				{
					return "off: " + _feature.OffReason;
				}
				if (mission == null)
				{
					return "no mission";
				}
				DkSettings dkSettings = DkPaths.ReadSettings("dka_droideka.txt");
				if (dkSettings == null)
				{
					return "off (no ModuleData/dka_droideka.txt)";
				}
				if (!dkSettings.B("enabled", def: true))
				{
					return "off (enabled = 0)";
				}
				mission.AddMissionBehavior(new DroidekaBehavior(_feature, dkSettings));
				return "on";
			}
			catch (Exception ex)
			{
				if (_feature != null)
				{
					_feature.Fail("DroidekaFeature.AddTo", ex);
				}
				return "error: " + ex.Message;
			}
		}
	}
}
