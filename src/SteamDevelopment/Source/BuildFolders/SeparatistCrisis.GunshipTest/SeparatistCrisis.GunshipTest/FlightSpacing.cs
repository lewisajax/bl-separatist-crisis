using System;

namespace SeparatistCrisis.GunshipTest;

public static class FlightSpacing
{
	public const float Separation = 22f;

	public static float Lane(int index)
	{
		if (index != 0)
		{
			return (float)((index + 1) / 2) * 22f * ((index % 2 == 1) ? 1f : (-1f));
		}
		return 0f;
	}

	public static float TurnSpeed(float alignment)
	{
		return Math.Max(0f, Math.Min(1f, (alignment - 0.2f) / 0.8f));
	}

	public static bool SafeStep(float currentSquared, float nextSquared)
	{
		if (!(nextSquared >= 484f))
		{
			return nextSquared >= currentSquared;
		}
		return true;
	}
}
