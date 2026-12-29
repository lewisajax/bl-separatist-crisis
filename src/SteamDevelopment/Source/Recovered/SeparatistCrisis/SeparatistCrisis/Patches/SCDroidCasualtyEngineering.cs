using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using Helpers;
using SandBox;
using SandBox.Missions.MissionLogics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions;

namespace SeparatistCrisis.Patches;

public static class SCDroidCasualtyEngineering
{
	public static bool IsDroid(CharacterObject character)
	{
		if (character == null)
		{
			return false;
		}
		int race = character.Race;
		if (race <= 0)
		{
			return false;
		}
		if (race != TaleWorlds.Core.FaceGen.GetRaceOrDefault("b1_droid") && race != TaleWorlds.Core.FaceGen.GetRaceOrDefault("b2_droid") && race != TaleWorlds.Core.FaceGen.GetRaceOrDefault("bx_droid") && race != TaleWorlds.Core.FaceGen.GetRaceOrDefault("mg_droid"))
		{
			return race == TaleWorlds.Core.FaceGen.GetRaceOrDefault("dka_droideka");
		}
		return true;
	}

	public static float SurvivalDenominator(int level, float engineeringEffect, bool playerBattle)
	{
		return 1f + engineeringEffect * (playerBattle ? 1f : 0.25f) + 0.02f * (float)level;
	}

	public static float SurvivalFromDenominator(float denominator, float deathMultiplier)
	{
		if (denominator <= 0f)
		{
			return 0f;
		}
		float val = 1f / denominator * deathMultiplier;
		return 1f - Math.Min(1f, Math.Max(0f, val));
	}

	public static bool SurvivalPrefix(PartyBase party, CharacterObject character, DamageTypes damageType, bool canDamageKillEvenIfBlunt, ref float __result)
	{
		if (!UsesEngineeringCasualties(character) || party == null || party.MobileParty == null)
		{
			return true;
		}
		if ((damageType == DamageTypes.Blunt && !canDamageKillEvenIfBlunt) || (character.IsHero && CampaignOptions.BattleDeath == CampaignOptions.Difficulty.VeryEasy) || (character.IsPlayerCharacter && CampaignOptions.BattleDeath == CampaignOptions.Difficulty.Easy))
		{
			__result = 1f;
			return false;
		}
		MobileParty mobileParty = party.MobileParty;
		Hero effectiveRoleHolder = mobileParty.GetEffectiveRoleHolder(PartyRole.Engineer);
		int skillLevel = ((effectiveRoleHolder == null) ? SkillHelper.GetEffectivePartyLeaderForSkill(party) : effectiveRoleHolder.CharacterObject)?.GetSkillValue(DefaultSkills.Engineering) ?? 0;
		float skillEffectValue = DefaultSkillEffects.SurgeonSurvivalBonus.GetSkillEffectValue(skillLevel);
		bool playerBattle = mobileParty.MapEvent != null && mobileParty.MapEvent.IsPlayerMapEvent;
		float num = SurvivalDenominator(character.Level, skillEffectValue, playerBattle);
		float num2 = 1f;
		if (character.IsHero)
		{
			num += character.GetTotalArmorSum() * 0.01f - character.Age * 0.01f;
			num *= 51f;
			if (character.HeroObject != null && character.HeroObject.Clan == Clan.PlayerClan)
			{
				num2 += Campaign.Current.Models.DifficultyModel.GetClanMemberDeathChanceMultiplier();
			}
		}
		__result = SurvivalFromDenominator(num, num2);
		return false;
	}

	public static void AwardEngineeringXp(MobileParty party, bool success, int tier)
	{
		party?.EffectiveEngineer?.AddSkillXp(DefaultSkills.Engineering, (success ? 10f : 5f) * (float)Math.Max(0, tier));
	}

	public static void SimulationCasualtyXp(MobileParty party, bool success, int tier, CharacterObject casualty, bool ownerParty)
	{
		if (!UsesEngineeringCasualties(casualty))
		{
			SkillLevelingManager.OnSurgeryApplied(party, success, tier);
		}
		else if (ownerParty)
		{
			AwardEngineeringXp(party, success, tier);
		}
	}

