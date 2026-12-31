using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.NotableNames
{
	public sealed class Entry : MBSubModuleBase
	{
		protected override void OnSubModuleLoad()
		{
			base.OnSubModuleLoad();
			try
			{
				MercenaryPatch.Install();
			}
			catch (Exception ex)
			{
				Debug.Print("[SC Mercenary] " + ex.Message);
			}
			try
			{
				MuzzlePatch.Install();
			}
			catch (Exception ex2)
			{
				Debug.Print("[SC Muzzle] Patch unavailable; native fire unchanged: " + ex2.Message);
			}
		}

		public override void OnMissionBehaviorInitialize(Mission mission)
		{
			base.OnMissionBehaviorInitialize(mission);
			if (!GameNetwork.IsMultiplayer)
			{
				FactionRules.InstallArena();
				mission.AddMissionBehavior(new ShotTrace());
				mission.AddMissionBehavior(new BoltVisibility());
			}
		}

		protected override void OnGameStart(Game game, IGameStarter starter)
		{
			base.OnGameStart(game, starter);
			if (starter is CampaignGameStarter campaignGameStarter)
			{
				GameplayRepairs.Install();
				GameplayRepairs.InstallAim();
				FactionRules.Install();
				AutoResolveBalance.Install();
				VolunteerTierBalance.Install();
				campaignGameStarter.AddBehavior(new Names());
				campaignGameStarter.AddBehavior(new LordComposition());
			}
		}
	}
}
