using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteUndo']")]
internal class SC_CC13_UndoButtonSuggestedWidth : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC13_UndoButtonSuggestedWidth";

	public override string Attribute => "SuggestedWidth";

	public override string Value => "92";
}
