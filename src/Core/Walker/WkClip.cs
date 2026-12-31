using System;

namespace SeparatistCrisis.Walker
{
	internal sealed class WkClip
	{
		public string Name;

		public int Count;

		public bool Loop;

		public float[] Data;

		public int Filled;

		public float Length(float fps)
		{
			if (Count > 1)
			{
				return (float)(Count - 1) / fps;
			}
			return 0f;
		}

		public void SamplePhase(float u, int parts, float[] o)
		{
			int num = parts * 7;
			if (Count <= 1)
			{
				Array.Copy(Data, 0, o, 0, num);
				return;
			}
			float num2 = Count - 1;
			float num3 = u * num2;
			if (Loop)
			{
				num3 %= num2;
				if (num3 < 0f)
				{
					num3 += num2;
				}
			}
			else
			{
				num3 = Math.Max(0f, Math.Min(num2, num3));
			}
			int num4 = (int)Math.Floor(num3);
			if (num4 >= Count - 1)
			{
				Array.Copy(Data, (Count - 1) * num, o, 0, num);
			}
			else
			{
				WkMath.Blend(Data, num4 * num, Data, (num4 + 1) * num, num3 - (float)num4, parts, o);
			}
		}
	}
}
