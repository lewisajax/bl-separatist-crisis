using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRandomizeAll']")]
internal class SC_CC13_RandomizeAllButtonSuggestedWidth : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC13_RandomizeAllButtonSuggestedWidth";

	public override string Attribute => "SuggestedWidth";

	public override string Value => "92";
}
