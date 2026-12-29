using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationGainedProperties", "descendant::TextWidget[@Text='@NameText']")]
internal class SC_CC14_Gained_AttributeName_NoYellow : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC14_Gained_AttributeName_NoYellow";

	public override string Attribute => "Brush.FontColor";

	public override string Value => "#FFFFFFFF";
}
