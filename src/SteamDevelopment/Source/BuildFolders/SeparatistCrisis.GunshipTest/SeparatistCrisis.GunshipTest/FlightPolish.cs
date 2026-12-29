using System;

namespace SeparatistCrisis.GunshipTest;

public static class FlightPolish
{
	public const float MaxSpeed = 25f;

	public const float Acceleration = 10f;

	public const float Braking = 12f;

	private static float Clamp(float v, float min, float max)
	{
		return Math.Max(min, Math.Min(max, v));
	}

	public static float Speed(float current, float target, float dt)
	{
		target = Clamp(target, 0f, 25f);
		dt = Math.Max(0f, dt);
		if (!(current < target))
		{
			return Math.Max(target, current - 12f * dt);
		}
		return Math.Min(target, current + 10f * dt);
	}

	public static float Bob(float clock, float speed)
	{
		float num = 0.9f - 0.45f * Clamp(speed / 25f, 0f, 1f);
		float num2 = 0.5f * (1f - (float)Math.Cos((double)(clock * 2f) * Math.PI / 2.8));
		float num3 = 0.5f * (1f - (float)Math.Cos((double)(clock * 2f) * Math.PI / 1.47));
		return num * (0.9f * num2 + 0.1f * num3);
	}

	public static float Smooth(float current, float target, float dt)
	{
		return current + (target - current) * (1f - (float)Math.Exp(-3f * Math.Max(0f, dt)));
	}

	public static float Pitch(float clock, float speed, float acceleration)
	{
		float num = Clamp(acceleration / 10f, -1f, 1f);
		return (float)Math.PI / 180f * (5.2f * num + 1.1f * Clamp(speed / 25f, 0f, 1f) + 0.45f * (float)Math.Sin((double)(clock * 2f) * Math.PI / 3.7));
	}

	public static float Bank(float clock, float speed, float turnRate)
	{
		float num = Clamp(speed / 25f, 0f, 1f);
		return (float)Math.PI / 180f * (10.5f * Clamp(turnRate, -1f, 1f) * num + 0.3f * (float)Math.Sin((double)(clock * 2f) * Math.PI / 4.3));
	}
}
