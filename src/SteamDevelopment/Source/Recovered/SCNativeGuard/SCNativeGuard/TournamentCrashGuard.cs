using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace SCNativeGuard;

public static class TournamentCrashGuard
{
	private static bool _installed;

	private static ItemObject _fallbackWeapon;

	private static ItemObject _fallbackArmor;

	public static void Install()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Expected Obj, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected Obj, but got Unknown
		if (_installed)
		{
			return;
		}
		try
		{
			Harmony val = new Harmony("sc.nativeguard.tournament_guard");
			int num = 0;
			Type type = AccessTools.TypeByName("TaleWorlds.CampaignSystem.TournamentGames.TournamentGame");
			if (type != null)
			{
				MethodInfo[] methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				foreach (MethodInfo methodInfo in methods)
				{
					if (methodInfo.Name == "OpenMission" && methodInfo.GetParameters().Length == 1)
					{
						val.Patch((MethodBase)methodInfo, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, new HarmonyMethod(typeof(TournamentCrashGuard), "FinalizerOpenMission", (Type[])null));
						num++;
					}
				}
			}
			Type type2 = AccessTools.TypeByName("TaleWorlds.CampaignSystem.TournamentGames.FightTournamentGame");
			if (type2 != null)
			{
				MethodInfo[] methods = type2.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				foreach (MethodInfo methodInfo2 in methods)
				{
					if (methodInfo2.Name == "GetParticipantArmor" && methodInfo2.GetParameters().Length == 2)
					{
						val.Patch((MethodBase)methodInfo2, (HarmonyMethod)null, new HarmonyMethod(typeof(TournamentCrashGuard), "PostfixParticipantArmor", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
						num++;
					}
				}
			}
			Type type3 = AccessTools.TypeByName("TaleWorlds.CampaignSystem.TournamentGames.TournamentMatch");
			if (type3 != null)
			{
				MethodInfo[] methods = type3.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				foreach (MethodInfo methodInfo3 in methods)
				{
					if (methodInfo3.Name == "GetParticipantEquipment" || methodInfo3.Name == "SetupParticipants")
					{
						val.Patch((MethodBase)methodInfo3, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, new HarmonyMethod(typeof(TournamentCrashGuard), "FinalizerLog", (Type[])null));
						num++;
					}
				}
			}
			_installed = true;
			Debug.Print($"[SC Native Guard] TournamentCrashGuard installed (patched={num}).");
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Native Guard] TournamentCrashGuard failed: " + ex);
		}
	}

	private static ItemObject GetFallbackWeapon()
	{
		if (_fallbackWeapon != null)
		{
			return _fallbackWeapon;
		}
		MBObjectManager instance = MBObjectManager.Instance;
		if (instance == null)
		{
			return null;
		}
		string[] array = new string[2] { "clone_riot_baton", "bothan_stun_stick" };
		foreach (string objectName in array)
		{
			ItemObject itemObject = instance.GetObject<ItemObject>(objectName);
			if (itemObject != null)
			{
				_fallbackWeapon = itemObject;
				return itemObject;
			}
		}
		return null;
	}

	private static ItemObject GetFallbackArmor()
	{
		if (_fallbackArmor != null)
		{
			return _fallbackArmor;
		}
		MBObjectManager instance = MBObjectManager.Instance;
		if (instance == null)
		{
			return null;
		}
		string[] array = new string[3] { "sc_civilian_suit", "sc_civilian_robe", "sc_civilian_travel_clothes" };
		foreach (string objectName in array)
		{
			ItemObject itemObject = instance.GetObject<ItemObject>(objectName);
			if (itemObject != null)
			{
				_fallbackArmor = itemObject;
				return itemObject;
			}
		}
		return null;
	}

	public static void PostfixParticipantArmor(BasicCharacterObject participant, ref Equipment __result)
	{
		try
		{
			if (__result == null)
			{
				__result = new Equipment();
			}
			bool flag = false;
			for (int i = 0; i < 4; i++)
			{
				if (__result.GetEquipmentFromSlot((EquipmentIndex)i).Item != null)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				ItemObject fallbackWeapon = GetFallbackWeapon();
				if (fallbackWeapon != null)
				{
					__result.AddEquipmentToSlotWithoutAgent(EquipmentIndex.WeaponItemBeginSlot, new EquipmentElement(fallbackWeapon));
				}
			}
			if (__result.GetEquipmentFromSlot(EquipmentIndex.Body).Item == null)
			{
				ItemObject fallbackArmor = GetFallbackArmor();
				if (fallbackArmor != null)
				{
					__result.AddEquipmentToSlotWithoutAgent(EquipmentIndex.Body, new EquipmentElement(fallbackArmor));
				}
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Native Guard] TournamentCrashGuard armor guard error: " + ex.Message);
		}
	}

	public static Exception FinalizerOpenMission(Exception __exception)
	{
		if (__exception != null)
		{
			Debug.Print("[SC Native Guard] TournamentCrashGuard caught OpenMission exception: " + __exception);
			InformationManager.DisplayMessage(new InformationMessage("Tournament mission hit an error and was safely aborted instead of crashing."));
		}
		return null;
	}

	public static Exception FinalizerLog(Exception __exception)
	{
		if (__exception != null)
		{
			Debug.Print("[SC Native Guard] TournamentCrashGuard caught participant exception: " + __exception);
		}
		return null;
	}
}
