using System;
using System.IO;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.InputSystem;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
namespace SeparatistCrisis.BlasterTest {
 public sealed class SubModule : MBSubModuleBase {
  public override void OnMissionBehaviorInitialize(Mission mission) {
   base.OnMissionBehaviorInitialize(mission);
   mission.AddMissionBehavior(new BlasterSoundLogic());
   mission.AddMissionBehavior(new HoldProbe());
  }
 }
 public sealed class BlasterSoundLogic : MissionLogic {
  private static bool IsBlaster(string id) { return id=="swsc_test_blaster" || id=="swsc_ee_4_blaster_carbine" || id=="swsc_slavemaster_stun_carbine" || id=="swsc_mk_ii_paladin_blaster_rifle" || id=="swsc_il_25x_blaster" || id=="swsc_dlt_19x_sniper_rifle" || id=="swsc_dh_447_sniper_rifle" || id=="swsc_shadow_repeater" || id=="swsc_ee_3_blaster_carbine"; }
  private int soundId = -1;
  private static bool reticleInstalled;
  private static MethodInfo arrowsMethod;
  private static bool reticleLogged;
  private static void ReticlePostfix(object __instance, ref bool __result) {
   if(__result)return;
   try {
    var mission=Mission.Current; var a=mission==null?null:mission.MainAgent;
    if(a==null||!BannerlordConfig.DisplayTargetingReticule)return;
    var w=a.WieldedWeapon;
    if(w.IsEmpty||w.Item==null||!IsBlaster(w.Item.StringId)||w.Ammo<=0)return;
    var action=a.GetCurrentAction(1);string n=action.Index<0?"":action.GetName();
    if(n!=null&&n.IndexOf("reload",StringComparison.OrdinalIgnoreCase)>=0)return;
    if(arrowsMethod!=null&&(bool)arrowsMethod.Invoke(__instance,null)) {
     __result=true;
     if(!reticleLogged){reticleLogged=true; File.AppendAllText(System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"Blaster Combat Trace.txt"),"RETICLE restored with loaded ammo="+w.Ammo+" phase="+w.ReloadPhase+"/"+w.ReloadPhaseCount+Environment.NewLine);}
    }
   }catch(Exception e){Debug.Print("Blaster reticle: "+e.Message);}
  }
  private void InstallReticle() {
   if(reticleInstalled)return;
   var t=AccessTools.TypeByName("TaleWorlds.MountAndBlade.GauntletUI.Mission.MissionGauntletCrosshair");
   if(t==null){Log("RETICLE view not available");return;}
   var target=AccessTools.Method(t,"GetShouldCrosshairBeVisible");
   arrowsMethod=AccessTools.Method(t,"GetShouldArrowsBeVisible");
   if(target==null||arrowsMethod==null||target.ReturnType!=typeof(bool)||target.GetParameters().Length!=0)throw new InvalidOperationException("Unexpected crosshair API");
   new Harmony("swsc.blastertest.reticle").Patch(target,postfix:new HarmonyMethod(typeof(BlasterSoundLogic),"ReticlePostfix"));
   reticleInstalled=true;Log("RETICLE patch installed");
  }
  private void Log(string msg) {
   try { File.AppendAllText(System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"Blaster Combat Trace.txt"),DateTime.Now.ToString("HH:mm:ss.fff")+" "+msg+Environment.NewLine); } catch {}
  }
  public override void AfterStart() {
   try {soundId=SoundEvent.GetEventIdFromString("swsc/blaster_test/fire"); Log("MISSION soundId="+soundId+" redMesh="+(Mesh.GetFromResource("blaster_bolt_long_red")!=null));}
   catch(Exception e){Log("MISSION ERROR "+e);}
   try{InstallReticle();}catch(Exception e){Log("RETICLE install error "+e);}
  }
  public override void OnAgentShootMissile(Agent shooterAgent, EquipmentIndex weaponIndex, Vec3 position, Vec3 velocity, Mat3 orientation, bool hasRigidBody, int forcedMissileIndex) {
   if(shooterAgent==null || weaponIndex<EquipmentIndex.WeaponItemBeginSlot || weaponIndex>=EquipmentIndex.NumAllWeaponSlots)return;
   try {
    var weapon=shooterAgent.Equipment[weaponIndex];var item=weapon.Item;
    if(shooterAgent==Mission.MainAgent)Log("SHOT callback slot="+weaponIndex+" weapon="+(item==null?"none":item.StringId)+" ammo="+weapon.Ammo+"/"+weapon.MaxAmmo+" phase="+weapon.ReloadPhase+"/"+weapon.ReloadPhaseCount);
    if(item==null||!IsBlaster(item.StringId))return;
    var ammo=weapon.AmmoWeapon.Item;
    Log("BLASTER ammoItem="+(ammo==null?"none":ammo.StringId)+" flying="+(ammo==null?"none":ammo.FlyingMeshName));
    var missiles=Mission.MissilesList;
    if(missiles.Count>0){var m=missiles[missiles.Count-1];if(m.ShooterAgent==shooterAgent){var mi=m.Weapon.Item;Log("MISSILE actual="+(mi==null?"none":mi.StringId)+" flying="+(mi==null?"none":mi.FlyingMeshName)+" entity="+(m.Entity!=null));}}
    if(soundId<0)soundId=SoundEvent.GetEventIdFromString("swsc/blaster_test/fire");
    if(soundId>=0){var ev=SoundEvent.CreateEvent(soundId,Mission.Scene);bool ok=ev!=null&&ev.IsValid&&ev.PlayInPosition(position);Log("SOUND id="+soundId+" played="+ok);}
    else Log("SOUND event missing");
   }catch(Exception e){Log("SHOT ERROR "+e);}
  }
  public override void OnMissileHit(Agent attacker,Agent victim,bool isCanceled,AttackCollisionData data) {
   if(attacker==Mission.MainAgent)Log("MISSILE HIT victim="+(victim==null?"none":victim.Index.ToString())+" canceled="+isCanceled);
  }
 }
 public sealed class HoldProbe : MissionLogic {
  private float elapsed; private string last = ""; private bool preview; private bool failed;
  private void Log(string message) {
   File.AppendAllText(System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"Blaster Runtime Probe.txt"), DateTime.Now.ToString("HH:mm:ss.fff")+" "+message+Environment.NewLine);
  }
  private string Describe(Agent a,int channel) {
   var ac=a.GetCurrentAction(channel);
   if(ac.Index<0)return "none";
   return ac.GetName()+" -> "+a.ActionSet.GetAnimationName(ref ac)+" progress="+a.GetCurrentActionProgress(channel);
  }
  public override void OnMissionTick(float dt) {
   if(failed)return;
   elapsed+=dt;if(elapsed<0.2f && !Input.IsKeyPressed(InputKey.F7))return;elapsed=0;
   try {
    var a=Mission.MainAgent;
    if(a==null||a.WieldedWeapon.IsEmpty||a.WieldedWeapon.Item==null||a.WieldedWeapon.Item.StringId!="swsc_test_blaster"){preview=false;last="";return;}
    var ac=ActionIndexCache.Create("act_swsc_blaster_test_idle");
    bool exists=ac.Index>=0 && ac!=ActionIndexCache.act_none && MBActionSet.CheckActionAnimationClipExists(a.ActionSet,ref ac);
    string map=exists?a.ActionSet.GetAnimationName(ref ac):"MISSING";
    var current=a.GetCurrentAction(0);var upper=a.GetCurrentAction(1);
    string key=a.ActionSet.GetName()+" usage="+a.WieldedWeapon.CurrentUsageItem.ItemUsage+" desired="+ac.Index+"/"+map+" channels="+current.Index+","+upper.Index;
    if(key!=last){last=key;Log(key+" c0="+Describe(a,0)+" c1="+Describe(a,1));}
    if(Input.IsKeyPressed(InputKey.F7)){
     preview=!preview;Log("F7 preview "+preview+" exists="+exists);
     if(!exists)preview=false;
     if(!preview && current==ac){ var none=ActionIndexCache.act_none; bool released=a.SetActionChannel(0,ref none,true); Log("Release action result="+released+" c0="+Describe(a,0)); }
     InformationManager.DisplayMessage(new InformationMessage("Blaster preview: "+(preview?"ON":exists?"OFF":"clip missing")+" / "+map));
    }
    if(preview&&exists&&current!=ac){
     bool ok=a.SetActionChannel(0,ref ac,true);
     Log("SetActionChannel result="+ok+" c0="+Describe(a,0));
    }
   }catch(Exception e){failed=true;preview=false;Log("ERROR "+e.ToString());}
  }
 }
}
