using System;

namespace SeparatistCrisis.GunshipTest;

public sealed class RadioLandingTiming
{
	public const float HoverSeconds = 2f;

	private float stableSince = -1f;

	private float departAt = -1f;

	public static float ApproachSpeed(float distance, float total)
	{
		float num = Math.Max(0f, distance - 2f);
		float num2 = Math.Max(0.01f, (total - 2f) * 0.15f);
		if (num <= num2)
		{
			return Math.Min(5f, (float)Math.Sqrt(6f * num));
		}
		return Math.Min(25f, (float)Math.Sqrt(25f + 24f * (num - num2)));
	}

	public bool Observe(bool safe, float now)
	{
		if (!safe)
		{
			stableSince = -1f;
			return false;
		}
		if (stableSince < 0f)
		{
			stableSince = now;
		}
		return now - stableSince >= 2f;
	}

	public void Deploy(float now)
	{
		departAt = now + 2f;
	}

	public bool HoldDeparture(float now)
	{
		if (departAt >= 0f)
		{
			return now < departAt;
		}
		return false;
	}

	public void Reset()
	{
		stableSince = -1f;
		departAt = -1f;
	}
}
