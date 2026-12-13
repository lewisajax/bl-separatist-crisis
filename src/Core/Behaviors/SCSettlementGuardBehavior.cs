using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.Behaviors
{
    // Replace only ambient security personnel. Army rosters and quest NPCs stay
    // under Native control. Resolve ownership at each visit, including conquests.
    internal sealed class SCSettlementGuardBehavior : CampaignBehaviorBase
    {
        private static Harmony _patches;
        internal static void Install()
        {
            if (_patches != null) return;
            var harmony = new Harmony("separatistcrisis.settlement.security");
            foreach (var constructor in typeof(LocationCharacter).GetConstructors())
            {
                var args = constructor.GetParameters();
                if (args.Length > 2 && args[0].ParameterType == typeof(AgentData))
                    harmony.Patch(constructor, prefix: new HarmonyMethod(typeof(SCSettlementGuardBehavior), nameof(BeforeLocationCharacter)));
            }
            var villageMethod = AccessTools.Method(typeof(SandBox.CampaignBehaviors.CommonVillagersCampaignBehavior), "AddVillageCenterCharacters");
            if (villageMethod == null) throw new MissingMethodException("AddVillageCenterCharacters");
            harmony.Patch(villageMethod,
                prefix: new HarmonyMethod(typeof(SCSettlementGuardBehavior), nameof(ReserveVillageSlots)),
                postfix: new HarmonyMethod(typeof(SCSettlementGuardBehavior), nameof(AddVillageSecurity)));
            _patches = harmony;
        }

        internal static string GuardId(string culture)
        {
            switch (culture)
            {
                case "republic": return "sc_guard_republic";
                case "separatist": return "sc_guard_separatist";
                case "new_mandalorians": return "sc_guard_mandalorian";
                case "hutt": return "sc_guard_hutt";
                default: return null;
            }
        }
        private static CharacterObject Guard(Settlement settlement)
        {
            var id = GuardId(SCMarketStockBehavior.MarketCulture(settlement));
            return id == null ? null : MBObjectManager.Instance.GetObject<CharacterObject>(id);
        }
        private static void BeforeLocationCharacter(AgentData __0, string __2)
        {
            if (__0 == null || __0.AgentCharacter?.IsHero == true ||
                (__2 != "sp_guard" && __2 != "sp_guard_with_spear" && __2 != "sp_prison_guard")) return;
            Settlement settlement = PlayerEncounter.LocationEncounter?.Settlement ?? Settlement.CurrentSettlement;
            var guard = Guard(settlement);
            if (guard == null) return;
            // Replace the full agent identity as well as its outfit, so face,
            // gender and race follow the selected troop rather than the garrison.
            __0.Character(guard)
                .Monster(TaleWorlds.Core.FaceGen.GetMonsterWithSuffix(guard.Race, "_settlement"))
                .Equipment(guard.Equipment.Clone())
                .TroopOrigin(new TaleWorlds.CampaignSystem.AgentOrigins.SimpleAgentOrigin(guard))
                .BodyProperties(guard.GetBodyProperties(guard.Equipment, __0.AgentEquipmentSeed));
        }
        public override void RegisterEvents()
        {
            // Village security is inserted around Native population generation.
        }
        public override void SyncData(IDataStore dataStore) { }
        private static void ReserveVillageSlots(Settlement __0, Dictionary<string, int> __1, out int __state)
        {
            __state = 0;
            if (__0?.IsVillage != true || Guard(__0) == null ||
                CampaignMission.Current?.Location?.StringId != "village_center") return;
            if (__1.TryGetValue("npc_common", out int count))
            {
                __state = Math.Min(2, Math.Max(0, count));
                __1["npc_common"] = count - __state;
            }
        }
        private static void AddVillageSecurity(Settlement __0, Dictionary<string, int> __1, int __state)
        {
            if (__state == 0) return;
            // Restore shared spawn capacity after reserving two slots from the
            // civilian generator. Other handlers observe the original dictionary.
            __1["npc_common"] += __state;
            Location location = CampaignMission.Current?.Location;
            var guard = Guard(__0);
            if (location == null || guard == null) return;
            location.AddLocationCharacters((culture, relation) =>
            {
                var data = new AgentData(guard).Monster(TaleWorlds.Core.FaceGen.GetMonsterWithSuffix(guard.Race, "_settlement"))
                    .Equipment(guard.Equipment.Clone()).TroopOrigin(new TaleWorlds.CampaignSystem.AgentOrigins.SimpleAgentOrigin(guard));
                return new LocationCharacter(data, SandBoxManager.Instance.AgentBehaviorManager.AddStandGuardBehaviors,
                    "npc_common", true, relation, null, false, false, null, false, false, true);
            }, __0.MapFaction.Culture, LocationCharacter.CharacterRelations.Neutral, __state);
        }
    }
}
