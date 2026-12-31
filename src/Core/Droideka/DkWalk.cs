using System;

namespace SeparatistCrisis.Droideka
{
	internal static class DkWalk
	{
		public static float PhaseDelta(float dist, float dt, float cap, float stride, bool back)
		{
			return (back ? (-1f) : 1f) * Math.Min(Math.Max(0f, dist), Math.Max(0.01f, cap) * Math.Max(0f, dt)) / Math.Max(0.2f, stride);
		}
	}
}
