using System;

namespace SeparatistCrisis.Droideka
{
	internal sealed class DkClip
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

		public void Sample(float t, float fps, int parts, float[] o)
		{
			int num = parts * 7;
			if (Count <= 1)
			{
				Array.Copy(Data, 0, o, 0, num);
				return;
			}
			float num2 = t * fps;
			float num3 = Count - 1;
			if (Loop)
			{
				num2 %= num3;
				if (num2 < 0f)
				{
					num2 += num3;
				}
			}
			else
			{
				num2 = Math.Max(0f, Math.Min(num3, num2));
			}
			int num4 = (int)Math.Floor(num2);
			if (num4 >= Count - 1)
			{
				Array.Copy(Data, (Count - 1) * num, o, 0, num);
				return;
			}
			float u = num2 - (float)num4;
			DkMath.Blend(Data, num4 * num, Data, (num4 + 1) * num, u, parts, o);
		}
	}
}
