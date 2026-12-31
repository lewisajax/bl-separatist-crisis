using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.CityServices
{
	public sealed class Entry : MBSubModuleBase
	{
		protected override void OnSubModuleLoad()
		{
			base.OnSubModuleLoad();
			try
			{
				AchievementNavPatch.Install();
			}
			catch (Exception ex)
			{
				Debug.Print("[SC Achievements] " + ex.Message);
			}
			try
			{
				ShipRepair.Install();
			}
			catch (Exception ex2)
			{
				Debug.Print("[SC Ships] " + ex2.Message);
			}
			try
			{
				MapUiRepair.Install();
			}
			catch (Exception ex3)
			{
				Debug.Print("[SC UI] " + ex3.Message);
			}
			try
			{
				CustodyPatch.Install();
			}
			catch (Exception ex4)
			{
				Debug.Print("[SC Custody] Patch unavailable: " + ex4.Message);
			}
			try
			{
				BountySystemFixes.Install();
			}
			catch (Exception ex5)
			{
				Debug.Print("[SC BountyFixes] " + ex5.Message);
			}
		}

		public override void OnMissionBehaviorInitialize(Mission mission)
		{
			base.OnMissionBehaviorInitialize(mission);
			if (Campaign.Current != null)
			{
				mission.AddMissionBehavior(new AchievementMission());
			}
		}

		protected override void OnGameStart(Game game, IGameStarter starter)
		{
			base.OnGameStart(game, starter);
			if (starter is CampaignGameStarter campaignGameStarter)
			{
				campaignGameStarter.AddBehavior(new Services());
				campaignGameStarter.AddBehavior(new PlayerWantedBehavior());
				campaignGameStarter.AddBehavior(new GalacticAchievements());
				campaignGameStarter.AddBehavior(new ForceLordReinforcements());
			}
		}
	}
}
