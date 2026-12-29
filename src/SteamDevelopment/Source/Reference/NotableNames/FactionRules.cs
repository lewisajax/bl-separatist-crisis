using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.Core;
using TaleWorlds.Library;
namespace SCNotableNames {
 public static class FactionRules {
  static readonly HashSet<string> Republic=new HashSet<string>{"republic","jedi","kamino","naboo","212_battalion","104_battalion","501_legion","327_star","21_nova","9_assault","91_recon"};
  static readonly HashSet<string> CIS=new HashSet<string>{"separatist","geonosis","zygerria","nimbus"};
  public static int Group(CultureObject c) {
   var id=c?.StringId??"";
   if(Republic.Contains(id))return 1;
   if(CIS.Contains(id)||id=="sith"||id.StartsWith("sith_",StringComparison.Ordinal))return 2;
   if(id=="new_mandalorians"||id=="death_watch")return 3;
   return 0;
  }
  public static bool IsJedi(CharacterObject t) {
   return t!=null&&t.StringId.StartsWith("sc_jedi_",StringComparison.OrdinalIgnoreCase);
  }
  public static bool IsSith(CharacterObject t) {
   return t!=null&&t.StringId.StartsWith("sc_sith_",StringComparison.OrdinalIgnoreCase);
  }
  public static bool IsForce(CharacterObject t) { return IsJedi(t)||IsSith(t); }
  static bool IsDroidId(CharacterObject t) {
   if(t==null)return false;
   var id=t.StringId;
   return id.IndexOf("droid",StringComparison.OrdinalIgnoreCase)>=0||id.IndexOf("b1_",StringComparison.OrdinalIgnoreCase)>=0||id.IndexOf("b2_",StringComparison.OrdinalIgnoreCase)>=0||id.IndexOf("droideka",StringComparison.OrdinalIgnoreCase)>=0;
  }
  static bool IsCloneId(CharacterObject t) {
   if(t==null)return false;
   var id=t.StringId;
   return id.IndexOf("clone",StringComparison.OrdinalIgnoreCase)>=0||id.StartsWith("republic_",StringComparison.OrdinalIgnoreCase)||id.StartsWith("sc_212_",StringComparison.OrdinalIgnoreCase)||id.StartsWith("sc_104_",StringComparison.OrdinalIgnoreCase)||id.StartsWith("sc_327_",StringComparison.OrdinalIgnoreCase)||id.StartsWith("sc_9_",StringComparison.OrdinalIgnoreCase)||id.StartsWith("21_galactic_",StringComparison.OrdinalIgnoreCase);
  }
  public static int ForceTargetCount(CultureObject c,int totalRegular) {
   int g=Group(c);
   if(g==1)return totalRegular/20;
   if(g==2)return totalRegular/10;
   return -1;
  }
  public static void CountRegularAndForce(MobileParty p,out int totalRegular,out int forceCount) {
   totalRegular=0;forceCount=0;
   if(p?.MemberRoster==null)return;
   foreach(var e in p.MemberRoster.GetTroopRoster()) {
    if(e.Character==null||e.Character.IsHero||e.Number<=0)continue;
    totalRegular+=e.Number;
    if(IsForce(e.Character))forceCount+=e.Number;
   }
  }
  public static CultureObject PartyCulture(MobileParty p) {
   var faction=p?.MapFaction?.Culture;
   var clan=p?.ActualClan?.Culture??p?.LeaderHero?.Culture; if(faction==null)return clan; return Group(faction)!=0&&Group(faction)==Group(clan)?clan:faction;
  }
  public static bool Allowed(CultureObject c,CharacterObject t) {
   int g=Group(c);
   if(g==0)return true;
   if(t==null)return false;
   if(g==1&&(IsSith(t)||IsDroidId(t)))return false;
   if(g==2&&(IsJedi(t)||IsCloneId(t)))return false;
   return Group(t.Culture)==g;
  }
  static bool installed,arenaInstalled;
  static System.Reflection.MethodInfo recruitIndividual;
  public static void Install() {
   if(installed)return;
   var method=AccessTools.Method(typeof(RecruitmentCampaignBehavior),"ApplyInternal");
   var recruitNotables=AccessTools.Method(typeof(RecruitmentCampaignBehavior),"RecruitVolunteersFromNotable");
   recruitIndividual=AccessTools.Method(typeof(RecruitmentCampaignBehavior),"GetRecruitVolunteerFromIndividual");
   if(method!=null) {
    try {
     var h=new Harmony("sc.faction.recruitment");
     h.Patch(method,prefix:new HarmonyMethod(typeof(FactionRules),nameof(BeforeRecruit)));
     if(recruitNotables!=null&&recruitIndividual!=null)
      h.Patch(recruitNotables,prefix:new HarmonyMethod(typeof(FactionRules),nameof(PrioritizeForceRecruits)));
    } catch(Exception e){Debug.Print("[SC Faction] "+e.Message);return;}
    installed=true;
   }
  }
  public static bool BeforeRecruit(MobileParty side1Party,CharacterObject troop) {
   if(side1Party==null||side1Party.IsMainParty||(!side1Party.IsLordParty&&!side1Party.IsGarrison))return true;
   var culture=PartyCulture(side1Party);
   if(!Allowed(culture,troop))return false;
   if(side1Party.IsLordParty&&IsForce(troop)) {
    CountRegularAndForce(side1Party,out int total,out int force);
    int target=ForceTargetCount(culture,total+1);
    if(target>=0&&force>=target)return false;
   }
   return true;
  }
  public static void PrioritizeForceRecruits(RecruitmentCampaignBehavior __instance,MobileParty mobileParty,TaleWorlds.CampaignSystem.Settlements.Settlement settlement) {
   if(__instance==null||recruitIndividual==null||mobileParty==null||mobileParty.IsMainParty||!mobileParty.IsLordParty||mobileParty.LeaderHero==null||settlement==null||settlement.Notables==null)return;
   var culture=PartyCulture(mobileParty);
   int g=Group(culture);
   if(g!=1&&g!=2)return;
   try {
    var hero=mobileParty.LeaderHero;
    var volunteerModel=Campaign.Current.Models.VolunteerModel;
    var wageModel=Campaign.Current.Models.PartyWageModel;
    int limit=mobileParty.Party.PartySizeLimit;
    while(mobileParty.MemberRoster.TotalManCount<limit) {
     CountRegularAndForce(mobileParty,out int total,out int force);
     int target=ForceTargetCount(culture,total+1);
     if(target<=0||force>=target)break;
     Hero bestNotable=null;int bestIdx=-1;CharacterObject bestTroop=null;int bestCost=0;
     foreach(var n in settlement.Notables) {
      if(n==null||!n.IsAlive||!n.CanHaveRecruits||n.VolunteerTypes==null)continue;
      int maxIdx=Math.Min(n.VolunteerTypes.Length,volunteerModel.MaximumIndexHeroCanRecruitFromHero(hero,n,-101));
      for(int i=0;i<maxIdx;i++) {
       var t=n.VolunteerTypes[i];
       if(t==null||!IsForce(t)||!Allowed(culture,t))continue;
       int cost=wageModel.GetTroopRecruitmentCost(t,hero,false).RoundedResultNumber;
       if(hero.Gold<cost)continue;
       if(bestTroop==null||t.Tier<bestTroop.Tier) { bestNotable=n;bestIdx=i;bestTroop=t;bestCost=cost; }
      }
     }
     if(bestNotable==null||bestTroop==null)break;
     int beforeCount=mobileParty.MemberRoster.TotalManCount;
     recruitIndividual.Invoke(__instance,new object[]{mobileParty,bestTroop,bestNotable,bestIdx});
     if(mobileParty.MemberRoster.TotalManCount<=beforeCount&&bestNotable.VolunteerTypes[bestIdx]==bestTroop)break;
    }
   }catch(Exception e){Debug.Print("[SC ForceQuota] "+e.Message);}
  }
  public static void InstallArena() {
   if(arenaInstalled)return;
   var t=AccessTools.TypeByName("SandBox.Missions.MissionLogics.Arena.ArenaPracticeFightMissionController");
   if(t==null)return;
   try {
    var participants=AccessTools.Method(t,"GetParticipantCharacters");
    var clothes=AccessTools.Method(t,"AddRandomClothes");
    var weapons=AccessTools.Method(t,"AddRandomWeapons");
    if(participants==null||clothes==null||weapons==null)throw new MissingMethodException("Arena practice methods");
    var h=new Harmony("sc.arena.droids");
    h.Patch(participants,postfix:new HarmonyMethod(typeof(FactionRules),nameof(PracticeParticipants)));
    h.Patch(clothes,prefix:new HarmonyMethod(typeof(FactionRules),nameof(PracticeClothes)));
    h.Patch(weapons,prefix:new HarmonyMethod(typeof(FactionRules),nameof(PracticeWeapons)));
    arenaInstalled=true;
    Debug.Print("[SC Arena] Faction armor, practice weapons and B2 exclusion installed.");
   }catch(Exception e){Debug.Print("[SC Arena] "+e.Message);}
  }
  static bool B2(CharacterObject c) {
   return c!=null&&(c.StringId.IndexOf("b2_",StringComparison.OrdinalIgnoreCase)>=0||c.StringId.IndexOf("super_battle_droid",StringComparison.OrdinalIgnoreCase)>=0);
  }
  static bool B1(CharacterObject c) {
   return c!=null&&(c.StringId.IndexOf("b1_",StringComparison.OrdinalIgnoreCase)>=0||c.StringId.IndexOf("b1a_",StringComparison.OrdinalIgnoreCase)>=0);
  }
  static CharacterObject Find(string id){return Game.Current?.ObjectManager?.GetObject<CharacterObject>(id);}
  static CharacterObject ArenaFallback(int group) {
   if(group==1)return Find("republic_clone_trooper");
   if(group==2)return Find("separatist_b1_battle_droid");
   if(group==3)return Find("sc_guard_mandalorian");
   return null;
  }
  static bool Clone(CharacterObject c){
   if(c==null||Group(c.Culture)!=1)return false;
   return c.BattleEquipments.Any(e=>e[EquipmentIndex.Head].Item?.StringId.IndexOf("clone",StringComparison.OrdinalIgnoreCase)>=0);
  }
  public static void PracticeParticipants(TaleWorlds.CampaignSystem.Settlements.Settlement settlement,ref List<CharacterObject> __result) {
   if(__result==null)return;
   int group=Group(settlement?.MapFaction?.Culture??settlement?.Culture);
   var fallback=ArenaFallback(group);
   for(int i=0;i<__result.Count;i++){
    var c=__result[i];
    if(B2(c))__result[i]=fallback??Find("separatist_b1_battle_droid")??c;
    else if(fallback!=null&&((group==1&&!Clone(c))||(group==2&&!B1(c))||(group==3&&Group(c?.Culture)!=3)))__result[i]=fallback;
   }
  }
  public static bool PracticeClothes(CharacterObject troop,Equipment equipment) {
   if(troop==null||equipment==null)return true;
   int group=Group(Hero.MainHero?.CurrentSettlement?.MapFaction?.Culture??troop.Culture);
   CharacterObject source=troop;
   if(troop==CharacterObject.PlayerCharacter&&ArenaFallback(group)!=null)source=ArenaFallback(group);
   else if(group==1&&!Clone(troop))source=ArenaFallback(group)??troop;
   else if(group==2&&!B1(troop))source=ArenaFallback(group)??troop;
   if(group!=1&&group!=2&&group!=3&&!B1(source))return true;
   var battle=source.BattleEquipments.FirstOrDefault(e=>e[EquipmentIndex.Body].Item!=null&&e[EquipmentIndex.Head].Item!=null&&e[EquipmentIndex.Gloves].Item!=null&&e[EquipmentIndex.Leg].Item!=null);
   if(battle==null)battle=ArenaFallback(group)?.BattleEquipments.FirstOrDefault(e=>e[EquipmentIndex.Body].Item!=null&&e[EquipmentIndex.Head].Item!=null);
   if(battle==null)return true;
   foreach(var slot in new[]{EquipmentIndex.Head,EquipmentIndex.Body,EquipmentIndex.Leg,EquipmentIndex.Gloves,EquipmentIndex.Cape}) {
    equipment.AddEquipmentToSlotWithoutAgent(slot,battle[slot]);
   }
   return false;
  }
  public static bool PracticeWeapons(Equipment equipment,int spawnIndex) {
   if(equipment==null)return true;
   var manager=Game.Current?.ObjectManager;
   var baton=manager?.GetObject<ItemObject>("bothan_stun_stick")??manager?.GetObject<ItemObject>("bx_droid_vibrosword");
   if(baton==null)return true;
   equipment.AddEquipmentToSlotWithoutAgent(EquipmentIndex.Weapon0,new EquipmentElement(baton));
   return false;
  }
 }
}
