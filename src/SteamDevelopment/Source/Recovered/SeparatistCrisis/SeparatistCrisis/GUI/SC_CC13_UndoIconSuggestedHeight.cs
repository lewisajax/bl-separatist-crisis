using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteUndo']/Children/Widget[1]")]
internal class SC_CC13_UndoIconSuggestedHeight : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC13_UndoIconSuggestedHeight";

	public override string Attribute => "SuggestedHeight";

	public override string Value => "60";
}
