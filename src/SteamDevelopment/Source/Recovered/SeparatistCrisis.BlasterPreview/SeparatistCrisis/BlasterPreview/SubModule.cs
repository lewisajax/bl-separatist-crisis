using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.BlasterPreview;

public class SubModule : MBSubModuleBase
{
	protected override void OnSubModuleLoad()
	{
		base.OnSubModuleLoad();
		try
		{
			PreviewPatch.Install();
		}
		catch (Exception ex)
		{
			Debug.Print("[Blaster preview] " + ex);
		}
	}
}
