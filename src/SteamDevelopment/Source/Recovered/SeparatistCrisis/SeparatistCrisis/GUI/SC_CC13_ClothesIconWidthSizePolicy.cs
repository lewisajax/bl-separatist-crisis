using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteChangeClothing']/Children/ButtonWidget[1]")]
internal class SC_CC13_ClothesIconWidthSizePolicy : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC13_ClothesIconWidthSizePolicy";

	public override string Attribute => "WidthSizePolicy";

	public override string Value => "Fixed";
}
