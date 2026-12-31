using System;

namespace SeparatistCrisis.Droideka
{
	internal static class DkShield
	{
		public static bool Eligible(bool excluded, bool named, string type, string weaponClass, bool native)
		{
			if (!excluded)
			{
				if (!named)
				{
					if (native)
					{
						switch (type)
						{
						default:
							switch (weaponClass)
							{
							default:
								return weaponClass == "SlingStone";
							case "Arrow":
							case "Bolt":
							case "Javelin":
							case "ThrowingAxe":
							case "ThrowingKnife":
							case "Stone":
								break;
							}
							break;
						case "Arrows":
						case "Bolts":
						case "SlingStones":
							break;
						}
						return true;
					}
					return false;
				}
				return true;
			}
			return false;
		}

		public static float Entry(float x, float y, float z, float dx, float dy, float dz, float radius, float reach)
		{
			float num = x * x + y * y + z * z - radius * radius;
			if (num <= 0f)
			{
				return -1f;
			}
			float num2 = x * dx + y * dy + z * dz;
			if (num2 >= 0f)
			{
				return -1f;
			}
			float num3 = num2 * num2 - num;
			if (num3 < 0f)
			{
				return -1f;
			}
			float num4 = 0f - num2 - (float)Math.Sqrt(num3);
			if (!(num4 <= reach))
			{
				return -1f;
			}
			return num4;
		}
	}
}
