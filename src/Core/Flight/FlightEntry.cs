using System;
using System.IO;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Flight
{
	public sealed class FlightEntry : MBSubModuleBase
	{
		protected override void OnSubModuleLoad()
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Expected Obj, but got Unknown
			base.OnSubModuleLoad();
			try
			{
				Packs.Init();
			}
			catch (Exception e)
			{
				Packs.Error(e);
			}
			GauntletThumbnail.Init();
			try
			{
				new Harmony("sc.v16.jetpack.aviation").Patch((MethodBase)AccessTools.Method(typeof(AgentDrivenProperties), "UpdateDrivenProperties", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(FlightEntry), "AirAim", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			}
			catch (Exception e2)
			{
				Packs.Error(e2);
			}
		}

		public static void AirAim(AgentDrivenProperties __instance, Agent agent)
		{
			try
			{
				JetpackBehavior.ApplyAirAim(agent, __instance);
			}
			catch (Exception e)
			{
				Packs.Error(e);
			}
		}

		protected override void OnGameStart(Game game, IGameStarter starter)
		{
			base.OnGameStart(game, starter);
			Packs.Save = null;
			if (starter is CampaignGameStarter campaignGameStarter)
			{
				Packs.Save = new AccessoryCampaign();
				campaignGameStarter.AddBehavior(Packs.Save);
			}
		}

		public override void OnMissionBehaviorInitialize(Mission mission)
		{
			if (mission == null || Swtc.InEditor() || mission.GetMissionBehavior<JetpackBehavior>() != null)
			{
				return;
			}
			Feature feature = new Feature("Flight", Path.Combine(Swtc.ModuleDir, "sc_flight.log"));
			try
			{
				Settings settings = Swtc.ReadSettings("sw_jetpack.txt");
				if (settings != null && settings.B("enabled", def: false))
				{
					mission.AddMissionBehavior(new JetpackBehavior(feature, settings));
				}
			}
			catch (Exception e)
			{
				feature.Fail("Flight registration", e);
			}
		}
	}
}
