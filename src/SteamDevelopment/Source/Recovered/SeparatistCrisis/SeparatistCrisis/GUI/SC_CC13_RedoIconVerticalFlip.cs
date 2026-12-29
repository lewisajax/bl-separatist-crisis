using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRedo']/Children/Widget[1]")]
internal class SC_CC13_RedoIconVerticalFlip : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC13_RedoIconVerticalFlip";

	public override string Attribute => "VerticalFlip";

	public override string Value => "false";
}
