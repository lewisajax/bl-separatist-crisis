using System;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SWTC.Sound;

internal static class AtstHooks
{
	public delegate float SizeFn(Agent mount);

	public delegate float ArmourFn(Agent mount, ItemObject ammo, Agent shooter);

	public delegate void TargetFn(Agent mount, Agent target);

	public delegate bool HeadOnFn(Agent mount, Vec3 aimPoint);

	public static SizeFn Size;

	public static ArmourFn Armour;

	public static string LastNote = "";

	public static TargetFn Target;

	public static HeadOnFn Head;

	public static float SizeOf(Agent mount)
	{
		try
		{
			SizeFn size = Size;
			if (size != null && mount != null)
			{
				float num = size(mount);
				if (num > 0.05f && num < 20f)
				{
					return num;
				}
			}
		}
		catch (Exception)
		{
		}
		return 1f;
	}

	public static float ArmourMult(Agent mount, ItemObject ammo, Agent shooter)
	{
		LastNote = "";
		try
		{
			ArmourFn armour = Armour;
			if (armour != null && mount != null)
			{
				return armour(mount, ammo, shooter);
			}
		}
		catch (Exception)
		{
		}
		return 1f;
	}

	public static string ArmourNote()
	{
		return LastNote;
	}

	public static void NoteTarget(Agent mount, Agent target)
	{
		try
		{
			TargetFn target2 = Target;
			if (target2 != null && mount != null)
			{
				target2(mount, target);
			}
		}
		catch (Exception)
		{
		}
	}

	public static bool HeadOn(Agent mount, Vec3 aimPoint)
	{
		try
		{
			HeadOnFn head = Head;
			if (head != null && mount != null)
			{
				return head(mount, aimPoint);
			}
		}
		catch (Exception)
		{
		}
		return true;
	}
}
