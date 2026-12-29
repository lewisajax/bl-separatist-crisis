using TaleWorlds.CampaignSystem;

namespace SeparatistCrisis.Helpers;

internal static class PlayerHelper
{
	public static Kingdom? GetOpposingKingdomIfPlayerKingdomProvided(Kingdom kingdom1, Kingdom kingdom2)
	{
		if (!((kingdom1 == Hero.MainHero.MapFaction) ^ (kingdom2 == Hero.MainHero.MapFaction)))
		{
			return null;
		}
		if (kingdom1 != Hero.MainHero.MapFaction)
		{
			return kingdom1;
		}
		return kingdom2;
	}
}
