using System;
using System.Linq;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.CampaignSystem.Encyclopedia;
using TaleWorlds.CampaignSystem.TournamentGames;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;


namespace SCRemainingFixes {
 public sealed class Entry : MBSubModuleBase {
  protected override void OnSubModuleLoad() {
   base.OnSubModuleLoad();
   var h = new Harmony("sc.remainingfixes.20261219");
   var picker = AccessTools.TypeByName("SeparatistCrisis.CustomBattle.SCTroopSelectionItemListVM");
   if (picker != null) Install(h, AccessTools.Method(picker, "IsValidEncyclopediaItem"), nameof(FilterTroop));
   if (picker != null) Install(h, AccessTools.Method(picker, "InitializeFilterItems"), nameof(FilterCultures));
   try { h.Patch(AccessTools.Method(typeof(SkillObject), "Initialize", new[]{typeof(TextObject),typeof(TextObject),typeof(CharacterAttribute[])}), prefix: new HarmonyMethod(typeof(Entry),nameof(FixRiding))); } catch(Exception ex) { Debug.Print("[SC Riding] Patch failed: "+ex); }
   Install(h, AccessTools.Method(typeof(TaleWorlds.CampaignSystem.GameComponents.DefaultTournamentModel), "GetRegularRewardItems"), nameof(RegularPool));
   Install(h, AccessTools.Method(typeof(TaleWorlds.CampaignSystem.GameComponents.DefaultTournamentModel), "GetEliteRewardItems"), nameof(ElitePool));
   Install(h, AccessTools.Method(typeof(FightTournamentGame), "GetTournamentPrize"), nameof(FixPrize));
   var bounty = AccessTools.TypeByName("SeparatistCrisis.BountyHunting.BountyHunterBehavior");
   if (bounty != null) Install(h, AccessTools.Method(bounty, "OnCanHeroDie"), nameof(RestrictForcedCapture));
   ShipMapFix.Install(h);
   CheatPartyFix.Install(h);
   GunshipPlacementFix.Install(h);
   Debug.Print("[SC Remaining Fixes] patch setup finished; see individual target results.");
  }
  // Preserve the original death veto but never queue unrelated death checks for player capture.
  public static void RestrictForcedCapture(object __instance, Hero hero, KillCharacterAction.KillCharacterActionDetail detail) {
   if (hero == null) return;
   var field = AccessTools.Field(__instance.GetType(), "_pendingForcedCaptures");
   var pending = field?.GetValue(__instance) as HashSet<Hero>;
   if (pending == null || !pending.Contains(hero)) return;
   bool battleDeath = detail == KillCharacterAction.KillCharacterActionDetail.DiedInBattle || detail == KillCharacterAction.KillCharacterActionDetail.WoundedInBattle;
   var eventForHero = hero.PartyBelongedTo?.MapEvent;
   var eventForPlayer = MobileParty.MainParty?.MapEvent;
   if (!battleDeath || eventForHero == null || eventForPlayer == null || eventForHero != eventForPlayer) {
    pending.Remove(hero);
   }
  }
  private static void Install(Harmony h, System.Reflection.MethodBase original, string method) {
   if (original == null) { Debug.Print("[SC Remaining Fixes] Missing patch target: " + method); return; }
   try { h.Patch(original, postfix: new HarmonyMethod(typeof(Entry), method)); Debug.Print("[SC Remaining Fixes] Installed " + method); } catch (Exception ex) { Debug.Print("[SC Remaining Fixes] Patch failed: " + method + " " + ex); }
  }
  private static readonly HashSet<string> HiddenHuttAliases = new HashSet<string>(new [] { "armed_trader_aserai","armed_trader_khuzait","aserai_archer","aserai_faris","aserai_footman","aserai_infantry","aserai_mameluke_axeman","aserai_mameluke_cavalry","aserai_mameluke_guard","aserai_mameluke_heavy_cavalry","aserai_mameluke_regular","aserai_mameluke_soldier","aserai_master_archer","aserai_militia_archer","aserai_militia_spearman","aserai_militia_veteran_archer","aserai_militia_veteran_spearman","aserai_recruit","aserai_skirmisher","aserai_tribal_horseman","aserai_tribesman","aserai_vanguard_faris","aserai_veteran_faris","aserai_veteran_infantry","aserai_youth","beni_zilal_tier_1","beni_zilal_tier_2","beni_zilal_tier_3","caravan_guard_aserai","caravan_guard_khuzait","caravan_master_aserai","caravan_master_khuzait","confident_contender","confident_contender_easy","confident_contender_hard","confident_contender_normal","confident_contender_very_hard","conspiracy_guardian","conspiracy_guardsman","conspiracy_horse_archer","conspiracy_mounted_master_archer","conspiracy_trained_bowman","ghilman_tier_1","ghilman_tier_2","ghilman_tier_3","guard_aserai","guard_khuzait","jawwal_tier_1","jawwal_tier_2","jawwal_tier_3","karakhuzaits_tier_1","karakhuzaits_tier_2","karakhuzaits_tier_3","khuzait_archer","khuzait_darkhan","khuzait_footman","khuzait_heavy_horse_archer","khuzait_heavy_lancer","khuzait_horse_archer","khuzait_horseman","khuzait_hunter","khuzait_khans_guard","khuzait_kheshig","khuzait_lancer","khuzait_marksman","khuzait_militia_archer","khuzait_militia_spearman","khuzait_militia_veteran_archer","khuzait_militia_veteran_spearman","khuzait_noble_son","khuzait_nomad","khuzait_qanqli","khuzait_raider","khuzait_spear_infantry","khuzait_spearman","khuzait_torguud","khuzait_tribal_warrior","mamluke_palace_guard","veteran_caravan_guard_aserai","veteran_caravan_guard_khuzait" }, StringComparer.Ordinal);
  public static void FilterTroop(BasicCharacterObject characterObject, ref bool __result) {
   if (!__result || characterObject == null) return;
   string id = characterObject.StringId;
   if (HiddenHuttAliases.Contains(id)) __result = false;
  }
  public static void FilterCultures(ref List<EncyclopediaFilterGroup> __result) {
   if (__result == null || __result.Count < 3) return;
   var group = __result[2]; // actual core's culture group, after Types and Classes
   var merged = group.Filters.GroupBy(f => f.Name.ToString(), StringComparer.OrdinalIgnoreCase)
      .Select(g => { var originals=g.ToArray(); return originals.Length == 1 ? originals[0] :
             new EncyclopediaFilterItem(originals[0].Name, obj => originals.Any(f => f.Predicate(obj))); }).ToList();
   __result[2] = new EncyclopediaFilterGroup(merged, group.Name);
  }
  public static void FixRiding(SkillObject __instance, ref TextObject description) {
   if (__instance is SkillObject && __instance.StringId == "Riding")
     description = new TextObject("{=sc_riding_description}Skill in controlling speeders and other rideable vehicles, maintaining balance and maneuvering during combat.");
  }
  // Only transferable hand-held items; never award humanoid/droid body pieces or legendary named weapons.
  private static string[] LoadRewardIds() {
   try {
    var path = System.IO.Path.GetFullPath(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(typeof(Entry).Assembly.Location), "..", "..", "ModuleData", "sc_tournament_rewards.xml"));
    var xml = new System.Xml.XmlDocument(); xml.Load(path);
    var ids = xml.SelectNodes("/TournamentRewards/Item").Cast<System.Xml.XmlElement>().Select(e => e.GetAttribute("id")).Where(id=>!string.IsNullOrWhiteSpace(id)).Distinct(StringComparer.Ordinal).ToArray();
    if(ids.Length>=4) return ids;
   } catch(Exception ex) { Debug.Print("[SC Tournament] Cannot load reward data: "+ex.Message); }
   return Array.Empty<string>();
  }
  private static readonly string[] RewardIds = LoadRewardIds();
  private static ItemObject[] GetRewardPool() {
   var manager = MBObjectManager.Instance;
   if(manager==null) return Array.Empty<ItemObject>();
   return RewardIds.Select(id=>manager.GetObject<ItemObject>(id)).Where(i=>i!=null && i.Value>0 && i.WeaponComponent!=null && !i.IsCraftedByPlayer).OrderBy(i=>i.Value).ToArray();
  }
  public static void RegularPool(int regularRewardMinValue, int regularRewardMaxValue, ref MBList<ItemObject> __result) {
   var all=GetRewardPool();
   if(all.Length<4) return;
   var pool=all.Where(i=>i.Value>=regularRewardMinValue && i.Value<=regularRewardMaxValue).ToList();
   if(pool.Count<4) pool.AddRange(all.Where(i=>!pool.Contains(i)).OrderBy(i=>i.Value<regularRewardMinValue?regularRewardMinValue-i.Value:Math.Max(0,i.Value-regularRewardMaxValue)).Take(4-pool.Count));
   __result=new MBList<ItemObject>(); __result.AddRange(pool);
  }
  public static void ElitePool(int regularRewardMinValue, int regularRewardMaxValue, ref MBList<ItemObject> __result) {
   var all=GetRewardPool();
   if(all.Length<4) return;
   var pool=all.Where(i=>i.Value>=regularRewardMaxValue).ToList();
   if(pool.Count<4) pool.AddRange(all.Reverse().Where(i=>!pool.Contains(i)).Take(4-pool.Count));
   __result=new MBList<ItemObject>(); __result.AddRange(pool);
  }
  private static readonly HashSet<string> Allowed = new HashSet<string>(RewardIds, StringComparer.Ordinal);
  public static void FixPrize(ref ItemObject __result) {
   if (__result != null && Allowed.Contains(__result.StringId)) return;
   var manager = MBObjectManager.Instance;
   if (manager == null) return;
   int value = __result != null ? Math.Max(1,__result.Value) : 2500;
   var choices = GetRewardPool()
       .OrderBy(i => Math.Abs(Math.Log((double)i.Value/value))).Take(4).ToArray();
   if (choices.Length == 0) { Debug.Print("[SC Remaining Fixes] No valid tournament reward was registered; preserving original."); return; }
   __result = choices[MBRandom.RandomInt(choices.Length)];
  }
 }
}
