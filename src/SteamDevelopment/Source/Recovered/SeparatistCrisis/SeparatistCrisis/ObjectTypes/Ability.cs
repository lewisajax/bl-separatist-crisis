using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Xml;
using SeparatistCrisis.Abilities;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.ObjectTypes;

public class Ability : MBObjectBase
{
	public const uint TYPE_ID = 105u;

	private static Dictionary<string, Type>? _abilityTypes;

	public string Name { get; private set; }

	public Type? Action { get; private set; }

	public static MBReadOnlyList<Ability> All => MBObjectManager.Instance.GetObjectTypeList<Ability>();

	public override void Deserialize(MBObjectManager objectManager, XmlNode node)
	{
		bool isInitialized = IsInitialized;
		base.Deserialize(objectManager, node);
		if (_abilityTypes == null)
		{
			_abilityTypes = CollectAbilityTypes();
		}
		if (node != null)
		{
			if (node.Attributes == null || node.Attributes["name"] == null)
			{
				throw new ArgumentNullException("node");
			}
			Name = node.Attributes["name"].Value;
			if (_abilityTypes.TryGetValue(StringId, out Type value) && value != null)
			{
				Action = value;
			}
		}
	}

	public static Ability Find(string idString)
	{
		return MBObjectManager.Instance.GetObject<Ability>(idString);
	}

	public static Ability FindFirst(Func<Ability, bool> predicate)
	{
		return All.FirstOrDefault(predicate);
	}

	public static IEnumerable<Ability> FindAll(Func<Ability, bool> predicate)
	{
		return All.Where(predicate);
	}

	private static Dictionary<string, Type> CollectAbilityTypes()
	{
		Dictionary<string, Type> dictionary = new Dictionary<string, Type>();
		Assembly assembly = typeof(AbilityAttribute).Assembly;
		Assembly[] referencingAssembliesSafe = assembly.GetReferencingAssembliesSafe();
		Assembly[] array = referencingAssembliesSafe.Append(assembly).ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			foreach (Type item in array[i].GetTypesSafe())
			{
				if (typeof(BaseAbility).IsAssignableFrom(item))
				{
					object[] customAttributesSafe = item.GetCustomAttributesSafe(typeof(AbilityAttribute), inherit: false);
					if (customAttributesSafe != null && customAttributesSafe.Length == 1 && customAttributesSafe[0] is AbilityAttribute && customAttributesSafe[0] is AbilityAttribute abilityAttribute && item != null)
					{
						dictionary[abilityAttribute.StringId] = item;
					}
				}
			}
		}
		return dictionary;
	}
}
