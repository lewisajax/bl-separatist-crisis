using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRandomize']")]
internal class SC_CC13_RandomizeButtonBrush : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC13_RandomizeButtonBrush";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.Extension.Button";
}
