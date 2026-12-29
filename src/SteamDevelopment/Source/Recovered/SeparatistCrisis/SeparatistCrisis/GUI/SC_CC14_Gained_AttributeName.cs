using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationGainedProperties", "descendant::TextWidget[@Text='@NameText']")]
internal class SC_CC14_Gained_AttributeName : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC14_Gained_AttributeName";

	public override string Attribute => "Brush";

	public override string Value => "SC.UI.Text.Label";
}
