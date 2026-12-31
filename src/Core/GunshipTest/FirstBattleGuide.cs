using System;
using System.IO;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Pages;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.GunshipTest
{


// The native inquiry dialog handles input and pauses the active game state.
// Acknowledgement is scoped to the unique campaign ID; custom battles have a separate marker.
internal sealed class FirstBattleGuide : MissionLogic
{
    private static bool acknowledged;
    private static string Marker = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SeparatistCrisis", "battle-guide-v1.acknowledged");
    private float readyTime;
    private bool offered, excluded;

    private static void RefreshMarker()
    {
        var id = Campaign.Current?.UniqueGameId;
        if (string.IsNullOrEmpty(id)) id = "custom";
        var path = Path.Combine(Path.GetDirectoryName(Marker), "battle-guide-v2-" + id + ".acknowledged");
        if (Marker != path)
        {
            Marker = path;
            acknowledged = false;
        }
    }
    private static bool HasAcknowledged()
    {
        RefreshMarker();
        if (acknowledged) return true;
        try { acknowledged = File.Exists(Marker); }
        catch (Exception ex) { Debug.Print("[SC Battle Guide] Read acknowledgement: " + ex.Message); }
        return acknowledged;
    }

    private static bool IsShaderWarmup()
    {
        // ShaderSync owns the authoritative flag. Do not exclude all battles on
        // the warmup map, since it is also used in real gameplay.
        var type = AccessTools.TypeByName("SeparatistCrisis.ShaderSync.CrisisWarmupManager");
        var flag = type == null ? null : AccessTools.Field(type, "Active");
        return flag != null && flag.GetValue(null) is bool active && active;
    }

    private static string ForceWheelKey()
    {
        try
        {
            var key = HotKeyManager.GetCategory("SCCombatHotKeyCategory")?.GetGameKey(37);
            if (key != null) return key.KeyboardKey.InputKey.ToString();
        }
        catch { }
        return "C";
    }
    private static void Acknowledge()
    {
        RefreshMarker();
        acknowledged = true;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Marker));
            File.WriteAllText(Marker, "Acknowledged");
        }
        catch (Exception ex) { Debug.Print("[SC Battle Guide] Save acknowledgement: " + ex.Message); }
    }
    internal static void Attach(Mission mission)
    {
        if (mission == null || GameNetwork.IsMultiplayer || HasAcknowledged()) return;
        if (mission.GetMissionBehavior<FirstBattleGuide>() == null)
            mission.AddMissionBehavior(new FirstBattleGuide());
    }

    public override void OnMissionTick(float dt)
    {
        if (offered || excluded || HasAcknowledged()) return;
        try
        {
            if (IsShaderWarmup()) { excluded = true; return; }
            if (Mission.CurrentState != Mission.State.Continuing || Mission.Mode != MissionMode.Battle ||
                Mission.MainAgent == null || !Mission.MainAgent.IsActive() || !Mission.MainAgent.IsPlayerControlled ||
                Mission.PlayerTeam == null || Mission.PlayerEnemyTeam == null || Mission.IsOrderMenuOpen ||
                Mission.GetMissionBehavior<MissionCombatantsLogic>() == null || InformationManager.IsAnyInquiryActive())
            {
                readyTime = 0f; return;
            }
            // Allow the battle screen and its native UI to initialize and avoid
            // showing the guide in the deployment phase/loading screen.
            readyTime += dt;
            if (readyTime < 0.75f) return;
            string text =
                "FORCE POWERS\nHold " + ForceWheelKey() + " to open the ability wheel, aim at a power and release to select. Press B to cast. Learn powers from a Force trainer.\n\n" +
                "AUTOMATIC FIRE\nPress V to switch eligible blasters between semi-auto and full-auto. Hold attack to fire continuously.\n\n" +
                "DROIDEKA\nWhile controlling a Droideka, press J to fold into rolling mode. Press J again to unfold and fight.\n\n" +
                "JETPACK\nEquip a jetpack. Hold R to ascend, release to hover, press R again to descend. Steer with W/A/S/D. Land to recharge.";
            offered = true;
            InformationManager.ShowInquiry(new InquiryData("Separatist Crisis | Battle Controls", text,
                true, false, "Understood", "", Acknowledge, null), true);
            Debug.Print("[SC Battle Guide] Shown in first real battle.");
        }
        catch (Exception ex)
        {
            excluded = true;
            Debug.Print("[SC Battle Guide] " + ex);
        }
    }
}

internal static class PlayerEncyclopedia
{
    private static bool installed;
    private static readonly FieldInfo HeroField = AccessTools.Field(typeof(EncyclopediaHeroPageVM), "_hero");

    internal static void Install()
    {
        if (installed) return;
        var harmony = new Harmony("separatistcrisis.playerencyclopedia");
        var infoMethod = AccessTools.Method(typeof(EncyclopediaHeroPageVM), "UpdateInformationText");
        var restrictionMethod = AccessTools.Method(typeof(CampaignUIHelper), "IsHeroInformationHidden");
        if (infoMethod == null || restrictionMethod == null || HeroField == null)
            throw new MissingMethodException("Native encyclopedia biography/restriction methods unavailable.");
        harmony.Patch(infoMethod, postfix: new HarmonyMethod(typeof(PlayerEncyclopedia), nameof(Biography)));
        harmony.Patch(restrictionMethod, postfix: new HarmonyMethod(typeof(PlayerEncyclopedia), nameof(OwnInformationVisible)));
        installed = true;
    }

    public static void OwnInformationVisible(Hero hero, ref TextObject disableReason, ref bool __result)
    {
        // Only override fog-of-war for the actual player character.
        if (hero == null || hero != Hero.MainHero) return;
        __result = false;
        disableReason = TextObject.GetEmpty();
    }

    public static void Biography(EncyclopediaHeroPageVM __instance)
    {
        try
        {
            var hero = HeroField.GetValue(__instance) as Hero;
            if (hero == null || hero != Hero.MainHero || !string.IsNullOrWhiteSpace(__instance.InformationText)) return;
            var clan = hero.Clan;
            var kingdom = clan?.Kingdom;
            string name = hero.Name.ToString();
            string culture = hero.Culture?.Name?.ToString();
            string intro = string.IsNullOrWhiteSpace(culture) ? name + " is the player character." :
                name + " is a leader of " + culture + " origin.";
            if (clan != null)
            {
                intro += " " + (clan.Leader == hero ? "Leads " : "Belongs to ") + clan.Name + ".";
                if (kingdom != null)
                    intro += " " + (kingdom.RulingClan == clan && clan.Leader == hero ? "Rules " :
                        clan.IsUnderMercenaryService ? "Serves as a mercenary for " : "Sworn to ") + kingdom.Name + ".";
                else intro += " Currently independent of any major faction.";
            }
            __instance.InformationText = intro;
        }
        catch (Exception ex) { Debug.Print("[SC Encyclopedia] " + ex.Message); }
    }
}

}
