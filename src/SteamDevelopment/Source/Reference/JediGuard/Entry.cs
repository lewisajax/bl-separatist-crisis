using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.Library;
namespace SCJediGuard {
 public sealed class Entry:MBSubModuleBase {
  public override void OnMissionBehaviorInitialize(Mission m){
   base.OnMissionBehaviorInitialize(m);
   if(!GameNetwork.IsMultiplayer)m.AddMissionBehavior(new Guard());
  }
 }
 public sealed class Guard:MissionLogic {
  sealed class Watch {public Agent a; public float start,end,next; public bool raised;}
  readonly List<Watch> jedi=new List<Watch>();
  int logs; bool failed;
  public override void OnAgentBuild(Agent a,Banner b){
   if(a==null||!a.IsHuman||a.Character==null)return;
   string id=a.Character.StringId;
   if(id!="sc_jedi_padawan"&&id!="sc_jedi_knight"&&id!="sc_jedi_guardian"&&id!="sc_jedi_consular"&&id!="sc_jedi_sentinel"&&id!="sc_jedi_master")return;
   foreach(var w in jedi)if(w.a==a)return;
   jedi.Add(new Watch{a=a});
  }
  void Drop(Agent a){for(int i=jedi.Count-1;i>=0;i--)if(jedi[i].a==a)jedi.RemoveAt(i);}
  public override void OnAgentRemoved(Agent a,Agent killer,AgentState state,KillingBlow blow){Drop(a);}
  public override void OnAgentDeleted(Agent a){Drop(a);}
  public override void OnClearScene(){jedi.Clear();base.OnClearScene();}
  static bool Saber(Agent a){
   if(!a.IsActive()||!a.IsAIControlled||a.IsUsingGameObject)return false;
   var item=a.WieldedWeapon.Item;
   return item!=null && item.StringId.StartsWith("sc_force_saber_",StringComparison.Ordinal);
  }
  public static float Incoming(Vec3 delta,Vec3 speed,Vec3 look,Vec3 moving){
   float d=delta.LengthSquared;
   if(d<1f||d>90000f||speed.LengthSquared<100f)return -1;
   float front=-Vec3.DotProduct(delta,look);
   if(front<=0||front*front<0.41318f*d)return -1;
   var v=speed-moving;
   float t=Vec3.DotProduct(delta,v)/Math.Max(1f,v.LengthSquared);
   if(t<=0||t>1.6f)return -1;
   var miss=delta-v*t;
   miss.z+=4.9f*t*t;
   return miss.x*miss.x+miss.y*miss.y<=1.44f && (Math.Abs(miss.z)<1.8f||Math.Abs(miss.z-4.9f*t*t)<1.8f)?t:-1;
  }
  public override void OnAgentShootMissile(Agent shooter,EquipmentIndex slot,Vec3 pos,Vec3 vel,Mat3 orientation,bool rigid,int index){
   if(failed||jedi.Count==0||shooter==null||(int)slot<0||(int)slot>=4)return;
   try{
    var weapon=shooter.Equipment[slot];
    if(weapon.Item==null)return;
    var ammo=weapon.AmmoWeapon.Item;
    if(ammo==null||!(ammo.StringId.StartsWith("blaster_bolt_",StringComparison.Ordinal)||ammo.StringId=="swsc_test_red_bolts"||ammo.StringId=="swsc_test_blue_bolts"))return;
    float now=Mission.CurrentTime;
    foreach(var w in jedi){
     var a=w.a;
     if(w.next>now||!a.IsActive()||!a.IsEnemyOf(shooter)||!Saber(a))continue;
     var delta=a.Position-pos;delta.z+=1.2f;
     float eta=Incoming(delta,vel,a.LookDirection,a.Velocity);
     if(eta<0)continue;
     float start=now+Math.Max(0,eta-0.24f);
     if(w.end>now && w.start<=start)continue;
     w.start=start;w.end=now+eta+0.13f;w.raised=false;
     if(start<=now)Raise(w,now);
    }
   }catch(Exception e){Fail(e);}
  }
  void Fail(Exception e){failed=true;Debug.Print("[SC Jedi Guard] "+e.Message);}
  void Raise(Watch w,float now){
   var a=w.a;
   var flags=a.MovementFlags;
   if((flags&Agent.MovementControlFlag.AttackMask)!=0)return;
   if(!w.raised){
    var weapon=a.WieldedWeapon;
    bool two=weapon.CurrentUsageItem.WeaponClass==WeaponClass.TwoHandedSword;
    var action=ActionIndexCache.Create(two?"act_defend_up_2h_active":"act_defend_up_1h_active");
    bool ok=a.SetActionChannel(1,ref action,false);
    w.raised=true;w.next=w.end+0.12f;
    if(logs++<6)Debug.Print("[SC Jedi Guard] "+a.Character.StringId+" raise="+ok);
   }
   if((flags&Agent.MovementControlFlag.DefendMask)==0)a.MovementFlags=flags|Agent.MovementControlFlag.DefendUp;
  }
  public override void OnMissionTick(float dt){
   if(failed||jedi.Count==0||dt<=0)return;
   try{float now=Mission.CurrentTime;
    foreach(var w in jedi)if(w.end>now&&w.start<=now&&Saber(w.a))Raise(w,now);
   }catch(Exception e){Fail(e);}
  }
 }
}
