using System;

namespace SeparatistCrisis.GunshipTest;

public static class FlightAltitude
{
	public static float Extra(float elapsed, bool transport)
	{
		if (transport)
		{
			return 0f;
		}
		float num = Math.Max(0f, Math.Min(1f, elapsed / 4f));
		return 11.432f * num * num * (3f - 2f * num);
	}
}
