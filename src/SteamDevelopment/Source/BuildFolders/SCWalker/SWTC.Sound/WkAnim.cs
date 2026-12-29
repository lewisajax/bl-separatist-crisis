using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using TaleWorlds.Library;

namespace SWTC.Sound;

internal sealed class WkAnim
{
	public float Fps = 30f;

	public float Scale = 1f;

	public string[] Parts = new string[0];

	public readonly Dictionary<string, int[]> Chains = new Dictionary<string, int[]>();

	public readonly Dictionary<string, int[]> Groups = new Dictionary<string, int[]>();

	public readonly Dictionary<string, int> PointPart = new Dictionary<string, int>();

	public readonly Dictionary<string, Vec3> Points = new Dictionary<string, Vec3>();

	public readonly Dictionary<string, float[]> Values = new Dictionary<string, float[]>();

	public readonly Dictionary<string, WkClip> Clips = new Dictionary<string, WkClip>();

	public float[] PivotRest;

	public float V(string k, float def)
	{
		if (!Values.TryGetValue(k, out var value) || value.Length == 0)
		{
			return def;
		}
		return value[0];
	}

	public int Part(string name)
	{
		return Array.IndexOf(Parts, name);
	}

	public int[] Group(string g)
	{
		if (!Groups.TryGetValue(g, out var value))
		{
			return new int[0];
		}
		return value;
	}

	public static WkAnim Load(string path, out string error)
	{
		error = null;
		WkAnim wkAnim = new WkAnim();
		WkClip wkClip = null;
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
				wkAnim.Fps = float.Parse(array2[1], invariantCulture);
				break;
			case "scale":
				wkAnim.Scale = float.Parse(array2[1], invariantCulture);
				break;
			case "parts":
			{
				wkAnim.Parts = new string[int.Parse(array2[1], invariantCulture)];
				for (int k = 0; k < wkAnim.Parts.Length; k++)
				{
					wkAnim.Parts[k] = array2[2 + k];
				}
				break;
			}
			case "chain":
				wkAnim.Chains[array2[1]] = wkAnim.Idx(array2, 2);
				break;
			case "group":
				wkAnim.Groups[array2[1]] = wkAnim.Idx(array2, 2);
				break;
			case "point":
				wkAnim.PointPart[array2[1]] = ((array2[2] == "-") ? (-1) : wkAnim.Part(array2[2]));
				wkAnim.Points[array2[1]] = new Vec3(float.Parse(array2[3], invariantCulture), float.Parse(array2[4], invariantCulture), float.Parse(array2[5], invariantCulture));
				break;
			case "value":
			{
				float[] array3 = new float[array2.Length - 2];
				for (int l = 0; l < array3.Length; l++)
				{
					array3[l] = float.Parse(array2[2 + l], invariantCulture);
				}
				wkAnim.Values[array2[1]] = array3;
				break;
			}
			case "clip":
				wkClip = new WkClip();
				wkClip.Name = array2[1];
				wkClip.Count = int.Parse(array2[2], invariantCulture);
				wkClip.Loop = array2[3] == "1";
				wkClip.Data = new float[wkClip.Count * wkAnim.Parts.Length * 7];
				wkAnim.Clips[wkClip.Name] = wkClip;
				break;
			case "f":
			{
				int num3 = wkAnim.Parts.Length * 7;
				if (wkClip == null || wkClip.Filled >= wkClip.Count)
				{
					error = "line " + num + ": frame outside a clip";
					return null;
				}
				if (array2.Length - 1 != num3)
				{
					error = "line " + num + ": " + (array2.Length - 1) + " numbers, expected " + num3;
					return null;
				}
				int num4 = wkClip.Filled * num3;
				for (int j = 0; j < num3; j++)
				{
					wkClip.Data[num4 + j] = float.Parse(array2[1 + j], invariantCulture);
				}
				wkClip.Filled++;
				break;
			}
			}
		}
		foreach (WkClip value in wkAnim.Clips.Values)
		{
			if (value.Filled != value.Count)
			{
				error = "clip " + value.Name + " has " + value.Filled + " of " + value.Count + " frames";
				return null;
			}
		}
		if (wkAnim.Parts.Length == 0)
		{
			error = "no parts line";
			return null;
		}
		if (!wkAnim.Clips.ContainsKey("idle") || !wkAnim.Clips.ContainsKey("walk"))
		{
			error = "clips 'idle' and 'walk' are required";
			return null;
		}
		wkAnim.PivotRest = new float[wkAnim.Parts.Length * 7];
		wkAnim.Clips["idle"].SamplePhase(0f, wkAnim.Parts.Length, wkAnim.PivotRest);
		return wkAnim;
	}

	private int[] Idx(string[] t, int from)
	{
		List<int> list = new List<int>();
		for (int i = from; i < t.Length; i++)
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
