using System.Collections.Generic;
using System.Linq;
using Helpers;
using SandBox;
using SandBox.Missions.MissionLogics;
using SeparatistCrisis.Behaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.TroopSuppliers;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Handlers;
using TaleWorlds.MountAndBlade.Source.Missions;
using TaleWorlds.MountAndBlade.Source.Missions.Handlers.Logic;

namespace SeparatistCrisis.Missions;

[MissionManager]
public static class SCMissions
{
	[MissionMethod]
	public static Mission OpenBattleMission(string scene, bool usesTownDecalAtlas, string sceneLevels)
	{
		return OpenBattleMission(SandBoxMissions.CreateSandBoxMissionInitializerRecord(scene, sceneLevels, doNotUseLoadingScreen: false, usesTownDecalAtlas ? DecalAtlasGroup.Town : DecalAtlasGroup.Battle));
	}

	[MissionMethod]
	public static Mission OpenBattleMission(MissionInitializerRecord rec)
	{
		bool isPlayerSergeant = MobileParty.MainParty.MapEvent.IsPlayerSergeant();
		bool isPlayerInArmy = MobileParty.MainParty.Army != null;
		List<string> heroesOnPlayerSideByPriority = HeroHelper.OrderHeroesOnPlayerSideByPriority();
		bool isPlayerAttacker = !MobileParty.MainParty.MapEvent.AttackerSide.Parties.Where((MapEventParty p) => p.Party == MobileParty.MainParty.Party).IsEmpty();
		return MissionState.OpenNew("SCBattle", rec, (Mission mission) =>
		{
			TextObject attackerGeneralName = MapEvent.PlayerMapEvent.AttackerSide.LeaderParty.LeaderHero?.Name;
			Hero leaderHero = MapEvent.PlayerMapEvent.DefenderSide.LeaderParty.LeaderHero;
			return new MissionBehavior[33]
			{
				CreateCampaignMissionAgentSpawnLogic(Mission.BattleSizeType.Battle),
				new BattlePowerCalculationLogic(),
				new BattleSpawnLogic("battle_set"),
				new SandBoxBattleMissionSpawnHandler(),
				new CampaignMissionComponent(),
				new BattleAgentLogic(),
				new MountAgentLogic(),
				new BannerBearerLogic(),
				new MissionOptionsComponent(),
				new BattleEndLogic(),
				new BattleReinforcementsSpawnController(),
				new MissionCombatantsLogic(MobileParty.MainParty.MapEvent.InvolvedParties, PartyBase.MainParty, MobileParty.MainParty.MapEvent.GetLeaderParty(BattleSideEnum.Defender), MobileParty.MainParty.MapEvent.GetLeaderParty(BattleSideEnum.Attacker), Mission.MissionTeamAITypeEnum.FieldBattle, isPlayerSergeant),
				new BattleObserverMissionLogic(),
				new AgentHumanAILogic(),
				new AgentVictoryLogic(),
				new BattleSurgeonLogic(),
				new BlasterMissileLogic(),
				new AbilitiesLogic(),
				new LightsaberBehavior(),
				new MissionAgentPanicHandler(),
				new BattleMissionAgentInteractionLogic(),
				new AgentMoraleInteractionLogic(),
				new AssignPlayerRoleInTeamMissionController(!isPlayerSergeant, isPlayerSergeant, isPlayerInArmy, heroesOnPlayerSideByPriority),
				new SandboxGeneralsAndCaptainsAssignmentLogic(attackerGeneralName, leaderHero?.Name),
				new AbilityControllerLeaveLogic(),
				new EquipmentControllerLeaveLogic(),
				new MissionHardBorderPlacer(),
				new MissionBoundaryPlacer(),
				new MissionBoundaryCrossingHandler(),
				new HighlightsController(),
				new BattleHighlightsController(),
				new BattleDeploymentMissionController(isPlayerAttacker),
				new BattleDeploymentHandler(isPlayerAttacker)
			};
		});
	}

	private static DefaultBattleMissionAgentSpawnLogic CreateCampaignMissionAgentSpawnLogic(Mission.BattleSizeType battleSizeType, FlattenedTroopRoster priorTroopsForDefenders = null, FlattenedTroopRoster priorTroopsForAttackers = null)
	{
		return new DefaultBattleMissionAgentSpawnLogic(new IMissionTroopSupplier[2]
		{
			new PartyGroupTroopSupplier(MapEvent.PlayerMapEvent, BattleSideEnum.Defender, priorTroopsForDefenders),
			new PartyGroupTroopSupplier(MapEvent.PlayerMapEvent, BattleSideEnum.Attacker, priorTroopsForAttackers)
		}, PartyBase.MainParty.Side, battleSizeType);
	}
}
