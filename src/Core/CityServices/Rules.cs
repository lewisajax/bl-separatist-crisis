namespace SeparatistCrisis.CityServices
{
	public static class Rules
	{
		public const int Reward = 500;

		public static bool Win(bool open, bool done, bool field, bool playerWon, bool bandits)
		{
			return (open && !done) & field & playerWon & bandits;
		}

		public static bool Pay(string origin, string town, bool done, bool main)
		{
			if ((main & done) && !string.IsNullOrEmpty(origin))
			{
				return origin == town;
			}
			return false;
		}

		public static string Problem(int gold, int members, int limit, int price, bool available)
		{
			if (!available)
			{
				return "This vehicle is unavailable.";
			}
			if (members >= limit)
			{
				return "Your party is full.";
			}
			if (gold < price)
			{
				return "You need " + (price - gold) + " more credits.";
			}
			return null;
		}
	}
}
