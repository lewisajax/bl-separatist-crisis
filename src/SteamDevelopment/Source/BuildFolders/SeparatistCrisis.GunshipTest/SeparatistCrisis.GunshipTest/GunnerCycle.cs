namespace SeparatistCrisis.GunshipTest;

public static class GunnerCycle
{
	public static bool Release(bool clear, bool ready, float held)
	{
		if (clear && ready)
		{
			return held >= 0.3f;
		}
		return false;
	}
}
