using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using SandBox.CampaignBehaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.Behaviors;

internal sealed class SCSettlementGuardBehavior : CampaignBehaviorBase
{
	private static Harmony _patches;

	internal static void Install()
	{
		if (_patches != null)
		{
			return;
		}
		Harmony harmony = new Harmony("separatistcrisis.settlement.security");
		ConstructorInfo[] constructors = typeof(LocationCharacter).GetConstructors();
		foreach (ConstructorInfo constructorInfo in constructors)
		{
			ParameterInfo[] parameters = constructorInfo.GetParameters();
			if (parameters.Length > 2 && parameters[0].ParameterType == typeof(AgentData))
			{
				harmony.Patch(constructorInfo, new HarmonyMethod(typeof(SCSettlementGuardBehavior), "BeforeLocationCharacter"));
			}
		}
		MethodInfo methodInfo = AccessTools.Method(typeof(CommonVillagersCampaignBehavior), "AddVillageCenterCharacters");
		if (methodInfo == null)
		{
			throw new MissingMethodException("AddVillageCenterCharacters");
		}
		harmony.Patch(methodInfo, new HarmonyMethod(typeof(SCSettlementGuardBehavior), "ReserveVillageSlots"), new HarmonyMethod(typeof(SCSettlementGuardBehavior), "AddVillageSecurity"));
		_patches = harmony;
	}

	internal static string GuardId(string culture)
	{
		return culture switch
		{
			"republic" => "sc_guard_republic", 
			"separatist" => "sc_guard_separatist", 
			"new_mandalorians" => "sc_guard_mandalorian", 
			"hutt" => "sc_guard_hutt", 
			_ => null, 
		};
	}

	private static CharacterObject Guard(Settlement settlement)
	{
		string text = GuardId(SCMarketStockBehavior.MarketCulture(settlement));
		if (text != null)
		{
			return MBObjectManager.Instance.GetObject<CharacterObject>(text);
		}
		return null;
	}

	private static void BeforeLocationCharacter(AgentData __0, string __2)
	{
		if (__0 == null)
		{
			return;
		}
		BasicCharacterObject agentCharacter = __0.AgentCharacter;
		if ((agentCharacter == null || !agentCharacter.IsHero) && (!(__2 != "sp_guard") || !(__2 != "sp_guard_with_spear") || !(__2 != "sp_prison_guard")))
		{
			Settlement settlement = PlayerEncounter.LocationEncounter?.Settlement ?? Settlement.CurrentSettlement;
			CharacterObject characterObject = Guard(settlement);
			if (characterObject != null)
			{
				__0.Character(characterObject).Monster(FaceGen.GetMonsterWithSuffix(characterObject.Race, "_settlement")).Equipment(characterObject.Equipment.Clone())
					.TroopOrigin(new SimpleAgentOrigin(characterObject))
					.BodyProperties(characterObject.GetBodyProperties(characterObject.Equipment, __0.AgentEquipmentSeed));
			}
		}
	}

	public override void RegisterEvents()
	{
	}

	public override void SyncData(IDataStore dataStore)
	{
	}

	private static void ReserveVillageSlots(Settlement __0, Dictionary<string, int> __1, out int __state)
	{
		__state = 0;
		if (__0 != null && __0.IsVillage && Guard(__0) != null && !(CampaignMission.Current?.Location?.StringId != "village_center") && __1.TryGetValue("npc_common", out var value))
		{
			__state = Math.Min(2, Math.Max(0, value));
			__1["npc_common"] = value - __state;
		}
	}

	private static void AddVillageSecurity(Settlement __0, Dictionary<string, int> __1, int __state)
	{
		if (__state == 0)
		{
			return;
		}
		__1["npc_common"] += __state;
		Location location = CampaignMission.Current?.Location;
		CharacterObject guard = Guard(__0);
		if (location != null && guard != null)
		{
			location.AddLocationCharacters((CultureObject culture, LocationCharacter.CharacterRelations relation) =>
			{
				AgentData agentData = new AgentData(guard).Monster(FaceGen.GetMonsterWithSuffix(guard.Race, "_settlement")).Equipment(guard.Equipment.Clone()).TroopOrigin(new SimpleAgentOrigin(guard));
				return new LocationCharacter(agentData, SandBoxManager.Instance.AgentBehaviorManager.AddStandGuardBehaviors, "npc_common", fixedLocation: true, relation, null, useCivilianEquipment: false);
			}, __0.MapFaction.Culture, LocationCharacter.CharacterRelations.Neutral, __state);
		}
	}
}
