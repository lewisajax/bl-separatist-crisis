using System;

namespace SWTC.Sound;

internal sealed class LiftProbe
{
	public int N;

	public int Up;

	public int Held;

	public int VisN;

	public int VisHeld;

	public float T;

	public float MaxA;

	public float MaxI;

	public float MaxV = -1f;

	public float SumA;

	public float SumI;

	public float MinIntended = 1f;

	public float Floor = 0.8f;

	public float Ratio = 0.6f;

	public void Reset()
	{
		N = (Up = (Held = (VisN = (VisHeld = 0))));
		T = (MaxA = (MaxI = (SumA = (SumI = 0f))));
		MaxV = -1f;
	}

	public void Add(float hI, float hA, float hV, float dt)
	{
		N++;
		T += dt;
		if (hA > MaxA)
		{
			MaxA = hA;
		}
		if (hI > MaxI)
		{
			MaxI = hI;
		}
		if (!float.IsNaN(hV) && hV > MaxV)
		{
			MaxV = hV;
		}
		if (hI < MinIntended)
		{
			return;
		}
		Up++;
		SumA += hA;
		SumI += hI;
		float num = Math.Max(Floor, Ratio * hI);
		bool flag = float.IsNaN(hV) || hV >= num;
		if (!float.IsNaN(hV))
		{
			VisN++;
			if (hV >= num)
			{
				VisHeld++;
			}
		}
		if ((hA >= num) & flag)
		{
			Held++;
		}
	}

	public int Verdict(int minUpFrames, float heldRatio, float minHeight, float maxSeconds, bool needVisual)
	{
		if (Up >= minUpFrames && (MaxI >= minHeight + 0.5f || T >= maxSeconds))
		{
			bool flag = !needVisual || VisN == 0 || (float)VisHeld / (float)VisN >= heldRatio;
			if (!(((float)Held / (float)Up >= heldRatio && MaxA >= minHeight) & flag))
			{
				return -1;
			}
			return 1;
		}
		if (T >= maxSeconds)
		{
			if (Up <= 0 || Held != 0 || !(MaxA < Floor))
			{
				return 2;
			}
			return -1;
		}
		return 0;
	}
}
