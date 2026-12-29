using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace SCNativeGuard;

public static class WeaponsQuest
{
	private static FieldInfo price;

	private static FieldInfo index;

	private static Type issue;

	private static bool installed;

	public static void Install()
	{
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Expected Obj, but got Unknown
		//IL_0158: Expected Obj, but got Unknown
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Expected Obj, but got Unknown
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Expected Obj, but got Unknown
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Expected Obj, but got Unknown
		if (installed)
		{
			return;
		}
		try
		{
			Type? type = typeof(Campaign).Assembly.GetType("TaleWorlds.CampaignSystem.Issues.GangLeaderNeedsWeaponsIssueQuestBehavior", throwOnError: true);
			issue = type.GetNestedType("GangLeaderNeedsWeaponsIssue", BindingFlags.Public | BindingFlags.NonPublic);
			FieldInfo fieldInfo = AccessTools.Field(type, "_canBeRequestedWeaponClassList");
			WeaponClass[] array = (WeaponClass[])fieldInfo.GetValue(null);
			price = AccessTools.Field(issue, "_averagePriceForItem");
			index = AccessTools.Field(issue, "_requiredWeaponClassIndex");
			MethodInfo methodInfo = AccessTools.PropertyGetter(issue, "RequestedWeaponAmount");
			MethodInfo methodInfo2 = AccessTools.PropertyGetter(issue, "RequestedWeaponClass");
			MethodInfo methodInfo3 = AccessTools.Method(type, "GetNeededClassTextObject", (Type[])null, (Type[])null);
			ConstructorInfo constructorInfo = AccessTools.Constructor(issue, new Type[1] { typeof(Hero) }, false);
			if (array.Length != 1 || array[0] != WeaponClass.OneHandedAxe || price == null || index == null || methodInfo == null || methodInfo2 == null || methodInfo3 == null || constructorInfo == null)
			{
				throw new InvalidOperationException("Native quest signature changed");
			}
			Harmony val = new Harmony("sc.nativeguard.gangweapons");
			val.Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(WeaponsQuest), "Repair", (Type[])null), new HarmonyMethod(typeof(WeaponsQuest), "Minimum", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			val.Patch((MethodBase)methodInfo2, new HarmonyMethod(typeof(WeaponsQuest), "Repair", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			val.Patch((MethodBase)methodInfo3, new HarmonyMethod(typeof(WeaponsQuest), "Label", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			val.Patch((MethodBase)constructorInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(WeaponsQuest), "Repair", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			fieldInfo.SetValue(null, new WeaponClass[1] { WeaponClass.Crossbow });
			installed = true;
			Debug.Print("[SC Native Guard] Gang leader weapon quest now requests market blasters.");
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Native Guard] Weapon quest installation failed: " + ex);
		}
	}

	public static bool Label(WeaponClass requestedWeaponClass, ref TextObject __result)
	{
		if (!installed || requestedWeaponClass != WeaponClass.Crossbow)
		{
			return true;
		}
		__result = new TextObject("{=!}blasters");
		return false;
	}

	public static void Minimum(ref int __result)
	{
		if (installed && __result < 1)
		{
			__result = 1;
		}
	}

	public static void Repair(object __instance)
	{
		if (!installed || __instance == null)
		{
			return;
		}
		int num = (int)price.GetValue(__instance);
		int num2 = (int)index.GetValue(__instance);
		if (num > 0 && num2 == 0)
		{
			return;
		}
		long num3 = 0L;
		long num4 = 0L;
		foreach (Settlement item2 in Settlement.All)
		{
			if (!item2.IsTown)
			{
				continue;
			}
			for (int i = 0; i < item2.ItemRoster.Count; i++)
			{
				ItemRosterElement itemRosterElement = item2.ItemRoster[i];
				ItemObject item = itemRosterElement.EquipmentElement.Item;
				if (item != null && item.PrimaryWeapon?.WeaponClass == WeaponClass.Crossbow && !item.NotMerchandise && itemRosterElement.Amount > 0 && itemRosterElement.EquipmentElement.ItemValue > 0)
				{
					num3 += (long)itemRosterElement.EquipmentElement.ItemValue * (long)itemRosterElement.Amount;
					num4 += itemRosterElement.Amount;
				}
			}
		}
		if (num4 == 0L)
		{
			foreach (ItemObject objectType in MBObjectManager.Instance.GetObjectTypeList<ItemObject>())
			{
				if (objectType != null && objectType.PrimaryWeapon?.WeaponClass == WeaponClass.Crossbow && !objectType.NotMerchandise && objectType.Value > 0)
				{
					num3 += objectType.Value;
					num4++;
				}
			}
		}
		int num5 = (int)((num4 > 0) ? Math.Max(1L, Math.Min(2147483647L, num3 / num4)) : 1100);
		price.SetValue(__instance, num5);
		index.SetValue(__instance, 0);
		Debug.Print("[SC Native Guard] Repaired stale gang weapons quest price=" + num5 + " (market/catalog entries=" + num4 + ").");
	}
}
