using System;
using System.IO;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Walker
{
	public sealed class WalkerEntry : MBSubModuleBase
	{
		private static void Register<T>(Mission m, string file, Func<Feature, Settings, T> create) where T : MissionBehavior
		{
			Feature feature = new Feature(file, Path.Combine(Swtc.ModuleDir, file + ".log"));
			try
			{
				Settings settings = Swtc.ReadSettings(file + ".txt");
				if (settings != null && settings.B("enabled", def: false) && m.GetMissionBehavior<T>() == null)
				{
					m.AddMissionBehavior(create(feature, settings));
				}
			}
			catch (Exception e)
			{
				feature.Fail("Register", e);
			}
		}

		public override void OnMissionBehaviorInitialize(Mission m)
		{
			if (m != null && !Swtc.InEditor())
			{
				Register(m, "sw_walker_rig", (Feature f, Settings s) => new WalkerRigBehavior(f, s));
				Register(m, "sw_atrt_gun", (Feature f, Settings s) => new AtrtGunBehavior(f, s));
				Register(m, "sw_walker_hull", (Feature f, Settings s) => new WalkerHullBehavior(f, s));
				if (File.Exists(Path.Combine(Swtc.ModuleDir, "ModuleData", "sw_explosives.txt")) && m.GetMissionBehavior<ExplosiveBehavior>() == null)
				{
					m.AddMissionBehavior(new ExplosiveBehavior());
				}
			}
		}
	}
}
