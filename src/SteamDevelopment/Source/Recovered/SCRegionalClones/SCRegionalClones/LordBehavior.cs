using System;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Library;

namespace SCRegionalClones;

public sealed class LordBehavior : CampaignBehaviorBase
{
	public override void RegisterEvents()
	{
		CampaignEvents.DailyTickPartyEvent.AddNonSerializedListener(this, Daily);
	}

	public override void SyncData(IDataStore dataStore)
	{
	}

	private void Daily(MobileParty party)
	{
		if (party == null || party == MobileParty.MainParty || !party.IsLordParty || party.LeaderHero == null || party.MapEvent != null || party.IsDisbanding || party.Party.IsStarving)
		{
			return;
		}
		string text = Logic.ClanKey(party.LeaderHero);
		string[] array = EliteRules.AiLine(party.LeaderHero.Clan);
		string[] array2 = EliteRules.Regular(text);
		if (text == null || array == null || array2 == null)
		{
			return;
		}
		TroopRoster memberRoster = party.MemberRoster;
		if (memberRoster == null)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		MBList<TroopRosterElement> troopRoster = memberRoster.GetTroopRoster();
		foreach (TroopRosterElement item in troopRoster)
		{
			if (item.Character != null)
			{
				if (EliteRules.AiOwn(party.LeaderHero.Clan, item.Character))
				{
					num2 += item.Number;
				}
				else if (Enumerable.Contains(array2, item.Character.StringId))
				{
					num += item.Number;
				}
			}
		}
		if (num2 >= Math.Max(1, (num + num2) / 5))
		{
			return;
		}
		foreach (TroopRosterElement item2 in troopRoster)
		{
			if (item2.Character != null && Enumerable.Contains(array2, item2.Character.StringId) && item2.Number > item2.WoundedNumber && item2.Xp == 0)
			{
				CharacterObject characterObject = Logic.At(array, item2.Character.Tier);
				if (characterObject != null && characterObject.Tier == item2.Character.Tier)
				{
					memberRoster.AddToCounts(item2.Character, -1);
					memberRoster.AddToCounts(characterObject, 1);
					return;
				}
			}
		}
		CharacterObject characterObject2 = Logic.At(array, 1);
		if (characterObject2 != null && !party.IsDisbanding && !party.Party.IsStarving && party.Party.NumberOfAllMembers < party.Party.PartySizeLimit)
		{
			int num3 = Math.Max(1, Campaign.Current.Models.PartyWageModel.GetTroopRecruitmentCost(characterObject2, party.LeaderHero).RoundedResultNumber);
			if (party.PartyTradeGold >= num3 && party.GetAvailableWageBudget() >= Campaign.Current.Models.PartyWageModel.GetCharacterWage(characterObject2))
			{
				memberRoster.AddToCounts(characterObject2, 1);
				GiveGoldAction.ApplyBetweenCharacters(party.LeaderHero, null, num3);
			}
		}
	}
}
