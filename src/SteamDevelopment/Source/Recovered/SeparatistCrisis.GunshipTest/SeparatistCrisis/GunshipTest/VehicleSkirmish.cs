using System;

namespace SeparatistCrisis.GunshipTest;

public static class VehicleSkirmish
{
	public const float Lift = 0.76f;

	public static float Radius(int lane)
	{
		return 45f + 24f * (float)Math.Max(0, lane);
	}

	public static void Heading(float x, float y, float radius, int side, out float dx, out float dy)
	{
		float num = (float)Math.Sqrt(x * x + y * y);
		if (num < 0.001f)
		{
			dx = 1f;
			dy = 0f;
			return;
		}
		x /= num;
		y /= num;
		float num2 = Math.Max(-1.8f, Math.Min(1.8f, (radius - num) / 18f));
		dx = (0f - y) * (float)side + x * num2;
		dy = x * (float)side + y * num2;
		float num3 = (float)Math.Sqrt(dx * dx + dy * dy);
		dx /= num3;
		dy /= num3;
	}
}
