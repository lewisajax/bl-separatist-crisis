using System.Collections.Generic;
using System.Linq;
using System.Xml;
using SeparatistCrisis.CampaignSystem;
using SeparatistCrisis.ObjectTypes;
using TaleWorlds.CampaignSystem;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.PartyVisuals;

public class DefaultShipAssignments
{
	public static DefaultShipAssignments Instance { get; set; }

	public SCCampaignObjectManager? ObjectManager { get; set; }

	public bool HasDeserializedDefaults { get; set; }

	public Dictionary<CultureObject, CultureDefaults> ShipDefaults { get; private set; } = new Dictionary<CultureObject, CultureDefaults>();

	public KingdomDefaults? GetAssignment(Kingdom kingdom)
	{
		if (kingdom != null && ShipDefaults.TryGetValue(kingdom.Culture, out CultureDefaults value) && value.Children.TryGetValue(kingdom, out IFactionAssignment value2))
		{
			return value2 as KingdomDefaults;
		}
		return null;
	}

	public ClanDefaults? GetAssignment(Clan clan)
	{
		if (clan?.Kingdom != null)
		{
			if (clan.Kingdom?.Culture == null)
			{
				return null;
			}
			KingdomDefaults kingdomDefaults = null;
			if (ShipDefaults.TryGetValue(clan.Kingdom.Culture, out CultureDefaults value) && value.Children.TryGetValue(clan.Kingdom, out IFactionAssignment value2))
			{
				kingdomDefaults = value2 as KingdomDefaults;
			}
			if (kingdomDefaults != null && kingdomDefaults.Children.TryGetValue(clan, out ClanDefaults value3))
			{
				return value3;
			}
		}
		else
		{
			if (clan?.Culture == null)
			{
				return null;
			}
			if (ShipDefaults.TryGetValue(clan.Culture, out CultureDefaults value4) && value4.Children.TryGetValue(clan, out IFactionAssignment value5))
			{
				return (ClanDefaults)value5;
			}
		}
		return null;
	}

	public CultureDefaults? AddAssignment(CultureObject culture, SpaceShip lordDefault = null, SpaceShip patrolDefault = null)
	{
		if (!ShipDefaults.ContainsKey(culture))
		{
			CultureDefaults cultureDefaults = new CultureDefaults();
			cultureDefaults.Culture = culture;
			cultureDefaults.LordDefault = lordDefault;
			cultureDefaults.PatrolDefault = patrolDefault;
			ShipDefaults.Add(culture, cultureDefaults);
			return cultureDefaults;
		}
		return null;
	}

	public KingdomDefaults? AddAssignment(Kingdom kingdom, SpaceShip lordDefault = null, SpaceShip patrolDefault = null)
	{
		CultureDefaults cultureDefaults = AddAssignment(kingdom.Culture, lordDefault, patrolDefault);
		if (cultureDefaults != null && !cultureDefaults.Children.ContainsKey(kingdom))
		{
			KingdomDefaults kingdomDefaults = new KingdomDefaults();
			kingdomDefaults.Kingdom = kingdom;
			kingdomDefaults.LordDefault = lordDefault;
			kingdomDefaults.PatrolDefault = patrolDefault;
			cultureDefaults.Children.Add(kingdom, kingdomDefaults);
			return kingdomDefaults;
		}
		return null;
	}

	public ClanDefaults? AddAssignment(Clan clan, SpaceShip lordDefault = null, SpaceShip patrolDefault = null)
	{
		if (clan.Kingdom != null)
		{
			KingdomDefaults kingdomDefaults = AddAssignment(clan.Kingdom, lordDefault, patrolDefault);
			if (kingdomDefaults != null && !kingdomDefaults.Children.ContainsKey(clan))
			{
				ClanDefaults clanDefaults = new ClanDefaults();
				clanDefaults.Clan = clan;
				clanDefaults.LordDefault = lordDefault;
				clanDefaults.PatrolDefault = patrolDefault;
				kingdomDefaults.Children.Add(clan, clanDefaults);
				return clanDefaults;
			}
		}
		else
		{
			CultureDefaults cultureDefaults = AddAssignment(clan.Culture, lordDefault, patrolDefault);
			if (cultureDefaults != null && !cultureDefaults.Children.ContainsKey(clan))
			{
				ClanDefaults clanDefaults2 = new ClanDefaults();
				clanDefaults2.Clan = clan;
				clanDefaults2.LordDefault = lordDefault;
				clanDefaults2.PatrolDefault = patrolDefault;
				cultureDefaults.Children.Add(clan, clanDefaults2);
				return clanDefaults2;
			}
		}
		return null;
	}

	public void DeserializeDefaults<TObject, TAssignment>(MBObjectManager objectManager, XmlNode parentNode, string nodeName)
	{
		if (parentNode == null)
		{
			return;
		}
		foreach (XmlNode childNode in parentNode.ChildNodes)
		{
			if (childNode.Name != nodeName)
			{
				continue;
			}
			char[] array = new char[1] { '.' };
			XmlAttributeCollection xmlAttributeCollection = childNode?.Attributes;
			if (xmlAttributeCollection != null)
			{
				if (nodeName == CultureDefaults.NodeName)
				{
					DeserializeCultureDefaults(xmlAttributeCollection, new CultureDefaults());
				}
				else if (nodeName == KingdomDefaults.NodeName)
				{
					DeserializeKingdomDefaults(xmlAttributeCollection, new KingdomDefaults());
				}
				else if (nodeName == ClanDefaults.NodeName)
				{
					DeserializeClanDefaults(xmlAttributeCollection, new ClanDefaults());
				}
			}
		}
	}

