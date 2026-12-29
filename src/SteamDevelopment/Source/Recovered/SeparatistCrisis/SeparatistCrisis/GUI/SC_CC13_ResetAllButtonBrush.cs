using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteResetAll']")]
internal class SC_CC13_ResetAllButtonBrush : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC13_ResetAllButtonBrush";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.Extension.Button";
}
