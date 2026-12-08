using HarmonyLib;
using SeparatistCrisis.PatchTools;
using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;

namespace SeparatistCrisis.Patches
{
    /// <summary>
    /// Fixes vanilla's new-game lord-party spawn for campaigns with 100 or more non-bandit clans.
    /// </summary>
    /// <remarks>
    /// HeroSpawnCampaignBehavior.OnNewGameCreatedPartialFollowUp spreads the clans over the 100
    /// OnNewGameCreatedPartialFollowUp steps. Its batch start index is computed as
    /// <c>count / 100 + (steps before i that got an extra clan)</c>, missing the <c>* i</c> that the sibling
    /// behaviours (GarrisonTroopsCampaignBehavior, MilitiasCampaignBehavior) use. Below 100 clans
    /// <c>count / 100</c> is 0 and the result is right, so vanilla Calradia never hits it. With this mod's
    /// 225 clans every step lands on the same window (indices 2..28), so only 27 clans got a party at game
    /// start and every kingdom lord was left without one until the first daily tick, which then spawns them
    /// without the new-game troop fill.
    /// This prefix runs vanilla unchanged below 100 clans; otherwise it does exactly what vanilla does, with
    /// the corrected start index.
    /// </remarks>
    public class HeroSpawnNewGameBatchPatch : PatchClass<HeroSpawnNewGameBatchPatch, HeroSpawnCampaignBehavior>
    {
        private const int PartialFollowUpSteps = CampaignEvents.OnNewGameCreatedPartialFollowUpEventMaxIndex;

        private static readonly Action<HeroSpawnCampaignBehavior, Clan, bool> TrySpawnHeroesAndParties =
            AccessTools.MethodDelegate<Action<HeroSpawnCampaignBehavior, Clan, bool>>(
                AccessTools.Method(typeof(HeroSpawnCampaignBehavior), "TrySpawnHeroesAndParties"));

        protected override IEnumerable<Patch> Prepare() => new Patch[]
        {
            new Prefix(nameof(OnNewGameCreatedPartialFollowUpPrefix), "OnNewGameCreatedPartialFollowUp")
        };

        private static bool OnNewGameCreatedPartialFollowUpPrefix(HeroSpawnCampaignBehavior __instance, int i)
        {
            List<Clan> clans = Clan.NonBanditFactions.ToList();
            int count = clans.Count;
            if (count < PartialFollowUpSteps)
                return true; // vanilla is correct here

            if (i == 0)
            {
                // Same as vanilla: activate every adult, living, non-disabled hero before the first batch.
                int heroComesOfAge = Campaign.Current.Models.AgeModel.HeroComesOfAge;
                foreach (Clan clan in Clan.All)
                {
                    foreach (Hero hero in clan.Heroes)
                    {
                        if (hero.Age >= heroComesOfAge && hero.IsAlive && !hero.IsDisabled)
                            hero.ChangeState(Hero.CharacterStates.Active);
                    }
                }
            }

            int batchSize = count / PartialFollowUpSteps + (count % PartialFollowUpSteps > i ? 1 : 0);
            int start = count / PartialFollowUpSteps * i + Math.Min(i, count % PartialFollowUpSteps);
            for (int k = 0; k < batchSize; k++)
                TrySpawnHeroesAndParties(__instance, clans[start + k], true);

            return false;
        }
    }
}
