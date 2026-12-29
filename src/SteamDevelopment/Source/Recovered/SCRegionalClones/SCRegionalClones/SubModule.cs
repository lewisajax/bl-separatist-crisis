using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace SCRegionalClones;

public sealed class SubModule : MBSubModuleBase
{
	protected override void OnSubModuleLoad()
	{
		base.OnSubModuleLoad();
		RelationGuard.Install();
		SkillGlyphs.Install();
		CreditsIcon.Install();
		DecimatorRender.Install();
		CampaignPresentation.Install();
		SettlementProjects.Install();
		BountyAndServiceFix.Install();
		PresentationHooks.Install();
		InventoryQualityColors.Install();
		HeroExecutionFix.Install();
		Issue105Repairs.Install();
		Harmony harmony = new Harmony("sc.regional.clones.v16");
		SiegeRepair.Install(harmony);
		MethodInfo methodInfo = AccessTools.Method(AccessTools.TypeByName("SeparatistCrisis.Behaviors.SCRecruitmentBehavior"), "Refresh");
		if (methodInfo != null)
		{
			harmony.Patch(methodInfo, new HarmonyMethod(typeof(Logic), "Refresh"));
		}
		MethodInfo methodInfo2 = AccessTools.Method(AccessTools.TypeByName("SeparatistCrisis.Behaviors.SCVolunteerModel"), "GetBasicVolunteer");
		if (methodInfo2 != null)
		{
			harmony.Patch(methodInfo2, null, new HarmonyMethod(typeof(Logic), "Volunteer"));
		}
		MethodInfo methodInfo3 = AccessTools.Method(typeof(RecruitmentCampaignBehavior), "GetRecruitVolunteerFromIndividual");
		if (methodInfo3 != null)
		{
			harmony.Patch(methodInfo3, new HarmonyMethod(typeof(EliteRules), "RecruitGate"));
		}
		MethodInfo methodInfo4 = AccessTools.Method(typeof(PartyUpgraderCampaignBehavior), "GetPossibleUpgradeTargets");
		if (methodInfo4 != null)
		{
			harmony.Patch(methodInfo4, null, new HarmonyMethod(typeof(EliteRules), "FilterUpgradeTargets"));
		}
		MethodInfo methodInfo5 = AccessTools.Method(AccessTools.TypeByName("SeparatistCrisis.SetOverride.EquipmentSetOverride"), "AssignEquipment");
		if (methodInfo5 != null)
		{
			harmony.Patch(methodInfo5, new HarmonyMethod(typeof(Logic), "Skin"));
		}
	}

	public override void OnMissionBehaviorInitialize(Mission mission)
	{
		base.OnMissionBehaviorInitialize(mission);
		if (mission != null && !GameNetwork.IsMultiplayer)
		{
			BoltForwardRender.Apply(mission);
			mission.AddMissionBehavior(new CultureHudBehavior());
			if (AtTeSiegeBehavior.DevEnabled)
			{
				mission.AddMissionBehavior(new AtTeSiegeBehavior());
			}
			if (Campaign.Current != null)
			{
				mission.AddMissionBehavior(new ServiceCombatBehavior());
			}
		}
	}

	protected override void OnApplicationTick(float dt)
	{
		base.OnApplicationTick(dt);
		SiegeRepair.EnsureUIHooks();
		AchievementToast.Tick(dt);
		Campaign.Current?.GetCampaignBehavior<CampaignLifeBehavior>()?.ServiceTick(dt);
	}

	public override void OnGameEnd(Game game)
	{
		EventPopup.Clear();
		AchievementToast.Reset();
		CreditsIcon.Clear();
		CampaignPresentation.Clear();
		SettlementProjects.Clear();
		HudArt.Clear();
		InventoryQualityColors.Clear();
		base.OnGameEnd(game);
	}

	protected override void OnGameStart(Game game, IGameStarter starter)
	{
		base.OnGameStart(game, starter);
		if (starter is CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddBehavior(new LordBehavior());
			campaignGameStarter.AddBehavior(new EliteRecruitmentBehavior());
			campaignGameStarter.AddBehavior(new CampaignLifeBehavior());
			campaignGameStarter.AddBehavior(new BountyEncounterBehavior());
			campaignGameStarter.AddBehavior(new TrainingSaberMarket());
		}
	}
}
