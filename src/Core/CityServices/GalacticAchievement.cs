using System.Collections.Generic;

namespace SeparatistCrisis.CityServices
{
	public sealed class GalacticAchievement
	{
		public string Id;

		public string Category;

		public string Tier;

		public string Name;

		public string Description;

		public string Metric;

		public int Target;

		public int Credits;

		public int Renown;

		public int PartyCapacity;

		public int FocusPoints;

		public int AttributePoints;

		public bool Hidden;

		public string BasicRewardText
		{
			get
			{
				List<string> list = new List<string>();
				if (Credits > 0)
				{
					list.Add(Credits.ToString("N0") + " credits");
				}
				if (Renown > 0)
				{
					list.Add(Renown.ToString("N0") + " renown");
				}
				if (list.Count != 0)
				{
					return string.Join(" + ", list);
				}
				return "No reward";
			}
		}

		public string BonusText
		{
			get
			{
				List<string> list = new List<string>();
				if (PartyCapacity > 0)
				{
					list.Add("+" + PartyCapacity + " troop capacity");
				}
				if (FocusPoints > 0)
				{
					list.Add("+" + FocusPoints + " focus point" + ((FocusPoints == 1) ? "" : "s"));
				}
				if (AttributePoints > 0)
				{
					list.Add("+" + AttributePoints + " attribute point" + ((AttributePoints == 1) ? "" : "s"));
				}
				return string.Join(" + ", list);
			}
		}

		public string RewardText
		{
			get
			{
				if (!string.IsNullOrEmpty(BonusText))
				{
					if (Credits != 0 || Renown != 0)
					{
						return BasicRewardText + " + " + BonusText;
					}
					return BonusText;
				}
				return BasicRewardText;
			}
		}
	}
}
