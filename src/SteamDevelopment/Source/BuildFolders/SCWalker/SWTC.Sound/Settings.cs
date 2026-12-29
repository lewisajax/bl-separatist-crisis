using System.Collections.Generic;
using System.Globalization;

namespace SWTC.Sound;

internal sealed class Settings
{
	public string Path;

	public readonly Dictionary<string, string> Values = new Dictionary<string, string>();

	public readonly List<string> Order = new List<string>();

	public readonly List<string> Bad = new List<string>();

	public string Str(string key, string def)
	{
		if (!Values.TryGetValue(key, out var value) || value.Length <= 0)
		{
			return def;
		}
		return value;
	}

	public float F(string key, float def)
	{
		if (Values.TryGetValue(key, out var value) && float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return result;
		}
		return def;
	}

	public bool B(string key, bool def)
	{
		if (!Values.TryGetValue(key, out var value))
		{
			return def;
		}
		switch (value.Trim().ToLowerInvariant())
		{
		case "1":
		case "true":
		case "on":
		case "yes":
			return true;
		case "0":
		case "false":
		case "off":
		case "no":
			return false;
		default:
			return def;
		}
	}
}
