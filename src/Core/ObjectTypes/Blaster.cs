using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

// Maybe holding down x will switch firing modes

/*
 * id: string
 * weaponId: string
 * firingModeFlags: uint
 * scopeUi?? (For faction specific snipers maybe)
 */

namespace SeparatistCrisis.ObjectTypes
{
    [Flags]
    public enum FiringMode
    {
        NONE = 0x0,
        FULLAUTO = 0x01,
        SHOTGUN = 0x02,
        // REPEATER_VERTICAL = 0x04,
        // REPEATER_HORIZONTAL = 0x08,
        // SNIPER = 0x10,
    }

    // Could just call it BlasterOptions, most of the ranged weapons will probably shoot lasers
    public class Blaster : MBObjectBase
    {
        public const uint TYPE_ID = 104U;

        public string WeaponId { get; private set; } = null!;

        public List<FiringMode> FiringModeFlags { get; private set; } = new List<FiringMode>();

        public List<float> ShootIntervals { get; private set; } = new List<float>();
        public bool HasValidFiringModes => FiringModeFlags != null && ShootIntervals != null &&
            FiringModeFlags.Count > 0 && FiringModeFlags.Count == ShootIntervals.Count &&
            ShootIntervals.All(value => value > 0 && !float.IsNaN(value) && !float.IsInfinity(value));

        public Blaster(): this(string.Empty, new List<FiringMode>(), new List<float> { }) {}

        public Blaster(string weaponId, List<FiringMode> firingModeFlags, List<float> shootIntervals)
        {
            this.WeaponId = weaponId;
            this.FiringModeFlags = firingModeFlags;
            this.ShootIntervals = shootIntervals;
        }

        public override void Deserialize(MBObjectManager objectManager, XmlNode node)
        {
            bool isInitialized = base.IsInitialized;
            base.Deserialize(objectManager, node);

            if (node == null)
                return;
            this.FiringModeFlags.Clear();
            this.ShootIntervals.Clear();

            string? wepId = node.Attributes?["weapon_id"]?.Value;

            if (wepId != null)
                this.WeaponId = wepId;
            else
                this.WeaponId = string.Empty;

            // Hex string
            string? modeFlags = node.Attributes?["firing_mode_flags"]?.Value;

            // Need to remove leading 0x for TryParse to work
            if (modeFlags != null && modeFlags.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                modeFlags = modeFlags.Substring(2);

            if (uint.TryParse(modeFlags, NumberStyles.HexNumber, null, out uint flagRes) && flagRes > 0)
            {
                foreach (FiringMode val in Enum.GetValues(((FiringMode)flagRes).GetType()))
                {
                    if ((val & (FiringMode)flagRes) > 0)
                        this.FiringModeFlags.Add(val);
                }
            }
            else
            {
                Debug.Print("Firing mode flag string could not be parsed");
            }

            // Can be a string of multiple intervals
            string? intervals = node.Attributes?["shoot_intervals"]?.Value;

            if (intervals != null)
            {
                char[] match = new char[] { ',' };
                string[] intervalsSplit = intervals.Split(match, StringSplitOptions.RemoveEmptyEntries);

                foreach (string val in intervalsSplit)
                {
                    if (float.TryParse(val, NumberStyles.Float, CultureInfo.InvariantCulture, out float interval))
                    {
                        this.ShootIntervals.Add(interval);
                    }
                }
            }

            if (!this.HasValidFiringModes)
            {
                Debug.Print("[SC Blaster] Invalid firing modes/intervals for " + WeaponId + "; using engine firing.");
                this.FiringModeFlags.Clear();
                this.ShootIntervals.Clear();
            }

        }

        public static MBReadOnlyList<Blaster> All
        {
            get
            {
                return MBObjectManager.Instance.GetObjectTypeList<Blaster>();
            }
        }

        public static Blaster Find(string idString)
        {
            return MBObjectManager.Instance.GetObject<Blaster>(idString);
        }

        public static Blaster FindFirst(Func<Blaster, bool> predicate)
        {
            return Blaster.All.FirstOrDefault(predicate);
        }

        public static IEnumerable<Blaster> FindAll(Func<Blaster, bool> predicate)
        {
            return Blaster.All.Where(predicate);
        }
    }
}