	public static bool BattleCasualtyXpPrefix(Agent agent, bool usedSurgery)
	{
		CharacterObject characterObject = ((agent == null) ? null : (agent.Character as CharacterObject));
		if (!UsesEngineeringCasualties(characterObject))
		{
			return true;
		}
		if (!usedSurgery || Mission.Current == null)
		{
			return false;
		}
		CampaignAgentComponent component = agent.GetComponent<CampaignAgentComponent>();
		MobileParty mobileParty = ((component == null || component.OwnerParty == null) ? null : component.OwnerParty.MobileParty);
		Hero hero = mobileParty?.EffectiveEngineer;
		if (hero == null)
		{
			return false;
		}
		AgentReadOnlyList agents = Mission.Current.Agents;
		for (int i = 0; i < agents.Count; i++)
		{
			Agent agent2 = agents[i];
			if (agent2 != null && agent2.Character == hero.CharacterObject && agent2.IsActive())
			{
				AwardEngineeringXp(mobileParty, success: true, characterObject.Tier);
				break;
			}
		}
		return false;
	}

	public static IEnumerable<CodeInstruction> SimulationXpTranspiler(IEnumerable<CodeInstruction> instructions)
	{
		List<CodeInstruction> list = new List<CodeInstruction>(instructions);
		List<int> list2 = new List<int>();
		for (int i = 0; i < list.Count; i++)
		{
			MethodInfo methodInfo = list[i].operand as MethodInfo;
			if (methodInfo != null && methodInfo.DeclaringType == typeof(SkillLevelingManager) && methodInfo.Name == "OnSurgeryApplied")
			{
				list2.Add(i);
			}
		}
		if (list2.Count != 4)
		{
			throw new InvalidOperationException("Simulation casualty XP IL changed");
		}
		FieldInfo fieldInfo = AccessTools.Field(typeof(MapEventSide), "_selectedSimulationTroop");
		MethodInfo methodInfo2 = AccessTools.Method(typeof(SCDroidCasualtyEngineering), "SimulationCasualtyXp");
		if (fieldInfo == null || methodInfo2 == null)
		{
			throw new InvalidOperationException("Missing simulation casualty metadata");
		}
		for (int num = list2.Count - 1; num >= 0; num--)
		{
			int num2 = list2[num];
			CodeInstruction codeInstruction = new CodeInstruction(OpCodes.Ldarg_0);
			codeInstruction.labels.AddRange(list[num2].labels);
			list[num2].labels.Clear();
			codeInstruction.blocks.AddRange(list[num2].blocks);
			list[num2].blocks.Clear();
			list[num2].opcode = OpCodes.Call;
			list[num2].operand = methodInfo2;
			list.Insert(num2, codeInstruction);
			list.Insert(num2 + 1, new CodeInstruction(OpCodes.Ldfld, fieldInfo));
			list.Insert(num2 + 2, new CodeInstruction((num % 2 == 0) ? OpCodes.Ldc_I4_1 : OpCodes.Ldc_I4_0));
		}
		return list;
	}

	public static void Install()
	{
		Harmony harmony = new Harmony("sc.droid.casualty.engineering");
		harmony.Patch(AccessTools.Method(typeof(DefaultPartyHealingModel), "GetSurvivalChance"), new HarmonyMethod(typeof(SCDroidCasualtyEngineering), "SurvivalPrefix"));
		harmony.Patch(AccessTools.Method(typeof(MapEventSide), "ApplySimulationDamageToSelectedTroop"), null, null, new HarmonyMethod(typeof(SCDroidCasualtyEngineering), "SimulationXpTranspiler"));
		harmony.Patch(AccessTools.Method(typeof(BattleSurgeonLogic), "OnGetAgentState"), new HarmonyMethod(typeof(SCDroidCasualtyEngineering), "BattleCasualtyXpPrefix"));
	}

	public static bool UsesEngineeringCasualties(CharacterObject character)
	{
		if (IsDroid(character))
		{
			return true;
		}
		return SCVehicleCasualtyTypes.IsVehicleUnit(character);
	}
}
