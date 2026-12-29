using System;

namespace SeparatistCrisis.GunshipTest;

public static class RadioEntry
{
	public static float Score(float target, float player)
	{
		return Math.Min(target, player) + 0.1f * Math.Max(target, player);
	}

	public static float Height(float target, float player)
	{
		if (!(Math.Min(target, player) < 120f))
		{
			return 12.192f;
		}
		return 30.48f;
	}

	public static float PathHeight(float remaining, float total, float from, bool outbound, float cruise)
	{
		float num = Math.Max(0f, Math.Min(1f, (remaining - 2f) / Math.Max(0.01f, total - 2f)));
		if (!outbound)
		{
			return cruise * num;
		}
		return from + (cruise - from) * (1f - num);
	}
}
