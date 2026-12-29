using System.Xml;
using SeparatistCrisis.SetOverride;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.ObjectTypes;

public class AssignedSet : MBObjectBase
{
	public const uint TYPE_ID = 107u;

	private BasicCharacterObject _character;

	public BasicCharacterObject Character => _character;

	public static MBReadOnlyList<AssignedSet> All => MBObjectManager.Instance.GetObjectTypeList<AssignedSet>();

	public override void Deserialize(MBObjectManager objectManager, XmlNode node)
	{
		SetAssignments instance = SetAssignments.Instance;
		if (!instance.HasDeserializedAssignments)
		{
			XmlNode xmlNode = node?.ParentNode?.SelectSingleNode(".//AssignedHeroSets");
			XmlNode xmlNode2 = node?.ParentNode?.SelectSingleNode(".//AssignedClanSets");
			if (xmlNode != null)
			{
				instance.Deserialize(objectManager, xmlNode);
			}
			if (xmlNode2 != null)
			{
				instance.Deserialize(objectManager, xmlNode2);
			}
			instance.HasDeserializedAssignments = true;
		}
		base.Deserialize(objectManager, node);
		XmlAttributeCollection xmlAttributeCollection = node?.Attributes;
		if (xmlAttributeCollection != null)
		{
			XmlAttribute xmlAttribute = xmlAttributeCollection["character_id"];
			if (xmlAttribute == null)
			{
				Debug.FailedAssert("The character attribute is null", "C:\\SeparatistCrisis\\ObjectTypes\\AssignedSet.cs", "Deserialize", 57);
				MBObjectManager.Instance.UnregisterObject(this);
			}
			else
			{
				BasicCharacterObject character = MBObjectManager.Instance.GetObject<BasicCharacterObject>(xmlAttribute.Value);
				_character = character;
			}
		}
	}

	public static AssignedSet? Find(string idString)
	{
		return MBObjectManager.Instance.GetObject<AssignedSet>(idString);
	}

	public static AssignedSet? Find(BasicCharacterObject charObj)
	{
		return MBObjectManager.Instance.GetObject((AssignedSet x) => x.Character == charObj);
	}
}
