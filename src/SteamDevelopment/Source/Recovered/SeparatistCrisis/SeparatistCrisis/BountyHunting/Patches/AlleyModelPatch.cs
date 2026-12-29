using System.Collections.Generic;
using SeparatistCrisis.PatchTools;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.BountyHunting.Patches;

public sealed class AlleyModelPatch : PatchClass<AlleyModelPatch, DefaultAlleyModel>
{
	protected override IEnumerable<Patch> Prepare()
	{
		yield return new PatchClass<AlleyModelPatch, DefaultAlleyModel>.Postfix("GetTroopsOfAIOwnedAlleyPostfix", "GetTroopsOfAIOwnedAlley");
	}

	private static void GetTroopsOfAIOwnedAlleyPostfix(Alley alley, ref TroopRoster __result)
	{
		BountyTarget bountyTarget = (Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>())?.FindActiveAlleyBountyForAlley(alley);
		if (bountyTarget?.TargetHero?.CharacterObject != null)
		{
			TroopRoster troopRoster = TroopRoster.CreateDummyTroopRoster();
			troopRoster.AddToCounts(bountyTarget.TargetHero.CharacterObject, 1);
			CharacterObject characterObject = MBObjectManager.Instance.GetObject<CharacterObject>(bountyTarget.TroopId);
			int num = ((bountyTarget.GuardPartySize > 0) ? bountyTarget.GuardPartySize : 4);
			if (characterObject != null)
			{
				troopRoster.AddToCounts(characterObject, num);
			}
			else
			{
				BountyLogger.Log($"[Harmony/AlleyModelPatch] guard TroopId '{bountyTarget.TroopId}' did not resolve — alley bounty '{bountyTarget.TargetHero.Name}' will have no guards, only the boss.");
			}
			__result = troopRoster;
			BountyLogger.Log($"[Harmony/AlleyModelPatch] Injected bounty roster for alley '{alley.Tag}' at '{alley.Settlement?.Name}' — hero '{bountyTarget.TargetHero.Name}' + {num}x '{bountyTarget.TroopId}'.");
		}
	}
}
