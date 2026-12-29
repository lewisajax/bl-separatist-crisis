using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;

namespace SCNativeGuard;

public sealed class Longevity : DefaultHeroDeathProbabilityCalculationModel
{
	public static bool Protected(float age)
	{
		return age < 250f;
	}

	public override float CalculateHeroDeathProbability(Hero hero)
	{
		if (!Protected(hero.Age))
		{
			return base.CalculateHeroDeathProbability(hero);
		}
		return 0f;
	}
}
