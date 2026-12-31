using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using SandBox.GameComponents;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ViewModelCollection.CharacterDeveloper;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Generic;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.SiegeDefence
{
	internal static class SpecialistSkills
	{
		internal static SkillObject Aviation = null;

		internal static SkillObject Heavy = null;

		private static readonly ConcurrentDictionary<WeaponComponentData, SkillObject> Weapons = new ConcurrentDictionary<WeaponComponentData, SkillObject>();

		private static readonly List<PerkObject> HeavyDamage = new List<PerkObject>();

		private static readonly List<PerkObject> HeavyAccuracy = new List<PerkObject>();

		private static readonly List<PerkObject> PilotControl = new List<PerkObject>();

		private static readonly List<PerkObject> PilotTraining = new List<PerkObject>();

		private static readonly string[] HeavyFamilies = new string[15]
		{
			"z_6_cannon", "z6_cannon", "plx_launcher", "wrist_rocket_launcher", "dc_15a_rifle", "dca_15", "dca15", "e_5c_rifle", "e_5_rifle", "acp_repeater_gun",
			"shadow_repeater", "dka_guns", "sw_atrt_gun_control", "lj_50_concussion_rifle", "thermal_detonator"
		};

		private static readonly string[] HeavyUsages = new string[8] { "swsc_g28_09_usage", "swsc_g28_05_usage", "swsc_g28_08_usage", "swsc_g28_04_usage", "swsc_hemp_original_launcher", "swsc_dka_quiet_usage", "swsc_shadow_usage", "swsc_tripo_lj50_concussion_rifle_usage" };

		internal static bool Aircraft(ItemObject? i)
		{
			if (i != null)
			{
				if (!i.StringId.Contains("laat_gunship_mount") && !i.StringId.Contains("barc_speeder_mount"))
				{
					return i.StringId.Contains("sith_gunship_mount");
				}
				return true;
			}
			return false;
		}

		internal static SkillObject? Classify(ItemObject? i)
		{
			if (i == null || Heavy == null || Aviation == null)
			{
				return null;
			}
			if (Aircraft(i))
			{
				return Aviation;
			}
			string id = i.StringId.ToLowerInvariant();
			if (HeavyFamilies.Any((string s) => id.Contains(s)) && (i.HasWeaponComponent || i.Type == ItemObject.ItemTypeEnum.Crossbow))
			{
				return Heavy;
			}
			return null;
		}

		private static SkillObject? Classify(WeaponComponentData? w)
		{
			if (w == null || Heavy == null)
			{
				return null;
			}
			if (Weapons.TryGetValue(w, out var value))
			{
				return value;
			}
			if (HeavyUsages.Contains(w.ItemUsage ?? ""))
			{
				return Heavy;
			}
			return null;
		}

		private static void Rename(PropertyObject item, string name, string description)
		{
			AccessTools.Field(typeof(PropertyObject), "_name").SetValue(item, new TextObject(name));
			AccessTools.Field(typeof(PropertyObject), "_description").SetValue(item, new TextObject(description));
		}

		public static void RenameSkills(DefaultSkills __instance)
		{
			try
			{
				Weapons.Clear();
				HeavyDamage.Clear();
				HeavyAccuracy.Clear();
				PilotControl.Clear();
				PilotTraining.Clear();
				Specialization.RegisterSkills(); Aviation = Specialization.Aviation;
				Heavy = (SkillObject)AccessTools.Field(typeof(DefaultSkills), "_skillThrowing").GetValue(__instance);
				Rename(Aviation, "Aviation", "Proficiency in operating speeders, gunships and jetpacks. Improves vehicle control, jetpack flight time, airborne accuracy and steering.");
				Rename(Heavy, "Heavy Weapons", "Proficiency with heavy blasters, rotary cannons, rocket launchers and thermal detonators.");
			}
			catch (Exception ex)
			{
				Hooks.Log("Specialist skill names: " + ex);
			}
		}

		private static void PerkText(PerkObject p, string name, string desc)
		{
			Rename(p, name, desc);
			AccessTools.PropertySetter(typeof(PerkObject), "PrimaryDescription").Invoke(p, new object[1]
			{
				new TextObject(desc)
			});
			AccessTools.PropertySetter(typeof(PerkObject), "SecondaryDescription").Invoke(p, new object[1]
			{
				new TextObject("")
			});
		}

		public static void RenamePerks()
		{
			try
			{
				if (Heavy == null || Aviation == null)
				{
					return;
				}
				HeavyDamage.Clear();
				HeavyAccuracy.Clear();
				PilotControl.Clear();
				PilotTraining.Clear();
				string[] array = new string[11]
				{
					"Heavy Handling", "Braced Fire", "Power Cycling", "Sustained Fire", "Assault Specialist", "Armor Breaker", "Heavy Gunner", "Overcharge", "Fire Support", "Weapons Master",
					"Devastator"
				};
				string[] array2 = new string[11]
				{
					"Steady Aim", "Controlled Burst", "Target Acquisition", "Recoil Discipline", "Precision Barrage", "Rangefinding", "Calibrated Optics", "Fire Control", "Sharpshooter", "Ballistic Expert",
					"Perfect Control"
				};
				string[] array3 = new string[11]
				{
					"Basic Controls", "Steady Flight", "Hover Discipline", "Combat Maneuver", "Formation Pilot", "Flight Veteran", "Agile Operator", "Advanced Navigation", "Combat Ace", "Master Aviator",
					"Sky Dominance"
				};
				string[] array4 = new string[11]
				{
					"Flight Training", "Flight Hours", "Checklists", "Route Practice", "Flight Instructor", "Combat Experience", "Aerial Drills", "Mission Planning", "Pilot Mentor", "Aviation Expert",
					"Flight Legend"
				};
				Specialization.RegisterAviationPerks(); MBReadOnlyList<PerkObject> objectTypeList = Game.Current.ObjectManager.GetObjectTypeList<PerkObject>();
				SkillObject[] array5 = new SkillObject[2] { Heavy, Aviation };
				foreach (SkillObject skill in array5)
				{
					int num = 0;
					foreach (IGrouping<float, PerkObject> item in from x in objectTypeList
						where x.Skill == skill
						group x by x.RequiredSkillValue into x
						orderby x.Key
						select x)
					{
						int num2 = 0;
						foreach (PerkObject item2 in item.OrderBy((PerkObject x) => x.StringId, StringComparer.Ordinal))
						{
							bool flag = num2++ % 2 == 1;
							int num3 = Math.Min(num, 10);
							if (skill == Heavy)
							{
								if (flag)
								{
									HeavyAccuracy.Add(item2);
									PerkText(item2, array2[num3], "+3% accuracy control with heavy weapons (reduced inaccuracy).");
								}
								else
								{
									HeavyDamage.Add(item2);
									PerkText(item2, array[num3], "+2% damage with heavy weapons.");
								}
							}
							else if (flag)
							{
								PilotTraining.Add(item2);
								PerkText(item2, array4[num3], "+10% Aviation experience when piloting a craft.");
							}
							else
							{
								PilotControl.Add(item2);
								PerkText(item2, array3[num3], "+6 effective Aviation skill while piloting a craft.");
							}
						}
						num++;
					}
				}
				Hooks.Log("Specialist perks: " + (HeavyDamage.Count + HeavyAccuracy.Count) + " heavy, " + (PilotControl.Count + PilotTraining.Count) + " aviation");
			}
			catch (Exception ex)
			{
				Hooks.Log("Specialist perk definitions: " + ex);
			}
		}

		private static int Count(Hero? h, List<PerkObject> list)
		{
			if (h != null)
			{
				return Enumerable.Count(list, (PerkObject p) => h.GetPerkValue(p));
			}
			return 0;
		}

		internal static float FlightXp(Hero hero, float xp)
		{
			return xp * (1f + 0.1f * (float)Count(hero, PilotTraining));
		}

		public static void SkillEffectsUi(SkillVM __instance)
		{
			if (Heavy != null && Aviation != null)
			{
				SkillObject skill = __instance.Skill;
				int level = __instance.Level;
				if (skill == Aviation)
				{
					__instance.SkillEffects.Clear();
					__instance.SkillEffects.Add(new BindingListStringItem("Pilot proficiency: " + level));
					float num = Math.Max(0f, Math.Min(1f, (float)level / 300f));
					__instance.SkillEffects.Add(new BindingListStringItem("Jetpack powered flight limit: " + (10f + 12f * num).ToString("0.0") + " s"));
					__instance.SkillEffects.Add(new BindingListStringItem("Jetpack airborne accuracy and steering: " + (30f * num).ToString("0.0") + "% improvement"));
					__instance.SkillEffects.Add(new BindingListStringItem("Improves maneuvering and speed on supported flight vehicles."));
				}
				else if (skill == Heavy)
				{
					__instance.SkillEffects.Clear();
					__instance.SkillEffects.Add(new BindingListStringItem("Additional heavy weapon damage: +" + Math.Min(18f, (float)level * 0.06f).ToString("0.0") + "%"));
					__instance.SkillEffects.Add(new BindingListStringItem("Additional heavy weapon accuracy control: " + Math.Min(55f, (float)level * 0.1f).ToString("0.0") + "% reduced inaccuracy"));
				}
			}
		}

		public static void LearnText(SkillObject __instance, ref TextObject __result)
		{
			if (__instance == Specialization.DualWielding) { __result = new TextObject("Dual-wield combat progression will activate with the combat system."); return; } if (__instance == Specialization.ForceAlchemy) { __result = new TextObject("Force Alchemy progression will activate with its crafting system."); return; } if (__instance == Heavy)
			{
				__result = new TextObject("Hit enemies with heavy blasters, launchers and thermal detonators.");
			}
			else if (__instance == Aviation)
			{
				__result = new TextObject("Pilot a flight-capable vehicle or actively fly with a jetpack in battle.");
			}
		}

		public static void ItemSkill(ItemObject __instance, ref SkillObject __result)
		{
			SkillObject skillObject = Classify(__instance);
			if (skillObject != null)
			{
				__result = skillObject;
			}
		}

		public static void WeaponSkill(WeaponComponentData __instance, ref SkillObject __result)
		{
			SkillObject skillObject = Classify(__instance);
			if (skillObject != null)
			{
				__result = skillObject;
			}
		}

		public static void WeaponLoaded(WeaponComponentData __instance, ItemObject item)
		{
			SkillObject skillObject = Classify(item);
			if (skillObject != null && skillObject == Heavy)
			{
				Weapons[__instance] = skillObject;
			}
		}

		internal static void Rebuild()
		{
			Weapons.Clear();
			foreach (ItemObject objectType in MBObjectManager.Instance.GetObjectTypeList<ItemObject>())
			{
				if (Heavy == null || Classify(objectType) != Heavy || objectType.Weapons == null)
				{
					continue;
				}
				foreach (WeaponComponentData weapon in objectType.Weapons)
				{
					if (weapon != null)
					{
						Weapons[weapon] = Heavy;
					}
				}
			}
		}

		private static bool Equipped(Equipment e, SkillObject skill)
		{
			return Enumerable.Range(0, 12).Any((int i) => Classify(e[(EquipmentIndex)i].Item) == skill);
		}

		internal static void SeedHero(Hero h)
		{
			if (h == null || h == Hero.MainHero || h.IsDead || h.HeroDeveloper == null || Heavy == null || Aviation == null)
			{
				return;
			}
			SkillObject[] array = new SkillObject[2] { Aviation, Heavy };
			foreach (SkillObject skillObject in array)
			{
				if (Equipped(h.BattleEquipment, skillObject))
				{
					bool flag = (from index in Enumerable.Range(0, 12)
						select h.BattleEquipment[(EquipmentIndex)index].Item).Any((ItemObject itemObject) => itemObject != null && Classify(itemObject) == Heavy && !itemObject.StringId.Contains("thermal_detonator"));
					Hero hero = h;
					SkillObject skill;
					if (skillObject != Aviation)
					{
						skill = (flag ? DefaultSkills.Crossbow : Heavy);
					}
					else
					{
						skill = DefaultSkills.Riding;
					}
					int num = Math.Max(15, hero.GetSkillValue(skill));
					if (h.GetSkillValue(skillObject) < num)
					{
						h.SetSkillValue(skillObject, num);
						h.HeroDeveloper.InitializeSkillXp(skillObject);
					}
				}
			}
		}

		public static void HeroCreated(Hero __result)
		{
			try
			{
				if (__result != null && __result.IsWanderer)
				{
					SeedHero(__result);
				}
			}
			catch (Exception ex)
			{
				Hooks.Log("Specialist companion: " + ex.Message);
			}
		}

		public static bool AviationXp(Hero hero, float baseXpAmount, ItemObject horse)
		{
			if (Aviation == null || hero == null || !Aircraft(horse))
			{
				return true;
			}
			hero.AddSkillXp(Aviation, FlightXp(hero, baseXpAmount * (1f + (float)horse.Difficulty * 0.02f)));
			return false;
		}

		internal static bool Flying(Agent a)
		{
			if (a != null && a.HasMount)
			{
				return Aircraft(a.SpawnEquipment[EquipmentIndex.ArmorItemEndSlot].Item);
			}
			return false;
		}

		public static void EffectiveSkill(Agent agent, SkillObject skill, ref int __result)
		{
			if (Aviation != null && skill == DefaultSkills.Riding && Flying(agent) && agent.Character is CharacterObject characterObject)
			{
				__result = (characterObject.IsHero ? characterObject.GetSkillValue(Aviation) : Math.Max(characterObject.GetSkillValue(Aviation), characterObject.GetSkillValue(DefaultSkills.Riding))) + 6 * Count(characterObject.HeroObject, PilotControl);
			}
		}

		public static void Damage(Agent agent, WeaponComponentData weapon, ref float __result)
		{
			if (Classify(weapon) == Heavy && Heavy != null && agent?.Character is CharacterObject characterObject)
			{
				__result *= 1f + Math.Min(0.18f, (float)characterObject.GetSkillValue(Heavy) * 0.0006f) + 0.02f * (float)Count(characterObject.HeroObject, HeavyDamage);
			}
		}

		public static void Accuracy(Agent agent, WeaponComponentData weapon, int weaponSkill, ref float __result)
		{
			if (Classify(weapon) == Heavy && Heavy != null && agent?.Character is CharacterObject characterObject)
			{
				__result *= 1f - Math.Min(0.55f, (float)characterObject.GetSkillValue(Heavy) * 0.001f + 0.03f * (float)Count(characterObject.HeroObject, HeavyAccuracy));
			}
		}

		internal static void Install()
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Expected Obj, but got Unknown
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Expected Obj, but got Unknown
			Harmony h = new Harmony("sc.specialist.native.skills");
			try
			{
				Post(typeof(DefaultSkills), "RegisterAll", "RenameSkills");
				Post(typeof(DefaultPerks), "RegisterAll", "RenamePerks");
				Prop(typeof(SkillObject), "HowToLearnSkillText", "LearnText");
				Post(typeof(SkillVM), "CreateLists", "SkillEffectsUi");
				Post(typeof(SkillVM), "RefreshLists", "SkillEffectsUi");
				Prop(typeof(ItemObject), "RelevantSkill", "ItemSkill");
				Prop(typeof(WeaponComponentData), "RelevantSkill", "WeaponSkill");
				Post(typeof(WeaponComponentData), "Deserialize", "WeaponLoaded");
				MethodInfo methodInfo = AccessTools.Method(typeof(HeroCreator), "CreateSpecialHero", (Type[])null, (Type[])null);
				if (methodInfo != null)
				{
					h.Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(SpecialistSkills), "HeroCreated", (Type[])null)
					{
						priority = 0
					}, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				MethodInfo methodInfo2 = AccessTools.Method(typeof(DefaultSkillLevelingManager), "OnGainingRidingExperience", (Type[])null, (Type[])null) ?? throw new MissingMethodException("OnGainingRidingExperience");
				h.Patch((MethodBase)methodInfo2, new HarmonyMethod(typeof(SpecialistSkills), "AviationXp", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				Post(typeof(SandboxAgentStatCalculateModel), "GetEffectiveSkill", "EffectiveSkill");
				Post(typeof(SandboxAgentStatCalculateModel), "GetWeaponDamageMultiplier", "Damage");
				Post(typeof(SandboxAgentStatCalculateModel), "GetWeaponInaccuracy", "Accuracy");
				Hooks.Log("Native Aviation and Heavy Weapons hooks installed");
			}
			catch (Exception ex)
			{
				h.UnpatchAll(h.Id);
				Hooks.Log("Specialist skill hooks reverted: " + ex);
			}
			void Post(Type t, string name, string hook)
			{
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_003b: Expected Obj, but got Unknown
				MethodInfo methodInfo3 = AccessTools.Method(t, name, (Type[])null, (Type[])null) ?? throw new MissingMethodException(t.FullName, name);
				h.Patch((MethodBase)methodInfo3, (HarmonyMethod)null, new HarmonyMethod(typeof(SpecialistSkills), hook, (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			}
			void Prop(Type t, string name, string hook)
			{
				//IL_002d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Expected Obj, but got Unknown
				MethodInfo methodInfo3 = AccessTools.PropertyGetter(t, name) ?? throw new MissingMethodException(t.FullName, name);
				h.Patch((MethodBase)methodInfo3, (HarmonyMethod)null, new HarmonyMethod(typeof(SpecialistSkills), hook, (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			}
		}
	}
}
