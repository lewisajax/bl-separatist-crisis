using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteChangeClothing']/Children/ButtonWidget[1]")]
internal class SC_CC13_ClothesIconBrush : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC13_ClothesIconBrush";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.Extension.ClothesButton";
}
