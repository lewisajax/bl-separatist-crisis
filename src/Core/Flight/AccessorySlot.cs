using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs2;

namespace SeparatistCrisis.Flight
{
	[PrefabExtension("Inventory", "//Widget[@Id='LeftMenu']/Children/InventoryEquippedItemSlot[@Parameter.DropTag='Equipment_7']")]
	public sealed class AccessorySlot : PrefabExtensionInsertPatch
	{
		public override InsertType Type => (InsertType)0;

		[PrefabExtensionText(false)]
		public string Content()
		{
			return "<ButtonWidget Id=\"SCAccessorySlot\" MarginLeft=\"5\" MarginTop=\"505\" SuggestedWidth=\"130\" SuggestedHeight=\"65\" WidthSizePolicy=\"Fixed\" HeightSizePolicy=\"Fixed\" Brush=\"SC.Inventory.Panel\" IsVisible=\"@IsBattleMode\" Command.Click=\"ExecuteAccessory\" AcceptDrop=\"true\" Command.Drop=\"ExecuteTransferWithParameters\" CommandParameter.Drop=\"SCAccessory\" GamepadNavigationIndex=\"5\">\n  <Children>\n    <TextWidget WidthSizePolicy=\"StretchToParent\" HeightSizePolicy=\"Fixed\" SuggestedHeight=\"25\" MarginTop=\"2\" Brush=\"SC.Inventory.HeaderFont\" Brush.FontSize=\"15\" Brush.TextHorizontalAlignment=\"Center\" Text=\"ACCESSORIES\" DoNotAcceptEvents=\"true\" />\n    <InventoryEquippedItemSlotWidget Id=\"AccessoryDrag\" DataSource=\"{AccessoryItem}\" WidthSizePolicy=\"Fixed\" HeightSizePolicy=\"Fixed\" SuggestedWidth=\"80\" SuggestedHeight=\"34\" HorizontalAlignment=\"Center\" MarginTop=\"18\" TargetEquipmentIndex=\"-1\" ItemType=\"@TypeName\" AcceptDrag=\"true\" DoNotPassEventsToChildren=\"true\" ImageIdentifier=\"ImageIdentifier\">\n      <Children><ImageIdentifierWidget Id=\"ImageIdentifier\" DataSource=\"{ImageIdentifier}\" WidthSizePolicy=\"StretchToParent\" HeightSizePolicy=\"StretchToParent\" ImageId=\"@Id\" AdditionalArgs=\"@AdditionalArgs\" TextureProviderName=\"@TextureProviderName\" /></Children>\n    </InventoryEquippedItemSlotWidget>\n    <TextWidget WidthSizePolicy=\"StretchToParent\" HeightSizePolicy=\"Fixed\" SuggestedHeight=\"26\" MarginTop=\"43\" Brush=\"SC.Inventory.GoldFont\" Brush.FontSize=\"17\" Brush.TextHorizontalAlignment=\"Center\" Text=\"@AccessoryLabel\" DoNotAcceptEvents=\"true\" />\n  </Children>\n</ButtonWidget>";
		}
	}
}
