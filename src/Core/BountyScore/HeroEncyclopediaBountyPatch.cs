using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Pages;

namespace SeparatistCrisis.BountyScore
{
	[HarmonyPatch(typeof(EncyclopediaHeroPageVM), "RefreshValues")]
	internal static class HeroEncyclopediaBountyPatch
	{
		private static void Postfix(EncyclopediaHeroPageVM __instance)
		{
			try
			{
				if (__instance == null || ScoreBehavior.Instance == null || !(__instance.Obj is Hero { IsDead: false } hero))
				{
					return;
				}
				int score = ScoreBehavior.Instance.GetScore(hero);
				if (score > 0)
				{
					string text = "Bounty Score: " + score + "/400";
					if (__instance.InformationText == null)
					{
						__instance.InformationText = text;
					}
					else if (!__instance.InformationText.Contains("Bounty Score:"))
					{
						__instance.InformationText = __instance.InformationText + "\n" + text;
					}
				}
			}
			catch (Exception)
			{
			}
		}
	}
}
