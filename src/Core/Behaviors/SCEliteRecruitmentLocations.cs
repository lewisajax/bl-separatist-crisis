using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;

namespace SeparatistCrisis.Behaviors
{
	public static class SCEliteRecruitmentLocations
	{
		public static string Resolve(Settlement settlement)
		{
			if (settlement != null && settlement.IsVillage)
			{
				Clan ownerClan = settlement.OwnerClan;
				if (ownerClan != null)
				{
					CultureObject culture = ownerClan.Culture;
					if (culture != null)
					{
						string stringId = culture.StringId;
						string stringId2 = settlement.StringId;
						if (stringId2 == "castle_village_DW1_1")
						{
							if (stringId == "death_watch")
							{
								return "death_watch";
							}
						}
						else if (stringId2 == "castle_village_SA_JB1_1" && stringId == "nimbus")
						{
							return "separatist_army";
						}
					}
				}
				return null;
			}
			if (settlement != null && settlement.IsTown)
			{
				switch (settlement.StringId)
				{
				case "town_GR1":
					return "501_legion";
				case "town_GR_DO1":
					return "104_battalion";
				case "town_GR4":
					return "327_star";
				case "town_GR_IT1":
					return "212_battalion";
				case "town_GR_AD1":
					return "21_nova";
				case "town_GR_TR1":
					return "9_assault";
				case "town_GR_CH1":
					return "91_recon";
				case "town_GR_GA1":
					return "kamino";
				}
				Clan ownerClan2 = settlement.OwnerClan;
				if (ownerClan2 != null)
				{
					switch (ownerClan2.StringId)
					{
					case "501_legion":
						return "501_legion";
					case "104_battalion":
						return "104_battalion";
					case "327_star":
						return "327_star";
					case "212_battalion":
						return "212_battalion";
					case "21_nova":
						return "21_nova";
					case "9_assault":
						return "9_assault";
					case "91_recon":
						return "91_recon";
					case "kamino":
						return "kamino";
					case "separatist_army":
						return "separatist_army";
					case "new_mandalorians":
						return "new_mandalorians";
					}
					CultureObject culture2 = ownerClan2.Culture;
					if (culture2 != null)
					{
						switch (culture2.StringId)
						{
						case "separatist":
							return "separatist_army";
						case "death_watch":
							return "death_watch";
						case "new_mandalorians":
							return "new_mandalorians";
						}
					}
				}
			}
			return null;
		}
	}
}
