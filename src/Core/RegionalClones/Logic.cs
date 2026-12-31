using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.RegionalClones
{
	public static class Logic
	{
		internal static readonly string[] Common = new string[6] { "sc_clone_fresh_recruit", "republic_clone_recruit", "republic_clone_trooper", "republic_clone_corporal", "republic_clone_sergeant", "republic_clone_veteran" };

		internal static readonly string[] Defence = new string[6] { "sc_republic_defence_volunteer", "sc_republic_defence_trooper", "sc_republic_defence_corporal", "sc_republic_defence_sergeant", "sc_republic_defence_veteran", "sc_republic_defence_officer" };

		internal static readonly Dictionary<string, string[]> Lines = new Dictionary<string, string[]>
		{
			{
				"212_battalion",
				new string[6] { "sc_212_fresh_recruit", "212_clone_airborne_recruit", "212_clone_airborne_trooper", "212_clone_airborne_corporal", "212_clone_airborne_sergeant", "212_clone_airborne_veteran" }
			},
			{
				"104_battalion",
				new string[6] { "sc_104_fresh_recruit", "104_clone_flame_trooper_recruit", "104_clone_flame_trooper", "104_clone_flame_trooper_corporal", "104_clone_flame_trooper_sergeant", "104_clone_flame_trooper_veteran" }
			},
			{
				"327_star",
				new string[6] { "sc_327_fresh_recruit", "327_clone_barc_recruit", "327_clone_barc_trooper", "327_clone_barc_corporal", "327_clone_barc_sergeant", "327_clone_barc_veteran" }
			},
			{
				"9_assault",
				new string[6] { "sc_9_fresh_recruit", "9_clone_arf_recruit", "9_clone_arf_trooper", "9_clone_arf_corporal", "9_clone_arf_walker_sergeant", "9_clone_arf_veteran" }
			},
			{
				"21_nova",
				new string[5] { "21_galactic_marine_recruit", "21_galactic_marine_trooper", "21_galactic_marine_corporal", "21_galactic_marine_sergeant", "21_galactic_marine_veteran" }
			},
			{
				"501_legion",
				new string[6] { "sc_501_recruit", "sc_501_trooper", "sc_501_corporal", "sc_501_sergeant", "sc_501_veteran", "sc_501_elite" }
			},
			{
				"91_recon",
				new string[6] { "sc_91_recruit", "sc_91_trooper", "sc_91_corporal", "sc_91_sergeant", "sc_91_veteran", "sc_91_elite" }
			},
			{
				"kamino",
				new string[6] { "sc_kamino_recruit", "sc_kamino_trooper", "sc_kamino_corporal", "sc_kamino_sergeant", "sc_kamino_veteran", "sc_kamino_elite" }
			}
		};

		internal static readonly Dictionary<string, string> Worlds = new Dictionary<string, string>
		{
			{ "town_GR_IT1", "212_battalion" },
			{ "town_GR_DO1", "104_battalion" },
			{ "town_GR1", "501_legion" },
			{ "town_GR4", "327_star" },
			{ "town_GR_AD1", "21_nova" },
			{ "town_GR_TR1", "9_assault" },
			{ "town_GR_CH1", "91_recon" },
			{ "town_GR_GA1", "kamino" }
		};

		private static readonly MethodInfo Market = AccessTools.Method(AccessTools.TypeByName("SeparatistCrisis.Behaviors.SCMarketStockBehavior"), "MarketCulture", (Type[])null, (Type[])null);

		private static readonly MethodInfo Managed = AccessTools.Method(AccessTools.TypeByName("SeparatistCrisis.Behaviors.SCRecruitmentPools"), "IsManaged", (Type[])null, (Type[])null);

		internal static CharacterObject At(string[] ids, int tier)
		{
			CharacterObject characterObject = null;
			foreach (string objectName in ids)
			{
				CharacterObject characterObject2 = MBObjectManager.Instance.GetObject<CharacterObject>(objectName);
				if (characterObject2 != null)
				{
					if (characterObject == null)
					{
						characterObject = characterObject2;
					}
					if (characterObject2.Tier <= tier && (characterObject.Tier > tier || characterObject2.Tier >= characterObject.Tier))
					{
						characterObject = characterObject2;
					}
				}
			}
			return characterObject;
		}

		private static bool Republic(Settlement settlement)
		{
			if (settlement != null && Market != null)
			{
				return (string)Market.Invoke(null, new object[1] { settlement }) == "republic";
			}
			return false;
		}

		public static void Volunteer(Hero sellerHero, ref CharacterObject __result)
		{
			string[] array = EliteRules.SettlementRegular(sellerHero?.CurrentSettlement);
			CharacterObject characterObject = ((array == null) ? null : At(array, 1));
			if (characterObject != null)
			{
				__result = characterObject;
			}
		}

		public static bool Refresh(Settlement settlement)
		{
			if (settlement == null || (!settlement.IsVillage && !settlement.IsTown))
			{
				return true;
			}
			string[] array = EliteRules.SettlementRegular(settlement);
			if (array == null)
			{
				return true;
			}
			foreach (Hero notable in settlement.Notables)
			{
				CharacterObject[] array2 = notable?.VolunteerTypes;
				if (array2 == null)
				{
					continue;
				}
				for (int i = 0; i < array2.Length; i++)
				{
					CharacterObject characterObject = array2[i];
					if (characterObject != null && !characterObject.IsHero)
					{
						CharacterObject characterObject2 = At(array, characterObject.Tier);
						if (characterObject2 != null)
						{
							array2[i] = characterObject2;
						}
					}
				}
			}
			return false;
		}

		internal static string ClanKey(Hero hero)
		{
			return hero?.Clan?.Culture?.StringId;
		}

		public static bool Skin(AgentBuildData agentBuildData)
		{
			if (agentBuildData == null || agentBuildData.AgentOrigin == null)
			{
				return false;
			}
			BasicCharacterObject agentCharacter = agentBuildData.AgentCharacter;
			if (agentCharacter == null || !Common.Contains(agentCharacter.StringId))
			{
				return true;
			}
			if (agentBuildData.AgentCivilianEquipment)
			{
				return false;
			}
			CharacterObject characterObject = agentBuildData.AgentOrigin.BattleCombatant?.General as CharacterObject;
			if (characterObject == null)
			{
				characterObject = agentBuildData.AgentTeam?.Leader?.Character as CharacterObject;
			}
			if (ClanKey(characterObject?.HeroObject) != "501_legion")
			{
				return false;
			}
			Equipment equipment = (agentBuildData.AgentOverridenSpawnEquipment ?? agentCharacter.FirstBattleEquipment)?.Clone();
			if (equipment == null)
			{
				return false;
			}
			EquipmentIndex[] array = new EquipmentIndex[5]
			{
				EquipmentIndex.NumAllWeaponSlots,
				EquipmentIndex.Body,
				EquipmentIndex.Cape,
				EquipmentIndex.Gloves,
				EquipmentIndex.Leg
			};
			string[] array2 = new string[5] { "helmet", "armor", "pauldrons", "gauntlets", "boots" };
			for (int i = 0; i < array.Length; i++)
			{
				EquipmentElement equipmentElement = equipment[array[i]];
				if (equipmentElement.Item == null)
				{
					continue;
				}
				string stringId = equipmentElement.Item.StringId;
				string text = "p1_clone_" + array2[i] + "_trooper";
				if (!(stringId != text) || !(stringId != text + "_sc_damaged"))
				{
					ItemObject itemObject = MBObjectManager.Instance.GetObject<ItemObject>("sc_501_skin_" + stringId);
					if (itemObject != null)
					{
						equipment[array[i]] = new EquipmentElement(itemObject, equipmentElement.ItemModifier, equipmentElement.CosmeticItem, equipmentElement.IsQuestItem);
					}
				}
			}
			agentBuildData.Equipment(equipment);
			return false;
		}
	}
}
