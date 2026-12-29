using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;

namespace SeparatistCrisis.Patches;

public static class SCEscortCaravanCompatibility
{
	public static void Install()
	{
		Type type = AccessTools.TypeByName("TaleWorlds.CampaignSystem.Issues.EscortMerchantCaravanIssueBehavior+EscortMerchantCaravanIssueQuest");
		if (type == null)
		{
			throw new InvalidOperationException("Escort caravan quest type unavailable");
		}
		Harmony harmony = new Harmony("sc.escort.caravan.compatibility");
		harmony.Patch(AccessTools.Method(type, "InitializeCaravanOnCreation"), null, null, new HarmonyMethod(typeof(SCEscortCaravanCompatibility), "InitialCaravanTranspiler"));
		harmony.Patch(AccessTools.Method(type, "ActivateBanditParty"), null, null, new HarmonyMethod(typeof(SCEscortCaravanCompatibility), "AmbushTranspiler"));
	}

	public static CharacterObject SelectGuard(IEnumerable<CharacterObject> candidates, Func<CharacterObject, bool> predicate, MobileParty party, Hero owner)
	{
		if (party != null && party.Party != null && party.Party.Owner != null)
		{
			CharacterObject characterObject = candidates.FirstOrDefault(predicate);
			if (characterObject != null)
			{
				return characterObject;
			}
		}
		CultureObject cultureObject = owner?.Culture;
		if (cultureObject != null)
		{
			if (cultureObject.CaravanMaster != null && !cultureObject.CaravanMaster.IsHero)
			{
				return cultureObject.CaravanMaster;
			}
			if (cultureObject.CaravanGuard != null && !cultureObject.CaravanGuard.IsHero)
			{
				return cultureObject.CaravanGuard;
			}
		}
		if (party != null && party.MemberRoster != null)
		{
			CharacterObject characterObject2 = null;
			for (int i = 0; i < party.MemberRoster.Count; i++)
			{
				CharacterObject characterAtIndex = party.MemberRoster.GetCharacterAtIndex(i);
				if (characterAtIndex != null && !characterAtIndex.IsHero && (characterObject2 == null || characterAtIndex.Level > characterObject2.Level))
				{
					characterObject2 = characterAtIndex;
				}
			}
			return characterObject2;
		}
		return null;
	}

	public static int AddGuardSafely(TroopRoster roster, CharacterObject troop, int count, bool insertAtFront, int woundedCount, int xp, bool removeDepleted, int index)
	{
		if (troop != null)
		{
			return roster.AddToCounts(troop, count, insertAtFront, woundedCount, xp, removeDepleted, index);
		}
		return 0;
	}

	public static bool IsValidTemplate(PartyTemplateObject template)
	{
		if (template == null || template.Stacks == null || template.Stacks.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < template.Stacks.Count; i++)
		{
			if (template.Stacks[i].Character == null)
			{
				return false;
			}
		}
		return true;
	}

	public static PartyTemplateObject SelectAmbusherTemplate(PartyTemplateObject vanilla, Clan clan)
	{
		if (clan != null && IsValidTemplate(clan.DefaultPartyTemplate))
		{
			return clan.DefaultPartyTemplate;
		}
		return vanilla;
	}

	public static void MoveEntry(CodeInstruction original, CodeInstruction inserted)
	{
		inserted.labels.AddRange(original.labels);
		original.labels.Clear();
		inserted.blocks.AddRange(original.blocks);
		original.blocks.Clear();
	}

	public static IEnumerable<CodeInstruction> InitialCaravanTranspiler(IEnumerable<CodeInstruction> instructions)
	{
		List<CodeInstruction> list = new List<CodeInstruction>(instructions);
		int num = -1;
		int num2 = -1;
		int num3 = 0;
		int num4 = 0;
		for (int i = 0; i < list.Count; i++)
		{
			MethodInfo methodInfo = list[i].operand as MethodInfo;
			if (!(methodInfo == null))
			{
				if (methodInfo.DeclaringType == typeof(Enumerable) && methodInfo.Name == "First" && methodInfo.IsGenericMethod && methodInfo.GetGenericArguments()[0] == typeof(CharacterObject) && methodInfo.GetParameters().Length == 2)
				{
					num = i;
					num3++;
				}
				if (methodInfo.DeclaringType == typeof(TroopRoster) && methodInfo.Name == "AddToCounts" && methodInfo.GetParameters().Length == 7)
				{
					num2 = i;
					num4++;
				}
			}
		}
		if (num3 != 1 || num4 != 1 || num2 <= num)
		{
			throw new InvalidOperationException("Escort caravan guard IL changed; patch not applied");
		}
		list[num2].opcode = OpCodes.Call;
		list[num2].operand = AccessTools.Method(typeof(SCEscortCaravanCompatibility), "AddGuardSafely");
		CodeInstruction codeInstruction = new CodeInstruction(OpCodes.Ldarg_1);
		MoveEntry(list[num], codeInstruction);
		list[num].opcode = OpCodes.Call;
		list[num].operand = AccessTools.Method(typeof(SCEscortCaravanCompatibility), "SelectGuard");
		list.Insert(num, codeInstruction);
		list.Insert(num + 1, new CodeInstruction(OpCodes.Ldarg_2));
		return list;
	}

	public static IEnumerable<CodeInstruction> AmbushTranspiler(IEnumerable<CodeInstruction> instructions)
	{
		List<CodeInstruction> list = new List<CodeInstruction>(instructions);
		int num = -1;
		int num2 = 0;
		for (int i = 0; i < list.Count - 5; i++)
		{
			if (!(list[i].operand is string) || (string)list[i].operand != "kingdom_hero_party_caravan_ambushers")
			{
				continue;
			}
			for (int j = i + 1; j < Math.Min(list.Count, i + 12); j++)
			{
				MethodInfo methodInfo = list[j].operand as MethodInfo;
				if (methodInfo != null && methodInfo.DeclaringType == typeof(Clan) && methodInfo.Name == "get_DefaultPartyTemplate" && j + 1 < list.Count && list[j + 1].opcode == OpCodes.Stloc_2)
				{
					num = j + 1;
					num2++;
				}
			}
		}
		if (num2 != 1)
		{
			throw new InvalidOperationException("Escort caravan ambusher IL changed; patch not applied");
		}
		CodeInstruction codeInstruction = new CodeInstruction(OpCodes.Ldloc_1);
		MoveEntry(list[num], codeInstruction);
		list.Insert(num, codeInstruction);
		list.Insert(num + 1, new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(SCEscortCaravanCompatibility), "SelectAmbusherTemplate")));
		return list;
	}
}
