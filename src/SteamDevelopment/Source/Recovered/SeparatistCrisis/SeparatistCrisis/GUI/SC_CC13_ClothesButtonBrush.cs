using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteChangeClothing']")]
internal class SC_CC13_ClothesButtonBrush : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC13_ClothesButtonBrush";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.Extension.Button";
}
