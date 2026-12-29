using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;

namespace SeparatistCrisis.Behaviors;

internal sealed class SCVolunteerModel : DefaultVolunteerModel
{
	public override CharacterObject GetBasicVolunteer(Hero sellerHero)
	{
		Settlement settlement = sellerHero?.CurrentSettlement;
		string text = SCMarketStockBehavior.MarketCulture(settlement);
		int num = SCRecruitmentPools.NotableIndex(sellerHero, settlement);
		string text2 = SCRecruitmentPools.SelectId(text, num, 1);
		if (sellerHero != null && sellerHero.IsRuralNotable && settlement != null && settlement.Village?.Bound?.IsCastle == true && num % 3 != 1)
		{
			if (text == "republic")
			{
				text2 = "republic_clone_arc_recruit";
			}
			else
			{
				text2 = ((text == "separatist") ? "separatist_b1_battle_droid_enforcer" : text2);
			}
		}
		return SCRecruitmentPools.Find(text2) ?? base.GetBasicVolunteer(sellerHero);
	}
}
