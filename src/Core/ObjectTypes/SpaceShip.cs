using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;

namespace SeparatistCrisis.ObjectTypes
{
    public class SpaceShip: MBObjectBase
    {
        public const uint TYPE_ID = 102U;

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
        private CultureObject? _culture = null;
        [SaveableField(22)]
        private string _shipType;
        [SaveableField(23)]
        private Settlement? _location = null;
        [SaveableField(24)]
        private float _basePrisonerEscapeChance;

        [SaveableProperty(20)]
        public bool IsDocked { get; set; }

        [SaveableProperty(21)]
        public bool IsActive { get; set; }

        public CultureObject? Culture => this._culture;

        public string Name
        {
            get
            {
                return this._name;
            }
            set
            {
                if (this._name != value)
                {
                    this._name = value;
                }
            }
        }

        public string Mesh
        {
            get
            {
                return this._mesh;
            }
            set
            {
                if (this._mesh != value)
                {
                    this._mesh = value;
                }
            }
        }

        public string ShipType
        {
            get
            {
                return this._shipType;
            }
            set
            {
                if (this._shipType != value)
                {
                    this._shipType = value;
                }
            }
        }

        public Settlement? Location
        {
            get
            {
                return this._location;
            }
            set
            {
                if (this._location != value)
                {
                    this._location = value;
                }
            }
        }

        public float ScaleMultiplier
        {
            get
            {
                return this._scaleMultiplier;
            }
            set
            {
                this._scaleMultiplier = value;
            }
        }

        public int StorageFee
        {
            get
            {
                return this._storageFee;
            }
            set
            {
                this._storageFee = value;
            }

        }

        public int BaseCost
        {
            get
            {
                return this._baseCost;
            }
            set
            {
                this._baseCost = value;
            }
        }

        public float BaseSpeed
        {
            get
            {
                return this._baseSpeed;
            }
            set
            {
                this._baseSpeed = value;
            }
        }

        public int BaseTroopCapacity
        {
            get
            {
                return this._baseTroopCapacity;
            }
            set
            {
                this._baseTroopCapacity = value;
            }
        }

        public int BasePrisonerCapacity
        {
            get
            {
                return this._basePrisonerCapacity;
            }
            set
            {
                this._basePrisonerCapacity = value;
            }
        }

        public float BasePrisonerEscapeChance
        {
            get
            {
                return this._basePrisonerEscapeChance;
            }
            set
            {
                this._basePrisonerEscapeChance = value;
            }
        }

        public float BaseCargoLoad
        {
            get
            {
                return this._baseCargoLoad;
            }
            set
            {
                this._baseCargoLoad = value;
            }
        }

        public SpaceShip() { }

        public override void Deserialize(MBObjectManager objectManager, XmlNode node)
        {
            base.Deserialize(objectManager, node);

            XmlAttributeCollection? attributes = node?.Attributes;
            if (attributes != null)
            {
                XmlAttribute? nameAttribute = attributes["name"];
                XmlAttribute? meshAttribute = attributes["mesh"]; // What we'll show on the map and in the menus
                XmlAttribute? scaleAttribute = attributes["scale_multiplier"]; // We might want to reuse the same mesh between the campaign map and battles etc
                XmlAttribute? feeAttribute = attributes["base_fee"]; // For mooring a ship on a planet
                XmlAttribute? costAttribute = attributes["base_cost"]; // Buy/sell price
                XmlAttribute? speedAttribute = attributes["base_speed"];
                XmlAttribute? troopsAttribute = attributes["troop_capacity"];
                XmlAttribute? prisonersAttribute = attributes["prisoner_capacity"];
                XmlAttribute? escapeAttribute = attributes["escape_chance"];
                XmlAttribute? cargoAttribute = attributes["cargo_load"]; // Inventory space
                XmlAttribute? cultureAttribute = attributes["culture"]; // For spawning ships in settlements. Could look at giving option for multiple cultures per ship
                XmlAttribute? shipTypeAttribute = attributes["type"]; // We could probably do something with this later but rn it's just to add to the ship screen list

                if (nameAttribute == null || meshAttribute == null || shipTypeAttribute == null)
                {
                    Debug.FailedAssert("Name or mesh on SpaceShip node is null", "SpaceShip.cs", "Deserialize");
                    MBObjectManager.Instance.UnregisterObject(this);
                    return;
                }

                this._name = nameAttribute.Value;
                this._mesh = meshAttribute.Value;
                this._shipType = shipTypeAttribute.Value;

                if (cultureAttribute != null)
                {
                    CultureObject? culture = MBObjectManager.Instance.GetObject<CultureObject>(cultureAttribute.Value);
                    this._culture = culture;
                }

                if (scaleAttribute != null)
                    this._scaleMultiplier = float.Parse(scaleAttribute.Value);

                this._storageFee = feeAttribute != null ? int.Parse(feeAttribute.Value) : 0;
                this._baseCost = costAttribute != null ? int.Parse(costAttribute.Value) : 0;
                this._baseSpeed = speedAttribute != null ? float.Parse(speedAttribute.Value) : 1f;
                this._baseTroopCapacity = troopsAttribute != null ? int.Parse(troopsAttribute.Value) : 1;
                this._basePrisonerCapacity = prisonersAttribute != null ? int.Parse(prisonersAttribute.Value) : 1;
                this._basePrisonerEscapeChance = escapeAttribute != null ? float.Parse(escapeAttribute.Value) : 0f;
                this._baseCargoLoad = cargoAttribute != null ? float.Parse(cargoAttribute.Value) : 1f;

                if (feeAttribute == null ||
                    costAttribute == null ||
                    speedAttribute == null ||
                    troopsAttribute == null ||
                    prisonersAttribute == null ||
                    escapeAttribute == null ||
                    cargoAttribute == null)
                {
                    // No need to unregister if these values are null
                    Debug.FailedAssert("An xml attribute is null on a SpaceShip entry", "SpaceShip.cs", "Deserialize");
                }
            }
        }

        public static SpaceShip CopyFrom(SpaceShip ship)
        {
            SpaceShip newShip = new SpaceShip();
            newShip.StringId = $"{ship.StringId}-{Guid.NewGuid().ToString()}"; // Do we even need the stringid to be unique when we can compare the internal mbguid value instead
            newShip.Name = ship.Name;
            newShip.Mesh = ship.Mesh;
            newShip.ScaleMultiplier = ship.ScaleMultiplier;
            newShip.StorageFee = ship.StorageFee;
            newShip.BaseCost = ship.BaseCost;
            newShip.BaseSpeed = ship.BaseSpeed;
            newShip.BaseTroopCapacity = ship.BaseTroopCapacity;
            newShip.BasePrisonerCapacity = ship.BasePrisonerCapacity;
            newShip.BaseCargoLoad = ship.BaseCargoLoad;
            newShip._culture = ship.Culture;
            newShip._shipType = ship._shipType;
            return newShip;
        }

        public static MBReadOnlyList<SpaceShip> All
        {
            get
            {
                return MBObjectManager.Instance.GetObjectTypeList<SpaceShip>();
            }
        }
    }
}
