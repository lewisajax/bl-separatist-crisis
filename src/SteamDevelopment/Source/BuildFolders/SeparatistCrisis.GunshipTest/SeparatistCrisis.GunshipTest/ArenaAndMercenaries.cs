using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.GunshipTest;

public sealed class ArenaAndMercenaries : CampaignBehaviorBase
{
    internal const string TrainerId = "sc_wandering_force_adept";
    internal const string BrokerId = "sc_elite_mercenary_broker";
    private static ArenaAndMercenaries Current;
    private static bool capacityHook;
    private string trainerTown = "";
    private float nextLesson; // retained for compatibility with older saves
    private bool trainingActive, trainingQueued, confirmingAbort;
    private int trainingPower;
    private float trainingHours;
    private const string TrainingMenu = "sc_force_training_wait";
    private static readonly string[] Powers = { "Force Push", "Force Choke", "Force Lightning" };
    private bool firstConquest;
    private string serviceTown = "";
    private MobileParty band;
    private int bandTier, mode;
    private string targetSettlement = "";
    private float expires, nextRoute;
    private bool choosing;
    private static readonly int[] Prices = { 5000, 15000, 25000 };
    private static readonly int[] Sizes = { 20, 45, 75 };
    private static readonly string[] Names = { "Scout company", "Veteran company", "Elite company" };
    private static readonly string[][] TroopIds = {
        new[] { "sc_goal_neutral_spec_1", "sc_goal_neutral_spec_2" },
        new[] { "sc_goal_neutral_spec_2", "sc_goal_neutral_spec_3" },
        new[] { "sc_goal_neutral_spec_4", "sc_goal_neutral_spec_5" }
    };

