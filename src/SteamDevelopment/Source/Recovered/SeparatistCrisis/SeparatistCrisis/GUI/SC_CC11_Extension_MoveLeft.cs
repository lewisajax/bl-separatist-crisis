using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::NavigatableListPanel[@Id='ExtensionButtons']")]
internal class SC_CC11_Extension_MoveLeft : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC11_Extension_MoveLeft";

	public override string Attribute => "MarginRight";

	public override string Value => "705";
}
