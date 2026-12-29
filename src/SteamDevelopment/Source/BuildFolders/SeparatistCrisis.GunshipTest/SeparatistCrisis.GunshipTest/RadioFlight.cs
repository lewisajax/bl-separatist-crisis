using System;

namespace SeparatistCrisis.GunshipTest;

public static class RadioFlight
{
	public const float CruiseHeight = 12.192f;

	public const float VerticalSeconds = 5f;

	public static int PassengerCount => 6;

	public static float Side(int i)
	{
		if (i >= 3)
		{
			return -1f;
		}
		return 1f;
	}

	public static float Row(int i)
	{
		return 0.768f - (float)(i % 3) * 0.768f;
	}

	private static float Ease(float t)
	{
		t = Math.Max(0f, Math.Min(1f, t));
		return t * t * (3f - 2f * t);
	}

	public static float Height(float distance, bool outbound, float elapsed)
	{
		return 12.192f * Ease(outbound ? (elapsed / 5f) : ((distance - 2f) / 55f));
	}

	public static float PathHeight(float remaining, float total, float from, bool outbound)
	{
		float num = Math.Max(0f, Math.Min(1f, (remaining - 2f) / Math.Max(0.01f, total - 2f)));
		if (!outbound)
		{
			return 12.192f * num;
		}
		return from + (12.192f - from) * (1f - num);
	}

	public static float Descent(float elapsed)
	{
		return 12.192f * (1f - Ease(elapsed / 5f));
	}

	public static float Climb(float from, float elapsed)
	{
		return from + (12.192f - from) * Ease(elapsed / 5f);
	}
}
