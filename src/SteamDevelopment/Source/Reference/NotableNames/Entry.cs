using System;
using System.Reflection;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.Library;
namespace SCNotableNames {
 public sealed class Entry:MBSubModuleBase {
  protected override void OnSubModuleLoad(){base.OnSubModuleLoad();try{MercenaryPatch.Install();}catch(Exception e){Debug.Print("[SC Mercenary] "+e.Message);}try{MuzzlePatch.Install();}catch(Exception e){Debug.Print("[SC Muzzle] Patch unavailable; native fire unchanged: "+e.Message);}}

  public override void OnMissionBehaviorInitialize(Mission mission) {
   base.OnMissionBehaviorInitialize(mission);
   if(!GameNetwork.IsMultiplayer) { GameplayRepairs.InstallAim(); FactionRules.InstallArena(); mission.AddMissionBehavior(new ShotTrace()); mission.AddMissionBehavior(new BoltVisibility()); }
  }
  protected override void OnGameStart(Game game, IGameStarter starter) {
   base.OnGameStart(game,starter);
   if(starter is CampaignGameStarter c) { GameplayRepairs.Install(); FactionRules.Install(); AutoResolveBalance.Install(); c.AddBehavior(new Names()); c.AddBehavior(new LordComposition()); c.AddBehavior(new VillageRecruitmentStart()); }
  }
 }
 public sealed class Names:CampaignBehaviorBase {
  static readonly string[][] Male={ new[]{"Taren","Venn","Kelro","Arven","Daric","Joren","Calven","Merek","Renlo","Orven","Selric","Valen"},new[]{"Vaskor","Drevan","Zerek","Kordal","Malvek","Serik","Vorran","Drelan","Tolven","Narvik","Erkon","Galvek"},new[]{"Kavren","Rovik","Taren","Varek","Kord","Torven","Branik","Vorren","Dravik","Kelvan","Rasken","Ordan"},new[]{"Gorvakk","Drozzek","Vorluu","Skavro","Grondo","Murvak","Tazlok","Velgoo","Razko","Thurvek","Krasso","Jorvuk"},new[]{"Dalen","Jerik","Varo","Neven","Orik","Kelro","Rovan","Telan","Ardo","Mavon","Saren","Lekto"},new[]{"Varkesh","Drazun","Malvek","Tharok","Zarven","Kharos","Vorath","Rhelkor","Dravon","Velkath","Kaerun","Narvok"} };
  static readonly string[][] Female={new[]{"Sera","Nevia","Alari","Kessa","Mirena","Elani","Venna","Tavia","Orisa","Liora","Dessa","Rynna"},new[]{"Zerra","Vesha","Velari","Korva","Drinna","Nalvek","Sivra","Merixa","Tavra","Lessa","Verin","Orvessa"},new[]{"Kavri","Revna","Talra","Varka","Kyren","Orla","Brana","Vessa","Dreya","Savri","Korra","Mirka"},new[]{"Zalva","Trivva","Morla","Nezzi","Vorga","Razha","Kavva","Tolza","Shurri","Brezza","Drovva","Velsha"},new[]{"Riala","Telia","Arvenna","Jessa","Nevara","Mavri","Selka","Orina","Lyren","Tessa","Vaila","Kiri"},new[]{"Veshara","Zarika","Malira","Kharra","Velasha","Thalira","Dravessa","Nerath","Veyra","Rhalis","Savora","Kalyth"}};
  static readonly string[][] Last={new[]{"Orvane","Tessik","Vellaro","Keldan","Merrow","Rellis","Tavrek","Cendral","Looren","Varrel","Drenlo","Calveth","Serrin","Nerall","Orren","Dovek"},new[]{"Vaskel","Rethor","Kavrax","Drenn","Storak","Orvex","Tervan","Zolren","Vorgal","Malrex","Narkesh","Drelok","Thoren","Gavrox","Velrik","Senvar"},new[]{"Korran","Vadrik","Torvek","Branik","Ravik","Drennar","Vaskir","Tavran","Orvok","Kelvar","Zevran","Kaldren","Vornik","Raskor","Dovran","Merik"},new[]{"Vrozza","Gorvak","Razzik","Truvok","Lokkar","Veshk","Morvakk","Zelgro","Drovik","Thazzar","Skorru","Tazvek","Brezok","Vurrek","Krellu","Drazza"},new[]{"Veren","Rellor","Tavik","Dovren","Keslar","Ralven","Orel","Kavell","Merik","Loran","Saren","Nevar","Arrek","Vossel","Drelan","Tessan"},new[]{"Varkath","Drazek","Kharven","Vorath","Zarok","Malrath","Velkar","Nerath","Kaerun","Rhelvor","Tharven","Draven","Zorvek","Kharvok","Veshar","Tarvek"}};
  public override void RegisterEvents(){ CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this,Apply); }
  public override void SyncData(IDataStore dataStore){}
  static int Group(string id){id=(id??"").ToLowerInvariant(); if(id.Contains("sith"))return 5;if(id.Contains("mandalorian")||id=="death_watch")return 2;if(id.Contains("hutt")||id.Contains("bandit")||id.Contains("raider")||id=="looters")return 3;if(id.Contains("separatist")||id=="geonosis"||id=="zygerria"||id=="nimbus")return 1;if(id=="republic"||id=="jedi"||id=="kamino"||id=="naboo"||id=="empire"||id.Contains("battalion")||id.Contains("legion")||id.Contains("corps"))return 0;return 4;}
  static uint Hash(string id){unchecked{uint h=2166136261;foreach(char c in id??""){h^=c;h*=16777619;}return h;}}
  void Apply(CampaignGameStarter starter){int count=0; foreach(var s in Settlement.All){ if(s==null)continue; GameplayRepairs.Normalize(s); foreach(var h in s.Notables){if(h==null||!h.IsNotable||!h.IsAlive)continue; try{ int group=Group(s.Culture?.StringId??h.Culture?.StringId);uint k=Hash(h.StringId);var pool=h.IsFemale?Female[group]:Male[group];string first=pool[k%(uint)pool.Length];string last=Last[group][(k/31u)%(uint)Last[group].Length];string full=first+" "+last;if(h.Name.ToString()!=full){h.SetName(new TextObject(full),new TextObject(first));count++;}}catch(Exception e){Debug.Print("[SC Notables] "+e.Message);}}} Debug.Print("[SC Notables] Renamed "+count+" settlement notables.");}
 }
 public static class MercenaryPatch {
  public static void Install(){
   var t=typeof(TaleWorlds.CampaignSystem.CampaignBehaviors.LordConversationsCampaignBehavior).GetNestedType("<>c",BindingFlags.NonPublic);
   var target=t?.GetMethod("<AddHeroGeneralConversations>b__54_4",BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public);
   if(target==null||target.ReturnType!=typeof(bool)||target.GetParameters().Length!=0){Debug.Print("[SC Mercenary] Native power refusal delegate missing; unchanged.");return;}
   new Harmony("sc.mercenary.wartime").Patch(target,prefix:new HarmonyMethod(typeof(MercenaryPatch),nameof(BeforeRefusal)));
   Debug.Print("[SC Mercenary] Wartime power-ratio refusal patch installed.");
  }
  public static bool BeforeRefusal(ref bool __result){
   try{
    var kingdom=Hero.OneToOneConversationHero?.MapFaction as Kingdom;
    if(kingdom!=null&&Helpers.FactionHelper.GetTotalEnemyKingdomPower(kingdom)>=1f&&Helpers.FactionHelper.CanPlayerOfferMercenaryService(kingdom,out var playerWars,out var factionWars)){
     __result=false;return false;
    }
   }catch(Exception e){Debug.Print("[SC Mercenary] "+e.Message);}
   return true;
  }
 }
 public static class MuzzlePatch {
  static readonly HashSet<string> Blasters=new HashSet<string>(new[]{"a_280_rifle","acp_repeater_gun","bowcaster","dc_15a_rifle","dc_15a_rifle_commando","dc_15s_carbine","dc_15x_sniper","dc_17m_rifle","dc_17m_sniper","e_5_rifle","ee_3_carbine","mandalorian_heavy_pistol","mandalorian_pistol","model_73_pistol","plx_launcher","rg_4d_pistol","swsc_dh_447_sniper_rifle","swsc_dl_18_pistol","swsc_dlt_19x_sniper_rifle","swsc_geonosian_sonic_blaster","swsc_gingy_a_180_pistol","swsc_gingy_a_280_rifle","swsc_gingy_acp_repeater_gun","swsc_gingy_bowcaster","swsc_gingy_ca_87_blaster","swsc_gingy_cdef_pistol","swsc_gingy_dc_15a_rifle","swsc_gingy_dc_15a_rifle_commando","swsc_gingy_dc_15s_carbine","swsc_gingy_dc_15sa_pistol","swsc_gingy_dc_15x_sniper","swsc_gingy_dc_17_pistol","swsc_gingy_dc_17m_rifle","swsc_gingy_dc_17m_sniper","swsc_gingy_de_10_pistol","swsc_gingy_dg_29_pistol","swsc_gingy_dp_23_shotgun","swsc_gingy_e_5_rifle","swsc_gingy_e_5c_rifle","swsc_gingy_ee3_carbine","swsc_gingy_mandalorian_heavy_pistol","swsc_gingy_mandalorian_pistol","swsc_gingy_model_73_pistol","swsc_gingy_plx_launcher","swsc_gingy_rg_4d_pistol","swsc_gingy_westar_34_pistol","swsc_gingy_westar_35_pistol","swsc_gingy_z_6_cannon","swsc_il_25x_blaster","swsc_lj_50_concussion_rifle","swsc_mk_ii_paladin_blaster_rifle","swsc_q2_blaster_pistol","swsc_quarren_spear_blaster","swsc_relby_k23_blaster_pistol","swsc_sci_fi_blaster_rifle","swsc_shadow_repeater","swsc_test_blaster","swsc_worn_galactic_blaster"});
  public static void Install(){
   var target=typeof(Mission).GetMethod("OnAgentShootMissile", BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public, null, new[]{typeof(Agent),typeof(EquipmentIndex),typeof(Vec3),typeof(Vec3),typeof(Mat3),typeof(bool),typeof(bool),typeof(int)},null);
   if(target==null){Debug.Print("[SC Muzzle] Native callback not found.");return;}
   new Harmony("sc.blaster.muzzle.native").Patch(target,prefix:new HarmonyMethod(typeof(MuzzlePatch),nameof(BeforeShot)));
   Debug.Print("[SC Muzzle] Native shot-origin correction installed; no ammo or reload changes.");
  }
  public static void BeforeShot(Agent shooterAgent, EquipmentIndex weaponIndex, ref Vec3 position, Vec3 velocity){
   try{
    if(GameNetwork.IsMultiplayer||shooterAgent==null||!shooterAgent.IsHuman||weaponIndex==EquipmentIndex.None)return;
    var w=shooterAgent.Equipment[weaponIndex]; var item=w.Item; var use=w.CurrentUsageItem;
    if(item==null||use==null||!Blasters.Contains(item.StringId)||use.WeaponClass!=WeaponClass.Crossbow)return;
    if(shooterAgent.GetPrimaryWieldedItemIndex()!=weaponIndex)return;
    var visuals=shooterAgent.AgentVisuals;
    var handIndex=visuals.GetRealBoneIndex(HumanBone.HandR);var itemIndex=visuals.GetRealBoneIndex(HumanBone.ItemR);
    if(handIndex<0||itemIndex<0)return;
    var root=visuals.GetGlobalFrame();
    var handBone=visuals.GetBoneEntitialFrame(handIndex,false);
    var itemBone=visuals.GetBoneEntitialFrame(itemIndex,false);
    var hand=root.TransformToParent(handBone.origin);
    var grip=root.TransformToParent(itemBone.origin);
    var candidate=root.TransformToParent(itemBone.TransformToParent(use.AmmoOffset));
    var direction=velocity;if(direction.Normalize()<0.01f)return;
    var handDelta=(position-hand).Length;
    if(float.IsNaN(handDelta)||handDelta>2.5f||(hand-shooterAgent.Position).Length>3.5f)return;
    var offset=candidate-hand;float forward=Vec3.DotProduct(offset,direction);
    float sideways=(offset-direction*forward).Length;
    bool boneValid=(grip-hand).Length<0.45f&&forward>0.05f&&forward<1.7f&&sideways<0.4f;
    float length=Math.Max(0.18f,Math.Min(1.15f,use.AmmoOffset.Length));
    var muzzle=boneValid?candidate:hand+direction*length;
    float delta=(position-muzzle).Length;
    if(float.IsNaN(delta)||float.IsInfinity(delta)||delta>3f)return;
    if(shooterAgent.IsMainAgent&&_logged.Add(item.StringId))Debug.Print("[SC Muzzle v2] "+item.StringId+" native="+position+" handR="+hand+" itemR="+grip+" boneCandidate="+candidate+" selected="+muzzle+" mode="+(boneValid?"item bone":"hand+direction")+" delta="+delta);
    position=muzzle;
   }catch(Exception e){if(!_error){_error=true;Debug.Print("[SC Muzzle] "+e.Message);}}
  }
  static readonly HashSet<string> _logged=new HashSet<string>();
  static bool _error;
 }
 public sealed class ShotTrace:MissionLogic {
  readonly System.Collections.Generic.HashSet<string> seen=new System.Collections.Generic.HashSet<string>();
  public override void OnAgentShootMissile(Agent shooter,EquipmentIndex index,Vec3 position,Vec3 velocity,Mat3 orientation,bool rigid,int missileIndex) {
   try {
    if(shooter==null||!shooter.IsMainAgent||index==EquipmentIndex.None||seen.Count>=30)return;
    var weapon=shooter.Equipment[index]; var item=weapon.Item; var use=weapon.CurrentUsageItem;
    if(item==null||use==null||!use.IsRangedWeapon||!seen.Add(item.StringId))return;
    var entity=shooter.GetWeaponEntityFromEquipmentSlot(index);
    if(!entity.IsValid){Debug.Print("[SC ShotTrace] "+item.StringId+" weapon entity missing; shot="+position);return;}
    var frame=entity.GetGlobalFrame();var offset=use.AmmoOffset;var muzzle=frame.TransformToParent(offset);
    Debug.Print("[SC ShotTrace] "+item.StringId+" callback="+position+" weapon="+frame.origin+" localAmmo="+offset+" legacyEntityCandidate="+muzzle+" delta="+(position-muzzle).Length+" velocity="+velocity);
   } catch(Exception e){Debug.Print("[SC ShotTrace] "+e.Message);}
  }
 }
}



