using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.RegionalClones
{
	public sealed class SubModule : MBSubModuleBase
	{
		protected override void OnSubModuleLoad()
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Expected Obj, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Expected Obj, but got Unknown
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Expected Obj, but got Unknown
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Expected Obj, but got Unknown
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Expected Obj, but got Unknown
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Expected Obj, but got Unknown
			base.OnSubModuleLoad();
			RelationGuard.Install();
			SkillGlyphs.Install();
			RankGlyphs.Install();
			CreditsIcon.Install();
			DecimatorRender.Install();
			CampaignPresentation.Install();
			SettlementProjects.Install();
			BountyAndServiceFix.Install();
			PresentationHooks.Install();
			InventoryQualityColors.Install();
			HeroExecutionFix.Install();
			Issue105Repairs.Install();
			Harmony val = new Harmony("sc.regional.clones.v16");
			SiegeRepair.Install(val);
			MethodInfo methodInfo = AccessTools.Method(AccessTools.TypeByName("SeparatistCrisis.Behaviors.SCRecruitmentBehavior"), "Refresh", (Type[])null, (Type[])null);
			if (methodInfo != null)
			{
				val.Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(Logic), "Refresh", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			MethodInfo methodInfo2 = AccessTools.Method(AccessTools.TypeByName("SeparatistCrisis.Behaviors.SCVolunteerModel"), "GetBasicVolunteer", (Type[])null, (Type[])null);
			if (methodInfo2 != null)
			{
				val.Patch((MethodBase)methodInfo2, (HarmonyMethod)null, new HarmonyMethod(typeof(Logic), "Volunteer", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			}
			MethodInfo methodInfo3 = AccessTools.Method(typeof(RecruitmentCampaignBehavior), "GetRecruitVolunteerFromIndividual", (Type[])null, (Type[])null);
			if (methodInfo3 != null)
			{
				val.Patch((MethodBase)methodInfo3, new HarmonyMethod(typeof(EliteRules), "RecruitGate", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			MethodInfo methodInfo4 = AccessTools.Method(typeof(PartyUpgraderCampaignBehavior), "GetPossibleUpgradeTargets", (Type[])null, (Type[])null);
			if (methodInfo4 != null)
			{
				val.Patch((MethodBase)methodInfo4, (HarmonyMethod)null, new HarmonyMethod(typeof(EliteRules), "FilterUpgradeTargets", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			}
			MethodInfo methodInfo5 = AccessTools.Method(AccessTools.TypeByName("SeparatistCrisis.SetOverride.EquipmentSetOverride"), "AssignEquipment", (Type[])null, (Type[])null);
			if (methodInfo5 != null)
			{
				val.Patch((MethodBase)methodInfo5, new HarmonyMethod(typeof(Logic), "Skin", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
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
}
