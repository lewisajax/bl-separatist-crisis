using System;
using TaleWorlds.Library;
using TaleWorlds.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.GunshipTest;

public sealed class SubModule : MBSubModuleBase
{
	protected override void OnBeforeInitialModuleScreenSetAsRoot()
	{
		base.OnBeforeInitialModuleScreenSetAsRoot();
		GunshipLogic.LoadRadioSettings();
        try { GunshipLogic.InstallSeatCamera(); } catch(Exception ex) { Debug.Print("[LAAT] camera: "+ex.Message); }
        try { PlayerEncyclopedia.Install(); }
        catch (Exception ex) { Debug.Print("[SC Encyclopedia] install: " + ex); }
		try
		{
			PartyPreview.Install();
			MiniaturePreview.Install();
		}
		catch (Exception ex)
		{
			Debug.Print("[Gunships V11.7 Radio] party hook: " + ex.Message);
		}
	}

	protected override void OnGameStart(Game game, IGameStarter gameStarter)
{
    base.OnGameStart(game, gameStarter);
    if (game.GameType is Campaign && gameStarter is CampaignGameStarter starter) { starter.AddBehavior(new CommandDefenseCampaign()); starter.AddBehavior(new MountMarkets()); starter.AddBehavior(new ArenaAndMercenaries()); }
}
protected override void OnApplicationTick(float dt) { base.OnApplicationTick(dt); ArenaAndMercenaries.CheckMapTraining(); }
public override void OnMissionBehaviorInitialize(Mission mission)
	{
		base.OnMissionBehaviorInitialize(mission);
        try { FirstBattleGuide.Attach(mission); }
        catch (Exception ex) { Debug.Print("[SC Battle Guide] attach: " + ex); }
		if (mission.GetMissionBehavior<CommandDefenseMission>() != null) return;
        if (Campaign.Current != null && ArenaAndMercenaries.ShouldWatchArena) mission.AddMissionBehavior(new ArenaServicePlacement());
        mission.AddMissionBehavior(new GunshipLogic());
		try
		{
			MissionTeardown.Install();
		}
		catch (Exception ex)
		{
			Debug.Print("[Gunships V11.7 Radio] teardown install: " + ex.Message);
		}
	}
}