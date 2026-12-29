using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.ObjectTypes;

public class Blaster : MBObjectBase
{
	public const uint TYPE_ID = 104u;

	public string WeaponId { get; private set; }

	public List<FiringMode> FiringModeFlags { get; private set; } = new List<FiringMode>();

	public List<float> ShootIntervals { get; private set; } = new List<float>();

	public static MBReadOnlyList<Blaster> All => MBObjectManager.Instance.GetObjectTypeList<Blaster>();

	public Blaster()
		: this(string.Empty, new List<FiringMode>(), new List<float>())
	{
	}

	public Blaster(string weaponId, List<FiringMode> firingModeFlags, List<float> shootIntervals)
	{
		WeaponId = weaponId;
		FiringModeFlags = firingModeFlags;
		ShootIntervals = shootIntervals;
	}

	public override void Deserialize(MBObjectManager objectManager, XmlNode node)
	{
		bool isInitialized = IsInitialized;
		base.Deserialize(objectManager, node);
		if (node == null)
		{
			return;
		}
		string text = node.Attributes?["weapon_id"]?.Value;
		if (text != null)
		{
			WeaponId = text;
		}
		else
		{
			WeaponId = string.Empty;
		}
		string text2 = node.Attributes?["firing_mode_flags"]?.Value;
		if (text2 != null)
		{
			text2 = text2.Substring(2);
		}
		if (uint.TryParse(text2, NumberStyles.HexNumber, null, out var result) && result != 0)
		{
			foreach (FiringMode value in Enum.GetValues(((FiringMode)result).GetType()))
			{
				if ((int)((uint)value & result) > 0)
				{
					FiringModeFlags.Add(value);
				}
			}
		}
		else
		{
			Debug.Print("Firing mode flag string could not be parsed");
		}
		string text3 = node.Attributes?["shoot_intervals"]?.Value;
		if (text3 != null)
		{
			char[] separator = new char[1] { ',' };
			string[] array = text3.Split(separator, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = array;
			foreach (string s in array2)
			{
				if (float.TryParse(s, out var result2))
				{
					ShootIntervals.Add(result2);
				}
			}
		}
		if (ShootIntervals.Count != FiringModeFlags.Count)
		{
			Debug.Print("ShootIntervals has a different size to FiringModeFlags");
		}
	}

	public static Blaster Find(string idString)
	{
		return MBObjectManager.Instance.GetObject<Blaster>(idString);
	}

	public static Blaster FindFirst(Func<Blaster, bool> predicate)
	{
		return All.FirstOrDefault(predicate);
	}

	public static IEnumerable<Blaster> FindAll(Func<Blaster, bool> predicate)
	{
		return All.Where(predicate);
	}
}
