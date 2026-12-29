using System;
using System.Xml;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;

namespace SeparatistCrisis.ObjectTypes;

public class SpaceShip : MBObjectBase
{
	public const uint TYPE_ID = 102u;

	[SaveableField(10)]
	private string _name;

	[SaveableField(11)]
	private string _mesh;

	[SaveableField(12)]
	private float _scaleMultiplier = 1f;

	[SaveableField(13)]
	private int _storageFee;

	[SaveableField(14)]
	private int _baseCost;

	[SaveableField(15)]
	private float _baseSpeed;

	[SaveableField(16)]
	private int _baseTroopCapacity;

	[SaveableField(17)]
	private int _basePrisonerCapacity;

	[SaveableField(18)]
	private float _baseCargoLoad;

	[SaveableField(19)]
	private CultureObject? _culture;

	[SaveableField(22)]
	private string _shipType;

	[SaveableField(23)]
	private Settlement? _location;

	[SaveableField(24)]
	private float _basePrisonerEscapeChance;

	[SaveableProperty(20)]
	public bool IsDocked { get; set; }

	[SaveableProperty(21)]
	public bool IsActive { get; set; }

	public CultureObject? Culture => _culture;

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			if (_name != value)
			{
				_name = value;
			}
		}
	}

	public string Mesh
	{
		get
		{
			return _mesh;
		}
		set
		{
			if (_mesh != value)
			{
				_mesh = value;
			}
		}
	}

	public string ShipType
	{
		get
		{
			return _shipType;
		}
		set
		{
			if (_shipType != value)
			{
				_shipType = value;
			}
		}
	}

	public Settlement? Location
	{
		get
		{
			return _location;
		}
		set
		{
			if (_location != value)
			{
				_location = value;
			}
		}
	}

	public float ScaleMultiplier
	{
		get
		{
			return _scaleMultiplier;
		}
		set
		{
			_scaleMultiplier = value;
		}
	}

	public int StorageFee
	{
		get
		{
			return _storageFee;
		}
		set
		{
			_storageFee = value;
		}
	}

	public int BaseCost
	{
		get
		{
			return _baseCost;
		}
		set
		{
			_baseCost = value;
		}
	}

	public float BaseSpeed
	{
		get
		{
			return _baseSpeed;
		}
		set
		{
			_baseSpeed = value;
		}
	}

	public int BaseTroopCapacity
	{
		get
		{
			return _baseTroopCapacity;
		}
		set
		{
			_baseTroopCapacity = value;
		}
	}

	public int BasePrisonerCapacity
	{
		get
		{
			return _basePrisonerCapacity;
		}
		set
		{
			_basePrisonerCapacity = value;
		}
	}

	public float BasePrisonerEscapeChance
	{
		get
		{
			return _basePrisonerEscapeChance;
		}
		set
		{
			_basePrisonerEscapeChance = value;
		}
	}

	public float BaseCargoLoad
	{
		get
		{
			return _baseCargoLoad;
		}
		set
		{
			_baseCargoLoad = value;
		}
	}

	public static MBReadOnlyList<SpaceShip> All => MBObjectManager.Instance.GetObjectTypeList<SpaceShip>();

	public override void Deserialize(MBObjectManager objectManager, XmlNode node)
	{
		base.Deserialize(objectManager, node);
		XmlAttributeCollection xmlAttributeCollection = node?.Attributes;
		if (xmlAttributeCollection == null)
		{
			return;
		}
		XmlAttribute xmlAttribute = xmlAttributeCollection["name"];
		XmlAttribute xmlAttribute2 = xmlAttributeCollection["mesh"];
		XmlAttribute xmlAttribute3 = xmlAttributeCollection["scale_multiplier"];
		XmlAttribute xmlAttribute4 = xmlAttributeCollection["base_fee"];
		XmlAttribute xmlAttribute5 = xmlAttributeCollection["base_cost"];
		XmlAttribute xmlAttribute6 = xmlAttributeCollection["base_speed"];
		XmlAttribute xmlAttribute7 = xmlAttributeCollection["troop_capacity"];
		XmlAttribute xmlAttribute8 = xmlAttributeCollection["prisoner_capacity"];
		XmlAttribute xmlAttribute9 = xmlAttributeCollection["escape_chance"];
		XmlAttribute xmlAttribute10 = xmlAttributeCollection["cargo_load"];
		XmlAttribute xmlAttribute11 = xmlAttributeCollection["culture"];
		XmlAttribute xmlAttribute12 = xmlAttributeCollection["type"];
		if (xmlAttribute == null || xmlAttribute2 == null || xmlAttribute12 == null)
		{
			Debug.FailedAssert("Name or mesh on SpaceShip node is null", "SpaceShip.cs", "Deserialize", 236);
			MBObjectManager.Instance.UnregisterObject(this);
			return;
		}
		_name = xmlAttribute.Value;
		_mesh = xmlAttribute2.Value;
		_shipType = xmlAttribute12.Value;
		if (xmlAttribute11 != null)
		{
			CultureObject culture = MBObjectManager.Instance.GetObject<CultureObject>(xmlAttribute11.Value);
			_culture = culture;
		}
		if (xmlAttribute3 != null)
		{
			_scaleMultiplier = float.Parse(xmlAttribute3.Value);
		}
		_storageFee = ((xmlAttribute4 != null) ? int.Parse(xmlAttribute4.Value) : 0);
		_baseCost = ((xmlAttribute5 != null) ? int.Parse(xmlAttribute5.Value) : 0);
		_baseSpeed = ((xmlAttribute6 != null) ? float.Parse(xmlAttribute6.Value) : 1f);
		_baseTroopCapacity = ((xmlAttribute7 == null) ? 1 : int.Parse(xmlAttribute7.Value));
		_basePrisonerCapacity = ((xmlAttribute8 == null) ? 1 : int.Parse(xmlAttribute8.Value));
		_basePrisonerEscapeChance = ((xmlAttribute9 != null) ? float.Parse(xmlAttribute9.Value) : 0f);
		_baseCargoLoad = ((xmlAttribute10 != null) ? float.Parse(xmlAttribute10.Value) : 1f);
		if (xmlAttribute4 == null || xmlAttribute5 == null || xmlAttribute6 == null || xmlAttribute7 == null || xmlAttribute8 == null || xmlAttribute9 == null || xmlAttribute10 == null)
		{
			Debug.FailedAssert("An xml attribute is null on a SpaceShip entry", "SpaceShip.cs", "Deserialize", 271);
		}
	}

	public static SpaceShip CopyFrom(SpaceShip ship)
	{
		SpaceShip spaceShip = new SpaceShip();
		spaceShip.StringId = ship.StringId + "-" + Guid.NewGuid().ToString();
		spaceShip.Name = ship.Name;
		spaceShip.Mesh = ship.Mesh;
		spaceShip.ScaleMultiplier = ship.ScaleMultiplier;
		spaceShip.StorageFee = ship.StorageFee;
		spaceShip.BaseCost = ship.BaseCost;
		spaceShip.BaseSpeed = ship.BaseSpeed;
		spaceShip.BaseTroopCapacity = ship.BaseTroopCapacity;
		spaceShip.BasePrisonerCapacity = ship.BasePrisonerCapacity;
		spaceShip.BaseCargoLoad = ship.BaseCargoLoad;
		spaceShip._culture = ship.Culture;
		spaceShip._shipType = ship._shipType;
		return spaceShip;
	}
}
