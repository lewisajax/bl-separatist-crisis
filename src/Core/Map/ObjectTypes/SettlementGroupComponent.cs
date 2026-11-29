using System.Xml;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;

namespace SeparatistCrisis.Components
{
    public class SettlementGroupComponent: SettlementComponent, ISpottable
    {
        public const uint TYPE_ID = 101U;

        [SaveableField(10)]
        private bool _isSpotted = true;

        public bool IsSpotted
        {
            get
            {
                return this._isSpotted;
            }
            set
            {
                this._isSpotted = value;
            }
        }

        public override IFaction MapFaction => null;

        public override void Deserialize(MBObjectManager objectManager, XmlNode node)
        {
            base.Deserialize(objectManager, node);
            if (node.Attributes["background_crop_position"] != null)
            {
                base.BackgroundCropPosition = float.Parse(node.Attributes["background_crop_position"].Value);
            }
            if (node.Attributes["background_mesh"] != null)
            {
                base.BackgroundMeshName = node.Attributes["background_mesh"].Value;
            }
            if (node.Attributes["wait_mesh"] != null)
            {
                base.WaitMeshName = node.Attributes["wait_mesh"].Value;
            }
        }

        protected override void OnInventoryUpdated(ItemRosterElement item, int count)
        {
            return;
        }
    }
}
