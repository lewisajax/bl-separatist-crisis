using System.Collections.Generic;
using SeparatistCrisis.PatchTools;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.Patches;

public class InitializeSandboxXMLsPatch : PatchClass<InitializeSandboxXMLsPatch, SandBoxManager>
{
	protected override IEnumerable<Patch> Prepare()
	{
		return new Patch[1]
		{
			new PatchClass<InitializeSandboxXMLsPatch, SandBoxManager>.Postfix("InitializeSandboxXMLsPostfix", "InitializeSandboxXMLs")
		};
	}

	private static void InitializeSandboxXMLsPostfix(bool isSavedCampaign)
	{
		if (Campaign.Current.GameMode == CampaignGameMode.Campaign && !Game.Current.IsEditModeOn)
		{
			MBObjectManager.Instance.LoadXML("SettlementGroups");
		}
	}
}
