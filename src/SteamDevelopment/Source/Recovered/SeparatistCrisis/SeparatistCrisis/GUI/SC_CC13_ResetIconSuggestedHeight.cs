using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteReset']/Children/Widget[1]")]
internal class SC_CC13_ResetIconSuggestedHeight : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC13_ResetIconSuggestedHeight";

	public override string Attribute => "SuggestedHeight";

	public override string Value => "70";
}
