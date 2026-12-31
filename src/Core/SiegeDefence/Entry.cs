using System;
using System.Reflection;
using HarmonyLib;
using SeparatistCrisis.Map.ViewModels;
using SeparatistCrisis.Map.Views;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.SiegeDefence
{
	public sealed class Entry : MBSubModuleBase
	{
		private const string Id = "separatistcrisis.hempire.defenderpanel";

		private bool _startupCheatPreferenceApplied;

		protected override void OnSubModuleLoad()
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Expected Obj, but got Unknown
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Expected Obj, but got Unknown
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Expected Obj, but got Unknown
			//IL_00e6: Expected Obj, but got Unknown
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Expected Obj, but got Unknown
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Expected Obj, but got Unknown
			base.OnSubModuleLoad();
			SiegeWallSelection.Install();
			DroidBloodEffects.Install();
			CharacterCreationTextGuard.Install();
			SaveMenuRig.Install();
			CampaignPolish.Install();
			RaceCompanions.Install();
			FactionWanderers.Install();
			DroidArmorRules.Install();
			BattleFreezeTrace.Install();
			MissionStabilityGuard.Install();
			QuestMarketRepair.Install();
			SpecialistSkills.Install();
			Harmony val = new Harmony("separatistcrisis.hempire.defenderpanel");
			try
			{
				Hooks.Resolve();
				ForceLightningLifetime.Install();
				val.Patch((MethodBase)AccessTools.DeclaredMethod(typeof(SCMapSiegeOverlayView), "CreateLayout", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(Hooks), "AfterLayout", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
				val.Patch((MethodBase)AccessTools.DeclaredMethod(typeof(SCMapSiegeVM), "Update", new Type[1] { typeof(float) }, (Type[])null), new HarmonyMethod(typeof(Hooks), "BeforeUpdate", (Type[])null), new HarmonyMethod(typeof(Hooks), "AfterUpdate", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
				val.Patch((MethodBase)AccessTools.DeclaredMethod(typeof(SCMapSiegeVM), "RefreshValues", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(Hooks), "AfterRefresh", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
				val.Patch((MethodBase)AccessTools.DeclaredMethod(typeof(SCMapSiegeOverlayView), "OnFinalize", (Type[])null, (Type[])null), new HarmonyMethod(typeof(Hooks), "BeforeFinalize", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				Hooks.Log("Defender panel hooks registered; core assembly unchanged.");
			}
			catch (Exception ex)
			{
				try
				{
					val.UnpatchAll("separatistcrisis.hempire.defenderpanel");
				}
				catch (Exception ex2)
				{
					Hooks.Log("Unpatch: " + ex2);
				}
				Hooks.Log("Panel unavailable: " + ex);
			}
		}

		protected override void OnBeforeInitialModuleScreenSetAsRoot()
		{
			base.OnBeforeInitialModuleScreenSetAsRoot();
			if (_startupCheatPreferenceApplied)
			{
				return;
			}
			_startupCheatPreferenceApplied = true;
			try
			{
				NativeConfig.OnConfigChanged();
				if (NativeConfig.CheatMode)
				{
					Utilities.ExecuteCommandLineCommand("config.cheat_mode 0");
					NativeConfig.OnConfigChanged();
				}
			}
			catch (Exception)
			{
			}
		}

		protected override void OnGameStart(Game game, IGameStarter starter)
		{
			base.OnGameStart(game, starter);
			DroidBloodEffects.Reset();
			if (starter is CampaignGameStarter campaignGameStarter)
			{
				campaignGameStarter.AddBehavior(new CampaignPolish());
				campaignGameStarter.AddBehavior(new DroidCreationFinal());
				campaignGameStarter.AddBehavior(new DroidMarketsAndWanderers());
				campaignGameStarter.AddBehavior(new SpecialistCampaign());
			}
		}

		public override void OnMissionBehaviorInitialize(Mission mission)
		{
			base.OnMissionBehaviorInitialize(mission);
			if (mission.GetMissionBehavior<DroidGroundStains>() == null)
			{
				mission.AddMissionBehavior(new DroidGroundStains());
			}
			if (mission.GetMissionBehavior<ForceLightningLifetime>() == null)
			{
				mission.AddMissionBehavior(new ForceLightningLifetime());
			}
			if (mission.GetMissionBehavior<SpecialistFlightPractice>() == null)
			{
				mission.AddMissionBehavior(new SpecialistFlightPractice());
			}
		}

		public override void OnGameEnd(Game game)
		{
			Hooks.CloseAll();
			base.OnGameEnd(game);
		}
	}
}
