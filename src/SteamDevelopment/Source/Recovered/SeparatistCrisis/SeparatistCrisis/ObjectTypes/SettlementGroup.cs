using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using SeparatistCrisis.ViewModels;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.ObjectTypes;

public class SettlementGroup : MBObjectBase
{
	public const uint TYPE_ID = 100u;

	private MBList<Settlement> _boundSettlements;

	private Vec2 _position;

	private TextObject _name;

	private PartyBase? _party;

	public Settlement? MapEntity { get; set; }

	public bool AreBoundEntitiesHidden { get; set; }

	public SCNameplateVM? Nameplate { get; set; }

	public MBReadOnlyList<Settlement> BoundSettlements => _boundSettlements;

	public float Radius { get; private set; }

	public Vec2 Position2D
	{
		get
		{
			return _position;
		}
		private set
		{
			_position = value;
		}
	}

	public TextObject Name
	{
		get
		{
			return _name;
		}
		private set
		{
			_name = value;
		}
	}

	public static SettlementGroup? CurrentGroup
	{
		get
		{
			Settlement settlement = null;
			if (PlayerCaptivity.CaptorParty != null && PlayerCaptivity.CaptorParty.IsSettlement)
			{
				settlement = PlayerCaptivity.CaptorParty.Settlement;
			}
			if (PlayerEncounter.EncounterSettlement != null)
			{
				settlement = PlayerEncounter.EncounterSettlement;
			}
			if (MobileParty.MainParty.CurrentSettlement != null)
			{
				settlement = MobileParty.MainParty.CurrentSettlement;
			}
			if (settlement != null)
			{
				SettlementGroup settlementGroup = FindFirst((SettlementGroup n) => n.PrimarySettlement == settlement);
				if (settlementGroup != null)
				{
					return settlementGroup;
				}
			}
			return null;
		}
	}

	public Settlement PrimarySettlement { get; private set; }

	public IFaction MapFaction => PrimarySettlement.MapFaction;

	public Clan? OwnerClan
	{
		get
		{
			if (PrimarySettlement.Village != null)
			{
				return PrimarySettlement.Village.Bound.OwnerClan;
			}
			if (PrimarySettlement.Town != null)
			{
				return PrimarySettlement.Town.OwnerClan;
			}
			return null;
		}
	}

	public bool IsActive { get; set; }

	public PartyBase? Party
	{
		get
		{
			return MapEntity?.Party;
		}
		private set
		{
			_party = value;
		}
	}

	public string EncyclopediaLink => Campaign.Current.EncyclopediaManager.GetIdentifier(typeof(SettlementGroup)) + "-" + StringId;

	public TextObject EncyclopediaText { get; private set; }

	public TextObject EncyclopediaLinkWithName => HyperlinkTexts.GetSettlementHyperlinkText(EncyclopediaLink, Name);

	public CultureObject Culture => PrimarySettlement.Culture;

	public static MBReadOnlyList<SettlementGroup> All => MBObjectManager.Instance.GetObjectTypeList<SettlementGroup>();

	public SettlementGroup()
		: this(new TextObject("{=!}unnamed"), null, null)
	{
	}

	public SettlementGroup(TextObject name, Settlement? mapEntity, List<Settlement>? childNodes)
	{
		_name = name;
		_position = Vec2.Zero;
		if (childNodes != null)
		{
			_boundSettlements = new MBList<Settlement>(childNodes);
		}
		else
		{
			_boundSettlements = new MBList<Settlement>();
		}
		if (mapEntity != null)
		{
			MapEntity = mapEntity;
		}
		AreBoundEntitiesHidden = false;
		IsActive = true;
		EncyclopediaText = new TextObject("");
	}

	public static SettlementGroup Find(string idString)
	{
		return MBObjectManager.Instance.GetObject<SettlementGroup>(idString);
	}

	public static SettlementGroup? FindFirst(Func<SettlementGroup, bool> predicate)
	{
		return All.FirstOrDefault(predicate);
	}

	public static IEnumerable<SettlementGroup> FindAll(Func<SettlementGroup, bool> predicate)
	{
		return All.Where(predicate);
	}

	internal void AddBoundSettlementInternal(Settlement settlement)
	{
		if (settlement != null)
		{
			_boundSettlements.Add(settlement);
		}
	}

	internal void RemoveBoundSettlementInternal(Settlement settlement)
	{
		_boundSettlements.Remove(settlement);
	}

	public Vec3 GetPosition()
	{
		return GetLogicalPosition();
	}

	public Vec3 GetLogicalPosition()
	{
		float height = 0f;
		CampaignVec2 point = new CampaignVec2(Position2D, isOnLand: true);
		Campaign.Current.MapSceneWrapper.GetHeightAtPoint(in point, ref height);
		return new Vec3(Position2D.x, Position2D.y, height);
	}

	public override void Deserialize(MBObjectManager objectManager, XmlNode node)
	{
		bool isInitialized = IsInitialized;
		base.Deserialize(objectManager, node);
		Name = new TextObject(node.Attributes["name"].Value);
		Position2D = new Vec2((float)Convert.ToDouble(node.Attributes["posX"].Value), (float)Convert.ToDouble(node.Attributes["posY"].Value));
		Radius = (float)Convert.ToDouble(node.Attributes["radius"].Value);
		EncyclopediaText = ((node.Attributes["text"] != null) ? new TextObject(node.Attributes["text"].Value) : TextObject.GetEmpty());
		XmlAttribute xmlAttribute = node.Attributes["primaryNode"];
		if (xmlAttribute != null)
		{
			PrimarySettlement = Settlement.Find(xmlAttribute.Value);
			{
				foreach (object childNode in node.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)childNode;
					if (!(xmlNode.Name == "Children"))
					{
						continue;
					}
					foreach (object childNode2 in xmlNode.ChildNodes)
					{
						XmlNode xmlNode2 = (XmlNode)childNode2;
						XmlAttribute xmlAttribute2 = xmlNode2.Attributes["id"];
						if (xmlAttribute2 != null)
						{
							Settlement settlement = Settlement.Find(xmlAttribute2.Value);
							AddBoundSettlementInternal(settlement);
						}
					}
				}
				return;
			}
		}
		throw new Exception();
	}
}
