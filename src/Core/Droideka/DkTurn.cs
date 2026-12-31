using System;
using System.Globalization;

namespace SeparatistCrisis.Droideka
{
	internal static class DkTurn
	{
		public const float Rad = (float)Math.PI / 180f;

		public static int Choose(float delta)
		{
			float num = Math.Abs(delta) / ((float)Math.PI / 180f);
			if (num < 7.5f)
			{
				return 0;
			}
			int num2 = Math.Min(90, Math.Max(5, (int)Math.Round(num / 5f, MidpointRounding.AwayFromZero) * 5));
			if (!(delta < 0f))
			{
				return num2;
			}
			return -num2;
		}

		public static string Name(int degrees)
		{
			return "turn_" + ((degrees > 0) ? "left_" : "right_") + Math.Abs(degrees).ToString(CultureInfo.InvariantCulture);
		}

		public static float Ease(float t)
		{
			t = Math.Max(0f, Math.Min(1f, t));
			return t * t * (3f - 2f * t);
		}

		public static float Heading(float start, int degrees, float elapsed, float duration)
		{
			return start + (float)degrees * ((float)Math.PI / 180f) * Ease(elapsed / Math.Max(0.001f, duration));
		}
	}
}
