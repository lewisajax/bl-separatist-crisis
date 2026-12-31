using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using SeparatistCrisis.BountyHunting;
using SeparatistCrisis.PartyVisuals;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SeparatistCrisis.RegionalClones
{
	internal static class Issue105Repairs
	{
		internal static void Install()
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected Obj, but got Unknown
			Harmony h = new Harmony("sc.regionalclones.issue105");
			Patch(h, AccessTools.Method(typeof(EndCaptivityAction), "ApplyByPeace", (Type[])null, (Type[])null), "PreserveWarrant", prefix: true);
			Patch(h, AccessTools.Method(typeof(EndCaptivityAction), "ApplyByEscape", (Type[])null, (Type[])null), "PreserveWarrant", prefix: true);
			Patch(h, AccessTools.Method(typeof(SCMobilePartyVisual), "Tick", (Type[])null, (Type[])null), "MapTick", prefix: false);
			Patch(h, AccessTools.Constructor(typeof(TextObject), new Type[2]
			{
				typeof(string),
				typeof(Dictionary<string, object>)
			}, false), "TranslateConstructor", prefix: true);
			Patch(h, AccessTools.Method(typeof(TextObject), "ToString", Type.EmptyTypes, (Type[])null), "TranslateRendered", prefix: false);
		}

		private static void Patch(Harmony h, MethodBase method, string name, bool prefix)
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Expected Obj, but got Unknown
			if (method == null)
			{
				return;
			}
			HarmonyMethod val = new HarmonyMethod(typeof(Issue105Repairs), name, (Type[])null);
			try
			{
				if (prefix)
				{
					h.Patch(method, val, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				else
				{
					h.Patch(method, (HarmonyMethod)null, val, (HarmonyMethod)null, (HarmonyMethod)null);
				}
			}
			catch (Exception ex)
			{
				Debug.Print("[SC A1.0.5] " + name + ": " + ex.Message);
			}
		}

		private static bool PreserveWarrant(Hero __0)
		{
			if (__0 == null || __0 == Hero.MainHero || Campaign.Current == null || !__0.IsPrisoner || __0.PartyBelongedToAsPrisoner != PartyBase.MainParty || MobileParty.MainParty.PrisonRoster.GetTroopCount(__0.CharacterObject) <= 0)
			{
				return true;
			}
			BountyHunterBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<BountyHunterBehavior>();
			if (campaignBehavior == null)
			{
				return true;
			}
			foreach (BountyTarget item in campaignBehavior.GetCapturedAwaitingTurnIn())
			{
				if (item != null && item.TargetHero == __0 && !item.IsPlayerBounty && (item.AssociatedQuest == null || item.AssociatedQuest.IsOngoing))
				{
					return false;
				}
			}
			return true;
		}

		private static void MapTick(SCMobilePartyVisual __instance)
		{
			GameEntity shipVisuals = __instance.ShipVisuals;
			if (shipVisuals == null)
			{
				return;
			}
			PartyBase mapEntity = __instance.MapEntity;
			if (mapEntity == null || mapEntity.MobileParty == null)
			{
				return;
			}
			if (mapEntity.MobileParty.CurrentSettlement != null)
			{
				if (shipVisuals.GetVisibilityExcludeParents())
				{
					shipVisuals.SetVisibilityExcludeParents(visible: false);
				}
			}
			else if (mapEntity.IsVisible && !mapEntity.MobileParty.IsTransitionInProgress && !shipVisuals.GetVisibilityExcludeParents())
			{
				shipVisuals.SetVisibilityExcludeParents(visible: true);
			}
		}

		private static bool BlasterId(string raw)
		{
			if (string.IsNullOrEmpty(raw) || !raw.StartsWith("{=", StringComparison.Ordinal))
			{
				return false;
			}
			int num = raw.IndexOf('}');
			if (num < 3)
			{
				return false;
			}
			return "|VqpmXU1m|3cBX5x0x|8ieLwTyG|97nYJcKO|aA8T7AsY|aIyRxlCf|BbaidhT4|bVUQyN8t|cD8a5zbZ|HB2wwuj6|j3J0Hbax|Jtx8Czql|JwWnpD40|KhCU9FZU|laWxqjBP|LCsu8rXa|Stykk4VR|sUFw8cDt|UZHvbYTr|VY7WQSgu|W0Zu4iDz|W7PaF7Lr|wFWdhNCN|WUaSub02|wUov3khT|Y9Af8mOd|YHjdf1uO|yz8xogMc|ZTt5Es7q|".Contains("|" + raw.Substring(2, num - 2) + "|");
		}

		private static string ReplaceBlaster(string text)
		{
			return text?.Replace("Crossbowman", "Blaster Trooper").Replace("crossbowmen", "blaster troops").Replace("Crossbows", "Blasters")
				.Replace("crossbows", "blasters")
				.Replace("Crossbow", "Blaster")
				.Replace("crossbow", "blaster");
		}

		private static void TranslateConstructor(ref string __0)
		{
			if (BlasterId(__0))
			{
				__0 = ReplaceBlaster(__0);
			}
		}

		private static void TranslateRendered(TextObject __instance, ref string __result)
		{
			if (BlasterId(__instance.Value))
			{
				__result = ReplaceBlaster(__result);
			}
		}
	}
}
