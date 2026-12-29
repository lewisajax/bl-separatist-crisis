using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SCBountyScore;
using SeparatistCrisis.BountyHunting;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;

namespace SCAIBountyBoard;

public sealed class Board : CampaignBehaviorBase
{
	internal static FieldInfo ListField;

	private const string Tag = "sc_ai_wanted_";

	private List<string> collected = new List<string>();

	private double lastRefresh = -1000000.0;

	private bool syncing;

	private bool loggedError;

	private bool rewardV2;

	private static Board Current => Campaign.Current?.GetCampaignBehavior<Board>();

	private static ScoreBehavior Scores => Campaign.Current?.GetCampaignBehavior<ScoreBehavior>();

	private static BountyHunterBehavior NativeBoard => Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>();

	public override void SyncData(IDataStore store)
	{
		store.SyncData("sc_ai_wanted_claimed_v1", ref collected);
		store.SyncData("sc_ai_wanted_reward_v2", ref rewardV2);
		if (collected == null)
		{
			collected = new List<string>();
		}
	}

	public override void RegisterEvents()
	{
		CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, Daily);
	}

	private static List<BountyTarget> List(BountyHunterBehavior board)
	{
		return ListField?.GetValue(board) as List<BountyTarget>;
	}

	private static bool Ours(BountyTarget x)
	{
		if (x != null && !string.IsNullOrEmpty(x.TrackerId))
		{
			return x.TrackerId.StartsWith("sc_ai_wanted_", StringComparison.Ordinal);
		}
		return false;
	}

	private static int Tier(int score)
	{
		if (score < 1000)
		{
			return (score >= 500) ? 1 : 0;
		}
		return 2;
	}

	private static int Reward(int tier)
	{
		if (tier != 2)
		{
			return 6000;
		}
		return 12000;
	}

	private static bool Eligible(Hero h)
	{
		if (h != null && h.IsAlive && h.Age >= 18f && h != Hero.MainHero && h.Clan != Clan.PlayerClan && !h.IsPrisoner && h.PartyBelongedTo != null && h.PartyBelongedTo.IsActive)
		{
			return h.PartyBelongedTo.LeaderHero == h;
		}
		return false;
	}

	private int CollectedTier(Hero h)
	{
		if (h == null)
		{
			return 0;
		}
		string text = h.StringId + "|";
		if (!collected.Contains(text + "2"))
		{
			return collected.Contains(text + "1") ? 1 : 0;
		}
		return 2;
	}

	private void ResetClaim(Hero h)
	{
		string key = h.StringId + "|";
		collected.RemoveAll((string x) => x?.StartsWith(key, StringComparison.Ordinal) ?? false);
	}

	private void RecordClaim(Hero h, int tier)
	{
		if (h != null && tier > 0)
		{
			int num = Math.Max(tier, CollectedTier(h));
			ResetClaim(h);
			collected.Add(h.StringId + "|" + num);
		}
	}

	private void Daily()
	{
		Reconcile(NativeBoard, force: true);
	}

	public static void Refresh(BountyHunterBehavior __instance)
	{
		Current?.Reconcile(__instance, force: false);
	}

	public static void ScoreChanged(Hero hero, int value)
	{
		Board current = Current;
		if (current == null || hero == null || hero == Hero.MainHero || current.syncing)
		{
			return;
		}
		try
		{
			BountyHunterBehavior nativeBoard = NativeBoard;
			if (nativeBoard != null)
			{
				current.MigrateRewards(nativeBoard);
				current.Update(nativeBoard, hero, value);
			}
		}
		catch (Exception ex)
		{
			current.Error(ex);
		}
	}

	public static void BeforeTurnIn(BountyHunterBehavior __instance)
	{
		Board current = Current;
		if (current == null)
		{
			return;
		}
		try
		{
			current.MigrateRewards(__instance);
		}
		catch (Exception ex)
		{
			current.Error(ex);
		}
	}

	private void MigrateRewards(BountyHunterBehavior board)
	{
		if (rewardV2)
		{
			return;
		}
		List<BountyTarget> list = List(board);
		if (list == null)
		{
			return;
		}
		foreach (BountyTarget item in list)
		{
			if (Ours(item) && (item.Status == BountyStatus.Active || item.Status == BountyStatus.Captured))
			{
				if (item.BountyValue == 3000)
				{
					item.BountyValue = 6000;
				}
				else if (item.BountyValue == 6000)
				{
					item.BountyValue = 12000;
				}
			}
		}
		rewardV2 = true;
	}

	public static void TurnedIn(BountyHunterBehavior __instance, BountyTarget bounty)
	{
		if (bounty == null || bounty.Status != BountyStatus.Captured)
		{
			return;
		}
		Board current = Current;
		if (current == null || !Ours(bounty) || bounty.TargetHero == null)
		{
			return;
		}
		try
		{
			List<BountyTarget> list = List(__instance);
			if (list != null && !list.Contains(bounty))
			{
				current.RecordClaim(bounty.TargetHero, (bounty.BountyValue < 12000) ? 1 : 2);
			}
		}
		catch (Exception ex)
		{
			current.Error(ex);
		}
	}

	private void Error(Exception ex)
	{
		if (!loggedError)
		{
			loggedError = true;
			Debug.Print("[SC AI Bounty] Sync failure: " + ex);
		}
	}

	private void Reconcile(BountyHunterBehavior board, bool force)
	{
		if (board == null || Scores == null || syncing)
		{
			return;
		}
		double toHours = CampaignTime.Now.ToHours;
		if (!force && toHours >= lastRefresh && toHours - lastRefresh < 1.0)
		{
			return;
		}
		lastRefresh = toHours;
		syncing = true;
		try
		{
			List<BountyTarget> list = List(board);
			if (list == null)
			{
				return;
			}
			MigrateRewards(board);
			BountyTarget[] array = list.ToArray();
			foreach (BountyTarget bountyTarget in array)
			{
				if (!Ours(bountyTarget) || (bountyTarget.Status != BountyStatus.Active && bountyTarget.Status != BountyStatus.Captured))
				{
					continue;
				}
				Hero targetHero = bountyTarget.TargetHero;
				if (targetHero == null || !targetHero.IsAlive || targetHero.Clan == Clan.PlayerClan)
				{
					Expire(board, bountyTarget);
				}
				else if (bountyTarget.Status == BountyStatus.Captured)
				{
					if (MobileParty.MainParty == null || MobileParty.MainParty.PrisonRoster.GetTroopCount(targetHero.CharacterObject) <= 0)
					{
						Expire(board, bountyTarget);
					}
				}
				else if (Tier(Scores.GetScore(targetHero)) == 0)
				{
					ResetClaim(targetHero);
					Expire(board, bountyTarget);
				}
			}
			foreach (Hero item in Hero.AllAliveHeroes.ToList())
			{
				if (item != null && item != Hero.MainHero)
				{
					int score = Scores.GetScore(item);
					if (Tier(score) > 0 || CollectedTier(item) > 0)
					{
						Update(board, item, score);
					}
				}
			}
		}
		catch (Exception ex)
		{
			Error(ex);
		}
		finally
		{
			syncing = false;
		}
	}

	private void Expire(BountyHunterBehavior board, BountyTarget bounty)
	{
		bounty.Status = BountyStatus.Expired;
		if (bounty.IsTracked)
		{
			board.UntrackBounty(bounty);
		}
		bounty.AssociatedQuest?.CompleteBountyQuest(success: false);
	}

	private void Update(BountyHunterBehavior board, Hero hero, int score)
	{
		List<BountyTarget> list = List(board);
		if (list == null)
		{
			return;
		}
		int num = Tier(score);
		BountyTarget bountyTarget = list.FirstOrDefault((BountyTarget b) => b != null && b.TargetHero == hero && !b.IsPlayerBounty && (b.Status == BountyStatus.Active || b.Status == BountyStatus.Captured));
		if (num == 0)
		{
			ResetClaim(hero);
			if (Ours(bountyTarget) && bountyTarget.Status == BountyStatus.Active)
			{
				Expire(board, bountyTarget);
			}
		}
		else if (bountyTarget != null)
		{
			if (Ours(bountyTarget) && bountyTarget.Status == BountyStatus.Active)
			{
				bountyTarget.BountyValue = Reward(num);
				bountyTarget.Description = Describe(score);
				if (bountyTarget.IsExpired)
				{
					Expire(board, bountyTarget);
				}
			}
		}
		else if (num > CollectedTier(hero) && Eligible(hero))
		{
			int guardPartySize = Math.Max(0, hero.PartyBelongedTo.MemberRoster.TotalManCount - 1);
			BountyTarget bountyTarget2 = new BountyTarget(hero, Reward(num), guardPartySize, 30)
			{
				TrackerId = "sc_ai_wanted_" + Guid.NewGuid().ToString("N"),
				Description = Describe(score),
				FactionId = null,
				TargetFactionId = hero.MapFaction?.StringId
			};
			hero.IsKnownToPlayer = true;
			list.Add(bountyTarget2);
			Debug.Print("[SC AI Bounty] Posted " + hero.StringId + " at " + score + " for " + bountyTarget2.BountyValue + " credits; no party spawned.");
		}
	}

	private static string Describe(int score)
	{
		return "Galactic wanted notice. This commander has accumulated a bounty score of " + score + "/1000. Locate their existing party, defeat it and bring the commander in alive.";
	}
}
