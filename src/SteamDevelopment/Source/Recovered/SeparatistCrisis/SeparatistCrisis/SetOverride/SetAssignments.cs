using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.SetOverride;

public class SetAssignments
{
	public static SetAssignments Instance { get; } = new SetAssignments();

	public bool HasDeserializedAssignments { get; set; }

	public Dictionary<BasicCharacterObject, Tuple<BasicCultureObject, int>[]> Lords { get; private set; } = new Dictionary<BasicCharacterObject, Tuple<BasicCultureObject, int>[]>();

	public Dictionary<IFaction, Tuple<BasicCultureObject, int>[]> Clans { get; private set; } = new Dictionary<IFaction, Tuple<BasicCultureObject, int>[]>();

	public int GetSetIndex(BasicCharacterObject npc, BasicCultureObject culture)
	{
		if (Lords.TryGetValue(npc, out Tuple<BasicCultureObject, int>[] value) && value != null)
		{
			for (int i = 0; i < value.Length; i++)
			{
				var (basicCultureObject2, result) = value[i];
				if (basicCultureObject2 == culture)
				{
					return result;
				}
			}
		}
		return 0;
	}

	public int GetSetIndex(IFaction fac, BasicCultureObject culture)
	{
		if (Clans.TryGetValue(fac, out Tuple<BasicCultureObject, int>[] value) && value != null)
		{
			for (int i = 0; i < value.Length; i++)
			{
				var (basicCultureObject2, result) = value[i];
				if (basicCultureObject2 == culture)
				{
					return result;
				}
			}
		}
		return 0;
	}

	public void Deserialize(MBObjectManager objectManager, XmlNode parentNode)
	{
		if (parentNode == null)
		{
			return;
		}
		foreach (XmlNode childNode in parentNode.ChildNodes)
		{
			if (childNode.Name != "AssignedHeroSet" && childNode.Name != "AssignedClanSet")
			{
				continue;
			}
			XmlAttributeCollection xmlAttributeCollection = childNode?.Attributes;
			if (xmlAttributeCollection != null)
			{
				if (childNode.Name == "AssignedHeroSet")
				{
					DeserializeLords(xmlAttributeCollection, childNode);
				}
				else if (Game.Current.GameType.GetType() == typeof(Campaign) && childNode.Name == "AssignedClanSet")
				{
					DeserializeClans(xmlAttributeCollection, childNode);
				}
			}
		}
	}

	public void DeserializeSets(List<Tuple<BasicCultureObject, int>> sets, XmlNode parentNode)
	{
		char[] separator = new char[1] { '.' };
		foreach (XmlNode childNode in parentNode.ChildNodes)
		{
			if (childNode.Name != "Set")
			{
				continue;
			}
			int item = 0;
			XmlAttributeCollection xmlAttributeCollection = childNode?.Attributes;
			if (xmlAttributeCollection != null)
			{
				XmlAttribute xmlAttribute = xmlAttributeCollection["index"];
				XmlAttribute xmlAttribute2 = xmlAttributeCollection["culture"];
				if (xmlAttribute == null || xmlAttribute2 == null)
				{
					Debug.FailedAssert("The index or culture attribute is null", "C:\\SeparatistCrisis\\SetOverride\\SetAssignments.cs", "DeserializeSets", 111);
					break;
				}
				if (int.TryParse(xmlAttribute.Value, out var result))
				{
					item = result;
				}
				string objectName = (xmlAttribute2.Value.Contains('.') ? xmlAttribute2.Value.Split(separator)[1] : xmlAttribute2.Value);
				BasicCultureObject basicCultureObject = MBObjectManager.Instance.GetObject<BasicCultureObject>(objectName);
				if (basicCultureObject != null)
				{
					sets.Add(Tuple.Create(basicCultureObject, item));
				}
			}
		}
	}

	public void DeserializeLords(XmlAttributeCollection attributes, XmlNode node)
	{
		char[] separator = new char[1] { '.' };
		XmlAttribute xmlAttribute = attributes["character_id"];
		if (xmlAttribute == null)
		{
			Debug.FailedAssert("The character attribute is null", "C:\\SeparatistCrisis\\SetOverride\\SetAssignments.cs", "DeserializeLordSets", 134);
			return;
		}
		string objectName = (xmlAttribute.Value.Contains('.') ? xmlAttribute.Value.Split(separator)[1] : xmlAttribute.Value);
		BasicCharacterObject basicCharacterObject = MBObjectManager.Instance.GetObject<BasicCharacterObject>(objectName);
		if (basicCharacterObject != null)
		{
			bool flag = Lords.ContainsKey(basicCharacterObject);
			List<Tuple<BasicCultureObject, int>> list = (flag ? Lords[basicCharacterObject].ToList() : new List<Tuple<BasicCultureObject, int>>());
			DeserializeSets(list, node);
			if (flag)
			{
				Lords[basicCharacterObject] = list.ToArray();
			}
			else
			{
				Lords.Add(basicCharacterObject, list.ToArray());
			}
		}
	}

	public void DeserializeClans(XmlAttributeCollection attributes, XmlNode node)
	{
		char[] separator = new char[1] { '.' };
		XmlAttribute xmlAttribute = attributes["clan_id"];
		if (xmlAttribute == null)
		{
			Debug.FailedAssert("The clan attribute is null", "C:\\SeparatistCrisis\\SetOverride\\SetAssignments.cs", "DeserializeClans", 166);
			return;
		}
		string objectName = (xmlAttribute.Value.Contains('.') ? xmlAttribute.Value.Split(separator)[1] : xmlAttribute.Value);
		Clan clan = MBObjectManager.Instance.GetObject<Clan>(objectName);
		if (clan != null)
		{
			bool flag = Clans.ContainsKey(clan);
			List<Tuple<BasicCultureObject, int>> list = (flag ? Clans[clan].ToList() : new List<Tuple<BasicCultureObject, int>>());
			DeserializeSets(list, node);
			if (flag)
			{
				Clans[clan] = list.ToArray();
			}
			else
			{
				Clans.Add(clan, list.ToArray());
			}
		}
	}

	public void Dispose()
	{
		Lords.Clear();
		Clans.Clear();
		HasDeserializedAssignments = false;
	}
}
