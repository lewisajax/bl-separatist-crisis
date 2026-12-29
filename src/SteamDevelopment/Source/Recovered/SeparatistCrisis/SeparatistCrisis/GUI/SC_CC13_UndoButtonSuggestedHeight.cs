using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteUndo']")]
internal class SC_CC13_UndoButtonSuggestedHeight : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC13_UndoButtonSuggestedHeight";

	public override string Attribute => "SuggestedHeight";

	public override string Value => "92";
}
