using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using SeparatistCrisis.BountyHunting;
using SeparatistCrisis.BountyHunting.UI;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace SCCity
{
    public static class BountySystemFixes
    {
        static bool installed;
        static FieldInfo fActiveBounties;
        static FieldInfo fUsedDefIds;
        static FieldInfo fPendingHideoutIds;
        static FieldInfo fMarkerTimer;
        static MethodInfo mRefreshMarkers;
        static MethodInfo mGenerateBounty;
        static MethodInfo mFindParty;

        public static void Install()
        {
            if (installed) return;
            installed = true;
            try
            {
                var bhType = typeof(BountyHunterBehavior);
                fActiveBounties = AccessTools.Field(bhType, "_activeBounties");
                fUsedDefIds = AccessTools.Field(bhType, "_usedDefinitionIds");
                fPendingHideoutIds = AccessTools.Field(bhType, "_pendingHideoutDefinitionIds");
                fMarkerTimer = AccessTools.Field(bhType, "_markerRefreshTimer");
                mRefreshMarkers = AccessTools.Method(bhType, "RefreshTrackedMarkers");
                mGenerateBounty = AccessTools.Method(bhType, "GenerateBounty");
                mFindParty = AccessTools.Method(bhType, "FindMobilePartyByStringId");

                var h = new Harmony("sc.bounty.system.fixes");

                var onTick = AccessTools.Method(bhType, "OnTick");
                if (onTick != null)
                    h.Patch(onTick, prefix: new HarmonyMethod(typeof(BountySystemFixes), nameof(CleanOnTick)));

                if (mGenerateBounty != null)
                    h.Patch(mGenerateBounty, prefix: new HarmonyMethod(typeof(BountySystemFixes), nameof(AllowRepeatableBounties)));

                var gangSpawn = AccessTools.Method(bhType, "EnsureGangPartySpawnedNow");
                if (gangSpawn != null)
                    h.Patch(gangSpawn, postfix: new HarmonyMethod(typeof(BountySystemFixes), nameof(FixGangPartyTroops)));

                var turnIn = AccessTools.Method(bhType, "TurnInBounty");
                if (turnIn != null)
                    h.Patch(turnIn, postfix: new HarmonyMethod(typeof(BountySystemFixes), nameof(AfterTurnInRewards)));

                var itemRefresh = AccessTools.Method(typeof(BountyItemVM), "RefreshValues");
                if (itemRefresh != null)
                    h.Patch(itemRefresh, postfix: new HarmonyMethod(typeof(BountySystemFixes), nameof(FormatItemCredits)));

                var playerItemRefresh = AccessTools.Method(typeof(BountyOnPlayerItemVM), "RefreshValues");
                if (playerItemRefresh != null)
                    h.Patch(playerItemRefresh, postfix: new HarmonyMethod(typeof(BountySystemFixes), nameof(FormatPlayerItemCredits)));

                var hasAlert = AccessTools.PropertyGetter(typeof(BountyNavigationElement), "HasAlert");
                if (hasAlert != null)
                    h.Patch(hasAlert, postfix: new HarmonyMethod(typeof(BountySystemFixes), nameof(PlayerWantedAlert)));

                var notifyCap = AccessTools.Method(typeof(BountyQuest), "NotifyBountyCaptured");
                if (notifyCap != null)
                    h.Patch(notifyCap, postfix: new HarmonyMethod(typeof(BountySystemFixes), nameof(AfterBountyCaptured)));

                Debug.Print("[SC BountyFixes] Repeatable contracts, Star Wars troops, credits UI, relation rewards, and alert patches installed.");
            }
            catch (Exception ex)
            {
                Debug.Print("[SC BountyFixes] Install error: " + ex.Message);
            }
        }

        // Replaces OnTick to strip 300-tick heartbeat log spam and F10 debug spawner while keeping map marker updates.
        public static bool CleanOnTick(BountyHunterBehavior __instance, float dt)
        {
            if (fMarkerTimer == null || mRefreshMarkers == null) return true;
            try
            {
                float t = (float)fMarkerTimer.GetValue(__instance) + dt;
                if (t >= 10f)
                {
                    t = 0f;
                    mRefreshMarkers.Invoke(__instance, null);
                }
                fMarkerTimer.SetValue(__instance, t);
                return false;
            }
            catch
            {
                return true;
            }
        }

        // Recycle _usedDefinitionIds once all definitions have been used so the bounty board never permanently dries up.
        public static void AllowRepeatableBounties(BountyHunterBehavior __instance)
        {
            try
            {
                var used = fUsedDefIds?.GetValue(__instance) as List<string>;
                var defs = BountyDefinitionRegistry.Definitions;
                if (used == null || defs == null || defs.Count == 0) return;

                if (used.Count >= defs.Count)
                {
                    var pending = fPendingHideoutIds?.GetValue(__instance) as List<string>;
                    used.Clear();
                    if (pending != null)
                    {
                        foreach (var id in pending)
                            if (!used.Contains(id)) used.Add(id);
                    }
                    Debug.Print("[SC BountyFixes] Recycled bounty definition pool for repeatable contracts.");
                }
            }
            catch (Exception ex)
            {
                Debug.Print("[SC BountyFixes] Recycle error: " + ex.Message);
            }
        }

        // Replace vanilla "looter" troops in gang bounty parties with faction-matched Star Wars troops.
        public static void FixGangPartyTroops(BountyTarget bounty, Settlement settlement)
        {
            try
            {
                if (bounty == null || string.IsNullOrEmpty(bounty.GangPartyId) || mFindParty == null) return;
                var party = mFindParty.Invoke(null, new object[] { bounty.GangPartyId }) as MobileParty;
                if (party == null || !party.IsActive) return;

                var looter = MBObjectManager.Instance.GetObject<CharacterObject>("looter");
                int looterCount = looter != null ? party.MemberRoster.GetTroopCount(looter) : 0;
                if (looterCount > 0)
                    party.MemberRoster.AddToCounts(looter, -looterCount);

                int targetRegulars = bounty.GuardPartySize > 0 ? bounty.GuardPartySize : 12;
                int currentRegulars = party.MemberRoster.TotalRegulars;
                int needed = Math.Max(0, targetRegulars - currentRegulars);
                if (needed <= 0) return;

                string troopId = ResolveStarWarsGangTroop(bounty.TargetFactionId ?? bounty.FactionId);
                var swTroop = MBObjectManager.Instance.GetObject<CharacterObject>(troopId)
                    ?? MBObjectManager.Instance.GetObject<CharacterObject>("weequay_pirates_raider");
                if (swTroop != null)
                    party.MemberRoster.AddToCounts(swTroop, needed);
            }
            catch (Exception ex)
            {
                Debug.Print("[SC BountyFixes] Gang troop fix error: " + ex.Message);
            }
        }

        internal static string ResolveStarWarsGangTroop(string factionId)
        {
            string f = (factionId ?? "").ToLowerInvariant();
            if (f.Contains("separatist") || f.Contains("trade_federation") || f.Contains("techno_union") || f.Contains("jabiim"))
                return "separatist_b1_battle_droid";
            if (f.Contains("republic") || f.Contains("corellia") || f.Contains("mon_cala"))
                return "republic_clone_trooper";
            if (f.Contains("death_watch") || f.Contains("mandalor"))
                return "sc_guard_mandalorian";
            if (f.Contains("hutt") || f.Contains("pyke") || f.Contains("black_sun"))
                return "sc_guard_hutt";
            return "weequay_pirates_raider";
        }

        // Award faction relation and renown when a bounty is turned in.
        public static void AfterTurnInRewards(BountyTarget bounty)
        {
            try
            {
                if (bounty == null || bounty.IsPlayerBounty) return;
                Hero giver = null;
                if (!string.IsNullOrEmpty(bounty.FactionId))
                {
                    var k = Kingdom.All.FirstOrDefault(x => x.StringId == bounty.FactionId);
                    giver = k?.RulingClan?.Leader;
                }
                if (giver == null && Settlement.CurrentSettlement?.OwnerClan?.Leader != null)
                    giver = Settlement.CurrentSettlement.OwnerClan.Leader;

                if (giver != null && giver != Hero.MainHero)
                {
                    int relGain = bounty.BountyValue >= 3500 ? 8 : 5;
                    ChangeRelationAction.ApplyPlayerRelation(giver, relGain, true, true);
                }
                if (Clan.PlayerClan != null)
                    Clan.PlayerClan.AddRenown(3f, true);
            }
            catch (Exception ex)
            {
                Debug.Print("[SC BountyFixes] TurnIn reward error: " + ex.Message);
            }
        }

        public static void FormatItemCredits(BountyItemVM __instance)
        {
            if (__instance?.Bounty != null)
                __instance.BountyValueText = __instance.Bounty.BountyValue + " credits";
        }

        public static void FormatPlayerItemCredits(BountyOnPlayerItemVM __instance)
        {
            if (__instance != null && __instance.RewardText != null && __instance.RewardText.EndsWith(" gold"))
                __instance.RewardText = __instance.RewardText.Substring(0, __instance.RewardText.Length - 5) + " credits";
        }

        public static void PlayerWantedAlert(ref bool __result)
        {
            if (__result) return;
            var bh = Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>();
            if (bh != null && bh.GetActiveBountiesOnPlayer().Count > 0)
                __result = true;
        }

        public static void AfterBountyCaptured(BountyQuest __instance)
        {
            InformationManager.DisplayMessage(new InformationMessage(
                "Bounty target captured! Deliver them to an allied town's Bounty Board to collect your credits.",
                Colors.Green));
        }

        internal static List<BountyTarget> GetRawActiveList(BountyHunterBehavior bh)
        {
            return bh == null ? null : fActiveBounties?.GetValue(bh) as List<BountyTarget>;
        }

        internal static void ForceGenerateOne(BountyHunterBehavior bh)
        {
            if (bh == null || mGenerateBounty == null) return;
            try { mGenerateBounty.Invoke(bh, new object[] { true }); } catch { }
        }
    }

    public sealed class PlayerWantedBehavior : CampaignBehaviorBase
    {
        string activeHunterPartyId = "";
        string activeHunterFactionId = "";
        int daysUntilNextHunter = 3;
        bool seededInitial;

        public override void SyncData(IDataStore dataStore)
        {
            dataStore.SyncData("sc_wanted_hunter_party_v1", ref activeHunterPartyId);
            dataStore.SyncData("sc_wanted_hunter_faction_v1", ref activeHunterFactionId);
            dataStore.SyncData("sc_wanted_hunter_cd_v1", ref daysUntilNextHunter);
            dataStore.SyncData("sc_bounty_seeded_v1", ref seededInitial);
        }

        public override void RegisterEvents()
        {
            CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);
            CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, OnDailyTick);
            CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, OnHourlyTick);
            CampaignEvents.MapEventEnded.AddNonSerializedListener(this, OnMapEventEnded);
            CampaignEvents.RaidCompletedEvent.AddNonSerializedListener(this, OnRaidCompleted);
            CampaignEvents.HeroKilledEvent.AddNonSerializedListener(this, OnHeroKilled);
            CampaignEvents.MakePeace.AddNonSerializedListener(this, OnMakePeace);
        }

        void OnSessionLaunched(CampaignGameStarter starter)
        {
            AddPayoffMenu(starter);

            var bh = Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>();
            if (bh != null && !seededInitial)
            {
                int active = bh.GetActiveBounties().Count;
                for (int i = active; i < 5; i++)
                    BountySystemFixes.ForceGenerateOne(bh);
                seededInitial = true;
            }
        }

        void AddPayoffMenu(CampaignGameStarter starter)
        {
            starter.AddGameMenuOption(
                "town",
                "sc_pay_player_bounty",
                "Clear Bounties on Your Head",
                args =>
                {
                    var bh = Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>();
                    if (bh == null || bh.GetActiveBountiesOnPlayer().Count == 0) return false;
                    args.optionLeaveType = GameMenuOption.LeaveType.Trade;
                    return true;
                },
                args => GameMenu.SwitchToMenu("sc_payoff_bounty_menu"),
                false,
                5);

            starter.AddGameMenu(
                "sc_payoff_bounty_menu",
                "{SC_PAYOFF_TEXT}",
                args =>
                {
                    var bh = Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>();
                    var list = bh?.GetActiveBountiesOnPlayer();
                    if (list == null || list.Count == 0)
                    {
                        MBTextManager.SetTextVariable("SC_PAYOFF_TEXT", "You have no active bounties on your head.");
                        return;
                    }
                    int total = list.Sum(b => b.BountyValue);
                    int fee = (int)Math.Ceiling(total * 1.25);
                    string factions = string.Join(", ", list.Select(b => ResolveFactionName(b.FactionId)));
                    MBTextManager.SetTextVariable("SC_PAYOFF_TEXT",
                        $"Active bounties on your head ({factions}): {total} credits.\n" +
                        $"A local syndicate broker can wipe your wanted records for {fee} credits.");
                });

            starter.AddGameMenuOption(
                "sc_payoff_bounty_menu",
                "sc_payoff_confirm",
                "Pay off all bounties",
                args =>
                {
                    var bh = Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>();
                    var list = bh?.GetActiveBountiesOnPlayer();
                    if (list == null || list.Count == 0) return false;
                    int fee = (int)Math.Ceiling(list.Sum(b => b.BountyValue) * 1.25);
                    args.IsEnabled = Hero.MainHero.Gold >= fee;
                    if (!args.IsEnabled)
                        args.Tooltip = new TextObject($"You need {fee - Hero.MainHero.Gold} more credits.");
                    return true;
                },
                args =>
                {
                    var bh = Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>();
                    var raw = BountySystemFixes.GetRawActiveList(bh);
                    var list = bh?.GetActiveBountiesOnPlayer().ToList();
                    if (raw == null || list == null || list.Count == 0) { GameMenu.SwitchToMenu("town"); return; }
                    int fee = (int)Math.Ceiling(list.Sum(b => b.BountyValue) * 1.25);
                    if (Hero.MainHero.Gold < fee) return;
                    GiveGoldAction.ApplyBetweenCharacters(Hero.MainHero, null, fee, false);
                    foreach (var b in list)
                    {
                        b.Status = BountyStatus.Expired;
                        raw.Remove(b);
                    }
                    DismissActiveHunterParty();
                    InformationManager.DisplayMessage(new InformationMessage(
                        $"Paid {fee} credits. All bounties on your head have been cleared.", Colors.Green));
                    GameMenu.SwitchToMenu("town");
                });

            starter.AddGameMenuOption(
                "sc_payoff_bounty_menu",
                "sc_payoff_back",
                "Leave",
                args => true,
                args => GameMenu.SwitchToMenu("town"),
                true);
        }

        void OnRaidCompleted(BattleSideEnum winnerSide, RaidEventComponent raidEvent)
        {
            if (raidEvent == null || winnerSide != BattleSideEnum.Attacker) return;
            if (!raidEvent.MapEvent.IsPlayerMapEvent || raidEvent.MapEvent.PlayerSide != BattleSideEnum.Attacker) return;
            var kingdom = raidEvent.MapEventSettlement?.MapFaction as Kingdom;
            if (kingdom != null && kingdom != Hero.MainHero.MapFaction)
                PlaceOrEscalatePlayerBounty(kingdom, 2500, "raiding " + raidEvent.MapEventSettlement.Name);
        }

        void OnHeroKilled(Hero victim, Hero killer, KillCharacterAction.KillCharacterActionDetail detail, bool showNotification)
        {
            if (killer != Hero.MainHero || victim == null) return;
            if (detail != KillCharacterAction.KillCharacterActionDetail.Executed) return;
            var kingdom = victim.MapFaction as Kingdom;
            if (kingdom != null && kingdom != Hero.MainHero.MapFaction)
                PlaceOrEscalatePlayerBounty(kingdom, 5000, "executing " + victim.Name);
        }

        void OnMapEventEnded(MapEvent mapEvent)
        {
            if (mapEvent == null || !mapEvent.IsPlayerMapEvent) return;

            // Check if player defeated our active bounty hunter squad
            if (!string.IsNullOrEmpty(activeHunterPartyId))
            {
                var hunter = MobileParty.All.FirstOrDefault(p => p.StringId == activeHunterPartyId);
                if (hunter == null || !hunter.IsActive || hunter.MemberRoster.TotalHealthyCount == 0)
                {
                    if (mapEvent.WinningSide == mapEvent.PlayerSide)
                    {
                        Clan.PlayerClan?.AddRenown(5f, true);
                        InformationManager.DisplayMessage(new InformationMessage(
                            "You defeated the bounty hunters tracking you! (+5 Renown)", Colors.Green));
                    }
                    activeHunterPartyId = "";
                    activeHunterFactionId = "";
                    daysUntilNextHunter = MBRandom.RandomInt(5, 8);
                }
            }

            if (mapEvent.WinningSide != mapEvent.PlayerSide) return;
            var defeatedSide = mapEvent.GetMapEventSide(mapEvent.DefeatedSide);
            if (defeatedSide == null) return;

            foreach (var p in defeatedSide.Parties)
            {
                var mp = p.Party?.MobileParty;
                if (mp == null || mp.IsBandit || mp.StringId == activeHunterPartyId) continue;
                var kingdom = mp.MapFaction as Kingdom;
                if (kingdom == null || kingdom == Hero.MainHero.MapFaction) continue;
                int add = mp.IsLordParty ? 2500 : (mp.IsCaravan || mp.IsVillager ? 1500 : 0);
                if (add > 0)
                {
                    PlaceOrEscalatePlayerBounty(kingdom, add, "attacking " + kingdom.Name + " forces");
                    break;
                }
            }
        }

        void OnMakePeace(IFaction f1, IFaction f2, MakePeaceAction.MakePeaceDetail detail)
        {
            var playerFac = Hero.MainHero?.MapFaction;
            if (playerFac == null) return;
            Kingdom other = f1 == playerFac ? f2 as Kingdom : (f2 == playerFac ? f1 as Kingdom : null);
            if (other == null) return;

            var bh = Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>();
            var raw = BountySystemFixes.GetRawActiveList(bh);
            if (raw == null) return;

            int removed = raw.RemoveAll(b => b.IsPlayerBounty && b.FactionId == other.StringId);
            if (removed > 0)
            {
                if (activeHunterFactionId == other.StringId) DismissActiveHunterParty();
                InformationManager.DisplayMessage(new InformationMessage(
                    $"{other.Name} has rescinded the bounty on your head following peace.", Colors.Green));
            }
        }

        void PlaceOrEscalatePlayerBounty(Kingdom kingdom, int amount, string reason)
        {
            var bh = Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>();
            var raw = BountySystemFixes.GetRawActiveList(bh);
            if (raw == null || kingdom == null || Hero.MainHero == null) return;

            var existing = raw.FirstOrDefault(b =>
                b.IsPlayerBounty && b.Status == BountyStatus.Active && b.FactionId == kingdom.StringId);

            if (existing != null)
            {
                existing.BountyValue = Math.Min(25000, existing.BountyValue + amount);
                existing.ExpiryDate = CampaignTime.DaysFromNow(30);
                existing.Description = $"Wanted by {kingdom.Name} for {reason}.";
                InformationManager.DisplayMessage(new InformationMessage(
                    $"{kingdom.Name} increased the bounty on your head to {existing.BountyValue} credits!", Colors.Red));
            }
            else
            {
                var bounty = new BountyTarget(Hero.MainHero, Math.Min(25000, amount), 0, 30, isPlayerBounty: true)
                {
                    FactionId = kingdom.StringId,
                    Description = $"Wanted by {kingdom.Name} for {reason}."
                };
                raw.Add(bounty);
                InformationManager.DisplayMessage(new InformationMessage(
                    $"{kingdom.Name} has placed a {bounty.BountyValue} credit bounty on your head!", Colors.Red));
            }
        }

        void OnDailyTick()
        {
            var bh = Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>();
            if (bh == null) return;

            // Keep board healthy (at least 4 active contracts)
            if (bh.GetActiveBounties().Count < 4)
                BountySystemFixes.ForceGenerateOne(bh);

            var playerBounties = bh.GetActiveBountiesOnPlayer();
            if (playerBounties.Count == 0)
            {
                DismissActiveHunterParty();
                return;
            }

            if (!string.IsNullOrEmpty(activeHunterPartyId))
            {
                var existing = MobileParty.All.FirstOrDefault(p => p.StringId == activeHunterPartyId);
                if (existing != null && existing.IsActive && existing.MemberRoster.TotalManCount > 0)
                    return;
                activeHunterPartyId = "";
                activeHunterFactionId = "";
            }

            if (daysUntilNextHunter > 0)
            {
                daysUntilNextHunter--;
                return;
            }

            var topBounty = playerBounties.OrderByDescending(b => b.BountyValue).FirstOrDefault();
            if (topBounty != null)
                SpawnHunterSquad(topBounty);
        }

        void OnHourlyTick()
        {
            if (string.IsNullOrEmpty(activeHunterPartyId) || MobileParty.MainParty == null) return;
            var hunter = MobileParty.All.FirstOrDefault(p => p.StringId == activeHunterPartyId);
            if (hunter == null || !hunter.IsActive)
            {
                activeHunterPartyId = "";
                activeHunterFactionId = "";
                return;
            }
            if (hunter.MapEvent == null && MobileParty.MainParty.CurrentSettlement == null)
                hunter.SetMoveEngageParty(MobileParty.MainParty, MobileParty.NavigationType.Default);
        }

        void SpawnHunterSquad(BountyTarget bounty)
        {
            try
            {
                if (MobileParty.MainParty == null) return;
                var kingdom = Kingdom.All.FirstOrDefault(k => k.StringId == bounty.FactionId);
                var spawnTown = Settlement.All
                    .Where(s => s.IsTown && (kingdom == null || s.MapFaction == kingdom))
                    .OrderBy(s => s.GatePosition.Distance(MobileParty.MainParty.Position))
                    .FirstOrDefault()
                    ?? Settlement.All.FirstOrDefault(s => s.IsTown);
                if (spawnTown == null) return;

                var clan = Clan.BanditFactions.FirstOrDefault(c => c.StringId != "looters")
                    ?? Clan.BanditFactions.FirstOrDefault();
                if (clan == null) return;

                int playerSize = MobileParty.MainParty.MemberRoster.TotalManCount;
                int squadSize = Math.Max(12, Math.Min(45, (int)(playerSize * 0.75f) + 6));

                var roster = TroopRoster.CreateDummyTroopRoster();
                var t1 = MBObjectManager.Instance.GetObject<CharacterObject>("weequay_pirates_raider");
                var t2 = MBObjectManager.Instance.GetObject<CharacterObject>("trandoshan_slavers_raider");
                var t3 = MBObjectManager.Instance.GetObject<CharacterObject>("sc_mandalorian_warrior");

                int eliteCount = Math.Max(2, squadSize / 5);
                int midCount = Math.Max(4, squadSize / 3);
                int baseCount = Math.Max(4, squadSize - eliteCount - midCount);

                if (t3 != null) roster.AddToCounts(t3, eliteCount);
                if (t2 != null) roster.AddToCounts(t2, midCount);
                if (t1 != null) roster.AddToCounts(t1, baseCount);
                if (roster.TotalManCount == 0) return;

                string facName = ResolveFactionName(bounty.FactionId);
                var partyName = new TextObject($"Bounty Hunters ({facName} Contract)");
                var party = CustomPartyComponent.CreateCustomPartyWithTroopRoster(
                    spawnTown.GatePosition,
                    1.5f,
                    spawnTown,
                    partyName,
                    clan,
                    roster,
                    TroopRoster.CreateDummyTroopRoster(),
                    null);

                party.SetPartyUsedByQuest(true);
                party.SetMoveEngageParty(MobileParty.MainParty, MobileParty.NavigationType.Default);

                activeHunterPartyId = party.StringId;
                activeHunterFactionId = bounty.FactionId ?? "";
                daysUntilNextHunter = MBRandom.RandomInt(5, 8);

                InformationManager.DisplayMessage(new InformationMessage(
                    $"Word spreads: a Bounty Hunter squad hired by {facName} is tracking you!", Colors.Red));
                Debug.Print($"[SC Wanted] Spawned hunter squad '{party.StringId}' ({roster.TotalManCount} troops) at {spawnTown.Name}.");
            }
            catch (Exception ex)
            {
                Debug.Print("[SC Wanted] SpawnHunterSquad error: " + ex.Message);
            }
        }

        void DismissActiveHunterParty()
        {
            if (string.IsNullOrEmpty(activeHunterPartyId)) return;
            try
            {
                var p = MobileParty.All.FirstOrDefault(x => x.StringId == activeHunterPartyId);
                if (p != null && p.IsActive && p.MapEvent == null)
                    DestroyPartyAction.Apply(null, p);
            }
            catch { }
            activeHunterPartyId = "";
            activeHunterFactionId = "";
        }

        static string ResolveFactionName(string factionId)
        {
            if (string.IsNullOrEmpty(factionId)) return "Unknown";
            var k = Kingdom.All.FirstOrDefault(x => x.StringId == factionId);
            if (k != null) return k.Name.ToString();
            var c = Clan.All.FirstOrDefault(x => x.StringId == factionId);
            return c != null ? c.Name.ToString() : factionId;
        }
    }
}
