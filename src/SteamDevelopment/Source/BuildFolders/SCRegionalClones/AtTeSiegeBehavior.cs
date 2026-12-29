using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using Path=System.IO.Path;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace SCRegionalClones {
 // Native ram retains navigation, crew, deployment, collision, destruction and gate damage.
 // Experimental visuals and anti-infantry projectiles are independent of those systems.
 public sealed class AtTeSiegeBehavior : MissionLogic {
  private const float Scale=.130f;
  private const float RearOffset=-3.45f; // keep the enlarged forward nose approximately at the previous gate contact point.
  private const float TwoPi=6.2831853f;
  private static readonly string[] Parts={"body_front (4)","body_back (4)","body_motor (4)","front_legs_left (4)","front_legs_right (4)","middle_legs_left (5)","middle_legs_right (4)","back_legs_left (4)","back_legs_right (4)","turret_back (4)","turret_front_up (4)","turret_front_down (4)","detail / decals (4)"};
  // Pivots measured directly from the existing model's raw mesh geometry.
  private static readonly Vec3[] Hips={new Vec3(-21,-8.5f,24.3f),new Vec3(-21,8.5f,24.3f),new Vec3(7,-13.6f,29.0f),new Vec3(7,13.6f,29.0f),new Vec3(26.4f,-12.1f,21.7f),new Vec3(26.4f,12.1f,21.7f)};
  private static readonly Vec3[] Feet={new Vec3(-22.65f,-14.24f,.06f),new Vec3(-22.65f,14.24f,.06f),new Vec3(7.04f,-23.51f,.04f),new Vec3(7.04f,23.51f,.04f),new Vec3(36.92f,-14.24f,.06f),new Vec3(36.92f,14.24f,.06f)};
  private static readonly int[] Tripod={0,1,1,0,0,1};
  private static readonly int[] TurretPart={10,11,9};
  private static readonly Vec3[] TurretPivot={new Vec3(-25.4f,0,26.6f),new Vec3(-26,0,19.3f),new Vec3(35.5f,0,26.7f)};
  private static readonly Vec3[,] Tips={{new Vec3(-36.47f,6.03f,26.61f),new Vec3(-36.47f,-6.03f,26.61f)},{new Vec3(-37.52f,5.74f,19.18f),new Vec3(-37.52f,-5.74f,19.18f)},{new Vec3(46.40f,3.62f,26.70f),new Vec3(46.40f,-3.62f,26.70f)}};
  private static readonly Vec3 Main=new Vec3(-47.27f,0,36.58f);
  private sealed class Turret { public Agent Target; public float Yaw,Pitch,NextScan,NextShot; public int Barrel; }
  private sealed class Visual {
   public BatteringRam Ram; public GameEntity Root,Model; public GameEntity[] Parts=new GameEntity[13]; public DestructableComponent Health;
   public BatteringRam.RamState Previous; public bool Failed,HasPosition,Moving,Dead,Flipped=true,FacingMotionChecked; public Vec3 LastPosition,AttachPosition; public float Phase,Stride,DistanceSinceStep,NextServo,NextFrontScan,NextFrontShot; public Agent FrontTarget;
   public Turret[] Turrets={new Turret(),new Turret(),new Turret()};
   public List<KeyValuePair<Mesh,VisibilityMaskFlags>> Hidden=new List<KeyValuePair<Mesh,VisibilityMaskFlags>>();
  }
  private sealed class Tracer {public GameEntity Entity;public Vec3 Start,End;public float Age,Duration;}
  private readonly Dictionary<BatteringRam,Visual> _rams=new Dictionary<BatteringRam,Visual>();
  private readonly HashSet<BatteringRam> _missing=new HashSet<BatteringRam>();
  private readonly List<Tracer> _tracers=new List<Tracer>();
  private static bool _logged;
  private float _time,_nextScan; private ItemObject _bolt; private bool _visualOnly;
  private int _nativeShots,_fallbackShots,_visibleShots,_frontVolleys; private bool _tracerMissingLogged; private int _shot=-2,_step=-2,_servo=-2,_soundReports;
  public static string DevFile {get {return Path.Combine(Path.GetDirectoryName(typeof(AtTeSiegeBehavior).Assembly.Location),"..","..","ModuleData","sc_atte_dev.txt");}}
  public static bool DevEnabled {get {try{return File.Exists(DevFile);}catch{return false;}}}
  private void Log(string msg){try{var d=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"SeparatistCrisis");Directory.CreateDirectory(d);File.AppendAllText(Path.Combine(d,"atte-dev.log"),DateTime.UtcNow.ToString("O")+" "+msg+Environment.NewLine);}catch{}}
  private MatrixFrame PartFrame(Visual v,float bob=0){
   float sign=v.Flipped?-1f:1f;
   return new MatrixFrame(new Mat3(0,-Scale*sign,0,Scale*sign,0,0,0,0,Scale),new Vec3(0,RearOffset*sign,-.003f+bob));
  }
  // The model's actual forward axis is raw -X (the four-gun nose and long cannon).
  private Vec3 ModelFront(Visual v){Vec3 f=-v.Model.GetGlobalFrame().rotation.s;f.z=0;f.Normalize();return f;}
  private void CheckFacing(Visual v,Vec3 expected,string reason){
   expected.z=0;if(expected.LengthSquared<.04f)return;expected.Normalize();
   float dot=Vec3.DotProduct(ModelFront(v),expected);
   if(dot<-.2f){
    v.Flipped=!v.Flipped;var frame=PartFrame(v);v.Model.SetFrame(ref frame,false);
    v.FrontTarget=null;v.NextFrontScan=0f;foreach(var t in v.Turrets){t.Target=null;t.Yaw=0;t.Pitch=0;t.NextScan=0f;}
   }
   Log("Facing check "+reason+": pre="+dot.ToString("F2")+" post="+Vec3.DotProduct(ModelFront(v),expected).ToString("F2")+" reversed="+v.Flipped);
  }
  private static float Clamp(float x,float a,float b){return Math.Max(a,Math.Min(b,x));}
  private static float Approach(float a,float b,float d){return a+Clamp(b-a,-d,d);}
  private static float Wrap(float a){while(a>Math.PI)a-=TwoPi;while(a< -Math.PI)a+=TwoPi;return a;}
  private static MatrixFrame PivotFrame(Vec3 pivot,Mat3 rot){return new MatrixFrame(rot,pivot-rot.TransformToParent(in pivot));}
  private Vec3 Muzzle(Visual v,int group,int barrel){var tip=Tips[group,barrel];return v.Parts[TurretPart[group]].GetGlobalFrame().TransformToParent(in tip);}
  private static void Mask(Visual v,Mesh mesh){if(mesh==null)return;v.Hidden.Add(new KeyValuePair<Mesh,VisibilityMaskFlags>(mesh,mesh.VisibilityMask));mesh.SetVisibilityMask((VisibilityMaskFlags)0);}
  private void Restore(Visual v){for(int i=v.Hidden.Count-1;i>=0;i--)try{var x=v.Hidden[i];x.Key.SetVisibilityMask(x.Value);}catch{}v.Hidden.Clear();if(v.Model!=null)try{v.Model.Remove(0);}catch{}v.Model=null;}
  private Visual Attach(BatteringRam ram){
   var root=GameEntity.CreateFromWeakEntity(ram.GameEntity);if(root==null)return null;
   var v=new Visual{Ram=ram,Root=root,Health=root.GetFirstScriptOfType<DestructableComponent>(),Previous=ram.State};
   try{
    var meshes=new List<MetaMesh>();foreach(string name in Parts){var mm=MetaMesh.GetCopy(name,false,true);if(mm==null||mm.MeshCount==0){Log("Missing mesh "+name);return null;}meshes.Add(mm);}
    var children=new List<GameEntity>{root};root.GetChildrenRecursive(ref children);
    v.Model=GameEntity.CreateEmpty(Mission.Scene,false,false,false);v.Model.Name="sc_atte_siege_visual";v.Model.SetMobility(GameEntity.Mobility.Dynamic);root.AddChild(v.Model,false);var f=PartFrame(v);v.Model.SetFrame(ref f);v.AttachPosition=root.GetGlobalFrame().origin;var targetGate=ram.TargetCastlePosition;if(targetGate!=null&&targetGate.GameEntity.IsValid)CheckFacing(v,targetGate.GameEntity.GetGlobalFrame().origin-v.AttachPosition,"gate");
    for(int i=0;i<meshes.Count;i++){var part=GameEntity.CreateEmpty(Mission.Scene,false,false,false);part.Name="sc_atte_"+Parts[i];part.SetMobility(GameEntity.Mobility.Dynamic);v.Model.AddChild(part,false);var local=MatrixFrame.Identity;part.SetFrame(ref local);part.AddMultiMesh(meshes[i]);v.Parts[i]=part;}
    foreach(var e in children){if(e==null||e==v.Model)continue;for(int k=0;k<e.MultiMeshComponentCount;k++){var mm=e.GetMetaMesh(k);if(mm==null)continue;for(int j=0;j<mm.MeshCount;j++)Mask(v,mm.GetMeshAtIndex(j));}if(e.Skeleton!=null)foreach(var mesh in e.Skeleton.GetAllMeshes())Mask(v,mesh);}
    for(int i=0;i<3;i++)v.Turrets[i].NextShot=_time+.3f+i*.13f;v.NextFrontShot=_time+.5f;
    Log("Attached 12.17m visual / six articulated hip pivots / three turret pairs; native ram physics retained.");return v;
   }catch(Exception e){Log("Attach failed: "+e.Message);Restore(v);return null;}
  }
  public override void OnMissionTick(float dt){
   base.OnMissionTick(dt);if(Mission.Mode!=MissionMode.Battle||Mission.IsMissionEnding||!Mission.IsSiegeBattle||GameNetwork.IsMultiplayer||GameNetwork.IsClientOrReplay)return;
   if(!_logged){_logged=true;Log("AT-TE development behavior active");}
   _time+=dt;
   if(_time>=_nextScan){_nextScan=_time+.75f;foreach(var r in Mission.MissionObjects.OfType<BatteringRam>().ToArray()){if(_rams.ContainsKey(r)||_missing.Contains(r)||!r.GameEntity.IsValid||!r.GameEntity.IsVisibleIncludeParents())continue;var v=Attach(r);if(v!=null)_rams.Add(r,v);else _missing.Add(r);}}
   foreach(var v in _rams.Values){if(v.Failed||v.Dead)continue;try{TickRam(v,Math.Min(dt,.15f));}catch(Exception e){v.Failed=true;Log("Ram restored after error: "+e);Restore(v);}}
   for(int i=_tracers.Count-1;i>=0;i--){var b=_tracers[i];try{b.Age+=dt;if(b.Age>=b.Duration){b.Entity.Remove(0);_tracers.RemoveAt(i);continue;}var f=b.Entity.GetGlobalFrame();f.origin=b.Start+(b.End-b.Start)*(b.Age/b.Duration);b.Entity.SetGlobalFrame(in f,false);}catch{_tracers.RemoveAt(i);}}
  }
  private void Sound(ref int id,string name,Vec3 pos,int agent=-1){try{if(id==-2){id=SoundEvent.GetEventIdFromString(name);Log("Sound "+name+" resolved to "+id);if(id<0){string fallback=name=="sc/atte/footfall"?"swtc/walker/atst_step":name=="sc/atte/servo"?"swtc/walker/atst_servo":"swsc/hemp/dc15le";id=SoundEvent.GetEventIdFromString(fallback);}}if(id>=0)Mission.MakeSound(id,pos,false,false,agent,-1);}catch{}}
  private void Walk(Visual v,float dt){
   Vec3 pos=v.Root.GetGlobalFrame().origin;float d=0;
   if(v.HasPosition){d=(pos-v.LastPosition).AsVec2.Length;if(d>Math.Max(1.5f,dt*8f))d=0;}
   v.HasPosition=true;v.LastPosition=pos;if(!v.FacingMotionChecked&&(pos-v.AttachPosition).AsVec2.Length>.40f){v.FacingMotionChecked=true;CheckFacing(v,pos-v.AttachPosition,"movement");}
   float speed=dt>0?d/dt:0;bool walking=speed>.075f;
   v.Stride=Approach(v.Stride,walking?Clamp(speed/.65f,.25f,1):0,dt*3f);
   if(walking){v.Phase=(v.Phase+d*TwoPi/2.4f)%TwoPi;v.DistanceSinceStep+=d;}
   else if(v.Stride<.001f)v.Phase=0;
   float bob=(float)Math.Sin(v.Phase*2f)*.035f*v.Stride;var modelFrame=PartFrame(v,bob);v.Model.SetFrame(ref modelFrame,false);
   for(int i=0;i<6;i++){
    float phase=v.Phase+Tripod[i]*(float)Math.PI;float swing=(float)Math.Cos(phase)*.19f*v.Stride;float lift=Math.Max(0,(float)Math.Sin(phase))*v.Stride;
    Mat3 rot=Mat3.Identity;rot.RotateAboutForward(swing);
    // Small outward fold lifts swinging tripod; opposite tripod remains on the ground.
    rot.RotateAboutSide((i%2==0?-1f:1f)*.12f*lift);
    var f=PivotFrame(Hips[i],rot);v.Parts[i+3].SetFrame(ref f,false);
   }
   if(walking&&v.DistanceSinceStep>=1.2f){v.DistanceSinceStep%=1.2f;int group=(int)(v.Phase/(float)Math.PI)%2;int leg=group==0?0:1;var foot=Feet[leg];var point=v.Parts[leg+3].GetGlobalFrame().TransformToParent(in foot);Sound(ref _step,"sc/atte/footfall",point);}
   if(walking&&_time>=v.NextServo){v.NextServo=_time+1.2f;Sound(ref _servo,"sc/atte/servo",pos);}
   v.Moving=walking;
  }
  private static bool ValidCrew(Agent a){return a!=null&&a.IsActive()&&a.IsHuman&&a.Team!=null&&a.Team.Side==BattleSideEnum.Attacker&&a.Origin!=null&&a.Origin.BattleCombatant!=null&&a.Character!=null;}
  private static bool Enemy(Agent a,Agent shooter){return a!=null&&a.IsActive()&&a.IsHuman&&a.Team!=null&&shooter.Team.IsEnemyOf(a.Team);}
  private bool AimAngles(Visual v,int group,Vec3 target,out float yaw,out float pitch){
   var mf=v.Model.GetGlobalFrame();var local=mf.TransformToLocalNonOrthogonal(in target)-TurretPivot[group];
   yaw=Wrap((float)Math.Atan2(local.y,local.x)-(group==2?0f:(float)Math.PI));
   pitch=(float)Math.Atan2(local.z,Math.Sqrt(local.x*local.x+local.y*local.y));
   return Math.Abs(yaw)<=(group<2?.95f:.72f)&&pitch>=-.65f&&pitch<=(group<2?1.02f:.60f);
  }
  private bool Clear(Visual v,Agent shooter,Vec3 start,Vec3 dest){
   Vec3 dir=dest-start;float dist=dir.Length;if(dist<.4f)return false;dir.Normalize();start+=dir*.16f;dist-=.16f;
   float hit;GameEntity entity;if(Mission.Scene.RayCastForClosestEntityOrTerrainIgnoreEntity(in start,in dest,v.Ram.GameEntity,out hit,out entity,.035f)&&hit<dist-.40f)return false;
   Agent first=Mission.RayCastForClosestAgent(start,dest,shooter.Index,.12f,out hit);return first==null||first.Team==null||shooter.Team.IsEnemyOf(first.Team);
  }
  private bool AnyBarrelClear(Visual v,int group,Agent shooter,Vec3 dest){
   return Clear(v,shooter,Muzzle(v,group,0),dest)||Clear(v,shooter,Muzzle(v,group,1),dest);
  }
  private Agent Acquire(Visual v,int group,Agent shooter){
   Vec3 start=Muzzle(v,group,0);var list=new List<Tuple<Agent,float>>();
   foreach(var a in Mission.Agents){if(!Enemy(a,shooter))continue;Vec3 dest=a.GetChestGlobalPosition();float range=(dest-start).LengthSquared;if(range<9f||range>8100f)continue;if(!AimAngles(v,group,dest,out _,out _))continue;list.Add(Tuple.Create(a,range));}
   foreach(var x in list.OrderBy(a=>a.Item2).Take(12))if(AnyBarrelClear(v,group,shooter,x.Item1.GetChestGlobalPosition()))return x.Item1;return null;
  }
  private Vec3 FrontDestination(Visual v,int group,int barrel,Vec3 dest){
   Vec3 side=v.Model.GetGlobalFrame().rotation.f;side.z=0;side.Normalize();
   return dest+side*(barrel==0?.22f:-.22f)+new Vec3(0,0,group==0?.18f:-.18f);
  }
  private int FrontClearCount(Visual v,Agent shooter,Vec3 dest){
   int count=0;for(int group=0;group<2;group++)for(int b=0;b<2;b++)if(Clear(v,shooter,Muzzle(v,group,b),FrontDestination(v,group,b,dest)))count++;
   return count;
  }
  private Agent AcquireFront(Visual v,Agent shooter){
   Vec3 origin=(Muzzle(v,0,0)+Muzzle(v,1,1))*.5f;var candidates=new List<Tuple<Agent,float>>();
   foreach(var a in Mission.Agents){
    if(!Enemy(a,shooter))continue;Vec3 dest=a.GetChestGlobalPosition();float range=(dest-origin).LengthSquared;
    if(range<9f||range>12000f||!AimAngles(v,0,dest,out _,out _)||!AimAngles(v,1,dest,out _,out _))continue;
    candidates.Add(Tuple.Create(a,range));
   }
   Agent best=null;int bestCount=0;
   foreach(var candidate in candidates.OrderBy(x=>x.Item2).Take(16)){
    int n=FrontClearCount(v,shooter,candidate.Item1.GetChestGlobalPosition());
    if(n>bestCount){best=candidate.Item1;bestCount=n;}
    if(n==4)break;
   }
   return bestCount>=2?best:null;
  }
  private bool AimFrontPair(Visual v,int group,Vec3 dest,bool hasTarget,float dt){
   var t=v.Turrets[group];float yaw=0,pitch=0;
   bool allowed=hasTarget&&AimAngles(v,group,dest,out yaw,out pitch);
   if(!allowed){yaw=0;pitch=0;}
   t.Yaw=Approach(t.Yaw,yaw,dt*1.65f);t.Pitch=Approach(t.Pitch,pitch,dt*1.35f);
   Mat3 rot=Mat3.Identity;rot.RotateAboutUp(t.Yaw);rot.RotateAboutForward(t.Pitch);
   var frame=PivotFrame(TurretPivot[group],rot);v.Parts[TurretPart[group]].SetFrame(ref frame,false);
   return allowed&&Math.Abs(t.Yaw-yaw)<.10f&&Math.Abs(t.Pitch-pitch)<.10f;
  }
  private void FireSecondarySound(Vec3 pos){
   try{
    const string path="event:/sc/atte/secondary_fire";
    if(_shot==-2){_shot=SoundManager.GetEventGlobalIndex(path);Log("Native FMOD secondary event index="+_shot);}
    bool started=_shot>=0&&SoundManager.StartOneShotEventWithIndex(_shot,in pos);
    if(!started)started=SoundManager.StartOneShotEvent(path,in pos);
    if(_soundReports++<6)Log("Native FMOD secondary sound started="+started);
   }catch(Exception e){if(_soundReports++<6)Log("Native FMOD secondary sound error: "+e.Message);}
  }
  private void FrontVolley(Visual v,Agent shooter,float dt){
   if(_time>=v.NextFrontScan){
    v.NextFrontScan=_time+.55f;
    if(!Enemy(v.FrontTarget,shooter)||!AimAngles(v,0,v.FrontTarget.GetChestGlobalPosition(),out _,out _)||!AimAngles(v,1,v.FrontTarget.GetChestGlobalPosition(),out _,out _)||FrontClearCount(v,shooter,v.FrontTarget.GetChestGlobalPosition())<4)
     v.FrontTarget=AcquireFront(v,shooter);
   }
   bool has=Enemy(v.FrontTarget,shooter);Vec3 dest=has?v.FrontTarget.GetChestGlobalPosition():Vec3.Zero;
   bool top=AimFrontPair(v,0,dest,has,dt),bottom=AimFrontPair(v,1,dest,has,dt);
   if(!top||!bottom||_time<v.NextFrontShot)return;
   // Both front turret pairs share a salvo clock: four independent muzzle origins, never a single alternating gun.
   int clear=FrontClearCount(v,shooter,dest);
   if(clear<2){v.NextFrontScan=_time;v.NextFrontShot=_time+.15f;return;}
   v.NextFrontShot=_time+1.05f;int fired=0;Vec3 soundAt=Vec3.Zero;
   for(int group=0;group<2;group++)for(int barrel=0;barrel<2;barrel++){
    Vec3 start=Muzzle(v,group,barrel),end=FrontDestination(v,group,barrel,dest);
    if(!Clear(v,shooter,start,end))continue;
    if(FireBolt(v,shooter,v.FrontTarget,start,end,group,barrel)){soundAt+=start;fired++;}
   }
   if(fired>0){FireSecondarySound(soundAt/fired);if(++_frontVolleys<=20)Log("Front coordinated volley: "+fired+"/4 barrels, clear="+clear+" target="+v.FrontTarget.Index);}
  }
  private void AimAndFire(Visual v,int group,Agent shooter,float dt){
   var t=v.Turrets[group];
   if(_time>=t.NextScan){t.NextScan=_time+.45f;if(!Enemy(t.Target,shooter)||!AimAngles(v,group,t.Target.GetChestGlobalPosition(),out _,out _)||!AnyBarrelClear(v,group,shooter,t.Target.GetChestGlobalPosition()))t.Target=Acquire(v,group,shooter);}
   bool target=Enemy(t.Target,shooter);Vec3 dest=target?t.Target.GetChestGlobalPosition():Vec3.Zero;
   float yaw=0,pitch=0;bool allowed=target&&AimAngles(v,group,dest,out yaw,out pitch);
   if(!allowed){yaw=0;pitch=0;}
   t.Yaw=Approach(t.Yaw,yaw,dt*1.65f);t.Pitch=Approach(t.Pitch,pitch,dt*1.3f);
   Mat3 rot=Mat3.Identity;rot.RotateAboutUp(t.Yaw);rot.RotateAboutForward(group==2?-t.Pitch:t.Pitch);var frame=PivotFrame(TurretPivot[group],rot);v.Parts[TurretPart[group]].SetFrame(ref frame,false);
   if(!allowed||_time<t.NextShot||Math.Abs(t.Yaw-yaw)>.09f||Math.Abs(t.Pitch-pitch)>.09f)return;
   // Both barrels of each forward pair are real firing points, not an alternating single gun.
   // Retain the existing rear-pair cadence. Give each barrel its own line-of-fire check.
   t.NextShot=_time+(group<2?1.05f:.85f);
   int first=group<2?0:t.Barrel;int count=group<2?2:1;Vec3 soundAt=Vec3.Zero;int fired=0;
   if(group==2)t.Barrel=1-t.Barrel;
   for(int i=0;i<count;i++){
    int barrel=first+i;Vec3 start=Muzzle(v,group,barrel);
    if(!Clear(v,shooter,start,dest))continue;
    if(FireBolt(v,shooter,t.Target,start,dest,group,barrel)){if(fired==0)soundAt=start;fired++;}
   }
   // One report per paired volley, not two stacked full-volume sounds.
   if(fired>0)FireSecondarySound(soundAt);
  }
  private void TickRam(Visual v,float dt){
   var r=v.Ram;if(!r.GameEntity.IsValid||!r.GameEntity.IsVisibleIncludeParents())return;
   if(v.Health!=null&&v.Health.IsDestroyed){/* Native FMOD batteringram/break event supplies the mechanical destruction sound. */v.Model.SetVisibilityExcludeParents(false);v.Dead=true;return;}
   Walk(v,dt);
   if(r.HasArrivedAtTarget&&r.State==BatteringRam.RamState.AfterHit&&v.Previous!=BatteringRam.RamState.AfterHit)MainFire(v);
   v.Previous=r.State;if(r.IsDeactivated)return;
   Agent shooter=r.PilotAgent;if(!ValidCrew(shooter))shooter=r.StandingPoints.Select(x=>x.UserAgent).FirstOrDefault(ValidCrew);
   if(!ValidCrew(shooter))return;
   FrontVolley(v,shooter,dt);AimAndFire(v,2,shooter,dt);
  }
  private bool FireBolt(Visual v,Agent shooter,Agent target,Vec3 start,Vec3 end,int group,int barrel){
   Vec3 direction=end-start;if(direction.LengthSquared<.01f)return false;direction.Normalize();start+=direction*.16f;
   if(_bolt==null)_bolt=MBObjectManager.Instance.GetObject<ItemObject>("sw_atrt_light_bolt_blue");
   bool fired=false;
   if(!_visualOnly&&_bolt!=null&&ValidCrew(shooter)&&target.Origin!=null&&target.Origin.BattleCombatant!=null){
    try{var ammo=new MissionWeapon(_bolt,null,shooter.Origin.Banner,(short)1);var orient=Mat3.CreateMat3WithForward(in direction);var missile=Mission.AddCustomMissile(shooter,ammo,start,direction,orient,150f,150f,false,v.Ram);fired=missile!=null;}
    catch(Exception e){_visualOnly=true;Log("Native secondary projectile disabled after error: "+e.Message);}
   }
   if(fired){if(++_nativeShots<=12)Log("Live secondary bolt: group="+group+" barrel="+barrel+" shooter="+shooter.Index+" target="+target.Index);}
   else if(++_fallbackShots<=4)Log("Visual-only secondary bolt: group="+group+" barrel="+barrel);
   // Native missile supplies damage; independent mesh ensures a visible discharge even if the native projectile renderer culls it.
   bool visible=SpawnTracer(start,end,1.20f,140f,.12f);
   if(visible&&++_visibleShots<=12)Log("Visible secondary tracer: group="+group+" barrel="+barrel);
   return fired||visible;
  }
  private bool SpawnTracer(Vec3 start,Vec3 end,float scale,float speed,float minDuration){
   GameEntity e=null;
   try{
    Vec3 dir=end-start;float length=dir.Length;if(length<.1f)return false;dir.Normalize();
    var mm=MetaMesh.GetCopy("blaster_bolt_long_blue",false,true);
    if(mm==null||mm.MeshCount==0){if(!_tracerMissingLogged){_tracerMissingLogged=true;Log("Missing visible bolt mesh");}return false;}
    e=GameEntity.CreateEmpty(Mission.Scene,false,false,false);e.Name="sc_atte_visual_bolt";e.SetMobility(GameEntity.Mobility.Dynamic);e.AddMultiMesh(mm);
    var rot=Mat3.CreateMat3WithForward(in dir);rot.ApplyScaleLocal(scale);var f=new MatrixFrame(rot,start);e.SetGlobalFrame(in f);
    _tracers.Add(new Tracer{Entity=e,Start=start,End=end,Duration=Math.Max(minDuration,Math.Min(.8f,length/speed))});
    return true;
   }catch(Exception ex){if(e!=null)try{e.Remove(0);}catch{}if(!_tracerMissingLogged){_tracerMissingLogged=true;Log("Tracer error: "+ex.Message);}return false;}
  }
  private void MainFire(Visual v){
   Vec3 start=v.Model.GetGlobalFrame().TransformToParent(in Main);var gate=v.Ram.TargetCastlePosition;if(gate==null||!gate.GameEntity.IsValid)return;
   Vec3 end=gate.GameEntity.GetGlobalFrame().origin+new Vec3(0,0,1.65f);Vec3 forward=ModelFront(v);
   // In contact with the gate, its origin can be behind the muzzle.
   // Never fire backwards or vanish in a sub-frame 0.7m trace.
   Vec3 delta=end-start;float distance=delta.Length;
   if(distance<1.6f||Vec3.DotProduct(delta,forward)<=.4f)end=start+forward*2.4f;
   bool rendered=SpawnTracer(start,end,2.65f,65f,.30f);
   // Main cannon audio is emitted exclusively by the native FMOD batteringram/hit event.
   Log("Main cannon gate discharge: visible="+rendered+" distance="+(end-start).Length.ToString("F2"));
   // Native ram performs the gate hit; never apply a second damaging shot.
  }
 }
}