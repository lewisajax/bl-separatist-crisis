using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.MilitaryCareer
{
    // TLD-inspired persistent wounds, independently implemented for Bannerlord.
    public sealed class PersistentInjuryBehavior : CampaignBehaviorBase
    {
        private bool enabled;
        private string data = "";
        private readonly Dictionary<string, int> recovery = new Dictionary<string, int>(StringComparer.Ordinal);
        internal bool Enabled { get => enabled; set { enabled = value; if (!value) recovery.Clear(); } }
        private static int Today => (int)Math.Floor(CampaignTime.Now.ToDays);
        public override void RegisterEvents()
        {
            CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, Daily);
            CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, _ => Daily());
        }
        public override void SyncData(IDataStore store)
        {
            if (store.IsSaving) data = string.Join(";", recovery.Select(x => x.Key + "=" + x.Value));
            store.SyncData("sc_persistent_injuries_enabled_v1", ref enabled);
            store.SyncData("sc_persistent_injuries_recovery_v1", ref data);
            if (!store.IsLoading) return;
            recovery.Clear();
            if (!enabled) return;
            foreach (string entry in (data ?? "").Split(';'))
            {
                string[] parts = entry.Split('=');
                if (parts.Length == 2 && !string.IsNullOrEmpty(parts[0]) && int.TryParse(parts[1], out int end) && end > 0)
                    recovery[parts[0]] = end;
            }
        }
        internal static bool Eligible(Hero? hero) => hero != null && hero.IsAlive &&
            (hero == Hero.MainHero || (hero.IsPlayerCompanion && hero.PartyBelongedTo == MobileParty.MainParty));
        internal int Severity(Hero? hero)
        {
            if (!Enabled || !Eligible(hero) || hero == null || !recovery.TryGetValue(hero.StringId, out int end)) return 0;
            return Math.Min(3, Math.Max(0, (end - Today + 4) / 5));
        }
        internal void Wound(Hero hero)
        {
            if (!Enabled || !Eligible(hero)) return;
            int end = recovery.TryGetValue(hero.StringId, out int old) ? Math.Max(old, Today) : Today;
            recovery[hero.StringId] = Math.Min(Today + 15, end + 5);
            InformationManager.DisplayMessage(new InformationMessage(hero.Name + " suffered a persistent injury. Recovery: " + (recovery[hero.StringId] - Today) + " days."));
        }
        private void Daily()
        {
            int today = Today;
            foreach (string id in recovery.Where(x => x.Value <= today || x.Value > today + 15).Select(x => x.Key).ToList())
                recovery.Remove(id);
        }
    }

    // Native CampaignOptionsManager auto-discovers public ICampaignOptionProvider types.
    public sealed class PersistentInjuryOptions : ICampaignOptionProvider
    {
        private const string Id = "SC_PersistentInjuries";
        public IEnumerable<ICampaignOptionData> GetGameplayCampaignOptions() { yield break; }
        public IEnumerable<ICampaignOptionData> GetCharacterCreationCampaignOptions()
        {
            var behavior = Campaign.Current?.GetCampaignBehavior<PersistentInjuryBehavior>();
            var manager = Game.Current?.GameTextManager;
            if (behavior == null || manager == null) yield break;
            manager.AddGameText("str_campaign_options_type").SetVariationWithId(Id, new TextObject("{=sc_injury_option}Persistent Injuries"), new List<GameTextManager.ChoiceTag>());
            manager.AddGameText("str_campaign_options_description").SetVariationWithId(Id, new TextObject("{=sc_injury_desc}Battle knockouts can cause injuries to you and companions. Each injury reduces starting battle health by 10% (up to 30%) and takes five campaign days to recover. Off by default."), new List<GameTextManager.ChoiceTag>());
            yield return new BooleanCampaignOptionData(Id, 1200, CampaignOptionEnableState.Enabled, () => behavior.Enabled ? 1f : 0f, value => behavior.Enabled = value >= 0.5f);
        }
    }

    internal sealed class PersistentInjuryMission : MissionBehavior
    {
        private readonly HashSet<string> wounded = new HashSet<string>(StringComparer.Ordinal);
        private readonly HashSet<Agent> capped = new HashSet<Agent>();
        public override MissionBehaviorType BehaviorType => MissionBehaviorType.Other;
        private static PersistentInjuryBehavior? Current => Campaign.Current?.GetCampaignBehavior<PersistentInjuryBehavior>();
        private static bool RealBattle => MapEvent.PlayerMapEvent != null && MapEvent.PlayerMapEvent.IsPlayerMapEvent;
        public override void OnAgentBuild(Agent agent, Banner banner)
        {
            if (!RealBattle || Current == null || !Current.Enabled || agent == null || !agent.IsHuman || !capped.Add(agent)) return;
            var hero = (agent.Character as CharacterObject)?.HeroObject;
            int severity = Current.Severity(hero);
            if (severity > 0) agent.Health = Math.Min(agent.Health, Math.Max(1f, agent.HealthLimit * (1f - severity * 0.1f)));
        }
        public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState state, KillingBlow blow)
        {
            if (!RealBattle || Current == null || !Current.Enabled || state != AgentState.Unconscious || affectedAgent == null || !affectedAgent.IsHuman) return;
            Hero? hero = (affectedAgent.Character as CharacterObject)?.HeroObject;
            if (hero != null && PersistentInjuryBehavior.Eligible(hero) && wounded.Add(hero.StringId)) Current.Wound(hero);
        }
    }
}

