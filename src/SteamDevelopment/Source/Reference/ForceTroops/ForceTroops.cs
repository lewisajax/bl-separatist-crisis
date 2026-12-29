using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.ForceTroops
{
    public sealed class Entry : MBSubModuleBase
    {
        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();
            var h = new Harmony("SeparatistCrisis.ForceTroops.v1");
            var core = Assembly.Load("SeparatistCrisis");
            Recruitment.MarketCulture = AccessTools.Method(core.GetType("SeparatistCrisis.Behaviors.SCMarketStockBehavior", true), "MarketCulture");
            h.Patch(AccessTools.Method(core.GetType("SeparatistCrisis.Behaviors.SCRecruitmentPools", true), "IsManaged"),
                prefix: new HarmonyMethod(typeof(Recruitment), "KeepForceTroops"));
            h.Patch(AccessTools.Method(typeof(RecruitmentCampaignBehavior), "UpdateVolunteersOfNotablesInSettlement"),
                new HarmonyMethod(typeof(Recruitment), "Before"), new HarmonyMethod(typeof(Recruitment), "After"));
            h.Patch(AccessTools.Method(typeof(DefaultVolunteerModel), "GetDailyVolunteerProductionProbability"),
                postfix: new HarmonyMethod(typeof(Recruitment), "Rate"));
            var runtime = Assembly.Load("SeparatistCrisis.Force").GetType("SeparatistCrisis.Force.ForceRuntime", true);
            ForceAI.Cast = AccessTools.Method(runtime, "Cast");
            if (ForceAI.Cast == null) throw new MissingMethodException("ForceRuntime.Cast");
            h.Patch(AccessTools.Method(runtime, "AttachMissionBehaviors"),
                postfix: new HarmonyMethod(typeof(ForceAI), "Attach"));
        }
    }

    internal static class Recruitment
    {
        internal static MethodInfo MarketCulture;
        public static bool KeepForceTroops(CharacterObject troop, ref bool __result)
        {
            if (!Force(troop)) return true;
            __result = false;
            return false;
        }
        internal static bool Force(CharacterObject c) => c != null &&
            (c.StringId.StartsWith("sc_jedi_") || c.StringId.StartsWith("sc_sith_"));
        private static bool Eligible(Settlement s) => s != null && s.IsVillage &&
            s.Village.Bound != null && s.Village.Bound.IsCastle &&
            Starter((string)MarketCulture.Invoke(null, new object[] { s })) != null;
        internal static string Starter(string culture) => culture == "republic" ? "sc_jedi_initiate" :
            culture == "separatist" ? "sc_sith_initiate" : null;
        internal static string Elite(string culture) => culture == "republic" ? "republic_clone_arc_recruit" :
            culture == "separatist" ? "separatist_b1_battle_droid_enforcer" : null;

        public static void Before(Settlement settlement, out Dictionary<Hero, bool[]> __state)
        {
            __state = null;
            if (!Eligible(settlement)) return;
            __state = new Dictionary<Hero, bool[]>();
            foreach (var n in settlement.Notables)
                if (n.IsAlive && n.CanHaveRecruits)
                    __state[n] = n.VolunteerTypes.Select(c => c == null).ToArray();
        }

        public static void After(Settlement settlement, Dictionary<Hero, bool[]> __state)
        {
            if (__state == null) return;
            string culture = (string)MarketCulture.Invoke(null, new object[] { settlement });
            string starter = Starter(culture);
            if (starter == null) return;
            var recruit = CharacterObject.Find(starter);
            if (recruit == null) return;
            // Native sorts the slots after filling them: compare empty counts, not slot indices.
            foreach (var pair in __state)
            {
                var n = pair.Key;
                int added = pair.Value.Count(empty => empty) - n.VolunteerTypes.Count(c => c == null);
                if (added <= 0) continue;
                var basic = Campaign.Current.Models.VolunteerModel.GetBasicVolunteer(n);
                if (!n.IsRuralNotable || basic?.StringId != Elite(culture)) continue;
                for (int i = 0; i < n.VolunteerTypes.Length && added > 0; i++)
                {
                    if (n.VolunteerTypes[i] != basic) continue;
                    added--;
                    // One Force recruit opportunity per three normal elite spawn opportunities on average.
                    if (MBRandom.RandomFloat < 1f / 3f) n.VolunteerTypes[i] = recruit;
                }
            }
        }

        public static void Rate(Hero hero, int index, ref float __result)
        {
            if (hero?.VolunteerTypes != null && index >= 0 && index < hero.VolunteerTypes.Length && Force(hero.VolunteerTypes[index]))
                __result /= 3f;
        }
    }

    internal sealed class ForceAI : MissionLogic
    {
        internal static MethodInfo Cast;
        private readonly Dictionary<Agent, float> ready = new Dictionary<Agent, float>();
        private float nextScan;
        public static void Attach(Mission mission, ref IEnumerable<MissionBehavior> __2)
        {
            if (GameNetwork.IsMultiplayer || mission == null || __2 == null) return;
            var list = __2.ToList();
            if (mission.GetMissionBehavior<ForceAI>() == null && !list.Any(b => b is ForceAI)) list.Add(new ForceAI());
            __2 = list;
        }
        private bool Live(Agent a) => a != null && a.IsHuman && a.IsActive() && a.Health >= 1f && !a.IsFadingOut();
        public override void OnMissionTick(float dt)
        {
            if (Mission == null || Mission.MissionEnded || Mission.IsMissionEnding || Mission.MissionIsEnding || Mission.Mode != MissionMode.Battle || Mission.CurrentTime < nextScan) return;
            nextScan = Mission.CurrentTime + .5f;
            foreach (var dead in ready.Keys.Where(a => !Live(a)).ToArray()) ready.Remove(dead);
            foreach (var a in Mission.Agents.ToArray())
            {
                var c = a.Character as CharacterObject;
                if (!a.IsAIControlled || !Live(a) || a.Team == null || !Recruitment.Force(c)) continue;
                if (!ready.TryGetValue(a, out float time))
                {
                    ready[a] = Mission.CurrentTime + 2f + MBRandom.RandomFloat * 5f;
                    continue;
                }
                if (time > Mission.CurrentTime) continue;
                bool sith = c.StringId.StartsWith("sc_sith_");
                int power = sith && c.Tier >= 3 ? (c.StringId.Contains("consular") || c.StringId.Contains("master") ? 2 : 1) : 0;
                float range = power == 0 ? 15f : (power == 2 ? 14f + Math.Max(0f, Math.Min(300f, (float)c.GetSkillValue(DefaultSkills.Bow))) * 0.06f : 8f);
                var target = Mission.GetNearbyAgents(a.Position.AsVec2, range, new MBList<Agent>())
                    .FirstOrDefault(e => Live(e) && e.Team != null && a.IsEnemyOf(e) && Vec3.DotProduct(a.LookDirection, (e.Position - a.Position).NormalizedCopy()) > .86f);
                if (target == null) { ready[a] = Mission.CurrentTime + 1f; continue; }
                try
                {
                    int hits = (int)Cast.Invoke(null, new object[] { Mission, a, power, c.Tier < 3 ? .35f : .65f + .08f * c.Tier });
                    ready[a] = Mission.CurrentTime + (hits > 0 ? Math.Max(10f, 28f - c.Tier * 2f) + MBRandom.RandomFloat * 3f : 1f);
                }
                catch (Exception ex)
                {
                    ready[a] = float.MaxValue;
                    Debug.Print("[SC Force Troops] AI power error: " + ex, 0, Debug.DebugColor.Red);
                }
            }
        }
        protected override void OnEndMission() { ready.Clear(); base.OnEndMission(); }
    }
}

