using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using SWScopedReticle;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SCCombatFix;

public class Entry : MBSubModuleBase
{
	private static readonly Harmony h = new Harmony("sc.combat.v13.corrections");

	private static bool V15OrderHookInstalled;

	internal static void Log(string s)
	{
		Debug.Print("[SC CombatFix] " + s);
	}

	private static void Hook(Type t, string method, string prefix, string postfix)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			h.Patch((MethodBase)AccessTools.Method(t, method, (Type[])null, (Type[])null), (prefix == null) ? ((HarmonyMethod)null) : new HarmonyMethod(typeof(Entry), prefix, (Type[])null), (postfix == null) ? ((HarmonyMethod)null) : new HarmonyMethod(typeof(Entry), postfix, (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			Log(method + " ready");
		}
		catch (Exception ex)
		{
			Log(method + " " + ex.Message);
		}
	}

	protected override void OnSubModuleLoad()
	{
		base.OnSubModuleLoad();
		if (typeof(Entry).Assembly.Location.IndexOf("wEditor", StringComparison.OrdinalIgnoreCase) < 0)
		{
			Install();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void Install()
	{
		Hook(typeof(AgentDrivenProperties), "UpdateDrivenProperties", null, "BlasterAimPostfix");
		Hook(typeof(AgentDrivenProperties), "InitializeDrivenProperties", null, "BlasterAimPostfix");
		Hook(typeof(DefaultPartyTroopUpgradeModel), "GetXpCostForUpgrade", null, "Price");
		Hook(typeof(DirectWave), "Enqueue", "Boost", null);
		try
		{
			Dictionary<string, string> dictionary = (Dictionary<string, string>)AccessTools.Field(typeof(DonorAudio), "families").GetValue(null);
			dictionary["swsc_b2_wrist_blaster"] = "e5";
			dictionary["ee_3_carbine"] = "ee3";
			dictionary["swsc_sci_fi_blaster_rifle"] = "ee3";
			string[] array = new string[2] { "swsc_b2_wrist_blaster", "ee_3_carbine" };
			foreach (string item in array)
			{
				((HashSet<string>)AccessTools.Field(typeof(Blasters), "ids").GetValue(null)).Add(item);
				FieldInfo fieldInfo = AccessTools.Field(AccessTools.TypeByName("SCNotableNames.MuzzlePatch"), "Blasters");
				if (fieldInfo != null)
				{
					((HashSet<string>)fieldInfo.GetValue(null)).Add(item);
				}
			}
			Log("B2 and E-10 registered");
		}
		catch (Exception ex)
		{
			Log(ex.Message);
		}
	}

	public override void OnMissionBehaviorInitialize(Mission m)
	{
		base.OnMissionBehaviorInitialize(m);
		if (typeof(Entry).Assembly.Location.IndexOf("wEditor", StringComparison.OrdinalIgnoreCase) < 0 && !GameNetwork.IsMultiplayer && m.GetMissionBehavior<Reload>() == null)
		{
			m.AddMissionBehavior(new Reload());
		}
	}

	private static void Price(CharacterObject __1, CharacterObject __2, ref int __result)
	{
		if (__result == 0 && __1 != null && __2 != null)
		{
			if (__1.StringId == "separatist_b1_heavy_battle_droid" && __2.StringId == "swsc_b2_damaged")
			{
				__result = 900;
			}
			if (__1.StringId == "swsc_b2_damaged" && __2.StringId == "swsc_b2_standard")
			{
				__result = 1300;
			}
		}
	}

	private static void Boost(string __0, ref float __1, bool __2)
	{
		if (!__2 && __0 != "droideka")
		{
			__1 = Math.Min(0.94f, __1 * 1.5f);
		}
	}

	private static void Capture(OrderController __instance, OrderType __0, out Formation[] __state)
	{
		__state = null;
		Mission m = Mission.Current;
		if (__0 == OrderType.Charge && m != null && !GameNetwork.IsMultiplayer && m.Mode == MissionMode.Battle && !m.IsSiegeBattle && m.PlayerTeam != null && m.PlayerTeam.PlayerOrderController == __instance && __instance.SelectedFormations.Count >= 2)
		{
			__state = __instance.SelectedFormations.Where((Formation f) => f.CountOfUnits > 0 && f.Team == m.PlayerTeam && __instance.IsFormationSelectable(f)).ToArray();
		}
	}

	private static void Charge(OrderController __instance, Formation[] __state)
	{
		if (__state == null)
		{
			return;
		}
		int num = 0;
		foreach (Formation formation in __state)
		{
			if (formation.CountOfUnits != 0 && __instance.IsFormationSelectable(formation))
			{
				if (formation.IsAIControlled && formation.PlayerOwner == Mission.Current.MainAgent)
				{
					formation.SetControlledByAI(isControlledByAI: false);
				}
				if (formation.GetReadonlyMovementOrderReference().OrderType != OrderType.Charge)
				{
					formation.SetMovementOrder(MovementOrder.MovementOrderCharge);
					num++;
				}
			}
		}
		Log("group charge selected=" + __state.Length + " restored=" + num);
	}

	static Entry()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
	}

	internal static void InstallOrderHookInMission()
	{
		if (!V15OrderHookInstalled && Mission.Current != null)
		{
			V15OrderHookInstalled = true;
			Hook(typeof(OrderController), "SetOrder", "Capture", "Charge");
		}
	}

	private static void BlasterAimPostfix(AgentDrivenProperties __instance, Agent __0)
	{
		try
		{
			if (GameNetwork.IsMultiplayer || __instance == null || __0 == null || !__0.IsHuman || !__0.IsActive() || !__0.IsMainAgent)
			{
				return;
			}
			MissionWeapon wieldedWeapon = __0.WieldedWeapon;
			ItemObject item = wieldedWeapon.Item;
			if (item == null)
			{
				return;
			}
			WeaponComponentData currentUsageItem = wieldedWeapon.CurrentUsageItem;
			if (currentUsageItem != null && currentUsageItem.IsRangedWeapon)
			{
				string stringId = item.StringId;
				if (DonorAudio.Family(stringId) != null || Blasters.Contains(stringId))
				{
					__instance.WeaponBestAccuracyWaitTime = 0.01f;
					__instance.WeaponMaxUnsteadyAccuracyPenalty = 0f;
				}
			}
		}
		catch (Exception)
		{
		}
	}
}
