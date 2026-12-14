using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;

namespace SeparatistCrisis.Patches
{
    // Conversion-specific bandit placement: native initialization assumes every hideout
    // is on a navigable land face. Keep native party creation and campaign lifecycle,
    // but select only valid hideouts and validate roaming positions.
    internal static class SCCampaignSpawnCompatibility
    {
        private static bool installed;
        [ThreadStatic] private static bool writingDiagnostic;
        private static readonly string DiagnosticPath = System.IO.Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "Mount and Blade II Bannerlord", "Configs", "ModLogs", "SCBanditStartup.log");
        private static void Record(string value)
        {
            if (writingDiagnostic) return;
            writingDiagnostic = true;
            try { System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(DiagnosticPath)); System.IO.File.AppendAllText(DiagnosticPath, DateTime.Now.ToString("HH:mm:ss.fff") + " " + value + Environment.NewLine); }
            catch { }
            finally { writingDiagnostic = false; }
        }
        private static readonly MethodInfo Spawn = AccessTools.Method(typeof(BanditSpawnCampaignBehavior), "SpawnBanditParty");
        private static readonly MethodInfo Fill = AccessTools.Method(typeof(BanditSpawnCampaignBehavior), "FillANewHideoutWithBandits");
        private static readonly HashSet<string> Reported = new HashSet<string>();
        private static void BeginSession()
        {
            Reported.Clear();
            nextCensus = 0;
            Record("Campaign ready for hourly patrol checks");
        }
        private static bool BeginInitialHideouts()
        {
            BeginSession();
            // The runtime can inline the per-clan startup loop. Guard the outer event too.
            bool onlyCustom = Clan.BanditFactions.All(IsCustom);
            Record("New campaign: defer entire hideout initialization=" + onlyCustom);
            return !onlyCustom;
        }
        // Defer custom population until the map clock runs, including when loading a save.
        private static bool DeferCustom(Clan __0) => !IsCustom(__0);
        private static bool Eligible(Hideout h, Clan clan) =>
            h?.Settlement != null && h.Settlement.Culture == clan.Culture && h.IsInfested && ValidHideout(h);
        private static bool CanSpawn(Clan __0) =>
            !IsCustom(__0) || (Reported.Contains(__0.StringId) && __0.DefaultPartyTemplate != null && Hideout.All.Any(h => Eligible(h, __0)));

        private static double nextCensus;
        private static void LogPatrolCensus()
        {
            var main = MobileParty.MainParty;
            if (main == null || !main.IsActive || !main.Position.IsValid()) return;
            double hours = CampaignTime.Now.ToHours;
            if (hours < nextCensus) return;
            nextCensus = hours + 3;
            int roaming = 0, visible = 0, inside = 0;
            var here = main.Position.ToVec2();
            float nearest = float.MaxValue;
            MobileParty? closest = null;
            foreach (var p in MobileParty.AllBanditParties)
            {
                if (!p.IsActive || !IsCustom(p.ActualClan)) continue;
                if (p.CurrentSettlement != null) { inside++; continue; }
                roaming++;
                if (p.IsVisible) visible++;
                if (!p.Position.IsValid()) continue;
                float distance = p.Position.ToVec2().Distance(here);
                if (distance < nearest) { nearest = distance; closest = p; }
            }
            string info = closest == null ? "none" : $"{closest.ActualClan.StringId} distance={nearest:F1} position={closest.Position}";
            Record($"Census hour={hours:F0} roaming={roaming} visible={visible} inside={inside} nearest={info}");
        }

        private static void PatrolTick(BanditSpawnCampaignBehavior __instance, Clan __0)
        {
            var clan = __0;
            if (!IsCustom(clan) || clan.IsEliminated || !clan.IsBanditFaction) return;
            if (Reported.Count >= CustomBandits.Count) LogPatrolCensus();
            bool first = Reported.Add(clan.StringId);
            if (clan.DefaultPartyTemplate == null || clan.Culture == null)
            {
                if (first) Record("Missing template or culture " + clan.StringId);
                return;
            }
            var density = Campaign.Current.Models.BanditDensityModel;
            int limit = density.NumberOfMaximumBanditPartiesAroundEachHideout;
            if (limit <= 0 || density.NumberOfMaximumHideoutsAtEachBanditFaction <= 0) return;
            int bases = Hideout.All.Count(h => Eligible(h, clan));
            // Bootstrap an empty faction once per session. Leave later cleared camps to native daily recovery.
            if (first && bases == 0)
            {
                int initial = Math.Min(2, density.NumberOfInitialHideoutsAtEachBanditFaction);
                for (int i = 0; i < initial; i++)
                    Fill.Invoke(__instance, new object[] { clan });
                bases = Hideout.All.Count(h => Eligible(h, clan));
            }
            int roaming = 0, total = 0;
            foreach (var party in MobileParty.AllBanditParties)
            {
                if (party.ActualClan != clan || !party.IsActive) continue;
                total++;
                if (party.CurrentSettlement == null) roaming++;
            }
            int target = bases * Math.Min(2, limit);
            if (first) Record($"{clan.StringId} bases={bases} roaming={roaming} total={total} target={target}");
            if (roaming >= target || total >= bases * (limit + density.NumberOfMaximumBanditPartiesInEachHideout)) return;
            if (!first && roaming > 0 && !Campaign.Current.IsNight) return;
            int before = MobileParty.AllBanditParties.Count;
            Spawn.Invoke(__instance, new object[] { clan });
            int after = MobileParty.AllBanditParties.Count;
            if (after > before || first)
                Record($"{clan.StringId} patrol creation delta={after-before}, roaming now={MobileParty.AllBanditParties.Count(p => p.ActualClan == clan && p.IsActive && p.CurrentSettlement == null)}");
        }
        private static readonly HashSet<string> CustomBandits = new HashSet<string> {
            "trandoshan_slavers", "zygerrian_slavers", "weequay_pirates",
            "quarren_raiders", "revenants", "rogue_navy", "commerce_raiders"
        };
        private static bool IsCustom(Clan clan) => clan != null && CustomBandits.Contains(clan.StringId);
        private static bool Valid(CampaignVec2 p)
        {
            return p.IsValid() && p.IsOnLand && p.Face.FaceIndex >= 0;
        }
        private static bool ValidHideout(Hideout h) =>
            h?.Settlement != null && Valid(h.Settlement.GatePosition);
        internal static void Install()
        {
            if (installed) return;
            var harmony = new Harmony("separatistcrisis.campaign.spawn.compatibility");
            var b = typeof(BanditSpawnCampaignBehavior);
            var self = typeof(SCCampaignSpawnCompatibility);
            harmony.Patch(AccessTools.Method(b, "SelectANonInfestedHideoutOfSameCultureByWeight"),
                prefix: new HarmonyMethod(self, nameof(ChooseUninfested)));
            harmony.Patch(AccessTools.Method(b, "SelectBanditHideout"),
                prefix: new HarmonyMethod(self, nameof(ChooseInfested)));
            harmony.Patch(AccessTools.Method(b, "GetSpawnPositionAroundSettlement"),
                prefix: new HarmonyMethod(self, nameof(ChooseRoamingPosition)));
            harmony.Patch(AccessTools.Method(b, "OnGameLoaded"), postfix: new HarmonyMethod(self, nameof(BeginSession)));
            harmony.Patch(AccessTools.Method(b, "InitializeInitialHideouts"), prefix: new HarmonyMethod(self, nameof(BeginInitialHideouts)));
            harmony.Patch(AccessTools.Method(b, "SpawnHideoutsAndBanditsPartiallyOnNewGame"), prefix: new HarmonyMethod(self, nameof(DeferCustom)));
            harmony.Patch(AccessTools.Method(b, "SpawnBanditsAroundHideout"), prefix: new HarmonyMethod(self, nameof(DeferCustom)));
            harmony.Patch(AccessTools.Method(b, "HourlyTickClan"), postfix: new HarmonyMethod(self, nameof(PatrolTick)));
            harmony.Patch(AccessTools.Method(b, "SpawnBanditParty"), prefix: new HarmonyMethod(self, nameof(CanSpawn)));
            foreach (string method in new[] {"OnNewGameCreatedPartialFollowUp", "AddBanditToHideout", "SpawnBanditParty", "InitializeBanditParty", "SpawnBanditsAroundHideout", "CacheBanditCounts"})
                harmony.Patch(AccessTools.Method(b, method), finalizer: new HarmonyMethod(self, nameof(TraceFailure)));
            var c = typeof(CharacterCreationCampaignBehavior);
            foreach (string method in new[] {"GetYouthMenuNarrativeMenuCharacterArgs", "GetAdultMenuNarrativeMenuCharacterArgs"})
                harmony.Patch(AccessTools.Method(c, method), postfix: new HarmonyMethod(self, nameof(PreviewRifle)));
            installed = true;
            Debug.Print("[SC Campaign Compatibility] Native bandit spawn guards and rifle preview installed.");
        }
        private static bool ChooseUninfested(Clan __0, ref Hideout __result) => Choose(__0, false, ref __result);
        private static bool ChooseInfested(Clan __0, ref Hideout __result) => Choose(__0, true, ref __result);
        private static bool Choose(Clan clan, bool infested, ref Hideout result)
        {
            if (!IsCustom(clan)) return true;
            var choices = Hideout.All.Where(h => h?.Settlement != null && h.Settlement.Culture == clan.Culture && h.IsInfested == infested && ValidHideout(h)).ToList();
            result = choices.Count == 0 ? null : choices[MBRandom.RandomInt(choices.Count)];
            if (!infested) Debug.Print("[SC Bandit Spawn] " + clan.StringId + " valid uninfested hideouts=" + choices.Count + " selected=" + (result?.Settlement.StringId ?? "none"));
            return false;
        }
        private static bool ChooseRoamingPosition(Clan __0, Settlement __1, ref CampaignVec2 __result)
        {
            if (!IsCustom(__0) || __1 == null) return true;
            var gate = __1.GatePosition;
            if (!Valid(gate)) return true;
            // Do not call the native accessible-point search during world initialization.
            // Probe nearby land faces directly, requiring the same navmesh island.
            __result = gate;
            int island = gate.Face.FaceIslandIndex;
            for (int i = 0; i < 12; i++)
            {
                float angle = MBRandom.RandomFloat * 6.2831853f;
                float radius = 1.5f + MBRandom.RandomFloat * 4f;
                var p = new CampaignVec2(gate.ToVec2() + new Vec2((float)Math.Cos(angle) * radius, (float)Math.Sin(angle) * radius), true);
                if (Valid(p) && p.Face.FaceIslandIndex == island) { __result = p; break; }
            }
            Record("Roaming position " + __0.StringId + " " + __1.StringId + " " + __result);
            return false;
        }
        private static Exception TraceFailure(Exception __exception, MethodBase __originalMethod)
        {
            if (__exception != null)
                Record("[SC Bandit Spawn Failure] " + __originalMethod.Name + ": " + __exception.ToString());
            return __exception;
        }
        private static void PreviewRifle(ref List<NarrativeMenuCharacterArgs> __result, CharacterCreationManager __2)
        {
            if (__result == null || !SeparatistCrisis.Character.SCNarrativeInjector.IsCustomCulture(__2?.CharacterCreationContent?.SelectedCulture?.StringId)) return;
            for (int i = 0; i < __result.Count; i++)
            {
                var a = __result[i];
                if (!a.IsHuman || (a.CharacterId != "player_youth_character" && a.CharacterId != "player_adulthood_character")) continue;
                __result[i] = new NarrativeMenuCharacterArgs(a.CharacterId, a.Age, a.EquipmentId,
                    "act_run_idle_crossbow", a.SpawnPointEntityId, a.LeftHandItemId, a.RightHandItemId,
                    a.MountCreationKey, a.IsHuman, a.IsFemale);
            }
        }
    }
}

