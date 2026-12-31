using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Pages;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Selector;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.ViewModelCollection.FaceGenerator;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.SiegeDefence
{
	internal static class RaceCompanions
	{
		private static readonly EquipmentIndex[] DroidSlots = new EquipmentIndex[5]
		{
			EquipmentIndex.NumAllWeaponSlots,
			EquipmentIndex.Body,
			EquipmentIndex.Leg,
			EquipmentIndex.Gloves,
			EquipmentIndex.Cape
		};

		private static int B1 => TaleWorlds.Core.FaceGen.GetRaceOrDefault("b1_droid");

		private static int B2 => TaleWorlds.Core.FaceGen.GetRaceOrDefault("b2_droid");

		private static int Dka => TaleWorlds.Core.FaceGen.GetRaceOrDefault("dka_droideka");

		private static bool Droid(int race)
		{
			if (race > 0)
			{
				if (race != B1)
				{
					return race == B2;
				}
				return true;
			}
			return false;
		}

		private static string Head(int race)
		{
			if (race != B1)
			{
				return "swsc_b2_head_cover";
			}
			return "b1_droid_head_factory_new";
		}

		private static bool Named(CharacterObject t)
		{
			return t?.StringId.StartsWith("sc_companion_", StringComparison.Ordinal) ?? false;
		}

		private static bool Blocked(int race)
		{
			if (race < 0)
			{
				return true;
			}
			if (race != TaleWorlds.Core.FaceGen.GetRaceOrDefault("human") && race != B1)
			{
				return race != B2;
			}
			return false;
		}

		internal static void Install()
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected Obj, but got Unknown
			Harmony h = new Harmony("sc.v16.race.companions");
			Patch(h, AccessTools.Method(typeof(FaceGenVM), "Refresh", new Type[1] { typeof(bool) }, (Type[])null), null, "FilterRace");
			Patch(h, AccessTools.Method(typeof(FaceGenVM), "OnSelectRace", (Type[])null, (Type[])null), "GuardRace", null);
			Patch(h, AccessTools.Method(typeof(AgentVisuals), "Create", new Type[5]
			{
				typeof(AgentVisualsData),
				typeof(string),
				typeof(bool),
				typeof(bool),
				typeof(bool)
			}, (Type[])null), "PreviewHead", null);
			Patch(h, AccessTools.Method(typeof(AgentVisuals), "Refresh", new Type[3]
			{
				typeof(bool),
				typeof(AgentVisualsData),
				typeof(bool)
			}, (Type[])null), "PreviewRefresh", null);
			Patch(h, AccessTools.Method(typeof(Mission), "SpawnAgent", new Type[4]
			{
				typeof(AgentBuildData),
				typeof(bool),
				typeof(Equipment),
				typeof(ItemObject)
			}, (Type[])null), "SpawnDroidHero", null);
			Patch(h, AccessTools.Method(typeof(EncyclopediaHeroPageVM), "Refresh", (Type[])null, (Type[])null), "EncyclopediaTrace", null);
			Patch(h, AccessTools.Method(typeof(BodyGenerator), "SaveCurrentCharacter", (Type[])null, (Type[])null), null, "SaveHead");
			Patch(h, AccessTools.Method(typeof(CompanionsCampaignBehavior), "GetCompanionTemplateToSpawn", (Type[])null, (Type[])null), null, "Unique");
			Patch(h, AccessTools.Method(typeof(HeroCreator), "CreateSpecialHero", (Type[])null, (Type[])null), null, "NameHero");
			DroidCreationFinal.InstallRaceVisualGuards();
		}

		private static void Patch(Harmony h, MethodBase? target, string? prefix, string? postfix)
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				if (!(target == null))
				{
					h.Patch(target, (prefix == null) ? ((HarmonyMethod)null) : new HarmonyMethod(typeof(RaceCompanions), prefix, (Type[])null), (postfix == null) ? ((HarmonyMethod)null) : new HarmonyMethod(typeof(RaceCompanions), postfix, (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
				}
			}
			catch (Exception ex)
			{
				Hooks.Log("Race/companion hook failed: " + (prefix ?? postfix) + ": " + ex.Message);
			}
		}

		public static void FilterRace(FaceGenVM __instance, bool ____openedFromMultiplayer)
		{
			if (____openedFromMultiplayer)
			{
				return;
			}
			SelectorVM<SelectorItemVM> raceSelector = __instance.RaceSelector;
			if (raceSelector == null)
			{
				return;
			}
			for (int i = 0; i < raceSelector.ItemList.Count; i++)
			{
				if (Blocked(i))
				{
					raceSelector.ItemList[i].CanBeSelected = false;
				}
			}
		}

		public static bool GuardRace(SelectorVM<SelectorItemVM> s, int ____selectedRace, bool ____openedFromMultiplayer)
		{
			if (____openedFromMultiplayer || !Blocked(s.SelectedIndex))
			{
				return true;
			}
			if (s.SelectedIndex != ____selectedRace)
			{
				int num = ____selectedRace;
				if (num < 0 || num >= s.ItemList.Count || Blocked(num))
				{
					num = Enumerable.Range(0, s.ItemList.Count).FirstOrDefault((int i) => !Blocked(i) && s.ItemList[i].CanBeSelected);
				}
				s.SelectedIndex = num;
			}
			return false;
		}

		private static void SetHead(Equipment e, int race)
		{
			if (e == null || !Droid(race))
			{
				return;
			}
			ItemObject item = e[EquipmentIndex.NumAllWeaponSlots].Item;
			if (item != null)
			{
				bool flag;
				if (race != B1)
				{
					flag = item.StringId.StartsWith("swsc_b2_head_cover");
				}
				else
				{
					if (item.StringId.StartsWith("b1_droid_head_"))
					{
						return;
					}
					if (!item.StringId.StartsWith("sc_b1_"))
					{
						goto IL_0074;
					}
					flag = item.StringId.Contains("_head");
				}
				if (flag)
				{
					return;
				}
			}
			goto IL_0074;
			IL_0074:
			ItemObject itemObject = MBObjectManager.Instance.GetObject<ItemObject>(Head(race));
			if (itemObject != null)
			{
				e[EquipmentIndex.NumAllWeaponSlots] = new EquipmentElement(itemObject);
			}
		}

		private static void SetArmor(Equipment e, int race, EquipmentIndex slot, string? fallback)
		{
			ItemObject item = e[slot].Item;
			if (item != null)
			{
				string stringId = item.StringId;
				bool flag;
				if (race != B1)
				{
					flag = stringId.StartsWith("swsc_b2_heavy_plating", StringComparison.Ordinal);
				}
				else
				{
					if (stringId.StartsWith("b1_droid_", StringComparison.Ordinal))
					{
						return;
					}
					flag = stringId.StartsWith("sc_b1_", StringComparison.Ordinal);
				}
				if (flag)
				{
					return;
				}
			}
			if (fallback == null)
			{
				e[slot] = default;
				return;
			}
			ItemObject itemObject = MBObjectManager.Instance.GetObject<ItemObject>(fallback);
			if (itemObject != null)
			{
				e[slot] = new EquipmentElement(itemObject);
			}
		}

		private static void RepairVisualEquipment(Equipment e, int race)
		{
			SetHead(e, race);
			SetArmor(e, race, EquipmentIndex.Body, (race == B1) ? "b1_droid_body_factory_new" : "swsc_b2_heavy_plating");
			SetArmor(e, race, EquipmentIndex.Leg, (race == B1) ? "b1_droid_feet_factory_new" : null);
			SetArmor(e, race, EquipmentIndex.Gloves, (race == B1) ? "b1_droid_hands_factory_new" : null);
			SetArmor(e, race, EquipmentIndex.Cape, null);
		}

		public static void PreviewHead(AgentVisualsData data, string name)
		{
			if (data == null || !Droid(data.RaceData))
			{
				return;
			}
			try
			{
				Equipment equipment = data.EquipmentData?.Clone() ?? new Equipment();
				RepairVisualEquipment(equipment, data.RaceData);
				data.Equipment(equipment);
			}
			catch (Exception ex)
			{
				Hooks.Log("Droid visual equipment repair: " + ex.Message);
			}
		}

		public static void PreviewRefresh(AgentVisualsData data)
		{
			PreviewHead(data, "refresh");
		}

		public static void EncyclopediaTrace(Hero ____hero)
		{
			if (____hero != null)
			{
				Hooks.Log("Encyclopedia hero refresh: " + ____hero.StringId + " race=" + ____hero.CharacterObject.Race);
			}
		}

		public static void SpawnDroidHero(AgentBuildData agentBuildData, ref Equipment agentSpawnEquipment)
		{
			BasicCharacterObject basicCharacterObject = agentBuildData?.AgentCharacter;
			if (basicCharacterObject == null || !basicCharacterObject.IsHero || !Droid(basicCharacterObject.Race) || agentBuildData.AgentOverridenSpawnMissionEquipment != null)
			{
				return;
			}
			try
			{
				Equipment equipment = (agentSpawnEquipment ?? agentBuildData.AgentOverridenSpawnEquipment ?? (agentBuildData.AgentCivilianEquipment ? basicCharacterObject.FirstCivilianEquipment : basicCharacterObject.FirstBattleEquipment))?.Clone();
				if (equipment != null)
				{
					RepairVisualEquipment(equipment, basicCharacterObject.Race);
					if (agentSpawnEquipment != null)
					{
						agentSpawnEquipment = equipment;
					}
					else
					{
						agentBuildData.Equipment(equipment);
					}
				}
			}
			catch (Exception ex)
			{
				Hooks.Log("Droid hero mission outfit: " + ex.Message);
			}
		}

		private static void RepairOwnedOutfit(Hero hero, string field, Equipment defaultOutfit, bool returnItems)
		{
			PropertyInfo propertyInfo = AccessTools.Property(typeof(Hero), field);
			if (propertyInfo == null || propertyInfo.GetSetMethod(nonPublic: true) == null)
			{
				Hooks.Log("Droid outfit property not found: " + field);
				return;
			}
			Equipment owned = propertyInfo.GetValue(hero) as Equipment;
			Equipment e = (owned ?? defaultOutfit)?.Clone();
			if (e == null)
			{
				return;
			}
			RepairVisualEquipment(e, hero.CharacterObject.Race);
			if (owned != null)
			{
				if (returnItems)
				{
					ItemRoster itemRoster = MobileParty.MainParty?.ItemRoster;
					if (itemRoster == null)
					{
						return;
					}
					EquipmentIndex[] droidSlots = DroidSlots;
					foreach (EquipmentIndex index in droidSlots)
					{
						EquipmentElement rosterElement = owned[index];
						if (!rosterElement.IsEmpty && rosterElement.Item != e[index].Item)
						{
							itemRoster.AddToCounts(rosterElement, 1);
						}
					}
				}
				if (!DroidSlots.Any((EquipmentIndex slot) => owned[slot].Item != e[slot].Item))
				{
					return;
				}
			}
			propertyInfo.SetValue(hero, e);
		}

		internal static void EnsurePlayerHead(bool returnItems = false)
		{
			Hero mainHero = Hero.MainHero;
			if (mainHero == null || !Droid(mainHero.CharacterObject.Race))
			{
				return;
			}
			try
			{
				RepairOwnedOutfit(mainHero, "_battleEquipment", mainHero.BattleEquipment, returnItems);
				RepairOwnedOutfit(mainHero, "_civilianEquipment", mainHero.CivilianEquipment, returnItems);
				RepairOwnedOutfit(mainHero, "_stealthEquipment", mainHero.StealthEquipment, returnItems);
			}
			catch (Exception ex)
			{
				Hooks.Log("Droid outfit migration failed: " + ex);
			}
		}

		public static void SaveHead(BodyGenerator __instance)
		{
			if (Campaign.Current != null && Hero.MainHero != null && __instance.Character == Hero.MainHero.CharacterObject)
			{
				EnsurePlayerHead();
			}
		}

		public static void Unique(ref CharacterObject __result)
		{
			if (Named(__result) && Campaign.Current != null)
			{
				CharacterObject template = __result;
				if (Hero.AllAliveHeroes.Any((Hero x) => x.Template == template) || Hero.DeadOrDisabledHeroes.Any((Hero x) => x.Template == template))
				{
					__result = null;
				}
			}
		}

		private static bool IsLocalWanderer(CharacterObject t)
		{
			return t?.StringId.StartsWith("sc_local_spc_wanderer_", StringComparison.Ordinal) ?? false;
		}

		internal static bool FixedCompanionName(CharacterObject t)
		{
			if (t != null)
			{
				if (!Named(t) && !IsLocalWanderer(t))
				{
					return t.StringId.StartsWith("republic_spc_wanderer_", StringComparison.Ordinal);
				}
				return true;
			}
			return false;
		}

		internal static void ApplyCompanionName(Hero hero, CharacterObject template)
		{
			if (FixedCompanionName(template) && !(hero.Name.ToString() == template.Name.ToString()))
			{
				TextObject textObject = new TextObject(template.Name.ToString());
				hero.SetName(textObject, textObject);
			}
		}

		internal static void MigrateCompanionNames()
		{
			foreach (Hero item in Hero.AllAliveHeroes.Where((Hero h) => h.Template != null && FixedCompanionName(h.Template) && (h.IsWanderer || h.CompanionOf != null)).ToList())
			{
				string current2 = item.Name.ToString();
				bool flag = current2.IndexOf("Specialist", StringComparison.OrdinalIgnoreCase) >= 0 || current2.Contains("{FIRSTNAME}");
				if (item.Template.StringId.StartsWith("republic_spc_wanderer_", StringComparison.Ordinal))
				{
					string[] source = new string[12]
					{
						" the Scholar", " the Bull", " the Silent", " the Boar", " the Robber", " the Butcher", " of the Hills", " the Wanderer", " the Exile", " the Black",
						" the Surgeon", " the Dispossessed"
					};
					flag |= source.Any((string t) => current2.EndsWith(t, StringComparison.OrdinalIgnoreCase));
				}
				if ((item.CompanionOf == null) | flag)
				{
					ApplyCompanionName(item, item.Template);
				}
			}
		}

		public static void NameHero(CharacterObject template, Hero __result)
		{
			if (__result != null && FixedCompanionName(template))
			{
				ApplyCompanionName(__result, template);
			}
			if (__result == null || (!Named(template) && !IsLocalWanderer(template)))
			{
				return;
			}
			if (template.FirstBattleEquipment != null && !template.FirstBattleEquipment.IsEmpty())
			{
				__result.BattleEquipment.FillFrom(template.FirstBattleEquipment, useSourceEquipmentType: false);
			}
			if (template.FirstCivilianEquipment != null && !template.FirstCivilianEquipment.IsEmpty())
			{
				__result.CivilianEquipment.FillFrom(template.FirstCivilianEquipment, useSourceEquipmentType: false);
			}
			foreach (SkillObject item in Skills.All)
			{
				int skillValue = template.GetSkillValue(item);
				if (skillValue > __result.GetSkillValue(item))
				{
					__result.SetSkillValue(item, skillValue);
				}
			}
		}
	}
}
