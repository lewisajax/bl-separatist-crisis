using System.Linq;
using System.Xml;
using SeparatistCrisis.CampaignSystem;
using SeparatistCrisis.PartyVisuals;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;

namespace SeparatistCrisis.ObjectTypes;

public class AssignedSpaceShip : MBObjectBase
{
	public const uint TYPE_ID = 103u;

	[SaveableField(1)]
	public CharacterObject _character;

	[SaveableField(2)]
	public SpaceShip _ship;

	public CharacterObject Character => _character;

	public SpaceShip Ship => _ship;

	private static SpaceShip? GetDefaultShip(PartyBase party, IAssignment defaults)
	{
		if (defaults.PatrolDefault != null && (party.MobileParty.IsVillager || party.MobileParty.IsPatrolParty || party.MobileParty.IsCaravan))
		{
			return defaults.PatrolDefault;
		}
		return null;
	}

	public static SpaceShip? GetShip(PartyBase party)
	{
		DefaultShipAssignments instance = DefaultShipAssignments.Instance;
		SpaceShip spaceShip = null;
		Clan clan = party?.MobileParty?.HomeSettlement?.OwnerClan;
		if (clan == null)
		{
			return null;
		}
		ClanDefaults assignment = instance.GetAssignment(clan);
		if (assignment != null)
		{
			spaceShip = GetDefaultShip(party, assignment);
			if (spaceShip != null)
			{
				return spaceShip;
			}
		}
		IFaction mapFaction = party.MapFaction;
		KingdomDefaults kingdomDefaults = ((mapFaction is Kingdom) ? instance.GetAssignment(mapFaction as Kingdom) : null);
		if (kingdomDefaults != null)
		{
			spaceShip = GetDefaultShip(party, kingdomDefaults);
			if (spaceShip != null)
			{
				return spaceShip;
			}
		}
		CultureDefaults cultureDefaults = null;
		CultureDefaults value2;
		if (clan.Kingdom != null && instance.ShipDefaults.TryGetValue(clan.Kingdom.Culture, out CultureDefaults value))
		{
			cultureDefaults = value;
		}
		else if (clan.Kingdom == null && instance.ShipDefaults.TryGetValue(clan.Culture, out value2))
		{
			cultureDefaults = value2;
		}
		if (cultureDefaults != null)
		{
			spaceShip = GetDefaultShip(party, cultureDefaults);
			if (spaceShip != null)
			{
				return spaceShip;
			}
		}
		return null;
	}

	public static SpaceShip? GetShip(CharacterObject character)
	{
		DefaultShipAssignments instance = DefaultShipAssignments.Instance;
		if (character != null && character.IsHero && SCCampaign.Current.CampaignObjectManager.HeroShips.TryGetValue(character.HeroObject, out MBList<SpaceShip> value))
		{
			SpaceShip spaceShip = value.Find((SpaceShip e) => e.IsActive);
			if (spaceShip != null)
			{
				return spaceShip;
			}
		}
		Clan clan = character?.HeroObject?.Clan;
		if (clan == null)
		{
			return null;
		}
		ClanDefaults clanDefaults = ((clan != null) ? instance.GetAssignment(clan) : null);
		if (clanDefaults != null && clanDefaults.LordDefault != null)
		{
			return clanDefaults.LordDefault;
		}
		KingdomDefaults kingdomDefaults = ((clan.Kingdom != null) ? instance.GetAssignment(clan.Kingdom) : null);
		if (kingdomDefaults != null && kingdomDefaults.LordDefault != null)
		{
			return kingdomDefaults.LordDefault;
		}
		CultureDefaults cultureDefaults = null;
		CultureDefaults value3;
		if (clan.Kingdom != null && instance.ShipDefaults.TryGetValue(clan.Kingdom.Culture, out CultureDefaults value2))
		{
			cultureDefaults = value2;
		}
		else if (clan.Kingdom == null && instance.ShipDefaults.TryGetValue(clan.Culture, out value3))
		{
			cultureDefaults = value3;
		}
		if (cultureDefaults != null && cultureDefaults.LordDefault != null)
		{
			return cultureDefaults.LordDefault;
		}
		return null;
	}

	public override void Deserialize(MBObjectManager objectManager, XmlNode node)
	{
		DefaultShipAssignments instance = DefaultShipAssignments.Instance;
		if (!instance.HasDeserializedDefaults)
		{
			XmlNode xmlNode = node?.ParentNode?.SelectSingleNode(".//CultureSpaceShips");
			XmlNode xmlNode2 = node?.ParentNode?.SelectSingleNode(".//KingdomSpaceShips");
			XmlNode xmlNode3 = node?.ParentNode?.SelectSingleNode(".//ClanSpaceShips");
			if (xmlNode != null)
			{
				instance.DeserializeDefaults<IFaction, IFactionAssignment>(objectManager, xmlNode, CultureDefaults.NodeName);
			}
			if (xmlNode2 != null)
			{
				instance.DeserializeDefaults<Clan, ClanDefaults>(objectManager, xmlNode2, KingdomDefaults.NodeName);
			}
			if (xmlNode3 != null)
			{
				instance.DeserializeDefaults<CharacterObject, AssignedSpaceShip>(objectManager, xmlNode3, ClanDefaults.NodeName);
			}
			instance.HasDeserializedDefaults = true;
		}
		base.Deserialize(objectManager, node);
		XmlAttributeCollection xmlAttributeCollection = node?.Attributes;
		if (xmlAttributeCollection != null)
		{
			XmlAttribute xmlAttribute = xmlAttributeCollection["character"];
			XmlAttribute xmlAttribute2 = xmlAttributeCollection["ship"];
			if (xmlAttribute == null || xmlAttribute2 == null)
			{
				Debug.FailedAssert("The character or ship attribute is null", "C:\\SeparatistCrisis\\ObjectTypes\\AssignedSpaceShip.cs", "Deserialize", 186);
				MBObjectManager.Instance.UnregisterObject(this);
				return;
			}
			CharacterObject characterObject = MBObjectManager.Instance.GetObject<CharacterObject>(xmlAttribute.Value);
			string objectName = (xmlAttribute2.Value.Contains('.') ? xmlAttribute2.Value.Split('.')[1] : xmlAttribute2.Value);
			SpaceShip ship = MBObjectManager.Instance.GetObject<SpaceShip>(objectName);
			_character = characterObject;
			_ship = ship;
			Clan clan = characterObject.HeroObject.Clan;
			CultureObject cultureObject = ((clan.MapFaction is Clan) ? clan.Culture : clan.Kingdom.Culture);
		}
	}
}
