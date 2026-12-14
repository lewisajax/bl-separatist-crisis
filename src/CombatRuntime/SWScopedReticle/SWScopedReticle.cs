using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
namespace SWScopedReticle {
 public sealed class Entry : MBSubModuleBase {
  public override void OnMissionBehaviorInitialize(Mission m) {
   base.OnMissionBehaviorInitialize(m);
   m.AddMissionBehavior(new Reticle());
   m.AddMissionBehavior(new EngineAudio());
   m.AddMissionBehavior(new DirectAudio());
  }
 }
 public static class Blasters {
  static readonly HashSet<string> ids=new HashSet<string>(StringComparer.Ordinal){"swsc_barc_dl18_pistol","swsc_dh_447_sniper_rifle","swsc_dl_18_pistol","swsc_dlt_19x_sniper_rifle","swsc_ee_3_blaster_carbine","swsc_ee_4_blaster_carbine","swsc_geonosian_sonic_blaster","swsc_il_25x_blaster","swsc_lj_50_concussion_rifle","swsc_mk_ii_paladin_blaster_rifle","swsc_mon_calamari_spear_blaster","swsc_q2_blaster_pistol","swsc_quarren_spear_blaster","swsc_relby_k23_blaster_pistol","swsc_sci_fi_blaster_rifle","swsc_shadow_repeater","swsc_slavemaster_stun_carbine","swsc_test_blaster","swsc_worn_galactic_blaster"};
  public static bool Contains(string id){return id!=null && ids.Contains(id);}
  public static void AddNewWeapons(string id,ref bool __result){if(Contains(id))__result=true;}
 }
 public sealed class Reticle : MissionLogic {
  static readonly HashSet<string> reticleIds = new HashSet<string>(StringComparer.Ordinal){"a_280_rifle","acp_repeater_gun","bowcaster","dc_15a_rifle","dc_15a_rifle_commando","dc_15s_carbine","dc_15x_sniper","dc_17m_rifle","dc_17m_sniper","e_5_rifle","ee_3_carbine","mandalorian_heavy_pistol","mandalorian_pistol","model_73_pistol","plx_launcher","rg_4d_pistol","swsc_dh_447_sniper_rifle","swsc_dl_18_pistol","swsc_dlt_19x_sniper_rifle","swsc_geonosian_sonic_blaster","swsc_gingy_a_180_pistol","swsc_gingy_a_280_rifle","swsc_gingy_acp_repeater_gun","swsc_gingy_bowcaster","swsc_gingy_ca_87_blaster","swsc_gingy_cdef_pistol","swsc_gingy_dc_15a_rifle","swsc_gingy_dc_15a_rifle_commando","swsc_gingy_dc_15s_carbine","swsc_gingy_dc_15sa_pistol","swsc_gingy_dc_15x_sniper","swsc_gingy_dc_17_pistol","swsc_gingy_dc_17m_rifle","swsc_gingy_dc_17m_sniper","swsc_gingy_de_10_pistol","swsc_gingy_dg_29_pistol","swsc_gingy_dp_23_shotgun","swsc_gingy_e_5_rifle","swsc_gingy_e_5c_rifle","swsc_gingy_ee3_carbine","swsc_gingy_mandalorian_heavy_pistol","swsc_gingy_mandalorian_pistol","swsc_gingy_model_73_pistol","swsc_gingy_plx_launcher","swsc_gingy_rg_4d_pistol","swsc_gingy_westar_34_pistol","swsc_gingy_westar_35_pistol","swsc_gingy_z_6_cannon","swsc_il_25x_blaster","swsc_lj_50_concussion_rifle","swsc_mk_ii_paladin_blaster_rifle","swsc_q2_blaster_pistol","swsc_quarren_spear_blaster","swsc_relby_k23_blaster_pistol","swsc_sci_fi_blaster_rifle","swsc_shadow_repeater","swsc_test_blaster","swsc_worn_galactic_blaster"};
  static bool installed;
  static MethodInfo arrows;
  public override void AfterStart() {
   if(installed)return;
   try {
    var h=new Harmony("swsc.scoped.quarren.reticle");
    var t=AccessTools.TypeByName("TaleWorlds.MountAndBlade.GauntletUI.Mission.MissionGauntletCrosshair");
    var method=t==null?null:AccessTools.Method(t,"GetShouldCrosshairBeVisible");
    arrows=t==null?null:AccessTools.Method(t,"GetShouldArrowsBeVisible");
    if(method==null||arrows==null||method.ReturnType!=typeof(bool)||arrows.ReturnType!=typeof(bool)||method.GetParameters().Length!=0||arrows.GetParameters().Length!=0){Debug.Print("[SWScopedReticle] crosshair API missing");return;}
    h.Patch(method,postfix:new HarmonyMethod(typeof(Reticle).GetMethod("Postfix")));
    var sound=AccessTools.TypeByName("SeparatistCrisis.BlasterTest.BlasterSoundLogic");
    var isBlaster=sound==null?null:AccessTools.Method(sound,"IsBlaster",new Type[]{typeof(string)});
    if(isBlaster!=null && isBlaster.IsStatic && isBlaster.ReturnType==typeof(bool)){
     h.Patch(isBlaster,postfix:new HarmonyMethod(typeof(Blasters).GetMethod("AddNewWeapons")));
     var shot=AccessTools.Method(sound,"OnAgentShootMissile",new Type[]{typeof(Agent),typeof(EquipmentIndex),typeof(Vec3),typeof(Vec3),typeof(Mat3),typeof(bool),typeof(int)});
     if(shot!=null)h.Patch(shot,prefix:new HarmonyMethod(typeof(DonorAudio).GetMethod("ShotPrefix")));
     Debug.Print("[SWScopedReticle] original sound handler expanded to all registered test blasters");
    }else Debug.Print("[SWScopedReticle] blaster sound handler missing");
    var dk=AccessTools.TypeByName("SWDroideka.DroidekaBehavior");
    var fire=dk==null?null:AccessTools.Method(dk,"Sound",new Type[]{typeof(int),typeof(Vec3)});
    if(fire!=null)h.Patch(fire,prefix:new HarmonyMethod(typeof(DirectAudio).GetMethod("DroidekaPrefix")));
    installed=true;
   }catch(Exception e){Debug.Print("[SWScopedReticle] "+e.Message);}
  }
  public static void Postfix(object __instance,ref bool __result) {
   try {
    var m=Mission.Current;var a=m==null?null:m.MainAgent;
    if(a==null||!a.IsActive())return;
    var w=a.WieldedWeapon;
    if(w.IsEmpty||w.Item==null)return;
    // Keep the reticle for registered blasters even when the magazine is empty.
    bool droideka=w.Item.StringId=="dka_guns";
    if(!droideka&&(a.Controller!=AgentControllerType.Player||(!reticleIds.Contains(w.Item.StringId)&&!Blasters.Contains(w.Item.StringId))))return;
    if(w.CurrentUsageItem==null||w.CurrentUsageItem.WeaponClass!=WeaponClass.Crossbow)return;
    if(!BannerlordConfig.DisplayTargetingReticule){__result=false;return;}
    // Native arrow visibility also depends on ammunition, so it must not gate this override.
    __result=true;
   }catch(Exception){}
  }
 }
 public static class DonorAudio {
  static readonly Dictionary<string,string> families=new Dictionary<string,string>(StringComparer.Ordinal) {
   {"swsc_test_blaster","dc15"},{"swsc_ee_4_blaster_carbine","ee3"},{"swsc_slavemaster_stun_carbine","e5"},
   {"swsc_mk_ii_paladin_blaster_rifle","dc15"},{"swsc_il_25x_blaster","dc15"},{"swsc_dlt_19x_sniper_rifle","dc15le"},
   {"swsc_dh_447_sniper_rifle","dc15le"},{"swsc_shadow_repeater","t21"},{"swsc_ee_3_blaster_carbine","ee3"},
   {"swsc_sci_fi_blaster_rifle","dc15"},{"swsc_geonosian_sonic_blaster","e5"},{"swsc_lj_50_concussion_rifle","t21"},
   {"swsc_mon_calamari_spear_blaster","dc15"},{"swsc_quarren_spear_blaster","dc15"},{"swsc_relby_k23_blaster_pistol","relby"},
   {"swsc_dl_18_pistol","bf2_dl44"},{"swsc_worn_galactic_blaster","bf2_dl44"},{"swsc_q2_blaster_pistol","dc17"},
   {"swsc_barc_dl18_pistol","bf2_dl44"}
  };
  static readonly Dictionary<string,int> events=new Dictionary<string,int>(StringComparer.Ordinal);
  static int messages;
  public static string Family(string id) {string f;return id!=null&&families.TryGetValue(id,out f)?f:null;}
  public static bool ShotPrefix(Agent __0,EquipmentIndex __1,Vec3 __2) {
   try {
    Mission m=Mission.Current;
    if(m==null||__0==null||(int)__1<0)return true;
    MissionWeapon w=__0.Equipment[__1];if(w.IsEmpty||w.Item==null)return true;
    string f=Family(w.Item.StringId);if(f==null)return true;
    if(DirectAudio.Route(m,f,__2,__0==m.MainAgent))return false;
    // Retain the original recorded event only if the direct output is unavailable.
    int id;if(!events.TryGetValue(f,out id)){id=SoundEvent.GetEventIdFromString("swsc/hemp/"+f);events[f]=id;}
    if(id<0)return true;
    m.MakeSound(id,__2,false,true,-1,-1);
    return false;
   }catch(Exception e){if(messages++<20)Debug.Print("[SW donor audio] "+e.Message);return true;}
  }
 }
 public sealed class EngineAudio : MissionBehavior {
  public override MissionBehaviorType BehaviorType {get{return MissionBehaviorType.Other;}}
  sealed class Bike {
   public SoundEvent Loop;
   public int Band=-1;
   public float Retry, Changed;
  }
  readonly Dictionary<Agent,Bike> bikes=new Dictionary<Agent,Bike>();
  readonly List<Agent> near=new List<Agent>(),remove=new List<Agent>();
  readonly int[] ids=new int[4];
  static readonly float[] borders={.5f,4f,8f};
  float t,acc;bool init,failed;int logs;
  static bool IsBike(Agent a){return a!=null&&a.IsActive()&&a.IsMount&&a.Monster!=null&&a.Monster.StringId=="swsc_barc_speeder_monster"&&a.RiderAgent!=null&&a.RiderAgent.IsActive();}
  public static int BandFor(float speed,int old){
   if(old<0||old>3){int i=0;while(i<3&&speed>borders[i])i++;return i;}
   int b=old;
   while(b<3&&speed>borders[b]+.5f)b++;
   while(b>0&&speed<borders[b-1]-.5f)b--;
   return b;
  }
  void Start(){init=true;for(int i=0;i<4;i++)ids[i]=SoundEvent.GetEventIdFromString("swsc/barc/recorded_hum_"+i);Debug.Print("[BARC recorded audio] bands="+string.Join(",",Array.ConvertAll(ids,x=>x.ToString())));}
  void Stop(Bike b){if(b.Loop!=null){try{if(b.Loop.IsValid)b.Loop.Release();}catch{}b.Loop=null;}}
  public override void OnMissionTick(float dt){
   if(failed||dt<=0||Mission==null)return;
   t+=dt;acc+=dt;if(acc<.20f)return;acc=0;
   try{
    if(!init)Start();
    Agent player=Mission.MainAgent;
    if(player==null||!player.IsActive()){Clear();return;}
    near.Clear();
    foreach(Agent a in Mission.Agents)if(IsBike(a)&&(a.RiderAgent==player||(a.Position-player.Position).LengthSquared<3600f))near.Add(a);
    near.Sort((a,b)=>a.RiderAgent==player?(b.RiderAgent==player?0:-1):(b.RiderAgent==player?1:(a.Position-player.Position).LengthSquared.CompareTo((b.Position-player.Position).LengthSquared)));
    if(near.Count>8)near.RemoveRange(8,near.Count-8);
    remove.Clear();foreach(var kv in bikes)if(!near.Contains(kv.Key)){Stop(kv.Value);remove.Add(kv.Key);}foreach(var a in remove)bikes.Remove(a);
    foreach(Agent a in near){
     Bike b;if(!bikes.TryGetValue(a,out b)){b=new Bike();bikes.Add(a,b);}
     float speed=a.GetCurrentVelocity().Length;
     Vec3 pos=a.Position;pos.z+=1f;
     int band=BandFor(speed,b.Band);
     if(b.Band>=0&&band!=b.Band&&t-b.Changed<.35f)band=b.Band;
     bool change=b.Band!=band;
     if(change){Stop(b);b.Band=band;b.Changed=t;b.Retry=t;}
     if(b.Loop!=null&&(!b.Loop.IsValid||!b.Loop.IsPlaying()))Stop(b);
     if(b.Loop==null&&t>=b.Retry&&ids[band]>=0){
      b.Retry=t+.6f;
      SoundEvent e=SoundEvent.CreateEvent(ids[band],Mission.Scene);
      if(e!=null&&e.IsValid){
       e.SetPosition(pos);bool played=e.Play();
       if(played)b.Loop=e;else e.Release();
       if(logs++<24)Debug.Print("[BARC recorded audio] bike="+a.Index+" band="+band+" speed="+speed.ToString("F1")+" play="+played);
      }else if(logs++<24)Debug.Print("[BARC recorded audio] invalid event band="+band);
     }
     if(b.Loop!=null){b.Loop.SetPosition(pos);}
    }
   }catch(Exception e){failed=true;Clear();Debug.Print("[BARC recorded audio] disabled: "+e.Message);}
  }
  void Clear(){foreach(var b in bikes.Values)Stop(b);bikes.Clear();}
  protected override void OnEndMission(){Clear();base.OnEndMission();}
  public override void OnRemoveBehavior(){Clear();base.OnRemoveBehavior();}
 }
}