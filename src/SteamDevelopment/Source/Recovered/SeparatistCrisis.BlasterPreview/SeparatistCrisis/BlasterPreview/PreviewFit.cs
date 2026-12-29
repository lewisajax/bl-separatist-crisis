using System;

namespace SeparatistCrisis.BlasterPreview;

public static class PreviewFit
{
	public static int[] Axes(float x, float y, float z)
	{
		float[] d = new float[3] { x, y, z };
		int[] array = new int[3] { 0, 1, 2 };
		Array.Sort(array, (int i, int j) => d[j].CompareTo(d[i]));
		return array;
	}

	public static float Half(float x, float y, float z)
	{
		return Math.Max(0.05f, Math.Max(x, Math.Max(y, z)) * 0.64f);
	}
}
