using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteUndo']")]
internal class SC_CC13_UndoButtonBrush : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC13_UndoButtonBrush";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.Extension.Button";
}
