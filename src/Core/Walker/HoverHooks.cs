using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Walker
{
	internal static class HoverHooks
	{
		public delegate bool MountFn(Agent mount);

		public delegate bool SideFn(Agent mount, int shot, ref Vec3 pos, ref Vec3 nose);

		public delegate bool ArcFn(Agent mount, ref float yaw, ref float up, ref float down);

		public static MountFn Auto;

		public static SideFn Side;

		public static ArcFn Arc;

		public static bool AutoTurret(Agent mount)
		{
			try
			{
				MountFn auto = Auto;
				if (auto != null && mount != null)
				{
					return auto(mount);
				}
			}
			catch (Exception)
			{
			}
			return false;
		}

		public static bool SideGuns(Agent mount, int shot, ref Vec3 pos, ref Vec3 nose)
		{
			try
			{
				SideFn side = Side;
				if (side != null && mount != null)
				{
					return side(mount, shot, ref pos, ref nose);
				}
			}
			catch (Exception)
			{
			}
			return false;
		}

		public static bool SideArc(Agent mount, ref float yaw, ref float up, ref float down)
		{
			try
			{
				ArcFn arc = Arc;
				if (arc != null && mount != null)
				{
					return arc(mount, ref yaw, ref up, ref down);
				}
			}
			catch (Exception)
			{
			}
			return false;
		}
	}
}
