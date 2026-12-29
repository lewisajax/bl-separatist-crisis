using System;
using HarmonyLib;
using SeparatistCrisis.Map.ViewModels;
using SeparatistCrisis.Map.Views;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;

namespace SCSiegeDefence;

public sealed class Entry : MBSubModuleBase
{
	private const string Id = "separatistcrisis.hempire.defenderpanel";

	private bool _startupCheatPreferenceApplied;

	protected override void OnSubModuleLoad()
	{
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
		Harmony harmony = new Harmony("separatistcrisis.hempire.defenderpanel");
		try
		{
			Hooks.Resolve();
			ForceLightningLifetime.Install();
			harmony.Patch(AccessTools.DeclaredMethod(typeof(SCMapSiegeOverlayView), "CreateLayout"), null, new HarmonyMethod(typeof(Hooks), "AfterLayout"));
			harmony.Patch(AccessTools.DeclaredMethod(typeof(SCMapSiegeVM), "Update", new Type[1] { typeof(float) }), new HarmonyMethod(typeof(Hooks), "BeforeUpdate"), new HarmonyMethod(typeof(Hooks), "AfterUpdate"));
			harmony.Patch(AccessTools.DeclaredMethod(typeof(SCMapSiegeVM), "RefreshValues"), null, new HarmonyMethod(typeof(Hooks), "AfterRefresh"));
			harmony.Patch(AccessTools.DeclaredMethod(typeof(SCMapSiegeOverlayView), "OnFinalize"), new HarmonyMethod(typeof(Hooks), "BeforeFinalize"));
			Hooks.Log("Defender panel hooks registered; core assembly unchanged.");
		}
		catch (Exception ex)
		{
			try
			{
				harmony.UnpatchAll("separatistcrisis.hempire.defenderpanel");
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
