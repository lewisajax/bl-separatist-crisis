using System.Linq;
using SeparatistCrisis.BountyHunting;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace SCRegionalClones;

public sealed class BountyEncounterBehavior : CampaignBehaviorBase
{
	private string pending = "";

	public override void SyncData(IDataStore d)
	{
	}

	public override void RegisterEvents()
	{
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, Start);
		CampaignEvents.TickEvent.AddNonSerializedListener(this, Tick);
		CampaignEvents.HeroKilledEvent.AddNonSerializedListener(this, OnWarrantTargetKilled);
		CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, ReconcileDeadWarrants);
		CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, HunterSupplyIntegrity.Reconcile);
	}

	private void OnWarrantTargetKilled(Hero victim, Hero killer, KillCharacterAction.KillCharacterActionDetail detail, bool showNotification)
	{
		ExecutionIntegrity.CloseDeadBounties(victim);
	}

	private void ReconcileDeadWarrants()
	{
		ExecutionIntegrity.CloseDeadBounties();
	}

	private static BountyTarget ConversationTarget()
	{
		BountyTarget target = BountyAndServiceFix.Accepted(Hero.OneToOneConversationHero);
		if (target == null)
		{
			return null;
		}
		MobileParty mobileParty = MobileParty.All.FirstOrDefault((MobileParty p) => p.StringId == target.GangPartyId);
		if (mobileParty == null || !mobileParty.IsActive || mobileParty.MapEvent != null)
		{
			return null;
		}
		if (PlayerEncounter.EncounteredMobileParty != mobileParty && MobileParty.ConversationParty != mobileParty)
		{
			return null;
		}
		return target;
	}

	private void Start(CampaignGameStarter c)
	{
		c.AddDialogLine("sc_bounty_warrant_start", "start", "sc_bounty_warrant_options", "So, someone sent a bounty hunter after me. I will not go quietly.", () => ConversationTarget() != null, null, 250);
		c.AddPlayerLine("sc_bounty_warrant_attack", "sc_bounty_warrant_options", "close_window", "You're wanted. Prepare to be taken into custody.", () => ConversationTarget() != null, Queue, 250);
		c.AddPlayerLine("sc_bounty_warrant_leave", "sc_bounty_warrant_options", "close_window", "I'll return for you.", null, null);
		c.AddPlayerLine("sc_bounty_warrant_fallback", "hero_main_options", "close_window", "I'm here to collect your bounty. Surrender or fight.", () => ConversationTarget() != null, Queue, 250);
	}

	private void Queue()
	{
		BountyTarget bountyTarget = ConversationTarget();
		if (bountyTarget != null)
		{
			pending = bountyTarget.TrackerId;
		}
	}

	private void Tick(float dt)
	{
		if (string.IsNullOrEmpty(pending) || !(Game.Current?.GameStateManager?.ActiveState is MapState { MapConversationActive: false }))
		{
			return;
		}
		string trackerId = pending;
		pending = "";
		BountyTarget b = BountyAndServiceFix.Bounties?.FindBountyByTrackerId(trackerId);
		if (b == null || BountyAndServiceFix.Accepted(b.TargetHero) != b || Hero.MainHero.IsPrisoner || Hero.MainHero.IsWounded)
		{
			return;
		}
		MobileParty mobileParty = MobileParty.All.FirstOrDefault((MobileParty x) => x.StringId == b.GangPartyId);
		MobileParty mainParty = MobileParty.MainParty;
		if (mobileParty != null && mobileParty.IsActive && mobileParty.MapEvent == null && mainParty?.MapEvent == null && mainParty.CurrentSettlement == null && mobileParty.CurrentSettlement == null && (PlayerEncounter.EncounteredMobileParty == mobileParty || !(mainParty.GetPosition2D.Distance(mobileParty.GetPosition2D) > 3f)))
		{
			PlayerEncounter.RestartPlayerEncounter(mobileParty.Party, mainParty.Party);
			MapEvent mapEvent = PlayerEncounter.StartBattle();
			if (mapEvent != null && mapEvent.IsPlayerMapEvent)
			{
				GameMenu.ActivateGameMenu("encounter");
			}
		}
	}
}
