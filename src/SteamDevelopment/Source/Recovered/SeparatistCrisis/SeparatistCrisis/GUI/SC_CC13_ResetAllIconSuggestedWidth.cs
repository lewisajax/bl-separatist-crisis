using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteResetAll']/Children/Widget[1]")]
internal class SC_CC13_ResetAllIconSuggestedWidth : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC13_ResetAllIconSuggestedWidth";

	public override string Attribute => "SuggestedWidth";

	public override string Value => "70";
}
