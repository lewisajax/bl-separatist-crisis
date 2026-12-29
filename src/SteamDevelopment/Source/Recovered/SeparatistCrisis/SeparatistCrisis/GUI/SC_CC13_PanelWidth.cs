using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::NavigatableListPanel[@Id='ExtensionButtons']")]
internal class SC_CC13_PanelWidth : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC13_PanelWidth";

	public override string Attribute => "SuggestedWidth";

	public override string Value => "168";
}
