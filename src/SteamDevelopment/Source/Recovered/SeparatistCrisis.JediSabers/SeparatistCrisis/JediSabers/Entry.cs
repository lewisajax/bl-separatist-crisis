using System;
using System.Collections.Generic;
using System.Reflection;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.JediSabers;

public sealed class Entry : MBSubModuleBase
{
	protected override void OnSubModuleLoad()
	{
		base.OnSubModuleLoad();
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		foreach (Assembly assembly in assemblies)
		{
			if (assembly.GetName().Name == "SeparatistCrisis")
			{
				Register(assembly);
				return;
			}
		}
		SaberAudioSafety.Log("Core not loaded");
	}

	public static bool Register(Assembly core)
	{
		if (!((core.GetType("SeparatistCrisis.Behaviors.SCEquipmentCatalog")?.GetField("ConversionItems", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))?.GetValue(null) is HashSet<string> hashSet))
		{
			return false;
		}
		hashSet.Add("sc_force_saber_blue");
		hashSet.Add("sc_force_saber_green");
		hashSet.Add("sc_force_saber_yellow");
		SaberAudioSafety.Install(core);
		return true;
	}

	public override void OnMissionBehaviorInitialize(Mission mission)
	{
		base.OnMissionBehaviorInitialize(mission);
		if (mission != null && SaberAudioSafety.Installed && mission.GetMissionBehavior<SaberLifetime>() == null)
		{
			mission.AddMissionBehavior(new SaberLifetime());
		}
	}
}
