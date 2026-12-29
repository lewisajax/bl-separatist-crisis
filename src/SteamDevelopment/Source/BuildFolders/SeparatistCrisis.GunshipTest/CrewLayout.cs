using System;

public static class CrewLayout
{
	public struct Point(float x, float y, float z)
	{
		public float X = x;

		public float Y = y;

		public float Z = z;
	}

	public static readonly Point[] Slots = new Point[6]
    {
        new Point(0.976f, 1.14f, 1.704f),
        new Point(1.0249125f, -0.2489669f, 1.704f),
        new Point(-0.976f, 1.14f, 1.704f),
        new Point(-1.0249125f, -0.0510337f, 1.704f),
        new Point(1.0249125f, -1.35f, 1.704f),
        new Point(-1.0354843f, -1.35f, 1.704f)
    };

	public static Point World(Point s, float x, float y, float z, float fx, float fy)
	{
		float num = (float)Math.Sqrt(fx * fx + fy * fy);
		if (num < 1E-05f)
		{
			fx = 0f;
			fy = 1f;
		}
		else
		{
			fx /= num;
			fy /= num;
		}
		return new Point(x + fy * s.X + fx * s.Y, y - fx * s.X + fy * s.Y, z + s.Z);
	}
}
