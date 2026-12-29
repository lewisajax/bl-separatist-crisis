using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;

namespace SeparatistCrisis.BountyHunting;

public sealed class BountyQuest : QuestBase
{
	[SaveableField(1)]
	private string _bountyTrackerId;

	[SaveableField(2)]
	private BountyTarget _bounty;

	private JournalLog _captureLog;

	public override bool IsRemainingTimeHidden => false;

	public override TextObject Title
	{
		get
		{
			string variable = _bounty?.TargetHero?.Name?.ToString() ?? "Unknown";
			return new TextObject("{=BountyQuestTitle}Bounty: {HERO_NAME}").SetTextVariable("HERO_NAME", variable);
		}
	}

	public override string SpecialQuestType => "bounty_hunting";

	public BountyQuest(BountyTarget bounty, Hero questGiver, CampaignTime duration)
		: base("bountyquest_" + bounty.TrackerId, questGiver, duration, 0)
	{
		_bountyTrackerId = bounty.TrackerId;
		_bounty = bounty;
		InitializeQuestOnCreation();
		SetupBountyQuestContent();
	}

	private void SetupBountyQuestContent()
	{
		if (_bounty == null)
		{
			BountyLogger.Log("BountyQuest.SetupBountyQuestContent: ABORT — no bounty reference (tracker '" + _bountyTrackerId + "').");
			return;
		}
		string text = _bounty.TargetHero?.Name?.ToString() ?? "the target";
		_captureLog = AddDiscreteLog(new TextObject("{=BountyQuestLogTitleCapture}Capture {HERO_NAME}").SetTextVariable("HERO_NAME", text), new TextObject("{=BountyQuestLogTextCapture}{HERO_NAME} has a price on their head. Track them down, defeat them, and bring them in — dead or alive.").SetTextVariable("HERO_NAME", text), 0, 1);
		TrackBountyLocation();
		BountyLogger.Log("BountyQuest.SetupBountyQuestContent: quest set up for " + text + " (tracker '" + _bountyTrackerId + "').");
	}

	protected override void InitializeQuestOnGameLoad()
	{
		if (_bounty == null)
		{
			_bounty = ResolveBountyByTrackerId();
			BountyLogger.Log($"BountyQuest.InitializeQuestOnGameLoad: re-resolved bounty for tracker '{_bountyTrackerId}' — found={_bounty != null}.");
		}
		TrackBountyLocation();
	}

	private BountyTarget ResolveBountyByTrackerId()
	{
		return Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>()?.FindBountyByTrackerId(_bountyTrackerId);
	}

	private void TrackBountyLocation()
	{
		if (_bounty == null)
		{
			return;
		}
		if (_bounty.IsSettlementAnchored && !_bounty.IsPatrolBounty)
		{
			Settlement settlement = Settlement.All.FirstOrDefault((Settlement s) => s.StringId == _bounty.TargetSettlementId);
			if (settlement != null)
			{
				AddTrackedObject(settlement);
			}
		}
		else if (_bounty.TargetHero?.PartyBelongedTo != null)
		{
			AddTrackedObject(_bounty.TargetHero.PartyBelongedTo);
		}
	}

	public void NotifyBountyCaptured()
	{
		_captureLog?.UpdateCurrentProgress(1);
		BountyLogger.Log("BountyQuest.NotifyBountyCaptured: tracker '" + _bountyTrackerId + "'.");
	}

	public void CompleteBountyQuest(bool success)
	{
		if (IsOngoing)
		{
			if (success)
			{
				BountyLogger.Log("BountyQuest.CompleteBountyQuest: SUCCESS — tracker '" + _bountyTrackerId + "'.");
				CompleteQuestWithSuccess();
			}
			else
			{
				BountyLogger.Log("BountyQuest.CompleteBountyQuest: FAIL — tracker '" + _bountyTrackerId + "'.");
				CompleteQuestWithFail(new TextObject("{=BountyQuestFailed}The bounty is no longer available."));
			}
		}
	}

	protected override void SetDialogs()
	{
	}

	protected override void RegisterEvents()
	{
		base.RegisterEvents();
	}

	protected override void HourlyTick()
	{
	}
}
