using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using TaleWorlds.Library;

namespace SWDroideka;

internal sealed class DkAnim
{
	public float Fps = 15f;

	public string[] Parts = new string[0];

	public int[] ArmL = new int[0];

	public int[] ArmR = new int[0];

	public readonly List<Vec3> MuzzleL = new List<Vec3>();

	public readonly List<Vec3> MuzzleR = new List<Vec3>();

	public readonly Dictionary<string, float[]> Values = new Dictionary<string, float[]>();

	public readonly Dictionary<string, DkClip> Clips = new Dictionary<string, DkClip>();

	public int HandL = -1;

	public int HandR = -1;

	public int UpperL = -1;

	public int UpperR = -1;

	public float V(string k, float def)
	{
		if (!Values.TryGetValue(k, out var value) || value.Length == 0)
		{
			return def;
		}
		return value[0];
	}

	public Vec3 V3(string k, Vec3 def)
	{
		if (!Values.TryGetValue(k, out var value) || value.Length < 3)
		{
			return def;
		}
		return new Vec3(value[0], value[1], value[2]);
	}

	public static DkAnim Load(string path, out string error)
	{
		error = null;
		DkAnim dkAnim = new DkAnim();
		DkClip dkClip = null;
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		int num = 0;
		string[] array = File.ReadAllLines(path);
		foreach (string text in array)
		{
			num++;
			int num2 = text.IndexOf('#');
			string text2 = ((num2 >= 0) ? text.Substring(0, num2) : text).Trim();
			if (text2.Length == 0)
			{
				continue;
			}
			string[] array2 = text2.Split(new char[2] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
			switch (array2[0])
			{
			case "fps":
				dkAnim.Fps = float.Parse(array2[1], invariantCulture);
				break;
			case "parts":
			{
				dkAnim.Parts = new string[int.Parse(array2[1], invariantCulture)];
				for (int l = 0; l < dkAnim.Parts.Length; l++)
				{
					dkAnim.Parts[l] = array2[2 + l];
				}
				break;
			}
			case "arm_l":
				dkAnim.ArmL = dkAnim.Idx(array2);
				break;
			case "arm_r":
				dkAnim.ArmR = dkAnim.Idx(array2);
				break;
			case "muzzle":
				((array2[1] == "l") ? dkAnim.MuzzleL : dkAnim.MuzzleR).Add(new Vec3(float.Parse(array2[2], invariantCulture), float.Parse(array2[3], invariantCulture), float.Parse(array2[4], invariantCulture)));
				break;
			case "value":
			{
				float[] array3 = new float[array2.Length - 2];
				for (int k = 0; k < array3.Length; k++)
				{
					array3[k] = float.Parse(array2[2 + k], invariantCulture);
				}
				dkAnim.Values[array2[1]] = array3;
				break;
			}
			case "clip":
				dkClip = new DkClip();
				dkClip.Name = array2[1];
				dkClip.Count = int.Parse(array2[2], invariantCulture);
				dkClip.Loop = array2[3] == "1";
				dkClip.Data = new float[dkClip.Count * dkAnim.Parts.Length * 7];
				dkAnim.Clips[dkClip.Name] = dkClip;
				break;
			case "f":
			{
				if (dkClip == null || dkClip.Filled >= dkClip.Count)
				{
					error = "line " + num + ": frame outside a clip";
					return null;
				}
				int num3 = dkAnim.Parts.Length * 7;
				if (array2.Length - 1 != num3)
				{
					error = "line " + num + ": " + (array2.Length - 1) + " numbers, expected " + num3;
					return null;
				}
				int num4 = dkClip.Filled * num3;
				for (int j = 0; j < num3; j++)
				{
					dkClip.Data[num4 + j] = float.Parse(array2[1 + j], invariantCulture);
				}
				dkClip.Filled++;
				break;
			}
			}
		}
		foreach (DkClip value in dkAnim.Clips.Values)
		{
			if (value.Filled != value.Count)
			{
				error = "clip " + value.Name + " has " + value.Filled + " of " + value.Count + " frames";
				return null;
			}
		}
		array = new string[6] { "idle", "walk", "fold", "roll", "unfold", "brace" };
		foreach (string text3 in array)
		{
			if (!dkAnim.Clips.ContainsKey(text3))
			{
				error = "clip '" + text3 + "' missing";
				return null;
			}
		}
		dkAnim.HandL = Array.IndexOf(dkAnim.Parts, "hand_l");
		dkAnim.HandR = Array.IndexOf(dkAnim.Parts, "hand_r");
		dkAnim.UpperL = Array.IndexOf(dkAnim.Parts, "upperarm_l");
		dkAnim.UpperR = Array.IndexOf(dkAnim.Parts, "upperarm_r");
		if (dkAnim.Parts.Length == 0 || dkAnim.HandL < 0 || dkAnim.HandR < 0 || dkAnim.UpperL < 0 || dkAnim.UpperR < 0)
		{
			error = "parts line missing or no hand/upperarm parts";
			return null;
		}
		return dkAnim;
	}

	private int[] Idx(string[] t)
	{
		List<int> list = new List<int>();
		for (int i = 1; i < t.Length; i++)
		{
			int num = Array.IndexOf(Parts, t[i]);
			if (num >= 0)
			{
				list.Add(num);
			}
		}
		return list.ToArray();
	}
}
