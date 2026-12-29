using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Encyclopedia;
using TaleWorlds.CampaignSystem.Encyclopedia.Pages;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets.Nameplate;

namespace SCNotableNames;

public static class GameplayRepairs
{
	private static readonly HashSet<string> Republic = new HashSet<string>
	{
		"republic", "jedi", "kamino", "naboo", "212_battalion", "104_battalion", "501_legion", "327_star", "21_nova", "9_assault",
		"91_recon"
	};

	private static readonly HashSet<string> Separatist = new HashSet<string> { "separatist", "geonosis", "zygerria", "nimbus" };

	private static readonly HashSet<string> Others = new HashSet<string> { "new_mandalorians", "neutral_systems", "death_watch", "hutt" };

	private static bool installed;

	private static bool aimInstalled;

	private static int Group(string s)
	{
		if (!Republic.Contains(s))
		{
			if (!Separatist.Contains(s))
			{
				if (!Others.Contains(s))
				{
					return 0;
				}
				return 3;
			}
			return 2;
		}
		return 1;
	}

	private static bool SameFaction(string a, string b)
	{
		int num = Group(a);
		return num switch
		{
			0 => false, 
			3 => a == b, 
			_ => num == Group(b), 
		};
	}

	private static void TryPatch(Harmony h, MethodBase target, string pre, string post, string transpile)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (target == null)
			{
				throw new MissingMethodException(pre ?? post ?? transpile);
			}
			h.Patch(target, (pre == null) ? ((HarmonyMethod)null) : new HarmonyMethod(typeof(GameplayRepairs), pre, (Type[])null), (post == null) ? ((HarmonyMethod)null) : new HarmonyMethod(typeof(GameplayRepairs), post, (Type[])null), (transpile == null) ? ((HarmonyMethod)null) : new HarmonyMethod(typeof(GameplayRepairs), transpile, (Type[])null), (HarmonyMethod)null);
			Debug.Print("[SC Gameplay] Installed " + target.DeclaringType.Name + "." + target.Name);
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Gameplay] Patch skipped: " + ex.Message);
		}
	}

	public static void Install()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		if (!installed)
		{
			installed = true;
			Harmony h = new Harmony("sc.gameplay.recruitment.balance");
			TryPatch(h, AccessTools.Method(typeof(SettlementNameplateWidget), "SetNameplateRelationType", (Type[])null, (Type[])null), null, null, "HostileColor");
			TryPatch(h, AccessTools.Method(typeof(SettlementNameplateWidget), "DetermineTargetAlphaValue", (Type[])null, (Type[])null), null, "HostileOpacity", null);
			TryPatch(h, AccessTools.Method(typeof(DefaultVolunteerModel), "GetBasicVolunteer", (Type[])null, (Type[])null), null, "BasicVolunteer", null);
			TryPatch(h, AccessTools.Method(typeof(RecruitmentCampaignBehavior), "UpdateVolunteersOfNotablesInSettlement", (Type[])null, (Type[])null), null, "AfterVolunteerUpdate", null);
			TryPatch(h, AccessTools.Method(typeof(DefaultEncyclopediaUnitPage), "GetCultureFilterItems", (Type[])null, (Type[])null), null, "CultureFilters", null);
			TryPatch(h, AccessTools.Method(typeof(DefaultPartySpeedCalculatingModel), "CalculateFinalSpeed", (Type[])null, (Type[])null), null, null, "NoNightPenalty");
			Type type = AccessTools.TypeByName("SeparatistCrisis.BountyHunting.BountyTarget");
			if (type != null)
			{
				TryPatch(h, AccessTools.Constructor(type, new Type[5]
				{
					typeof(Hero),
					typeof(int),
					typeof(int),
					typeof(int),
					typeof(bool)
				}, false), null, "NewBounty", null);
			}
			Type type2 = AccessTools.TypeByName("SeparatistCrisis.BountyHunting.BountyHunterBehavior");
			if (type2 != null)
			{
				TryPatch(h, AccessTools.Method(type2, "TurnInBounty", (Type[])null, (Type[])null), "TurnIn", null, null);
			}
			InstallAim();
		}
	}

	public static IEnumerable<CodeInstruction> HostileColor(IEnumerable<CodeInstruction> instructions)
	{
		foreach (CodeInstruction instruction in instructions)
		{
			if (instruction.opcode == OpCodes.Ldstr && (string)instruction.operand == "#870707FF")
			{
				instruction.operand = "#FF4949FF";
			}
			yield return instruction;
		}
	}

	public static void HostileOpacity(SettlementNameplateWidget __instance, ref float __result)
	{
		if (__instance.RelationType == 2 && __instance.IsInsideWindow && __instance.IsVisibleOnMap && __result > 0f)
		{
			__result = Math.Max(__result, 0.85f);
		}
	}

	public static void InstallAim()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		if (!aimInstalled)
		{
			Type type = AccessTools.TypeByName("SandBox.GameComponents.SandboxAgentStatCalculateModel");
			if (!(type == null))
			{
				aimInstalled = true;
				TryPatch(new Harmony("sc.gameplay.blaster.aim"), AccessTools.Method(type, "UpdateAgentStats", new Type[2]
				{
					typeof(Agent),
					typeof(AgentDrivenProperties)
				}, (Type[])null), null, "Aim", null);
			}
		}
	}

	public static void Aim(Agent agent, AgentDrivenProperties agentDrivenProperties)
	{
		if (agent == null || agentDrivenProperties == null || !agent.IsHuman || !agent.IsMainAgent || GameNetwork.IsMultiplayer)
		{
			return;
		}
		MissionWeapon wieldedWeapon = agent.WieldedWeapon;
		ItemObject item = wieldedWeapon.Item;
		WeaponComponentData currentUsageItem = wieldedWeapon.CurrentUsageItem;
		if (item != null && currentUsageItem != null && currentUsageItem.WeaponClass == WeaponClass.Crossbow)
		{
			ItemObject item2 = wieldedWeapon.AmmoWeapon.Item;
			string stringId = item.StringId;
			if ((stringId.StartsWith("swsc_", StringComparison.Ordinal) || stringId.StartsWith("dc_", StringComparison.Ordinal) || stringId.StartsWith("e_5", StringComparison.Ordinal) || (item2 != null && item2.StringId.StartsWith("blaster_bolt_", StringComparison.Ordinal))) && agentDrivenProperties.WeaponBestAccuracyWaitTime > 0.25f)
			{
				agentDrivenProperties.WeaponBestAccuracyWaitTime = 0.25f;
			}
		}
	}

	private static CharacterObject Base(Hero h)
	{
		Settlement settlement = h?.CurrentSettlement;
		CultureObject cultureObject = settlement?.Culture;
		CultureObject cultureObject2 = settlement?.MapFaction?.Culture;
		if (FactionRules.Group(cultureObject2) != 0 && FactionRules.Group(cultureObject2) != FactionRules.Group(cultureObject))
		{
			cultureObject = cultureObject2;
		}
		if (cultureObject == null || Group(cultureObject.StringId) == 0)
		{
			return null;
		}
		if (h.IsRuralNotable && settlement.IsVillage)
		{
			Village village = settlement.Village;
			if (village != null && village.Bound?.IsCastle == true)
			{
				return cultureObject.EliteBasicTroop;
			}
		}
		return cultureObject.BasicTroop;
	}

	public static void BasicVolunteer(Hero sellerHero, ref CharacterObject __result)
	{
		CharacterObject characterObject = Base(sellerHero);
		if (characterObject != null)
		{
			__result = characterObject;
		}
	}

	public static void AfterVolunteerUpdate(Settlement settlement)
	{
		Normalize(settlement);
	}

	public static void Normalize(Settlement s)
	{
		if (s == null || (!s.IsTown && !s.IsVillage) || s.Culture == null || Group(s.Culture.StringId) == 0)
		{
			return;
		}
		foreach (Hero notable in s.Notables)
		{
			if (notable == null || !notable.IsAlive || !notable.CanHaveRecruits)
			{
				continue;
			}
			CharacterObject characterObject = Base(notable);
			if (characterObject == null || notable.VolunteerTypes == null)
			{
				continue;
			}
			for (int i = 0; i < notable.VolunteerTypes.Length; i++)
			{
				CharacterObject characterObject2 = notable.VolunteerTypes[i];
				if (characterObject2 != null)
				{
					int num = ((i < 4) ? 1 : 2);
					if (characterObject2.Tier > num || characterObject2.Culture == null || !((FactionRules.Group(characterObject.Culture) != 0) ? FactionRules.Allowed(characterObject.Culture, characterObject2) : SameFaction(characterObject2.Culture.StringId, characterObject.Culture.StringId)))
					{
						notable.VolunteerTypes[i] = characterObject;
					}
				}
			}
		}
	}

	public static void CultureFilters(ref List<EncyclopediaFilterItem> __result)
	{
		if (__result == null || Campaign.Current == null)
		{
			return;
		}
		foreach (CultureObject objectType in Game.Current.ObjectManager.GetObjectTypeList<CultureObject>())
		{
			if (objectType.StringId != "republic" && objectType.StringId != "separatist")
			{
				continue;
			}
			for (int i = 0; i < __result.Count; i++)
			{
				EncyclopediaFilterItem old = __result[i];
				if (!(old.Name.ToString() != objectType.Name.ToString()))
				{
					HashSet<string> set = ((objectType.StringId == "republic") ? Republic : Separatist);
					EncyclopediaFilterItem encyclopediaFilterItem = new EncyclopediaFilterItem(old.Name, (object o) => old.Predicate(o) || (o is CharacterObject { Culture: not null } characterObject && set.Contains(characterObject.Culture.StringId)));
					encyclopediaFilterItem.IsActive = old.IsActive;
					__result[i] = encyclopediaFilterItem;
				}
			}
		}
	}

	public static IEnumerable<CodeInstruction> NoNightPenalty(IEnumerable<CodeInstruction> instructions)
	{
		List<CodeInstruction> list = instructions.ToList();
		int index = -1;
		int num = 0;
		for (int i = 0; i + 1 < list.Count; i++)
		{
			if (list[i].opcode == OpCodes.Ldc_R4 && list[i].operand is float num2 && num2 == -0.25f && list[i + 1].opcode == OpCodes.Ldsfld && list[i + 1].operand is FieldInfo { Name: "_night" })
			{
				index = i;
				num++;
			}
		}
		if (num == 1)
		{
			list[index].operand = 0f;
			Debug.Print("[SC Gameplay] Night penalty removed; night/day perks retained.");
		}
		else
		{
			Debug.Print("[SC Gameplay] Night speed IL unexpected; left unchanged.");
		}
		return list;
	}

	private static void AdjustBounty(object b)
	{
		if (b == null || Campaign.Current == null || Hero.MainHero == null)
		{
			return;
		}
		try
		{
			Type type = b.GetType();
			if ((bool)AccessTools.Field(type, "IsPlayerBounty").GetValue(b))
			{
				return;
			}
			Hero hero = AccessTools.Field(type, "TargetHero").GetValue(b) as Hero;
			if (hero?.CharacterObject != null)
			{
				FieldInfo fieldInfo = AccessTools.Field(type, "BountyValue");
				int num = (int)fieldInfo.GetValue(b);
				int num2 = Campaign.Current.Models.RansomValueCalculationModel.PrisonerRansomValue(hero.CharacterObject, Hero.MainHero);
				int num3 = (int)Math.Min(2147483647.0, Math.Ceiling((double)num2 * 1.25) + 100.0);
				if (num3 > num)
				{
					fieldInfo.SetValue(b, num3);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Gameplay] Bounty floor skipped: " + ex.Message);
		}
	}

	public static void NewBounty(object __instance)
	{
		AdjustBounty(__instance);
	}

	public static void TurnIn(object bounty)
	{
		AdjustBounty(bounty);
	}
}
