using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Library;

namespace SeparatistCrisis.Behaviors
{
    // Shared loader for authored biome scenes. Reconcile saved Location objects
    // at session launch and before entering; assignment files contain village IDs.
    internal abstract class SCVillageSceneBehavior : CampaignBehaviorBase
    {
        private readonly string _sceneName, _configuration;
        private HashSet<string> _villages = new HashSet<string>(StringComparer.Ordinal);
        protected SCVillageSceneBehavior(string sceneName, string configuration)
        { _sceneName = sceneName; _configuration = configuration; }
        public override void RegisterEvents()
        {
            CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);
            CampaignEvents.BeforeSettlementEnteredEvent.AddNonSerializedListener(this, BeforeSettlementEntered);
        }
        public override void SyncData(IDataStore dataStore) { }
        internal static HashSet<string> ReadAssignmentTargets(string path, string sceneName)
        {
            var targets = new HashSet<string>(StringComparer.Ordinal);
            if (!File.Exists(path)) return targets;
            var document = new XmlDocument { XmlResolver = null }; document.Load(path);
            if (document.DocumentElement?.Name != "VillageSceneAssignments" ||
                document.DocumentElement.GetAttribute("scene") != sceneName) return targets;
            foreach (XmlNode node in document.DocumentElement.SelectNodes("Village"))
            {
                string id = node.Attributes?["id"]?.Value;
                if (!string.IsNullOrEmpty(id)) targets.Add(id);
            }
            return targets;
        }
        private void OnSessionLaunched(CampaignGameStarter starter)
        {
            string module = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(typeof(SubModule).Assembly.Location), "..", ".."));
            string scene = Path.Combine(module, "..", "SeparatistCrisis.Scenes", "SceneObj", _sceneName, "scene.xscene");
            if (!File.Exists(scene))
            {
                Debug.Print("SC villages: prepared scene missing: " + _sceneName + "; leaving existing scenes in place.");
                return;
            }
            _villages = ReadAssignmentTargets(Path.Combine(module, "ModuleData", _configuration), _sceneName);
            int applied = 0;
            foreach (Settlement settlement in Settlement.All)
                if (Refresh(settlement)) applied++;
            Debug.Print($"SC villages: applied {_sceneName} to {applied} configured villages.");
        }
        private void BeforeSettlementEntered(MobileParty party, Settlement settlement, Hero hero)
        { if (party == MobileParty.MainParty) Refresh(settlement); }
        private bool Refresh(Settlement settlement)
        {
            if (settlement == null || !settlement.IsVillage || !_villages.Contains(settlement.StringId)) return false;
            Location location = settlement.LocationComplex?.GetLocationWithId("village_center");
            if (location == null) return false;
            ApplyScene(location, _sceneName); return true;
        }
        internal static void ApplyScene(Location location, string sceneName)
        { for (int level = 0; level < 4; level++) location.SetSceneName(level, sceneName); }
    }

    // Retain the existing behavior type and helpers for desert compatibility.
    internal sealed class SCDesertVillageBehavior : SCVillageSceneBehavior
    {
        internal const string SceneName = "sc_village_desert_01";
        internal SCDesertVillageBehavior() : base(SceneName, "sc_desert_village_assignments.xml") { }
        internal static HashSet<string> ReadTargets(string path) => SCVillageSceneBehavior.ReadAssignmentTargets(path, SceneName);
        internal static void ApplyLocation(Location location) => SCVillageSceneBehavior.ApplyScene(location, SceneName);
    }
    internal sealed class SCSwampVillageBehavior : SCVillageSceneBehavior
    {
        internal const string SceneName = "sc_village_swamp_01";
        internal SCSwampVillageBehavior() : base(SceneName, "sc_swamp_village_assignments.xml") { }
        internal static HashSet<string> ReadTargets(string path) => SCVillageSceneBehavior.ReadAssignmentTargets(path, SceneName);
        internal static void ApplyLocation(Location location) => SCVillageSceneBehavior.ApplyScene(location, SceneName);
    }
}

