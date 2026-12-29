using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteChangeClothing']/Children/ButtonWidget[1]")]
internal class SC_CC13_ClothesIconSuggestedWidth : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC13_ClothesIconSuggestedWidth";

	public override string Attribute => "SuggestedWidth";

	public override string Value => "50";
}
