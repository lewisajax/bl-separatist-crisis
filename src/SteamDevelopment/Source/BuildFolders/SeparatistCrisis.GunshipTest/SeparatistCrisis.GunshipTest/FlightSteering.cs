using System;

namespace SeparatistCrisis.GunshipTest;

public static class FlightSteering
{
	private const float Accel = 0.85f;

	private const float Brake = 1.2f;

	public static float Step(ref float rate, float error, float speed, float dt, bool active)
	{
		if (dt <= 0f)
		{
			return 0f;
		}
		float val = 0.65f - 0.17f * Math.Max(0f, Math.Min(1f, speed / 25f));
		float num = (active ? ((float)Math.Sign(error) * Math.Min(val, (float)Math.Sqrt(2.4f * Math.Abs(error)))) : 0f);
		float num2 = ((Math.Sign(rate) == Math.Sign(num) && Math.Abs(num) > Math.Abs(rate)) ? 0.85f : 1.2f) * dt;
		if (rate == 0f)
		{
			num2 = 0.85f * dt;
		}
		rate += Math.Max(0f - num2, Math.Min(num2, num - rate));
		float num3 = rate * dt;
		if (active && Math.Sign(num3) == Math.Sign(error) && Math.Abs(num3) >= Math.Abs(error))
		{
			rate = 0f;
			return error;
		}
		return num3;
	}
}
