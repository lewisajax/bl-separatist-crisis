using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteReset']")]
internal class SC_CC13_ResetButtonSuggestedWidth : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC13_ResetButtonSuggestedWidth";

	public override string Attribute => "SuggestedWidth";

	public override string Value => "92";
}
