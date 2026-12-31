using System;
using System.Reflection;
using HarmonyLib;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.Library;

namespace SeparatistCrisis.NotableNames
{
	public static class MercenaryPatch
	{
		public static void Install()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Expected Obj, but got Unknown
			MethodInfo methodInfo = typeof(LordConversationsCampaignBehavior).GetNestedType("<>c", BindingFlags.NonPublic)?.GetMethod("<AddHeroGeneralConversations>b__54_4", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (methodInfo == null || methodInfo.ReturnType != typeof(bool) || methodInfo.GetParameters().Length != 0)
			{
				Debug.Print("[SC Mercenary] Native power refusal delegate missing; unchanged.");
				return;
			}
			new Harmony("sc.mercenary.wartime").Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(MercenaryPatch), "BeforeRefusal", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			Debug.Print("[SC Mercenary] Wartime power-ratio refusal patch installed.");
		}

		public static bool BeforeRefusal(ref bool __result)
		{
			try
			{
				if (Hero.OneToOneConversationHero?.MapFaction is Kingdom kingdom && FactionHelper.GetTotalEnemyKingdomPower(kingdom) >= 1f && FactionHelper.CanPlayerOfferMercenaryService(kingdom, out var _, out var _))
				{
					__result = false;
					return false;
				}
			}
			catch (Exception ex)
			{
				Debug.Print("[SC Mercenary] " + ex.Message);
			}
			return true;
		}
	}
}
