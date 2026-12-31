using System;
using TaleWorlds.Library;

namespace SeparatistCrisis.Droideka
{
	internal static class DkMath
	{
		public static void Blend(float[] a, int ao, float[] b, int bo, float u, int parts, float[] o)
		{
			float num = 1f - u;
			for (int i = 0; i < parts; i++)
			{
				int num2 = i * 7;
				int num3 = ao + num2;
				int num4 = bo + num2;
				float num5 = ((a[num3] * b[num4] + a[num3 + 1] * b[num4 + 1] + a[num3 + 2] * b[num4 + 2] + a[num3 + 3] * b[num4 + 3] < 0f) ? (0f - u) : u);
				float num6 = a[num3] * num + b[num4] * num5;
				float num7 = a[num3 + 1] * num + b[num4 + 1] * num5;
				float num8 = a[num3 + 2] * num + b[num4 + 2] * num5;
				float num9 = a[num3 + 3] * num + b[num4 + 3] * num5;
				float num10 = (float)Math.Sqrt(num6 * num6 + num7 * num7 + num8 * num8 + num9 * num9);
				if (num10 < 1E-06f)
				{
					num6 = 0f;
					num7 = 0f;
					num8 = 0f;
					num9 = 1f;
					num10 = 1f;
				}
				o[num2] = num6 / num10;
				o[num2 + 1] = num7 / num10;
				o[num2 + 2] = num8 / num10;
				o[num2 + 3] = num9 / num10;
				o[num2 + 4] = a[num3 + 4] * num + b[num4 + 4] * u;
				o[num2 + 5] = a[num3 + 5] * num + b[num4 + 5] * u;
				o[num2 + 6] = a[num3 + 6] * num + b[num4 + 6] * u;
			}
		}

		public static Mat3 QM(float x, float y, float z, float w)
		{
			return new Mat3(new Vec3(1f - 2f * (y * y + z * z), 2f * (x * y + z * w), 2f * (x * z - y * w)), new Vec3(2f * (x * y - z * w), 1f - 2f * (x * x + z * z), 2f * (y * z + x * w)), new Vec3(2f * (x * z + y * w), 2f * (y * z - x * w), 1f - 2f * (x * x + y * y)));
		}

		public static void MQ(Mat3 m, out float x, out float y, out float z, out float w)
		{
			float x2 = m.s.x;
			float y2 = m.s.y;
			float z2 = m.s.z;
			float x3 = m.f.x;
			float y3 = m.f.y;
			float z3 = m.f.z;
			float x4 = m.u.x;
			float y4 = m.u.y;
			float z4 = m.u.z;
			float num = x2 + y3 + z4;
			if (num > 0f)
			{
				float num2 = (float)Math.Sqrt(num + 1f) * 2f;
				w = 0.25f * num2;
				x = (z3 - y4) / num2;
				y = (x4 - z2) / num2;
				z = (y2 - x3) / num2;
			}
			else if (x2 > y3 && x2 > z4)
			{
				float num3 = (float)Math.Sqrt(1f + x2 - y3 - z4) * 2f;
				w = (z3 - y4) / num3;
				x = 0.25f * num3;
				y = (x3 + y2) / num3;
				z = (x4 + z2) / num3;
			}
			else if (y3 > z4)
			{
				float num4 = (float)Math.Sqrt(1f + y3 - x2 - z4) * 2f;
				w = (x4 - z2) / num4;
				x = (x3 + y2) / num4;
				y = 0.25f * num4;
				z = (y4 + z3) / num4;
			}
			else
			{
				float num5 = (float)Math.Sqrt(1f + z4 - x2 - y3) * 2f;
				w = (y2 - x3) / num5;
				x = (x4 + z2) / num5;
				y = (y4 + z3) / num5;
				z = 0.25f * num5;
			}
		}

		public static Vec3 Mul(Mat3 m, Vec3 v)
		{
			return m.s * v.x + m.f * v.y + m.u * v.z;
		}

		public static Mat3 Mul(Mat3 a, Mat3 b)
		{
			return new Mat3(Mul(a, b.s), Mul(a, b.f), Mul(a, b.u));
		}

		public static Mat3 Axis(Vec3 axis, float a)
		{
			axis.Normalize();
			float num = (float)Math.Cos(a);
			float num2 = (float)Math.Sin(a);
			float num3 = 1f - num;
			float x = axis.x;
			float y = axis.y;
			float z = axis.z;
			return new Mat3(new Vec3(num3 * x * x + num, num3 * x * y + num2 * z, num3 * x * z - num2 * y), new Vec3(num3 * x * y - num2 * z, num3 * y * y + num, num3 * y * z + num2 * x), new Vec3(num3 * x * z + num2 * y, num3 * y * z - num2 * x, num3 * z * z + num));
		}

		public static MatrixFrame MF(Mat3 m, Vec3 o)
		{
			return new MatrixFrame(in m, in o);
		}

		public static MatrixFrame Compose(MatrixFrame p, MatrixFrame c)
		{
			return MF(Mul(p.rotation, c.rotation), p.origin + Mul(p.rotation, c.origin));
		}

		public static float Wrap(float a)
		{
			while ((double)a > Math.PI)
			{
				a -= (float)Math.PI * 2f;
			}
			while ((double)a < -Math.PI)
			{
				a += (float)Math.PI * 2f;
			}
			return a;
		}
	}
}