    public override void RegisterEvents()
    {
        Current = this;
        CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, Session);
        CampaignEvents.LocationCharactersAreReadyToSpawnEvent.AddNonSerializedListener(this, AddLocationCharacters);
        CampaignEvents.OnSettlementOwnerChangedEvent.AddNonSerializedListener(this, OwnerChanged);
        CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, Tick);
    }
    public override void SyncData(IDataStore store)
    {
        store.SyncData("sc_force_trainer_town", ref trainerTown);
        store.SyncData("sc_force_trainer_next_lesson", ref nextLesson);
        store.SyncData("sc_force_training_active", ref trainingActive);
        store.SyncData("sc_force_training_queued", ref trainingQueued);
        store.SyncData("sc_force_training_power", ref trainingPower);
        store.SyncData("sc_force_training_hours", ref trainingHours);
        store.SyncData("sc_merc_first_conquest", ref firstConquest);
        store.SyncData("sc_merc_service_town", ref serviceTown);
        store.SyncData("sc_merc_active_party", ref band);
        store.SyncData("sc_merc_band_tier", ref bandTier);
        store.SyncData("sc_merc_order_mode", ref mode);
        store.SyncData("sc_merc_order_settlement", ref targetSettlement);
        store.SyncData("sc_merc_contract_expiry", ref expires);
        store.SyncData("sc_merc_next_route", ref nextRoute);
    }
    internal static bool ShouldPlaceTrainer => Current != null && Settlement.CurrentSettlement?.StringId == Current.trainerTown && !string.IsNullOrEmpty(Current.trainerTown);
    internal static bool ShouldWatchArena => Current != null && Settlement.CurrentSettlement?.IsTown == true;
    internal static bool TrainingQueued => Current != null && Current.trainingActive && Current.trainingQueued && ShouldPlaceTrainer;
    internal static void CheckMapTraining()
    {
        if (Current == null || Campaign.Current == null || !Current.trainingActive) return;
        if (Campaign.Current.ConversationManager.IsConversationInProgress) return;
        if (Game.Current?.GameStateManager.ActiveState is TaleWorlds.CampaignSystem.GameState.MapState && !ShouldPlaceTrainer)
        {
            Current.trainingActive = Current.trainingQueued = false;
            Say("Force training interrupted. No power learned.");
            return;
        }
        if (!TrainingQueued) return;
        if (Game.Current?.GameStateManager.ActiveState is TaleWorlds.CampaignSystem.GameState.MapState map && map.AtMenu)
        {
            if (map.MenuContext?.GameMenu?.StringId == TrainingMenu) { Current.trainingQueued = false; return; }
            Current.trainingQueued = false;
            GameMenu.SwitchToMenu(TrainingMenu);
        }
    }
    private static float Day => (float)CampaignTime.Now.ToDays;
    private static void Say(string msg) => InformationManager.DisplayMessage(new InformationMessage(msg));
    private static Settlement Find(string id) => Settlement.All.FirstOrDefault(s => s.StringId == id);
    private static bool IsFriendly(Settlement s) => s != null && s.IsFortification && s.MapFaction != null && Clan.PlayerClan != null &&
        (s.OwnerClan == Clan.PlayerClan || s.MapFaction == Clan.PlayerClan.MapFaction);
    private bool AtBroker() => firstConquest && Settlement.CurrentSettlement != null && Settlement.CurrentSettlement.StringId == serviceTown && IsFriendly(Settlement.CurrentSettlement);
    private bool HasBand => band != null && band.IsActive && band.MemberRoster.TotalManCount > 0;
    private static bool Talking(string id) => CharacterObject.OneToOneConversationCharacter?.StringId == id;
    private static bool IsArenaMaster() => CharacterObject.OneToOneConversationCharacter?.Occupation == Occupation.ArenaMaster;
    private void Session(CampaignGameStarter starter)
    {
        Current = this; choosing = false;
        InstallCapacity();
        if (!firstConquest)
        {
            // Older saves have no capture history for our new behavior. Existing fief owners qualify.
            var existing = Clan.PlayerClan.Settlements.FirstOrDefault(s => s.IsFortification);
            if (existing != null) Unlock(existing, false);
        }
        EnsureBroker();
        starter.AddPlayerLine("sc_force_rumor", "arena_master_talk", "sc_force_rumor_reply",
            "I've heard whispers of someone who can teach the Force. Is there any truth to it?", IsArenaMaster, Discover, 150);
        starter.AddDialogLine("sc_force_rumor_answer", "sc_force_rumor_reply", "arena_master_talk",
            "There is a wandering adept. Seek the one in robes at {SC_FORCE_TOWN}'s arena. Say nothing of it outside these walls.", RumorText, null, 150);
        starter.AddDialogLine("sc_force_trainer_start", "start", "sc_force_trainer_menu",
            "The Force is not the privilege of a single order. Tell me, what do you seek?", () => Talking(TrainerId), null, 1000);
        for (int i = 0; i < Powers.Length; i++)
        {
            int power = i;
            starter.AddPlayerLine("sc_force_train_" + i, "sc_force_trainer_menu", "sc_force_train_confirm_" + i,
                "Teach me " + Powers[i] + ".", () => !trainingActive && !Knows(power) && ForceReady(), null, 150);
            starter.AddDialogLine("sc_force_confirm_" + i, "sc_force_train_confirm_" + i, "sc_force_train_choice_" + i,
                "This requires three uninterrupted days of training. If you leave early, the lesson will be lost. Are you ready?", null, null, 150);
            starter.AddPlayerLine("sc_force_accept_" + i, "sc_force_train_choice_" + i, "close_window",
                "I am ready.", () => !trainingActive && !Knows(power), () => BeginTraining(power), 150);
            starter.AddPlayerLine("sc_force_decline_" + i, "sc_force_train_choice_" + i, "sc_force_trainer_menu",
                "Not yet.", null, null, 100);
        }
        starter.AddWaitGameMenu(TrainingMenu, "You are studying with the wandering Force adept.",
            WaitInit, args => trainingActive, args => FinishTraining(), WaitTick,
            GameMenu.MenuAndOptionType.WaitMenuShowProgressAndHoursOption, GameMenu.MenuOverlayType.SettlementWithCharacters, 72f);
        starter.AddGameMenuOption(TrainingMenu, "sc_force_interrupt", "Interrupt training",
            args => { args.optionLeaveType = GameMenuOption.LeaveType.Leave; return trainingActive; },
            args => ConfirmAbort(args), true);
        starter.AddGameMenuOption("town", "sc_force_resume_training", "Resume Force training",
            args => { args.optionLeaveType = GameMenuOption.LeaveType.Submenu; return trainingActive && ShouldPlaceTrainer; },
            args => { trainingQueued = false; GameMenu.SwitchToMenu(TrainingMenu); }, false, 6);
        starter.AddPlayerLine("sc_force_trainer_leave", "sc_force_trainer_menu", "close_window", "I'll be going.", null, null, 100);
        starter.AddDialogLine("sc_merc_broker_start", "start", "sc_merc_broker_menu",
            "Commander. My people work for credits, not banners. We can patrol your territory, guard a particular settlement, or escort your force.", () => Talking(BrokerId), null, 1000);
        starter.AddPlayerLine("sc_merc_broker_contract", "sc_merc_broker_menu", "close_window",
            "Let's discuss a contract.", () => AtBroker(), ShowService, 150);
        starter.AddPlayerLine("sc_merc_broker_leave", "sc_merc_broker_menu", "close_window", "Not right now.", null, null, 100);
        foreach (string menu in new[] { "town", "castle" })
            starter.AddGameMenuOption(menu, "sc_merc_contract_" + menu, "Speak with the elite mercenary broker",
                args => { args.optionLeaveType = GameMenuOption.LeaveType.Submenu; return AtBroker(); }, args => ShowService(), false, 6);
    }
    private bool RumorText()
    {
        var s = Find(trainerTown);
        MBTextManager.SetTextVariable("SC_FORCE_TOWN", s?.Name ?? new TextObject("this settlement"));
        return s != null;
    }
    private void Discover()
    {
        if (!string.IsNullOrEmpty(trainerTown)) return;
        var s = Settlement.CurrentSettlement;
        if (s == null || !s.IsTown) return;
        trainerTown = s.StringId;
        Say("Rumor discovered: a Force adept is in the arena at " + s.Name + ". Look near the regular trainer.");
    }
    private static FieldInfo LearnedField(out object study)
    {
        study = null;
        Type t = AccessTools.TypeByName("SeparatistCrisis.Force.ForceStudy");
        if (t == null) return null;
        study = AccessTools.Field(t, "Current")?.GetValue(null);
        return AccessTools.Field(t, "_learned");
    }
    private static bool ForceReady()
    {
        try { var f = LearnedField(out object study); return f != null && study != null; } catch { return false; }
    }
    private static bool Knows(int power)
    {
        try { var f = LearnedField(out object study); return study != null && f != null && (((int)f.GetValue(study)) & (1 << power)) != 0; }
        catch { return false; }
    }
    private void BeginTraining(int power)
    {
        if (trainingActive || !ShouldPlaceTrainer || !ForceReady() || Knows(power)) return;
        trainingPower = power; trainingActive = true; trainingQueued = true;
        trainingHours = 0f;
        Say("Training begins: " + Powers[power] + " (three campaign days).");
    }
    private float Progress => Math.Max(0f, Math.Min(1f, trainingHours / 72f));
    private void WaitInit(MenuCallbackArgs args)
    {
        var menu = args.MenuContext.GameMenu;
        menu.SetTargetedWaitingTimeAndInitialProgress(72f, Progress);
        menu.StartWait();
    }
    private void WaitTick(MenuCallbackArgs args, CampaignTime dt)
    {
        if (!trainingActive || confirmingAbort) return;
        trainingHours = Math.Min(72f, trainingHours + Math.Max(0f, (float)dt.ToHours));
        args.MenuContext.GameMenu.SetProgressOfWaitingInMenu(Progress);
    }
    private void ConfirmAbort(MenuCallbackArgs args)
    {
        if (!trainingActive || confirmingAbort) return;
        confirmingAbort = true;
        var menu = args.MenuContext.GameMenu;
        menu.EndWait();
        InformationManager.ShowInquiry(new InquiryData("Wandering Force Adept",
            "Are you sure you want to stop training? You will lose all progress on this lesson.",
            true, true, "Yes", "No",
            () => { confirmingAbort = false; trainingActive = trainingQueued = false; Say("Training interrupted. No power learned."); GameMenu.SwitchToMenu("town"); },
            () => { confirmingAbort = false; menu.StartWait(); }), true);
    }
    private void FinishTraining()
    {
        if (!trainingActive || confirmingAbort) return;
        if (Progress < 1f || !ShouldPlaceTrainer) return;
        try
        {
            var f = LearnedField(out object study);
            if (f == null || study == null || trainingPower < 0 || trainingPower >= Powers.Length)
                throw new InvalidOperationException("Force system unavailable.");
            int known = (int)f.GetValue(study);
            if ((known & (1 << trainingPower)) == 0)
            {
                f.SetValue(study, known | (1 << trainingPower));
                Hero.MainHero.AddSkillXp(DefaultSkills.Bow, 250f);
                Say("Learned " + Powers[trainingPower] + ". Hold C to select a power, press B to activate.");
            }
        }
        catch (Exception ex) { Debug.Print("[SC Force Trainer] " + ex); Say("Force lesson could not be completed."); }
        trainingActive = trainingQueued = false;
        GameMenu.SwitchToMenu("town");
    }
    private static void FixedBehaviors(IAgent agent)
    {
        try
        {
            SandBoxManager.Instance?.AgentBehaviorManager?.AddFixedCharacterBehaviors(agent);
        }
        catch (Exception ex) { Debug.Print("[SC Services] fixed character: " + ex.Message); }
    }
    internal static LocationCharacter PutNpc(Location location, string id, string tag)
    {
        if (location == null) return null;
        var existing = location.GetCharacterList()?.FirstOrDefault(c => c.Character.StringId == id);
        if (existing != null) return existing;
        CharacterObject troop = MBObjectManager.Instance.GetObject<CharacterObject>(id);
        if (troop == null) return null;
        Monster monster = TaleWorlds.Core.FaceGen.GetMonsterWithSuffix(troop.Race, "_settlement");
        var data = new AgentData(new SimpleAgentOrigin(troop)).Monster(monster).NoHorses(true).Age(43);
        var person = new LocationCharacter(data, FixedBehaviors, tag, true, LocationCharacter.CharacterRelations.Friendly,
            null, false, true, isVisualTracked: true);
        location.AddCharacter(person);
        return person;
    }
    private void AddLocationCharacters(Dictionary<string,int> unused)
    {
        try
        {
            var settlement = Settlement.CurrentSettlement;
            if (settlement == null) return;
            if (settlement.StringId == trainerTown)
                PutNpc(settlement.LocationComplex.GetLocationWithId("arena"), TrainerId, "spawnpoint_tournamentmaster");
            if (AtBroker())
            {
                string locationId = settlement.IsTown ? "center" : "lordshall";
                PutNpc(settlement.LocationComplex.GetLocationWithId(locationId), BrokerId, settlement.IsTown ? "npc_common" : "npc_common_limited");
            }
        }
        catch (Exception ex) { Debug.Print("[SC Services] location NPC: " + ex.Message); }
    }
    private void OwnerChanged(Settlement s, bool openClaim, Hero newOwner, Hero oldOwner, Hero capturer, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail detail)
    {
        if (s == null || !s.IsFortification) return;
        if (!firstConquest && ((detail == ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail.BySiege &&
            (capturer == Hero.MainHero || newOwner?.Clan == Clan.PlayerClan)) ||
            (detail == ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail.ByKingDecision && newOwner?.Clan == Clan.PlayerClan)))
            Unlock(s, true);
        if (firstConquest) EnsureBroker();
    }
    private void Unlock(Settlement s, bool notification)
    {
        firstConquest = true; serviceTown = s.StringId;
        if (notification) Say("Your first conquest has attracted an elite mercenary broker to " + s.Name + ". Visit the broker to hire a company.");
    }
    private void EnsureBroker()
    {
        if (!firstConquest || IsFriendly(Find(serviceTown))) return;
        var replacement = Clan.PlayerClan.Settlements.FirstOrDefault(IsFriendly)
            ?? Settlement.All.FirstOrDefault(IsFriendly);
        if (replacement != null) serviceTown = replacement.StringId;
    }
    private static void InstallCapacity()
    {
        if (capacityHook) return;
        try
        {
            var t = AccessTools.TypeByName("SeparatistCrisis.Models.SCPartySizeLimitModel");
            var m = t != null ? AccessTools.Method(t, "GetPartyMemberSizeLimit") : null;
            if (m == null) { Debug.Print("[SC Mercenaries] size model not found."); return; }
            new Harmony("sc.mercenary.contract.capacity").Patch(m, postfix: new HarmonyMethod(typeof(ArenaAndMercenaries), nameof(Capacity)));
            capacityHook = true;
        }
        catch (Exception ex) { Debug.Print("[SC Mercenaries] capacity hook: " + ex.Message); }
    }
    private static void Capacity(PartyBase party, ref ExplainedNumber __result)
    {
        var c = Current;
        if (c == null || party == null || c.band == null || party.MobileParty != c.band) return;
        int cap = Sizes[Math.Max(0, Math.Min(2, c.bandTier))];
        if (__result.ResultNumber < cap) __result.Add(cap - __result.ResultNumber, new TextObject("Hired company capacity"));
    }
    private void Choose(string title, string text, List<InquiryElement> options, Action<object> result)
    {
        if (choosing) return;
        choosing = true;
        try {
            MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData(title, text, options, true, 1, 1, "Confirm", "Cancel",
                selected => { choosing = false; if (selected != null && selected.Count == 1) result(selected[0].Identifier); },
                canceled => { choosing = false; }, "", true), true);
        } catch { choosing = false; throw; }
    }
    private void ShowService()
    {
        if (!AtBroker()) return;
        if (!HasBand)
        {
            var list = new List<InquiryElement>();
            for (int i = 0; i < Prices.Length; i++)
                list.Add(new InquiryElement(i, Names[i] + " | " + Sizes[i] + " mercenaries | " + Prices[i].ToString("N0") + " credits",
                    null, Hero.MainHero.Gold >= Prices[i] && (i == 0 || capacityHook), "30-day contract; higher tiers have stronger troops."));
            Choose("Mercenary contracts", "Hire one independent company. Each contract lasts 30 campaign days.", list,
                selected => SelectOrders((int)selected, true));
        }
        else
        {
            var options = new List<InquiryElement>{
                new InquiryElement(0, "Change assignment", null),
                new InquiryElement(1, "Extend contract by 30 days (" + Prices[bandTier].ToString("N0") + " credits)", null, Hero.MainHero.Gold >= Prices[bandTier], "Extends the existing company's contract; no replacement troops."),
                new InquiryElement(2, "Dismiss company (no refund)", null)
            };
            Choose("Manage " + Names[bandTier], band.MemberRoster.TotalManCount + " troops remaining; " + Math.Max(0, (int)Math.Ceiling(expires-Day)) + " days left.", options, selected => {
                if ((int)selected == 0) SelectOrders(bandTier, false);
                else if ((int)selected == 1) Extend();
                else if (band != null && band.MapEvent == null) Dismiss("Mercenary contract ended.");
                else Say("The company is currently in battle and cannot be dismissed.");
            });
        }
    }
    private void SelectOrders(int tier, bool hiring)
    {
        var options = new List<InquiryElement>{
            new InquiryElement(1, "General patrol - patrol friendly territory", null),
            new InquiryElement(2, "Defend a specific settlement", null),
            new InquiryElement(3, "Follow my party", null)
        };
        Choose("Company orders", "Choose the assignment for the mercenary company.", options, selected => {
            int order = (int)selected;
            if (order == 2) {
                var locations = Settlement.All.Where(IsFriendly).OrderBy(s => s.Name.ToString())
                    .Select(s => new InquiryElement(s, s.Name.ToString(), null)).ToList();
                if (locations.Count == 0) { Say("No friendly settlements available."); return; }
                Choose("Select settlement", "Choose a friendly settlement to patrol and defend.", locations,
                    chosen => ApplyContract(tier, hiring, order, chosen as Settlement));
            } else ApplyContract(tier, hiring, order, null);
        });
    }
    private void ApplyContract(int tier, bool hiring, int order, Settlement selected)
    {
        if (!AtBroker() || tier < 0 || tier >= 3 || (order == 2 && !IsFriendly(selected))) return;
        if (!hiring)
        {
            if (!HasBand) return;
            mode = order; targetSettlement = selected?.StringId ?? ""; nextRoute = 0;
            OrderBand(); Say("Mercenary orders updated."); return;
        }
        if (HasBand || Hero.MainHero.Gold < Prices[tier]) return;
        if (tier > 0 && !capacityHook) { Say("Company capacity service unavailable; no fee charged."); return; }
        MobileParty spawned = null;
        try
        {
            var roster = TroopRoster.CreateDummyTroopRoster();
            var a = MBObjectManager.Instance.GetObject<CharacterObject>(TroopIds[tier][0]);
            var b = MBObjectManager.Instance.GetObject<CharacterObject>(TroopIds[tier][1]);
            if (a == null || b == null) { Say("Mercenary troop templates are missing."); return; }
            roster.AddToCounts(a, Sizes[tier] / 2);
            roster.AddToCounts(b, Sizes[tier] - Sizes[tier] / 2);
            var home = Settlement.CurrentSettlement;
            spawned = CustomPartyComponent.CreateCustomPartyWithTroopRoster(home.GatePosition, 0.5f, home,
                new TextObject("Hired Mercenaries - " + Names[tier]), Clan.PlayerClan, roster, TroopRoster.CreateDummyTroopRoster(),
                Hero.MainHero, customPartyBaseSpeed: 4.8f, avoidHostileActions: false);
            if (spawned == null || !spawned.IsActive) throw new InvalidOperationException("Could not create company.");
            band = spawned; bandTier = tier; mode = order; targetSettlement = selected?.StringId ?? "";
            expires = Day + 30f; nextRoute = 0;
            band.PartyTradeGold = Prices[tier]; Supply();
            band.Ai.SetDoNotAttackMainParty(24 * 31);
            OrderBand();
            GiveGoldAction.ApplyBetweenCharacters(Hero.MainHero, null, Prices[tier]);
            Say(Names[tier] + " hired: " + Sizes[tier] + " mercenaries for 30 days.");
        }
        catch (Exception ex)
        {
            Debug.Print("[SC Mercenaries] hiring: " + ex);
            if (spawned != null && spawned.IsActive) DestroyPartyAction.Apply(null, spawned);
            band = null;
            Say("The mercenary contract could not be started. No fee charged.");
        }
    }
    private void Extend()
    {
        if (!AtBroker() || !HasBand || Hero.MainHero.Gold < Prices[bandTier]) return;
        GiveGoldAction.ApplyBetweenCharacters(Hero.MainHero, null, Prices[bandTier]);
        expires = Math.Max(Day, expires) + 30; band.PartyTradeGold += Prices[bandTier];
        Say("Mercenary contract extended by 30 days.");
    }
    private void Dismiss(string message)
    {
        var p = band; band = null; expires = 0; targetSettlement = ""; mode = 0;
        if (p != null && p.IsActive) DestroyPartyAction.ApplyForDisbanding(p, Find(serviceTown));
        Say(message);
    }
    private void Supply()
    {
        if (!HasBand) return;
        var grain = MBObjectManager.Instance.GetObject<ItemObject>("grain");
        if (grain == null || !grain.IsFood) return;
        int target = Math.Max(40, Sizes[bandTier] * 3);
        int count = band.ItemRoster.GetItemNumber(grain);
        if (count < target / 2) band.ItemRoster.AddToCounts(grain, target - count);
    }
    private void OrderBand()
    {
        if (!HasBand || band.MapEvent != null) return;
        var nav = band.NavigationCapability == MobileParty.NavigationType.None ? MobileParty.NavigationType.Default : band.NavigationCapability;
        band.Ai.SetDoNotMakeNewDecisions(true);
        if (mode == 3)
        {
            band.SetMoveEscortParty(MobileParty.MainParty, nav, false); return;
        }
        var target = Find(targetSettlement);
        if (!IsFriendly(target) || (mode == 1 && Day >= nextRoute))
        {
            var choices = Settlement.All.Where(IsFriendly).OrderBy(s => (s.GetPosition2D - band.GetPosition2D).LengthSquared).Take(5).ToList();
            if (choices.Count == 0) { band.SetMoveEscortParty(MobileParty.MainParty, nav, false); return; }
            var different = choices.Where(s => s.StringId != targetSettlement).ToList();
            target = mode == 1 && different.Count > 0 ? different[0] : choices[0];
            targetSettlement = target.StringId; nextRoute = Day + 0.75f;
        }
        // Patrol companies actively intercept manageable hostile parties near the protected area.
        float radius = mode == 2 ? 7f : 11f;
        var hostile = MobileParty.All.Where(p => p != band && p.IsActive && p.MapEvent == null && p.MapFaction != null &&
            p.CurrentSettlement == null && p.MemberRoster.TotalManCount > 0 &&
            (p.IsBandit || FactionManager.IsAtWarAgainstFaction(band.MapFaction, p.MapFaction)) &&
            p.MemberRoster.TotalManCount <= band.MemberRoster.TotalManCount * 0.85f &&
            (p.GetPosition2D - target.GetPosition2D).LengthSquared <= radius * radius &&
            (p.GetPosition2D - band.GetPosition2D).LengthSquared <= 9f * 9f)
            .OrderBy(p => (p.GetPosition2D - band.GetPosition2D).LengthSquared).FirstOrDefault();
        if (hostile != null) band.SetMoveEngageParty(hostile, nav);
        else band.SetMovePatrolAroundSettlement(target, nav, false);
    }
    private void Tick()
    {
        if (!firstConquest) return;
        try
        {
            EnsureBroker();
            if (band == null) return;
            if (!HasBand) { band = null; Say("Your hired mercenary company has been lost."); return; }
            if (band.MapEvent != null) return;
            if (Day >= expires) { Dismiss("Mercenary company contract expired."); return; }
            Supply(); OrderBand();
        }
        catch (Exception ex) { Debug.Print("[SC Mercenaries] hourly: " + ex.Message); }
    }
}

