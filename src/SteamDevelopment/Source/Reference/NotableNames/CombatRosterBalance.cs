using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace SCNotableNames {
 public static class AutoResolveBalance {
  static bool installed;
  public static void Install() {
   if(installed)return;
   try {
    var t=AccessTools.Method(typeof(DefaultCombatSimulationModel),"SimulateHit",
      new[]{typeof(CharacterObject),typeof(CharacterObject),typeof(PartyBase),typeof(PartyBase),typeof(float),typeof(MapEvent),typeof(BattleEnvironment),typeof(float),typeof(float)});
    if(t==null)throw new MissingMethodException("SimulateHit troop overload");
    new Harmony("sc.autoresolve.bandits").Patch(t,postfix:new HarmonyMethod(typeof(AutoResolveBalance),nameof(AfterHit)));
    installed=true;
    Debug.Print("[SC AutoResolve] Bandit simulated damage x0.70.");
   } catch(Exception e) {Debug.Print("[SC AutoResolve] "+e.Message);}
  }
  public static void AfterHit(PartyBase strikerParty, PartyBase struckParty,ref ExplainedNumber __result) {
   if(strikerParty?.MobileParty?.IsBandit==true && struckParty?.MobileParty?.IsBandit!=true)
    __result.AddFactor(-0.30f,new TextObject("Bandit coordination"));
  }
 }
 public sealed class LordComposition:CampaignBehaviorBase {
  readonly Dictionary<CharacterObject,bool> ranged=new Dictionary<CharacterObject,bool>();
  readonly Dictionary<CultureObject,List<CharacterObject>> pool=new Dictionary<CultureObject,List<CharacterObject>>();
  bool busy; int reports;
  public override void SyncData(IDataStore store){}
  public override void RegisterEvents() {
   CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this,OnSession);
   CampaignEvents.HourlyTickPartyEvent.AddNonSerializedListener(this,Check);
   CampaignEvents.OnTroopRecruitedEvent.AddNonSerializedListener(this,OnRecruit);
  }
  void OnSession(CampaignGameStarter starter) {
   ranged.Clear();pool.Clear();
   foreach(var p in MobileParty.All.ToArray())Check(p);
  }
  void OnRecruit(Hero recruiterHero,Settlement settlement,Hero source,CharacterObject troop,int amount) { Check(recruiterHero?.PartyBelongedTo); }
  bool IsRanged(CharacterObject c) {
   if(c==null)return false;
   if(ranged.TryGetValue(c,out bool result))return result;
   // A ranged soldier must actually carry a ranged primary weapon in every combat outfit.
   bool any=false; bool all=true;
   foreach(var e in c.BattleEquipments) {
    any=true; bool found=false;
    for(int i=0;i<4;i++) {
     var w=e[i].Item?.PrimaryWeapon;
     if(w==null)continue;
     switch(w.WeaponClass) {
      case WeaponClass.Bow:case WeaponClass.Crossbow:case WeaponClass.Pistol:case WeaponClass.Musket:case WeaponClass.Sling:found=true;break;
     }
    }
    if(!found){all=false;break;}
   }
   result=any&&all;
   ranged[c]=result;return result;
  }
  List<CharacterObject> Candidates(CultureObject c) {
   if(c==null)return new List<CharacterObject>();
   if(pool.TryGetValue(c,out var list))return list;
   list=new List<CharacterObject>();
   var visited=new HashSet<CharacterObject>();
   Action<CharacterObject> walk=null;
   walk=t=>{
    if(t==null || !visited.Add(t)||t.IsHero)return;
    if(IsRanged(t))list.Add(t);
    if(t.UpgradeTargets!=null)foreach(var u in t.UpgradeTargets)walk(u);
   };
   walk(c.BasicTroop);walk(c.EliteBasicTroop);
   foreach(var t in Game.Current.ObjectManager.GetObjectTypeList<CharacterObject>())
    if(t.Culture==c&&t.IsSoldier&&!t.IsHero&&IsRanged(t)&&!list.Contains(t)&&!t.StringId.Contains("militia")&&!t.StringId.Contains("villager")&&!t.StringId.Contains("tournament"))list.Add(t);
   pool[c]=list;return list;
  }
  void Check(MobileParty p) {
   if(busy||p==null||!p.IsActive||!p.IsLordParty||p.IsMainParty||p.MapEvent!=null||p.LeaderHero==null||p.LeaderHero==Hero.MainHero||p.MemberRoster==null)return;
   busy=true;
   try {
    var roster=p.MemberRoster;
    var regular=roster.GetTroopRoster().Where(x=>x.Character!=null&&!x.Character.IsHero&&x.Number>0).ToArray();
    int total=regular.Sum(x=>x.Number);
    int melee=regular.Where(x=>!IsRanged(x.Character)).Sum(x=>x.Number);
    int excess=melee-total/5;

    var culture=FactionRules.PartyCulture(p);
    int forceTarget=FactionRules.ForceTargetCount(culture,total);
    int forceCount=regular.Where(x=>FactionRules.IsForce(x.Character)).Sum(x=>x.Number);
    int forceExcess=forceTarget>=0?Math.Max(0,forceCount-forceTarget):0;

    var candidates=Candidates(culture);
    if(candidates.Count==0)return;
    candidates=candidates.Where(t=>FactionRules.Allowed(culture,t)&&!FactionRules.IsForce(t)).ToList(); if(candidates.Count==0)return; int changed=0;
    // Order: foreign troops first, then regular melee (lowest tier), then Force users (lowest tier) so within-quota Force users are preserved.
    foreach(var e in regular.Where(x=>!FactionRules.Allowed(culture,x.Character)||!IsRanged(x.Character)||FactionRules.IsForce(x.Character))
      .OrderBy(x=>!FactionRules.Allowed(culture,x.Character)?0:(FactionRules.IsForce(x.Character)?2:1))
      .ThenBy(x=>x.Character.Tier)) {
     bool foreign=!FactionRules.Allowed(culture,e.Character);
     bool isForce=FactionRules.IsForce(e.Character);
     int need=foreign?e.Number:(isForce?Math.Max(forceExcess,excess):excess);
     if(need<=0)continue;
     var target=candidates.OrderBy(t=>Math.Abs(t.Tier-e.Character.Tier)).ThenBy(t=>t.Tier>e.Character.Tier?1:0).ThenBy(t=>t.StringId,StringComparer.Ordinal).FirstOrDefault();
     if(target==null)continue;
     int n=Math.Min(need,e.Number);
     int wounded=Math.Min(n,e.WoundedNumber);
     // Transfer wounded count and proportional accumulated XP, never alter heroes/prisoners.
     int xp=(int)((long)e.Xp*n/e.Number);
     roster.AddToCounts(e.Character,-n,woundedCount:-wounded,xpChange:-xp);
     roster.AddToCounts(target,n,woundedCount:wounded,xpChange:xp);
     if(!IsRanged(e.Character)){excess-=n;melee-=n;}
     if(isForce&&forceExcess>0)forceExcess=Math.Max(0,forceExcess-n);
     changed+=n;
    }
    if(changed>0 && reports++<100)Debug.Print("[SC LordComposition] "+p.StringId+" shifted "+changed+" of "+total+" soldiers to ranged; melee left="+melee+", force left="+(forceCount-(forceTarget>=0?Math.Max(0,forceCount-forceTarget-forceExcess):0))+".");
   }catch(Exception e){if(reports++<100)Debug.Print("[SC LordComposition] "+e.Message);}
   finally{busy=false;}
  }
 }
 public sealed class BoltVisibility:MissionLogic {
  readonly HashSet<int> seen=new HashSet<int>();
  float timer;int reports;
  public override void OnMissionTick(float dt) {
   timer+=dt;if(timer<0.05f)return;timer=0f;
   try {
    foreach(var missile in Mission.MissilesList) {
     if(missile==null||!seen.Add(missile.Index))continue;
     var item=missile.Weapon.Item;
     if(item==null||!item.StringId.StartsWith("blaster_bolt_",StringComparison.Ordinal))continue;
     var entity=missile.Entity;
     if(entity==null)continue;
     entity.SetEnforcedMaximumLodLevel(0);
     entity.EntityFlags|=EntityFlags.NoOcclusionCulling;
     if(reports++<12)Debug.Print("[SC BoltVisibility] LOD0 forced for "+item.StringId+" missile="+missile.Index);
    }
   }catch(Exception e){if(reports++<12)Debug.Print("[SC BoltVisibility] "+e.Message);}
  }
  public override void OnMissileRemoved(int missileIndex){seen.Remove(missileIndex);}
 }
}


