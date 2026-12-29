using TaleWorlds.CampaignSystem;

namespace SeparatistCrisis.Helpers;

internal static class CampaignTimeHelper
{
	public static float ElapsedDaysBetween(CampaignTime endDate, CampaignTime srartDate)
	{
		return (float)(FieldAccessHelper.CampaignTimeNumTicksByRef(ref endDate) - FieldAccessHelper.CampaignTimeNumTicksByRef(ref srartDate)) / 864000000f;
	}
}