// Watch the live arena even before the rumor is discovered.
public sealed class ArenaServicePlacement : MissionLogic
{
    private bool placed, ending;
    private float elapsed;
    public override void OnMissionTick(float dt)
    {
        if (!ArenaAndMercenaries.ShouldPlaceTrainer || (elapsed += dt) < .5f) return;
        elapsed = 0;
        if (Campaign.Current?.ConversationManager.IsConversationInProgress == true) return;
        var ordinary = Mission.Agents.FirstOrDefault(a => a.Character is CharacterObject c && c.Occupation == Occupation.ArenaMaster);
        if (ordinary == null) return;
        if (ArenaAndMercenaries.TrainingQueued && !ending)
        {
            ending = true;
            Mission.EndMission();
            return;
        }
        if (placed) return;
        var trainer = Mission.Agents.FirstOrDefault(a => a.Character?.StringId == ArenaAndMercenaries.TrainerId);
        Vec2 dir = ordinary.GetMovementDirection();
        if (dir.LengthSquared < 0.01f) dir = new Vec2(0,1);
        dir.Normalize(); Vec2 side = new Vec2(dir.y, -dir.x);
        foreach (float distance in new[] {2.2f,-2.2f, 3.3f,-3.3f})
        {
            Vec2 xy = ordinary.Position.AsVec2 + side * distance;
            Vec3 p = new Vec3(xy.x, xy.y, Mission.Scene.GetTerrainHeight(xy) + .12f);
            if (Math.Abs(p.z-ordinary.Position.z) > 1 || Mission.Scene.GetNavigationMeshForPosition(in p) == UIntPtr.Zero) continue;
            try
            {
                if (trainer == null)
                {
                    var person = ArenaAndMercenaries.PutNpc(Settlement.CurrentSettlement.LocationComplex.GetLocationWithId("arena"),
                        ArenaAndMercenaries.TrainerId, "spawnpoint_tournamentmaster");
                    if (person == null) return;
                    var handler = Mission.MissionBehaviors.FirstOrDefault(b => b.GetType().FullName == "SandBox.Missions.MissionLogics.MissionAgentHandler");
                    if (handler == null) return;
                    var spawn = handler.GetType().GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                        .FirstOrDefault(m => m.Name == "SpawnWanderingAgentWithInitialFrame" && m.GetParameters().Length == 5);
                    if (spawn != null)
                    {
                        MatrixFrame frame = MatrixFrame.Identity; frame.origin = p;
                        var entityType = spawn.GetParameters()[2].ParameterType;
                        object entity = entityType.IsValueType ? Activator.CreateInstance(entityType) : null;
                        trainer = spawn.Invoke(handler, new object[] { person, frame, entity, true, false }) as Agent;
                    }
                    else
                    {
                        var fallback = AccessTools.Method(handler.GetType(), "SpawnDefaultLocationCharacter");
                        trainer = fallback?.Invoke(handler, new object[] { person, false }) as Agent;
                    }
                }
                if (trainer == null) return;
                trainer.TeleportToPosition(p); placed = true; return;
            }
            catch (Exception ex) { Debug.Print("[SC Force Trainer] live arena spawn: " + ex.Message); return; }
        }
    }
}
