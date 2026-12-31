using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using Helpers;
using SeparatistCrisis.BountyHunting;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace SeparatistCrisis.RegionalClones
{
	internal static class BountyAndServiceFix
	{
		internal static BountyHunterBehavior Bounties => Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>();

		private static CampaignLifeBehavior Service => Campaign.Current?.GetCampaignBehavior<CampaignLifeBehavior>();

		private static bool Spawned(BountyTarget b)
		{
			if (b != null && !b.IsPlayerBounty && !string.IsNullOrEmpty(b.GangPartyId) && !b.IsHideoutBounty && !b.IsAlleyBounty && !b.IsInSettlementBounty)
			{
				return !b.IsTavernBounty;
			}
			return false;
		}

		internal static BountyTarget Accepted(Hero h)
		{
			if (h != null)
			{
				return Bounties?.GetActiveBounties().FirstOrDefault((BountyTarget b) => Spawned(b) && b.TargetHero == h && b.AssociatedQuest != null && !b.IsExpired);
			}
			return null;
		}

		private static BountyTarget AcceptedParty(PartyBase p)
		{
			if (p?.MobileParty != null)
			{
				return Bounties?.GetActiveBounties().FirstOrDefault((BountyTarget b) => Spawned(b) && b.GangPartyId == p.MobileParty.StringId && b.AssociatedQuest != null && !b.IsExpired);
			}
			return null;
		}

		internal static void Install()
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Expected Obj, but got Unknown
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected Obj, but got Unknown
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Expected Obj, but got Unknown
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected Obj, but got Unknown
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Expected Obj, but got Unknown
			//IL_00aa: Expected Obj, but got Unknown
			HunterSupplyIntegrity.Install();
			Harmony val = new Harmony("sc.bounty.service.capture.20261226");
			Patch(val, typeof(BeHostileAction), "ApplyEncounterHostileAction", "NoFactionWar");
			Patch(val, typeof(MenuHelper), "CheckEnemyAttackableHonorably", "AllowWarrant");
			Patch(val, typeof(BountyHunterBehavior), "ProcessGangBountyOutcome", "GangOutcome");
			Patch(val, typeof(BountyHunterBehavior), "HandleBountyTargetCapturedInBattle", "CaptureDialogue");
			Patch(val, typeof(PlayerEncounter), "DoLootInventory", "LimitedLoot");
			Patch(val, typeof(PlayerEncounter), "DoLootMembersAndPrisonersOfParty", "NoRegularRecruitLoot");
		}

		private static void Patch(Harmony h, Type t, string target, string prefix)
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Expected Obj, but got Unknown
			MethodInfo methodInfo = AccessTools.Method(t, target, (Type[])null, (Type[])null);
			if (methodInfo != null)
			{
				h.Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(BountyAndServiceFix), prefix, (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
		}

		private static bool IsWarrantBattle(PartyBase target)
		{
			MapEvent playerMapEvent = MapEvent.PlayerMapEvent;
			if (playerMapEvent != null && playerMapEvent.IsFieldBattle && AcceptedParty(target) != null && playerMapEvent.InvolvedParties.Contains(target))
			{
				return target.Side == PartyBase.MainParty.OpponentSide;
			}
			return false;
		}

		public static bool NoFactionWar(PartyBase attackerParty, PartyBase defenderParty)
		{
			if (attackerParty == PartyBase.MainParty)
			{
				if (!IsWarrantBattle(defenderParty))
				{
					CampaignLifeBehavior service = Service;
					if (service == null)
					{
						return true;
					}
					return !service.IsServiceBattle(PlayerEncounter.Battle);
				}
				return false;
			}
			return true;
		}

		public static bool AllowWarrant()
		{
			if (!IsWarrantBattle(PlayerEncounter.EncounteredParty))
			{
				CampaignLifeBehavior service = Service;
				if (service == null)
				{
					return true;
				}
				return !service.IsServiceBattle(PlayerEncounter.Battle);
			}
			return false;
		}

		private static bool PlayerWon(MapEvent e)
		{
			if (e != null && e.WinningSide != BattleSideEnum.None)
			{
				return e.PartiesOnSide(e.WinningSide).Any((MapEventParty p) => p.Party == PartyBase.MainParty);
			}
			return false;
		}

		private static bool Capture(BountyHunterBehavior behavior, BountyTarget b)
		{
			Hero targetHero = b.TargetHero;
			if (targetHero == null || targetHero == Hero.MainHero || targetHero.IsDead || targetHero.PartyBelongedTo == MobileParty.MainParty)
			{
				return false;
			}
			TroopRoster prisonRoster = MobileParty.MainParty.PrisonRoster;
			if (prisonRoster.GetTroopCount(targetHero.CharacterObject) <= 0)
			{
				if (targetHero.IsPrisoner)
				{
					return false;
				}
				TakePrisonerAction.Apply(PartyBase.MainParty, targetHero);
			}
			if (!targetHero.IsPrisoner || prisonRoster.GetTroopCount(targetHero.CharacterObject) <= 0)
			{
				return false;
			}
			if (b.Status != BountyStatus.Captured)
			{
				b.Status = BountyStatus.Captured;
				behavior.UntrackBounty(b);
				b.AssociatedQuest?.NotifyBountyCaptured();
				InformationManager.DisplayMessage(new InformationMessage("Bounty captured: " + targetHero.Name?.ToString() + ". Return to the bounty board."));
			}
			return true;
		}

		public static bool GangOutcome(BountyHunterBehavior __instance, MapEvent mapEvent)
		{
			if (!PlayerWon(mapEvent) || mapEvent.DefeatedSide == BattleSideEnum.None)
			{
				return false;
			}
			HashSet<string> defeated = new HashSet<string>(from x in mapEvent.PartiesOnSide(mapEvent.DefeatedSide)
				select x.Party?.MobileParty?.StringId into x
				where !string.IsNullOrEmpty(x)
				select x);
			foreach (BountyTarget item in (from x in __instance.GetActiveBounties()
				where Spawned(x) && defeated.Contains(x.GangPartyId)
				select x).ToList())
			{
				try
				{
					Capture(__instance, item);
				}
				catch (Exception)
				{
				}
			}
			return false;
		}

		public static bool CaptureDialogue(BountyHunterBehavior __instance, Hero hero)
		{
			BountyTarget b = Accepted(hero);
			MapEvent playerMapEvent = MapEvent.PlayerMapEvent;
			if (b == null || !PlayerWon(playerMapEvent) || playerMapEvent.DefeatedSide == BattleSideEnum.None || !playerMapEvent.PartiesOnSide(playerMapEvent.DefeatedSide).Any((MapEventParty x) => x.Party?.MobileParty?.StringId == b.GangPartyId))
			{
				return true;
			}
			try
			{
				if (Capture(__instance, b))
				{
					return false;
				}
			}
			catch (Exception)
			{
			}
			return true;
		}

		public static void LimitedLoot(PlayerEncounter __instance)
		{
			CampaignLifeBehavior service = Service;
			if (service == null || !service.IsServiceBattle(PlayerEncounter.Battle))
			{
				return;
			}
			ItemRoster roster = __instance.RosterToReceiveLootItems;
			List<ItemRosterElement> list = (from i in Enumerable.Range(0, roster.Count)
				select roster.GetElementCopyAtIndex(i) into x
				orderby x.EquipmentElement.Item?.Value ?? int.MaxValue
				select x).ToList();
			int num = 3;
			foreach (ItemRosterElement item in list)
			{
				int num2 = Math.Min(num, item.Amount);
				num -= num2;
				if (item.Amount > num2)
				{
					roster.AddToCounts(item.EquipmentElement, num2 - item.Amount);
				}
			}
			if (roster.Count != 0)
			{
				return;
			}
			MapEvent battle = PlayerEncounter.Battle;
			if (!PlayerWon(battle) || battle.DefeatedSide == BattleSideEnum.None)
			{
				return;
			}
			foreach (TroopRosterElement item2 in (from x in battle.PartiesOnSide(battle.DefeatedSide).SelectMany((MapEventParty p) => p.DiedInBattle.GetTroopRoster().Concat(p.WoundedInBattle.GetTroopRoster()))
				where x.Character != null && !x.Character.IsHero && x.Number > 0
				select x).ToList().Take(5))
			{
				EquipmentElement lootedItemFromTroop = Campaign.Current.Models.BattleRewardModel.GetLootedItemFromTroop(item2.Character, 350f);
				if (lootedItemFromTroop.Item != null && lootedItemFromTroop.Item.Value <= 700)
				{
					roster.AddToCounts(lootedItemFromTroop, 1);
					break;
				}
			}
		}

		public static void NoRegularRecruitLoot(PlayerEncounter __instance)
		{
			CampaignLifeBehavior service = Service;
			if (service == null || !service.HasServiceContract)
			{
				return;
			}
			TroopRoster rosterToReceiveLootMembers = __instance.RosterToReceiveLootMembers;
			foreach (TroopRosterElement item in (from x in rosterToReceiveLootMembers.GetTroopRoster()
				where x.Character != null && !x.Character.IsHero && x.Number > 0
				select x).ToList())
			{
				rosterToReceiveLootMembers.AddToCounts(item.Character, -item.Number, insertAtFront: false, -item.WoundedNumber, -item.Xp);
			}
		}
	}
}
