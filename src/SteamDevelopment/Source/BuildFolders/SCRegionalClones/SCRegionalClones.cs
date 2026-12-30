using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;
namespace SCRegionalClones {
 public sealed class SubModule : MBSubModuleBase {
  protected override void OnSubModuleLoad() {
   base.OnSubModuleLoad();
   RelationGuard.Install(); SkillGlyphs.Install(); RankGlyphs.Install(); CreditsIcon.Install(); DecimatorRender.Install(); CampaignPresentation.Install(); SettlementProjects.Install(); BountyAndServiceFix.Install(); PresentationHooks.Install(); InventoryQualityColors.Install(); HeroExecutionFix.Install(); Issue105Repairs.Install();
   var h=new Harmony("sc.regional.clones.v16"); SiegeRepair.Install(h);
   var r=AccessTools.Method(AccessTools.TypeByName("SeparatistCrisis.Behaviors.SCRecruitmentBehavior"),"Refresh");
   if(r!=null) h.Patch(r,prefix:new HarmonyMethod(typeof(Logic),nameof(Logic.Refresh)));
   var v=AccessTools.Method(AccessTools.TypeByName("SeparatistCrisis.Behaviors.SCVolunteerModel"),"GetBasicVolunteer");
   if(v!=null) h.Patch(v,postfix:new HarmonyMethod(typeof(Logic),nameof(Logic.Volunteer)));
   var gate=AccessTools.Method(typeof(TaleWorlds.CampaignSystem.CampaignBehaviors.RecruitmentCampaignBehavior),"GetRecruitVolunteerFromIndividual");
   if(gate!=null)h.Patch(gate,prefix:new HarmonyMethod(typeof(EliteRules),nameof(EliteRules.RecruitGate)));
   var upgrades=AccessTools.Method(typeof(TaleWorlds.CampaignSystem.CampaignBehaviors.PartyUpgraderCampaignBehavior),"GetPossibleUpgradeTargets");
   if(upgrades!=null)h.Patch(upgrades,postfix:new HarmonyMethod(typeof(EliteRules),nameof(EliteRules.FilterUpgradeTargets)));
   var e=AccessTools.Method(AccessTools.TypeByName("SeparatistCrisis.SetOverride.EquipmentSetOverride"),"AssignEquipment");
   if(e!=null) h.Patch(e,prefix:new HarmonyMethod(typeof(Logic),nameof(Logic.Skin)));
  }
  public override void OnMissionBehaviorInitialize(Mission mission) { base.OnMissionBehaviorInitialize(mission); if(mission!=null && !GameNetwork.IsMultiplayer) { BoltForwardRender.Apply(mission); mission.AddMissionBehavior(new CultureHudBehavior()); if(AtTeSiegeBehavior.DevEnabled)mission.AddMissionBehavior(new AtTeSiegeBehavior());  if(Campaign.Current!=null)mission.AddMissionBehavior(new ServiceCombatBehavior()); } }
  protected override void OnApplicationTick(float dt) { base.OnApplicationTick(dt); SiegeRepair.EnsureUIHooks(); AchievementToast.Tick(dt); Campaign.Current?.GetCampaignBehavior<CampaignLifeBehavior>()?.ServiceTick(dt); }
  public override void OnGameEnd(Game game) { EventPopup.Clear(); AchievementToast.Reset(); CreditsIcon.Clear(); CampaignPresentation.Clear(); SettlementProjects.Clear(); HudArt.Clear(); InventoryQualityColors.Clear(); base.OnGameEnd(game); }
  protected override void OnGameStart(Game game, IGameStarter starter) {
   base.OnGameStart(game,starter);
   var s=starter as CampaignGameStarter;if(s!=null) {s.AddBehavior(new LordBehavior());s.AddBehavior(new EliteRecruitmentBehavior());s.AddBehavior(new CampaignLifeBehavior());s.AddBehavior(new BountyEncounterBehavior());s.AddBehavior(new TrainingSaberMarket());}
  }
 }
 public static class Logic {
  internal static readonly string[] Common={"sc_clone_fresh_recruit","republic_clone_recruit","republic_clone_trooper","republic_clone_corporal","republic_clone_sergeant","republic_clone_veteran"};
  internal static readonly string[] Defence={"sc_republic_defence_volunteer","sc_republic_defence_trooper","sc_republic_defence_corporal","sc_republic_defence_sergeant","sc_republic_defence_veteran","sc_republic_defence_officer"};
  internal static readonly Dictionary<string,string[]> Lines=new Dictionary<string,string[]> {
   {"212_battalion",new[]{"sc_212_fresh_recruit","212_clone_airborne_recruit","212_clone_airborne_trooper","212_clone_airborne_corporal","212_clone_airborne_sergeant","212_clone_airborne_veteran"}},
   {"104_battalion",new[]{"sc_104_fresh_recruit","104_clone_flame_trooper_recruit","104_clone_flame_trooper","104_clone_flame_trooper_corporal","104_clone_flame_trooper_sergeant","104_clone_flame_trooper_veteran"}},
   {"327_star",new[]{"sc_327_fresh_recruit","327_clone_barc_recruit","327_clone_barc_trooper","327_clone_barc_corporal","327_clone_barc_sergeant","327_clone_barc_veteran"}},
   {"9_assault",new[]{"sc_9_fresh_recruit","9_clone_arf_recruit","9_clone_arf_trooper","9_clone_arf_corporal","9_clone_arf_walker_sergeant","9_clone_arf_veteran"}},
   {"21_nova",new[]{"21_galactic_marine_recruit","21_galactic_marine_trooper","21_galactic_marine_corporal","21_galactic_marine_sergeant","21_galactic_marine_veteran"}},
   {"501_legion",new[]{"sc_501_recruit","sc_501_trooper","sc_501_corporal","sc_501_sergeant","sc_501_veteran","sc_501_elite"}},
   {"91_recon",new[]{"sc_91_recruit","sc_91_trooper","sc_91_corporal","sc_91_sergeant","sc_91_veteran","sc_91_elite"}},
   {"kamino",new[]{"sc_kamino_recruit","sc_kamino_trooper","sc_kamino_corporal","sc_kamino_sergeant","sc_kamino_veteran","sc_kamino_elite"}}
  };
  internal static readonly Dictionary<string,string> Worlds=new Dictionary<string,string>{
   {"castle_GR_AX1","212_battalion"},{"town_GR_DO1","104_battalion"},{"town_GR1","501_legion"},{"castle_GR_KY1","327_star"},{"castle_GR_CO1","21_nova"},{"castle_GR_UM1","9_assault"},{"castle_GR_RN1","91_recon"},{"castle_GR_CA1","kamino"}
  };
  static readonly MethodInfo Market=AccessTools.Method(AccessTools.TypeByName("SeparatistCrisis.Behaviors.SCMarketStockBehavior"),"MarketCulture");
  internal static CharacterObject At(string[] ids,int tier) {
   CharacterObject best=null;
   foreach(var id in ids){var c=MBObjectManager.Instance.GetObject<CharacterObject>(id);if(c==null)continue;if(best==null)best=c;if(c.Tier<=tier && (best.Tier>tier||c.Tier>=best.Tier))best=c;}
   return best;
  }
  static readonly MethodInfo Managed=AccessTools.Method(AccessTools.TypeByName("SeparatistCrisis.Behaviors.SCRecruitmentPools"),"IsManaged");
  static bool Republic(Settlement settlement){return settlement!=null && Market!=null && (string)Market.Invoke(null,new object[]{settlement})=="republic";}
  public static void Volunteer(Hero sellerHero,ref CharacterObject __result){
   var line=EliteRules.SettlementRegular(sellerHero?.CurrentSettlement);
   var c=line==null?null:At(line,1);if(c!=null)__result=c;
  }
  public static bool Refresh(Settlement settlement){
   if(settlement==null||(!settlement.IsVillage&&!settlement.IsTown))return true;
   var line=EliteRules.SettlementRegular(settlement);if(line==null)return true;
   foreach(var notable in settlement.Notables){
    var row=notable?.VolunteerTypes;if(row==null)continue;
    for(int j=0;j<row.Length;j++){var old=row[j];if(old==null||old.IsHero)continue;
     var next=At(line,old.Tier);if(next!=null)row[j]=next;
    }
   }
   return false;
  }
  internal static string ClanKey(Hero hero){return hero?.Clan?.Culture?.StringId;}
  public static bool Skin(AgentBuildData agentBuildData) {
   if(agentBuildData==null||agentBuildData.AgentOrigin==null)return false;
   var ch=agentBuildData.AgentCharacter;
   if(ch==null||!Common.Contains(ch.StringId))return true;
   if(agentBuildData.AgentCivilianEquipment)return false;
   var commander=agentBuildData.AgentOrigin.BattleCombatant?.General as CharacterObject;
   if(commander==null)commander=agentBuildData.AgentTeam?.Leader?.Character as CharacterObject;
   if(ClanKey(commander?.HeroObject)!="501_legion")return false;
   var equipment=(agentBuildData.AgentOverridenSpawnEquipment??ch.FirstBattleEquipment)?.Clone(false);
   if(equipment==null)return false;
   var slots=new[]{EquipmentIndex.Head,EquipmentIndex.Body,EquipmentIndex.Cape,EquipmentIndex.Gloves,EquipmentIndex.Leg};
   var parts=new[]{"helmet","armor","pauldrons","gauntlets","boots"};
   for(int i=0;i<slots.Length;i++){
    var original=equipment[slots[i]]; if(original.Item==null)continue;
    var originalId=original.Item.StringId;var expected="p1_clone_"+parts[i]+"_trooper";
    if(originalId!=expected && originalId!=expected+"_sc_damaged")continue;
    var item=MBObjectManager.Instance.GetObject<ItemObject>("sc_501_skin_"+originalId);
    if(item!=null) equipment[slots[i]]=new EquipmentElement(item,original.ItemModifier,original.CosmeticItem,original.IsQuestItem);
   }
   agentBuildData.Equipment(equipment);
   return false;
  }
 }
 public sealed class LordBehavior:CampaignBehaviorBase {
  public override void RegisterEvents(){
   CampaignEvents.DailyTickPartyEvent.AddNonSerializedListener(this,Daily);
  }
  public override void SyncData(IDataStore dataStore){}
  void Daily(MobileParty party){
   if(party==null||party==MobileParty.MainParty||!party.IsLordParty||party.LeaderHero==null||party.MapEvent!=null||party.IsDisbanding||party.Party.IsStarving)return;
   string key=Logic.ClanKey(party.LeaderHero);string[] line=EliteRules.AiLine(party.LeaderHero.Clan);var common=EliteRules.Regular(key);
   if(key==null||line==null||common==null)return;
   var roster=party.MemberRoster;if(roster==null)return;
   int regular=0,elite=0;
   var entries=roster.GetTroopRoster();
   foreach(var e in entries){if(e.Character==null)continue;if(EliteRules.AiOwn(party.LeaderHero.Clan,e.Character))elite+=e.Number;else if(common.Contains(e.Character.StringId))regular+=e.Number;}
   if(elite>=Math.Max(1,(regular+elite)/5))return;
   foreach(var e in entries){
    if(e.Character==null||!common.Contains(e.Character.StringId)||e.Number<=e.WoundedNumber||e.Xp!=0)continue;
    var next=Logic.At(line,e.Character.Tier);if(next==null||next.Tier!=e.Character.Tier)continue;
    // One healthy zero-XP clone is reassigned, never a free troop or an XP loss.
    roster.AddToCounts(e.Character,-1);
    roster.AddToCounts(next,1);
    return;
   }
   // The independent refill buys one recruit when there is no same-tier regular to reassign.
   var recruit=Logic.At(line,1);
   if(recruit==null||party.IsDisbanding||party.Party.IsStarving||party.Party.NumberOfAllMembers>=party.Party.PartySizeLimit)return;
   int price=Math.Max(1,Campaign.Current.Models.PartyWageModel.GetTroopRecruitmentCost(recruit,party.LeaderHero).RoundedResultNumber);
   if(party.PartyTradeGold<price||party.GetAvailableWageBudget()<Campaign.Current.Models.PartyWageModel.GetCharacterWage(recruit))return;
   roster.AddToCounts(recruit,1);
   TaleWorlds.CampaignSystem.Actions.GiveGoldAction.ApplyBetweenCharacters(party.LeaderHero,null,price,false);
  }
 }
}










