using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.ViewModelCollection.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SCWageGuard;

public sealed class Entry : MBSubModuleBase
{
	private static readonly HashSet<string> Warned = new HashSet<string>(StringComparer.Ordinal);

	private static readonly HashSet<string> WarnedSim = new HashSet<string>(StringComparer.Ordinal);

	protected override void OnSubModuleLoad()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected Obj, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Expected Obj, but got Unknown
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Expected Obj, but got Unknown
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Expected Obj, but got Unknown
		base.OnSubModuleLoad();
		Harmony val = new Harmony("sc.wage.culture.nullguard");
		try
		{
			MethodInfo methodInfo = AccessTools.Method(typeof(DefaultPartyWageModel), "GetTotalWage", new Type[3]
			{
				typeof(MobileParty),
				typeof(TroopRoster),
				typeof(bool)
			}, (Type[])null);
			if (methodInfo == null)
			{
				throw new MissingMethodException("DefaultPartyWageModel.GetTotalWage");
			}
			val.Patch((MethodBase)methodInfo, (HarmonyMethod)null, (HarmonyMethod)null, new HarmonyMethod(typeof(Entry), "GuardCulture", (Type[])null), (HarmonyMethod)null);
			Debug.Print("[SC Wage Guard] Installed exact null-culture check for party wages");
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Wage Guard] Could not install wage guard: " + ex);
		}
		try
		{
			MethodInfo methodInfo2 = AccessTools.Method(typeof(MapEventSide), "ApplySimulatedHitRewardToSelectedTroop", new Type[4]
			{
				typeof(CharacterObject),
				typeof(CharacterObject),
				typeof(int),
				typeof(bool)
			}, (Type[])null);
			if (methodInfo2 != null)
			{
				val.Patch((MethodBase)methodInfo2, new HarmonyMethod(typeof(Entry), "GuardSimulatedHit", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				Debug.Print("[SC Wage Guard] Installed null-equipment guard for auto-resolve hits");
			}
		}
		catch (Exception ex2)
		{
			Debug.Print("[SC Wage Guard] Could not install auto-resolve guard: " + ex2);
		}
		try
		{
			MethodInfo methodInfo3 = AccessTools.Method(typeof(PartyScreenLogic), "ValidateCommand", new Type[1] { typeof(PartyScreenLogic.PartyCommand) }, (Type[])null);
			if (methodInfo3 != null)
			{
				val.Patch((MethodBase)methodInfo3, (HarmonyMethod)null, new HarmonyMethod(typeof(Entry), "GuardZeroUpgradeCommand", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
				Debug.Print("[SC Wage Guard] Installed zero-count upgrade command guard");
			}
			MethodInfo methodInfo4 = AccessTools.Method(typeof(PartyVM), "UpgradeTroop", new Type[1] { typeof(PartyScreenLogic.PartyCommand) }, (Type[])null);
			if (methodInfo4 != null)
			{
				val.Patch((MethodBase)methodInfo4, new HarmonyMethod(typeof(Entry), "GuardPartyVMUpgrade", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				Debug.Print("[SC Wage Guard] Installed PartyVM.UpgradeTroop index guard");
			}
		}
		catch (Exception ex3)
		{
			Debug.Print("[SC Wage Guard] Could not install upgrade guards: " + ex3);
		}
	}

	public static IEnumerable<CodeInstruction> GuardCulture(IEnumerable<CodeInstruction> instructions)
	{
		List<CodeInstruction> original = instructions.ToList();
		MethodInfo getCulture = typeof(CharacterObject).GetProperty("Culture", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public).GetGetMethod();
		MethodInfo getBandit = typeof(BasicCultureObject).GetProperty("IsBandit", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public).GetGetMethod();
		int[] array = (from i in Enumerable.Range(0, Math.Max(0, original.Count - 1))
			where CodeInstructionExtensions.Calls(original[i], getCulture) && CodeInstructionExtensions.Calls(original[i + 1], getBandit)
			select i).ToArray();
		if (array.Length != 1)
		{
			throw new InvalidOperationException("Expected exactly one CharacterObject.Culture.IsBandit call; found " + array.Length);
		}
		int num = array[0];
		original[num].opcode = OpCodes.Ldarg_1;
		original[num].operand = null;
		original[num + 1].opcode = OpCodes.Call;
		original[num + 1].operand = AccessTools.Method(typeof(Entry), "IsBanditForWage", (Type[])null, (Type[])null);
		return original;
	}

	public static bool IsBanditForWage(CharacterObject character, MobileParty party)
	{
		CultureObject culture = character.Culture;
		if (culture != null)
		{
			return culture.IsBandit;
		}
		string text = character.StringId ?? "<unidentified troop>";
		lock (Warned)
		{
			if (Warned.Count < 128 && Warned.Add(text))
			{
				Debug.Print("[SC Wage Guard] Missing culture on troop " + text + " in party " + (party?.StringId ?? "<unknown>") + "; normal wages retained, bandit discount skipped");
			}
		}
		return false;
	}

	public static bool GuardSimulatedHit(CharacterObject strikerTroop)
	{
		if (strikerTroop != null && strikerTroop.FirstBattleEquipment != null)
		{
			return true;
		}
		string text = ((strikerTroop != null) ? (strikerTroop.StringId ?? "<unknown>") : "<null>");
		lock (WarnedSim)
		{
			if (WarnedSim.Count < 64 && WarnedSim.Add(text))
			{
				Debug.Print("[SC Wage Guard] Skipped simulated hit reward for troop with null FirstBattleEquipment: " + text);
			}
		}
		return false;
	}

	public static void GuardZeroUpgradeCommand(PartyScreenLogic.PartyCommand command, ref bool __result)
	{
		if (__result && command != null && command.Code == PartyScreenLogic.PartyCommandCode.UpgradeTroop && (command.TotalNumber <= 0 || command.Character == null || command.Character.UpgradeTargets == null || command.UpgradeTarget < 0 || command.UpgradeTarget >= command.Character.UpgradeTargets.Length || command.Character.UpgradeTargets[command.UpgradeTarget] == null))
		{
			__result = false;
		}
	}

	public static bool GuardPartyVMUpgrade(PartyVM __instance, PartyScreenLogic.PartyCommand command)
	{
		if (__instance == null || command == null || command.Character == null || command.Character.UpgradeTargets == null)
		{
			return false;
		}
		if (command.UpgradeTarget < 0 || command.UpgradeTarget >= command.Character.UpgradeTargets.Length)
		{
			return false;
		}
		CharacterObject characterObject = command.Character.UpgradeTargets[command.UpgradeTarget];
		if (characterObject == null)
		{
			return false;
		}
		PartyScreenLogic partyScreenLogic = __instance.PartyScreenLogic;
		object obj;
		if (partyScreenLogic == null)
		{
			obj = null;
		}
		else
		{
			TroopRoster[] memberRosters = partyScreenLogic.MemberRosters;
			obj = ((memberRosters != null) ? memberRosters[(uint)command.RosterSide] : null);
		}
		TroopRoster troopRoster = (TroopRoster)obj;
		if (troopRoster == null || troopRoster.FindIndexOfTroop(characterObject) < 0)
		{
			Debug.Print("[SC Wage Guard] Prevented PartyVM.UpgradeTroop IndexOutOfRange for target: " + (characterObject.StringId ?? "<unknown>"));
			return false;
		}
		return true;
	}
}
