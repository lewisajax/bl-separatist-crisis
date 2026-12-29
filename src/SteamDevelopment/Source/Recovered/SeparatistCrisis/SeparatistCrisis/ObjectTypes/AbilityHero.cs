using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.ObjectTypes;

public class AbilityHero : MBObjectBase
{
	public const uint TYPE_ID = 106u;

	public BasicCharacterObject? Character { get; private set; }

	public MBReadOnlyList<Ability> Abilities { get; private set; }

	public static MBReadOnlyList<AbilityHero> All => MBObjectManager.Instance.GetObjectTypeList<AbilityHero>();

	public override void Deserialize(MBObjectManager objectManager, XmlNode node)
	{
		bool isInitialized = IsInitialized;
		base.Deserialize(objectManager, node);
		if (node == null || objectManager == null)
		{
			return;
		}
		string text = node.Attributes?["character_id"]?.Value;
		if (text != null)
		{
			Character = objectManager.GetObject<BasicCharacterObject>(text);
		}
		Abilities = new MBReadOnlyList<Ability>();
		foreach (object childNode in node.ChildNodes)
		{
			XmlNode xmlNode = (XmlNode)childNode;
			if (xmlNode.Name == "AbilitySlot")
			{
				Ability ability = objectManager.ReadObjectReferenceFromXml<Ability>("action", xmlNode);
				if (ability != null)
				{
					Abilities.Add(ability);
				}
			}
		}
	}

	public static AbilityHero Find(string idString)
	{
		return MBObjectManager.Instance.GetObject<AbilityHero>(idString);
	}

	public static AbilityHero Find(BasicCharacterObject charObj)
	{
		return MBObjectManager.Instance.GetObject((AbilityHero x) => x.Character == charObj);
	}

	public static AbilityHero FindFirst(Func<AbilityHero, bool> predicate)
	{
		return All.FirstOrDefault(predicate);
	}

	public static IEnumerable<AbilityHero> FindAll(Func<AbilityHero, bool> predicate)
	{
		return All.Where(predicate);
	}
}
