using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;
using TaleWorlds.SaveSystem;

namespace SeparatistCrisis.BountyHunting;

public class BountyTarget
{
	[SaveableField(1)]
	public Hero TargetHero;

	[SaveableField(2)]
	public int BountyValue;

	[SaveableField(3)]
	public BountyStatus Status;

	[SaveableField(4)]
	public int GuardPartySize;

	[SaveableField(5)]
	public CampaignTime ExpiryDate;

	[SaveableField(6)]
	public bool IsPlayerBounty;

	[SaveableField(7)]
	public bool IsTracked;

	[SaveableField(8)]
	public string TrackerId;

	[SaveableField(9)]
	public string TargetSettlementId;

	[SaveableField(10)]
	public string GangPartyId;

	[SaveableField(12)]
	public string Description;

	[SaveableField(13)]
	public bool IsHideoutBounty;

	[SaveableField(14)]
	public string TroopId;

	[SaveableField(20)]
	public BountyQuest AssociatedQuest;

	[SaveableField(21)]
	public string FactionId;

	[SaveableField(24)]
	public string TargetFactionId;

	[SaveableField(22)]
	public bool IsPatrolBounty;

	[SaveableField(23)]
	public float PatrolRadius;

	[SaveableField(25)]
	public bool IsAlleyBounty;

	[SaveableField(26)]
	public string AlleyTag;

	[SaveableField(27)]
	public bool IsInSettlementBounty;

	[SaveableField(28)]
	public bool IsTavernBounty;

	[SaveableField(29)]
	public MBList<string> ThugCharacterIds = new MBList<string>();

	public bool TurnInRewardPending;

	public bool IsExpired => CampaignTime.Now > ExpiryDate;

	public bool IsSettlementAnchored => !string.IsNullOrEmpty(TargetSettlementId);

	public BountyTarget(Hero targetHero, int bountyValue, int guardPartySize, int daysUntilExpiry, bool isPlayerBounty = false)
	{
		TargetHero = targetHero;
		BountyValue = bountyValue;
		GuardPartySize = guardPartySize;
		Status = BountyStatus.Active;
		ExpiryDate = CampaignTime.DaysFromNow(daysUntilExpiry);
		IsPlayerBounty = isPlayerBounty;
		IsTracked = false;
		TrackerId = Guid.NewGuid().ToString();
	}

	public BountyTarget()
	{
	}
}
