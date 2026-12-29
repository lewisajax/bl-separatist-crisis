using System.Collections.Generic;
using SeparatistCrisis.PatchTools;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Roster;

namespace SeparatistCrisis.BountyHunting.Patches;

public sealed class DoCaptureHeroesPatch : PatchClass<DoCaptureHeroesPatch, PlayerEncounter>
{
	protected override IEnumerable<Patch> Prepare()
	{
		yield return new PatchClass<DoCaptureHeroesPatch, PlayerEncounter>.Prefix("DoCaptureHeroesPrefix", "DoCaptureHeroes");
		yield return new PatchClass<DoCaptureHeroesPatch, PlayerEncounter>.Postfix("DoCaptureHeroesPostfix", "DoCaptureHeroes");
	}

	private static bool DoCaptureHeroesPrefix(PlayerEncounter __instance, ref List<TroopRosterElement> ____capturedHeroes, ref bool ____stateHandled)
	{
		BountyHunterBehavior bountyHunterBehavior = Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>();
		if (bountyHunterBehavior != null && bountyHunterBehavior.IsBountyConversationInProgress)
		{
			____stateHandled = true;
			return false;
		}
		if (____capturedHeroes == null || ____capturedHeroes.Count == 0)
		{
			return true;
		}
		if (bountyHunterBehavior == null)
		{
			return true;
		}
		Hero hero = ____capturedHeroes[____capturedHeroes.Count - 1].Character?.HeroObject;
		if (hero == null || !bountyHunterBehavior.HasActiveBountyOn(hero))
		{
			return true;
		}
		____capturedHeroes.RemoveAt(____capturedHeroes.Count - 1);
		bountyHunterBehavior.HandleBountyTargetCapturedInBattle(hero);
		____stateHandled = true;
		return false;
	}

	private static void DoCaptureHeroesPostfix(PlayerEncounter __instance, ref PlayerEncounterState ____mapEventState, ref bool ____stateHandled)
	{
		if (____mapEventState != PlayerEncounterState.FreeHeroes)
		{
			return;
		}
		BountyHunterBehavior bountyHunterBehavior = Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>();
		if (bountyHunterBehavior == null)
		{
			return;
		}
		if (bountyHunterBehavior.IsBountyConversationInProgress)
		{
			____mapEventState = PlayerEncounterState.CaptureHeroes;
			____stateHandled = true;
			return;
		}
		Hero hero = bountyHunterBehavior.TakeNextPendingDeathVetoCapture();
		if (hero != null)
		{
			bountyHunterBehavior.HandleBountyTargetCapturedInBattle(hero);
			____mapEventState = PlayerEncounterState.CaptureHeroes;
			____stateHandled = true;
		}
	}
}
