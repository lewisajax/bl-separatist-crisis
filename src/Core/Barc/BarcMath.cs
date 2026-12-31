using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Barc
{
	public static class BarcMath
	{
		public static int TargetSpacing(int stock, float diameter)
		{
			float num = Math.Max(1f, diameter);
			float num2 = num + Formation.GetDefaultUnitInterval(isMounted: true, stock);
			float num3 = num + Formation.GetDefaultUnitDistance(isMounted: true, stock);
			int result = stock;
			float num4 = float.MaxValue;
			for (int i = stock; i <= 24; i++)
			{
				float num5 = num + Formation.GetDefaultUnitInterval(isMounted: true, i);
				float num6 = num + Formation.GetDefaultUnitDistance(isMounted: true, i);
				if (!(num6 < 4.75f))
				{
					float num7 = num5 / num2 - 2f;
					float num8 = num6 / num3 - 2f;
					float num9 = num7 * num7 + num8 * num8;
					if (num9 < num4)
					{
						num4 = num9;
						result = i;
					}
				}
			}
			return result;
		}

		public static MatrixFrame Capture(MatrixFrame seat, MatrixFrame hand)
		{
			return seat.TransformToLocal(in hand);
		}

		public static MatrixFrame Target(MatrixFrame seat, MatrixFrame local)
		{
			return seat.TransformToParent(in local);
		}
	}
}
