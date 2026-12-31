using System;
using System.Collections.Generic;
using TaleWorlds.Library;

namespace SeparatistCrisis.Flight
{
	internal static class JetMath
	{
		public static float Towards(float v, float target, float maxDelta)
		{
			if (v < target)
			{
				return Math.Min(target, v + maxDelta);
			}
			return Math.Max(target, v - maxDelta);
		}

		public static Vec2 Towards(Vec2 v, Vec2 target, float maxDelta)
		{
			Vec2 vec = target - v;
			float length = vec.Length;
			if (length <= maxDelta || length < 1E-05f)
			{
				return target;
			}
			return v + vec * (maxDelta / length);
		}

		public static void Step(JetTuning t, ref FlyStep s, float dt, bool wantThrust, Vec2 wish, float wantVz, bool hover)
		{
			s.Empty = false;
			bool flag = s.Fuel > 0f;
			bool flag2 = wantThrust & flag;
			float target;
			if (s.Dash)
			{
				target = 0f;
			}
			else if (float.IsNaN(wantVz))
			{
				if (flag2)
				{
					target = t.Climb;
				}
				else
				{
					target = (flag ? (0f - t.Glide) : (0f - t.EmptyDescent));
				}
			}
			else
			{
				target = ((wantVz > 0f && !flag) ? (0f - t.EmptyDescent) : wantVz);
			}
			float fuel = s.Fuel;
			float num = ((s.FuelUseScale > 0f) ? s.FuelUseScale : 1f);
			if (flag2)
			{
				s.Fuel -= dt * (hover ? t.HoverRate : t.ThrustRate) * num;
			}
			else if (flag && s.Height > 0.05f)
			{
				s.Fuel -= dt * t.GlideRate * num;
			}
			if (s.Fuel <= 0f)
			{
				s.Fuel = 0f;
				s.Empty = fuel > 0f;
			}
			s.Thrust = flag2;
			float num2 = ((s.ControlScale > 0f) ? s.ControlScale : 1f);
			s.Vz = Towards(s.Vz, target, t.VAccel * num2 * dt);
			if (s.Height >= t.MaxHeight && s.Vz > 0f)
			{
				s.Vz = 0f;
			}
			if (s.Vz < 0f && s.Height < 1f)
			{
				s.Vz = Math.Max(s.Vz, 0f - t.LandSpeed);
			}
			s.Height += s.Vz * dt;
			if (s.Height > t.MaxHeight)
			{
				s.Height = t.MaxHeight;
			}
			if (!s.Dash)
			{
				float num3;
				if (s.Top > 0f)
				{
					num3 = s.Top;
				}
				else
				{
					num3 = (flag2 ? t.FlySpeed : t.GlideSpeed);
				}
				float num4 = wish.Length;
				if (num4 > num3 && num4 > 0.01f)
				{
					wish *= num3 / num4;
					num4 = num3;
				}
				float length = s.V.Length;
				if (length > num3 + 0.05f)
				{
					float num5 = Math.Max(num3, length - t.Drag * dt);
					Vec2 target2 = ((num4 > 0.1f) ? (wish * (num5 / num4)) : (s.V * (num5 / length)));
					s.V = Towards(s.V, target2, Math.Max(t.Accel * num2 * dt, length - num5));
				}
				else
				{
					s.V = Towards(s.V, wish, ((num4 > 0.1f) ? t.Accel : t.Drag) * num2 * dt);
				}
			}
		}

		public static bool SecondTap(ref float lastTapT, float now, float window)
		{
			if (now - lastTapT <= window)
			{
				lastTapT = -100f;
				return true;
			}
			lastTapT = now;
			return false;
		}

		public static int SideCap(int wearers, int min, float share, int cap)
		{
			int val = Math.Max(min, (int)Math.Ceiling(share * (float)wearers));
			return Math.Min(Math.Max(cap, min), val);
		}

		public static bool Glob(string pattern, string text)
		{
			if (pattern == null || text == null)
			{
				return false;
			}
			pattern = pattern.Trim().ToLowerInvariant();
			text = text.ToLowerInvariant();
			if (pattern == "*")
			{
				return true;
			}
			string[] array = pattern.Split(new char[1] { '*' });
			int startIndex = 0;
			for (int i = 0; i < array.Length; i++)
			{
				string text2 = array[i];
				if (text2.Length != 0)
				{
					int num = text.IndexOf(text2, startIndex, StringComparison.Ordinal);
					if (num < 0)
					{
						return false;
					}
					if (i == 0 && num != 0)
					{
						return false;
					}
					startIndex = num + text2.Length;
				}
			}
			string text3 = array[array.Length - 1];
			if (text3.Length > 0 && !text.EndsWith(text3, StringComparison.Ordinal))
			{
				return false;
			}
			return true;
		}

		public static bool Any(List<string> pats, string text)
		{
			for (int i = 0; i < pats.Count; i++)
			{
				if (Glob(pats[i], text))
				{
					return true;
				}
			}
			return false;
		}

		public static List<string> List(string v)
		{
			List<string> list = new List<string>();
			if (string.IsNullOrEmpty(v) || v.Trim() == "-")
			{
				return list;
			}
			string[] array = v.Split(new char[1] { ',' });
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (text.Length > 0)
				{
					list.Add(text);
				}
			}
			return list;
		}
	}
}
