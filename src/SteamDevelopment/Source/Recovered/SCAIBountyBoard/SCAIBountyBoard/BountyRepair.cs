using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using SCBountyScore;
using SeparatistCrisis.BountyHunting;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace SCAIBountyBoard;

internal static class BountyRepair
{
	private static readonly Type BT = typeof(BountyHunterBehavior);

	private static bool Installed;

	private static bool errorReported;

	private static BountyHunterBehavior BoardNow => Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>();

	private static List<BountyTarget> Entries(BountyHunterBehavior b)
	{
		return Board.ListField.GetValue(b) as List<BountyTarget>;
	}

	private static bool Open(BountyTarget b)
	{
		if (b != null && !b.IsPlayerBounty)
		{
			if (b.Status != BountyStatus.Active)
			{
				return b.Status == BountyStatus.Captured;
			}
			return true;
		}
		return false;
	}

	private static string Name(Hero h)
	{
		return h?.Name?.ToString() ?? "";
	}

	private static MobileParty Party(BountyTarget b)
	{
		return MobileParty.All.FirstOrDefault((MobileParty p) => p.StringId == b.GangPartyId);
	}

	internal static void Install()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		if (Installed)
		{
			return;
		}
		Harmony val = new Harmony("sc.v16.bounty.integrity");
		try
		{
			Patch(val, BT, "ResolveDefinition", "Unique", null);
			Patch(val, BT, "ResolveHideoutBossBountyAt", "ChooseHideout", null);
			Patch(val, BT, "OnHideoutDeactivated", "NoFreeCapture", null);
			Patch(val, BT, "ResolveHideoutBountyOutcome", "PlayerRaidOnly", null);
			Patch(val, BT, "OnHourlyTick", "Repair", null);
			Patch(val, BT, "ResolvePatrolParty", null, "Repair");
			Patch(val, BT, "EnsurePatrolPartyFed", "FeedPatrol", null);
			Patch(val, BT, "EnsureBountyQuestCreated", null, "CleanQuestMarker");
			Patch(val, typeof(BountyQuest), "TrackBountyLocation", "TrackQuest", null);
			Patch(val, typeof(ScoreBehavior), "Spawn", null, "HunterSpawn");
			Patch(val, typeof(ScoreBehavior), "Tick", "HunterTick", null);
			Installed = true;
		}
		catch (Exception ex)
		{
			val.UnpatchAll(val.Id);
			Debug.Print("[SC Bounty] Integrity patch failed: " + ex.Message);
		}
	}

	private static void Patch(Harmony h, Type t, string method, string pre, string post)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		MethodInfo methodInfo = AccessTools.Method(t, method, (Type[])null, (Type[])null);
		if (methodInfo == null)
		{
			throw new MissingMethodException(t.FullName, method);
		}
		h.Patch((MethodBase)methodInfo, (pre == null) ? ((HarmonyMethod)null) : new HarmonyMethod(typeof(BountyRepair), pre, (Type[])null), (post == null) ? ((HarmonyMethod)null) : new HarmonyMethod(typeof(BountyRepair), post, (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
	}

	public static bool Unique(BountyHunterBehavior __instance, BountyDefinition definition)
	{
		if (definition == null)
		{
			return false;
		}
		string name = definition.Template?.NameText;
		return !Entries(__instance).Any((BountyTarget b) => Open(b) && ((!string.IsNullOrEmpty(name) && Name(b.TargetHero).Equals(name, StringComparison.OrdinalIgnoreCase)) || (!string.IsNullOrEmpty(definition.ExistingLordId) && b.TargetHero?.StringId == definition.ExistingLordId)));
	}

	private static bool Ready(Hideout h)
	{
		if (h?.Settlement != null && h.IsInfested)
		{
			return h.Settlement.Parties.Any((MobileParty p) => p.IsBandit && p.MemberRoster.TotalManCount > 0);
		}
		return false;
	}

	public static bool ChooseHideout(BountyHunterBehavior __instance, BountyDefinition definition, ref CampaignVec2 referencePosition)
	{
		if (!Unique(__instance, definition))
		{
			return false;
		}
		CampaignVec2 pos = referencePosition;
		HashSet<string> used = new HashSet<string>(from b in Entries(__instance)
			where Open(b) && b.IsHideoutBounty
			select b.TargetSettlementId);
		Hideout hideout = (from x in Hideout.All
			where Ready(x) && !used.Contains(x.Settlement.StringId)
			orderby x.Settlement.Position.Distance(pos)
			select x).FirstOrDefault();
		if (hideout == null)
		{
			return false;
		}
		referencePosition = hideout.Settlement.Position;
		return true;
	}

	public static bool NoFreeCapture()
	{
		return false;
	}

	public static bool PlayerRaidOnly(MapEvent mapEvent)
	{
		if (mapEvent != null && mapEvent.IsHideoutBattle)
		{
			return mapEvent.IsPlayerMapEvent;
		}
		return false;
	}

	public static bool TrackQuest(BountyQuest __instance)
	{
		if (AccessTools.Field(typeof(BountyQuest), "_bounty").GetValue(__instance) is BountyTarget bountyTarget)
		{
			return !bountyTarget.IsHideoutBounty;
		}
		return true;
	}

	public static void CleanQuestMarker(BountyTarget bounty)
	{
		BountyTarget bountyTarget = bounty;
		if (bountyTarget == null || !bountyTarget.IsHideoutBounty)
		{
			return;
		}
		BountyQuest associatedQuest = bounty.AssociatedQuest;
		if (associatedQuest != null && associatedQuest.IsOngoing)
		{
			Settlement settlement = Settlement.All.FirstOrDefault((Settlement s) => s.StringId == bounty.TargetSettlementId);
			if (settlement != null && bounty.AssociatedQuest.IsTracked(settlement))
			{
				bounty.AssociatedQuest.RemoveTrackedObject(settlement);
			}
		}
	}

	private static void Feed(MobileParty p)
	{
		if (p == null || !p.IsActive || p.Food >= Math.Max(20f, (float)p.MemberRoster.TotalManCount / 2f))
		{
			return;
		}
		ItemObject itemObject = MBObjectManager.Instance.GetObject<ItemObject>("grain");
		if (itemObject == null || !itemObject.IsFood)
		{
			itemObject = MBObjectManager.Instance.GetObjectTypeList<ItemObject>().FirstOrDefault((ItemObject i) => i.IsFood && !i.NotMerchandise) ?? MBObjectManager.Instance.GetObjectTypeList<ItemObject>().FirstOrDefault((ItemObject i) => i.IsFood);
		}
		if (itemObject != null)
		{
			p.ItemRoster.AddToCounts(itemObject, Math.Max(30, p.MemberRoster.TotalManCount));
		}
	}

	public static bool FeedPatrol(MobileParty party)
	{
		Feed(party);
		return false;
	}

	public static void HunterSpawn(MobileParty __result)
	{
		Feed(__result);
	}

	public static void HunterTick(ScoreBehavior __instance)
	{
		List<string> ids = AccessTools.Field(typeof(ScoreBehavior), "HunterIds").GetValue(__instance) as List<string>;
		if (ids == null)
		{
			return;
		}
		foreach (MobileParty item in MobileParty.All.Where((MobileParty p) => ids.Contains(p.StringId)))
		{
			Feed(item);
		}
	}

	public static void Repair(BountyHunterBehavior __instance)
	{
		try
		{
			RepairCore(__instance);
		}
		catch (Exception ex)
		{
			if (!errorReported)
			{
				errorReported = true;
				Debug.Print("[SC Bounty] Repair error: " + ex.Message);
			}
		}
	}

	private static void RepairCore(BountyHunterBehavior __instance)
	{
		List<BountyTarget> list = Entries(__instance);
		if (list == null)
		{
			return;
		}
		foreach (IGrouping<string, BountyTarget> item in (from g in list.Where((BountyTarget bountyTarget) => Open(bountyTarget) && !string.IsNullOrEmpty(Name(bountyTarget.TargetHero)) && (bountyTarget.IsPatrolBounty || bountyTarget.IsTavernBounty || bountyTarget.IsHideoutBounty || bountyTarget.IsInSettlementBounty || bountyTarget.IsAlleyBounty)).GroupBy((BountyTarget bountyTarget) => Name(bountyTarget.TargetHero), StringComparer.OrdinalIgnoreCase)
			where g.Count() > 1
			select g).ToList())
		{
			BountyTarget keeper = (from bountyTarget in item
				orderby bountyTarget.Status == BountyStatus.Captured descending, bountyTarget.AssociatedQuest?.IsOngoing ?? false descending, bountyTarget.IsTracked descending
				select bountyTarget).First();
			foreach (BountyTarget item2 in item.Where((BountyTarget bountyTarget) => bountyTarget != keeper && bountyTarget.Status == BountyStatus.Active).ToList())
			{
				MobileParty mobileParty = Party(item2);
				if (mobileParty?.MapEvent != null)
				{
					continue;
				}
				Hero targetHero = item2.TargetHero;
				if (targetHero == null || !targetHero.IsPrisoner)
				{
					item2.Status = BountyStatus.Expired;
					if (item2.IsTracked)
					{
						__instance.UntrackBounty(item2);
					}
					BountyQuest associatedQuest = item2.AssociatedQuest;
					if (associatedQuest != null && associatedQuest.IsOngoing)
					{
						item2.AssociatedQuest.CompleteBountyQuest(success: false);
					}
					if (item2.IsPatrolBounty && mobileParty != null && mobileParty.LeaderHero == item2.TargetHero && mobileParty != Party(keeper) && mobileParty.IsActive)
					{
						DestroyPartyAction.Apply(null, mobileParty);
					}
				}
			}
		}
		foreach (BountyTarget b in list.Where((BountyTarget bountyTarget) => Open(bountyTarget) && bountyTarget.Status == BountyStatus.Active).ToList())
		{
			if (b.IsHideoutBounty)
			{
				CleanQuestMarker(b);
				Hideout old = Hideout.All.FirstOrDefault((Hideout x) => x.Settlement.StringId == b.TargetSettlementId);
				if (old != null && !Ready(old) && MobileParty.MainParty?.MapEvent == null && MobileParty.MainParty?.CurrentSettlement != old.Settlement)
				{
					HashSet<string> used = new HashSet<string>(from x in list
						where x != b && Open(x) && x.IsHideoutBounty
						select x.TargetSettlementId);
					Hideout hideout = (from x in Hideout.All
						where Ready(x) && !used.Contains(x.Settlement.StringId)
						orderby x.Settlement.Position.Distance(old.Settlement.Position)
						select x).FirstOrDefault();
					if (hideout != null)
					{
						b.TargetSettlementId = hideout.Settlement.StringId;
						hideout.Settlement.IsVisible = true;
					}
				}
			}
			if (!b.IsPatrolBounty)
			{
				continue;
			}
			MobileParty p = Party(b);
			if (p == null || !p.IsActive || p.MapEvent != null || p.LeaderHero != b.TargetHero)
			{
				continue;
			}
			Feed(p);
			if (p.ActualClan != null && !p.ActualClan.IsBanditFaction && Name(b.TargetHero).Equals("Tor Vizsla's Enforcer", StringComparison.OrdinalIgnoreCase))
			{
				Clan clan = Clan.BanditFactions.FirstOrDefault((Clan c) => c.Culture == p.ActualClan.Culture) ?? Clan.BanditFactions.FirstOrDefault();
				if (clan != null)
				{
					b.TargetHero.Clan = clan;
					p.ActualClan = clan;
				}
			}
		}
	}
}