	public void DeserializeCultureDefaults(XmlAttributeCollection attributes, CultureDefaults assignment)
	{
		char[] separator = new char[1] { '.' };
		XmlAttribute xmlAttribute = attributes["culture"];
		XmlAttribute xmlAttribute2 = attributes["lord_default"];
		XmlAttribute xmlAttribute3 = attributes["patrol_default"];
		CultureObject cultureObject = MBObjectManager.Instance.GetObject<CultureObject>(xmlAttribute.Value);
		string objectName = (xmlAttribute2.Value.Contains('.') ? xmlAttribute2.Value.Split(separator)[1] : xmlAttribute2.Value);
		string objectName2 = (xmlAttribute3.Value.Contains('.') ? xmlAttribute3.Value.Split(separator)[1] : xmlAttribute3.Value);
		SpaceShip spaceShip = MBObjectManager.Instance.GetObject<SpaceShip>(objectName);
		SpaceShip spaceShip2 = MBObjectManager.Instance.GetObject<SpaceShip>(objectName2);
		if (cultureObject != null && spaceShip != null && spaceShip2 != null)
		{
			bool flag = ShipDefaults.ContainsKey(cultureObject);
			CultureDefaults cultureDefaults = (flag ? ShipDefaults[cultureObject] : assignment);
			cultureDefaults.Culture = cultureObject;
			cultureDefaults.LordDefault = spaceShip;
			cultureDefaults.PatrolDefault = spaceShip2;
			if (!flag)
			{
				ShipDefaults.Add(cultureObject, cultureDefaults);
			}
		}
	}

	public void DeserializeKingdomDefaults(XmlAttributeCollection attributes, KingdomDefaults assignment)
	{
		char[] separator = new char[1] { '.' };
		XmlAttribute xmlAttribute = attributes["kingdom"];
		XmlAttribute xmlAttribute2 = attributes["lord_default"];
		Kingdom kingdom = MBObjectManager.Instance.GetObject<Kingdom>(xmlAttribute.Value);
		string objectName = (xmlAttribute2.Value.Contains('.') ? xmlAttribute2.Value.Split(separator)[1] : xmlAttribute2.Value);
		SpaceShip spaceShip = MBObjectManager.Instance.GetObject<SpaceShip>(objectName);
		if (kingdom == null || spaceShip == null)
		{
			return;
		}
		assignment.Kingdom = kingdom;
		assignment.LordDefault = spaceShip;
		if (ShipDefaults.TryGetValue(kingdom.Culture, out CultureDefaults value))
		{
			if (value != null && value.Children.ContainsKey(kingdom))
			{
				KingdomDefaults kingdomDefaults = (KingdomDefaults)value[kingdom];
				kingdomDefaults.Kingdom = kingdom;
				kingdomDefaults.LordDefault = spaceShip;
			}
			else
			{
				value?.Children.Add(kingdom, assignment);
			}
		}
		else
		{
			CultureDefaults cultureDefaults = new CultureDefaults();
			cultureDefaults.Culture = kingdom.Culture;
			cultureDefaults.Children.Add(kingdom, assignment);
			ShipDefaults.Add(kingdom.Culture, cultureDefaults);
		}
	}

	public void DeserializeClanDefaults(XmlAttributeCollection attributes, ClanDefaults assignment)
	{
		char[] separator = new char[1] { '.' };
		XmlAttribute xmlAttribute = attributes["clan"];
		XmlAttribute xmlAttribute2 = attributes["lord_default"];
		Clan clan = MBObjectManager.Instance.GetObject<Clan>(xmlAttribute.Value);
		string objectName = (xmlAttribute2.Value.Contains('.') ? xmlAttribute2.Value.Split(separator)[1] : xmlAttribute2.Value);
		SpaceShip spaceShip = MBObjectManager.Instance.GetObject<SpaceShip>(objectName);
		if (clan == null || spaceShip == null)
		{
			return;
		}
		assignment.Clan = clan;
		assignment.LordDefault = spaceShip;
		CultureObject cultureObject = ((clan.MapFaction is Clan) ? clan.Culture : clan.Kingdom.Culture);
		if (!ShipDefaults.ContainsKey(cultureObject))
		{
			CultureDefaults cultureDefaults = new CultureDefaults();
			cultureDefaults.Culture = cultureObject;
			ShipDefaults.Add(cultureObject, cultureDefaults);
		}
		if (clan.Kingdom != null && !ShipDefaults[cultureObject].Children.ContainsKey(clan.Kingdom))
		{
			KingdomDefaults kingdomDefaults = new KingdomDefaults();
			kingdomDefaults.Kingdom = clan.Kingdom;
			kingdomDefaults.Children.Add(clan, assignment);
			ShipDefaults[cultureObject].Children.Add(clan.Kingdom, kingdomDefaults);
		}
		if (clan.Kingdom == null && !ShipDefaults[cultureObject].Children.ContainsKey(clan))
		{
			ShipDefaults[cultureObject].Children.Add(clan, assignment);
		}
		else if (clan.Kingdom != null)
		{
			KingdomDefaults kingdomDefaults2 = (KingdomDefaults)ShipDefaults[cultureObject][clan.Kingdom];
			if (!kingdomDefaults2.Children.ContainsKey(clan))
			{
				kingdomDefaults2.Children.Add(clan, assignment);
			}
			else
			{
				ClanDefaults clanDefaults = kingdomDefaults2[clan];
				clanDefaults.Clan = clan;
				clanDefaults.LordDefault = spaceShip;
			}
			ShipDefaults.Keys.ElementAt(0);
		}
	}

	public void Dispose()
	{
		ShipDefaults.Clear();
		HasDeserializedDefaults = false;
	}
}
