using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Localization;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.Party;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.GunshipTest {
 public sealed class SubModule:MBSubModuleBase {
  protected override void OnBeforeInitialModuleScreenSetAsRoot(){base.OnBeforeInitialModuleScreenSetAsRoot();GunshipLogic.LoadRadioSettings();try{PartyPreview.Install();MiniaturePreview.Install();}catch(Exception e){Debug.Print("[Gunships V11.7 Radio] party hook: "+e.Message);}}
  public override void OnMissionBehaviorInitialize(Mission mission){base.OnMissionBehaviorInitialize(mission);mission.AddMissionBehavior(new GunshipLogic());try{MissionTeardown.Install();}catch(Exception e){Debug.Print("[Gunships V11.7 Radio] teardown install: "+e.Message);}}
 }
 public static class PartyPreview {
  static bool installed;
  public static void Install(){
   if(installed)return;
   var h=new Harmony("SeparatistCrisis.LAAT.PartyPreview");
   h.Patch(AccessTools.Method(typeof(PartyCharacterVM),"GetCharacterCode"),postfix:new HarmonyMethod(typeof(PartyPreview).GetMethod("Portrait")));
   h.Patch(AccessTools.Method(typeof(PartyVM),"RefreshCurrentCharacterInformation"),postfix:new HarmonyMethod(typeof(PartyPreview).GetMethod("Tableau")));
   installed=true;
  }
  static bool IsLaat(BasicCharacterObject c){return c!=null&&VehicleProfile.IsPilot(c.StringId);}
  static Equipment PreviewEquipment(Equipment original){
   var e=new Equipment(original);
   e[EquipmentIndex.Horse]=default(EquipmentElement);e[EquipmentIndex.HorseHarness]=default(EquipmentElement);
   e[EquipmentIndex.Weapon0]=default(EquipmentElement);e[EquipmentIndex.Weapon1]=default(EquipmentElement);
   return e;
  }
  public static void Portrait(CharacterObject __0,ref CharacterCode __result){
   if(!IsLaat(__0))return;
   try{
    var e=PreviewEquipment(__0.Equipment);
    __result=CharacterCode.CreateFrom(e.CalculateEquipmentCode(),__result.BodyProperties,__result.IsFemale,__result.IsHero,__result.Color1,__result.Color2,__result.FormationClass,__result.Race);
   }catch(Exception e){Debug.Print("[Gunships V11.7 Radio] portrait: "+e.Message);}
  }
  public static void Tableau(PartyVM __instance){
   try{
    var current=__instance.CurrentCharacter;
    if(current==null||current.Character==null||__instance.SelectedCharacter==null)return;MiniaturePreview.Install();__instance.SelectedCharacter.CharStringId=current.Character.StringId;if(!IsLaat(current.Character))return;
    __instance.SelectedCharacter.SetEquipment(PreviewEquipment(current.Character.Equipment));__instance.SelectedCharacter.CharStringId=current.Character.StringId;
   }catch(Exception e){Debug.Print("[Gunships V11.7 Radio] tableau: "+e.Message);}
  }
 }
 public static class MiniaturePreview {
  static readonly System.Runtime.CompilerServices.ConditionalWeakTable<object,State> States=new System.Runtime.CompilerServices.ConditionalWeakTable<object,State>();
  static Type tableauType;
  static bool installed;
  sealed class State{public GameEntity Entity;public bool Failed;public string Id;}
  public static void Install(){
   if(installed)return;
   tableauType=AccessTools.TypeByName("TaleWorlds.MountAndBlade.View.Tableaus.CharacterTableau");
   if(tableauType==null)return;
   var h=new Harmony("SeparatistCrisis.LAAT.Miniature");
   h.Patch(AccessTools.Method(tableauType,"OnTick"),postfix:new HarmonyMethod(typeof(MiniaturePreview).GetMethod("AfterTick")));
   h.Patch(AccessTools.Method(tableauType,"OnFinalize"),prefix:new HarmonyMethod(typeof(MiniaturePreview).GetMethod("BeforeFinalize")));
   installed=true;
  }
  static object Get(object obj,string name){return AccessTools.Field(tableauType,name).GetValue(obj);}
  public static void BeforeFinalize(object __instance){
   State st;if(!States.TryGetValue(__instance,out st))return;
   try{if(st.Entity!=null)st.Entity.Remove(0);}catch{}
   States.Remove(__instance);
  }
  public static void AfterTick(object __instance){
   try{
    var id=Get(__instance,"_charStringId") as string;
    if(!VehicleProfile.IsPilot(id)){BeforeFinalize(__instance);return;}
    State prior;if(States.TryGetValue(__instance,out prior)&&prior.Id!=id)BeforeFinalize(__instance);var st=States.GetValue(__instance,key=>new State{Id=id});if(st.Failed)return;
    if(st.Entity==null){
     var scene=Get(__instance,"_tableauScene") as Scene;if(scene==null)return;
     var mesh=MetaMesh.GetCopy(VehicleProfile.Visual(id),true,true);if(mesh==null){st.Failed=true;return;}
     st.Entity=GameEntity.CreateEmpty(scene,false,true,false);
     var frame=(MatrixFrame)Get(__instance,"_initialSpawnFrame");
     frame.origin+=new Vec3(0,0,.70f);
     frame.rotation.RotateAboutUp(.55f+(float)Math.PI);
     frame.rotation.s*=.10f;frame.rotation.f*=.10f;frame.rotation.u*=.10f;
     st.Entity.AddMultiMesh(mesh,true);st.Entity.SetGlobalFrame(ref frame,true);
    }
    foreach(string field in new[]{"_agentVisuals","_oldAgentVisuals","_mountVisuals","_oldMountVisuals"}){
     var v=Get(__instance,field);if(v==null)continue;
     AccessTools.Method(v.GetType(),"SetVisible").Invoke(v,new object[]{false});
    }
   }catch(Exception e){BeforeFinalize(__instance);var st=States.GetValue(__instance,key=>new State());st.Failed=true;Debug.Print("[Gunships V11.7 Radio] miniature preview fallback: "+e.Message);}
  }
 }
 public static class MissionTeardown {
  static bool installed;
  public static void Install(){
   if(installed)return;
   var h=new Harmony("SeparatistCrisis.LAAT.Teardown");
   foreach(string name in new[]{"EndMission","EndMissionInternal"}){
    var method=AccessTools.Method(typeof(Mission),name);
    if(method!=null)h.Patch(method,prefix:new HarmonyMethod(typeof(MissionTeardown).GetMethod("BeforeEnd")));
   }
   var setter=AccessTools.PropertySetter(typeof(Mission),"MissionEnded");
   if(setter!=null)h.Patch(setter,prefix:new HarmonyMethod(typeof(MissionTeardown).GetMethod("BeforeEndedFlag")));
   installed=true;
  }
  public static void BeforeEnd(Mission __instance){
   try{var logic=__instance.GetMissionBehavior<GunshipLogic>();if(logic!=null)logic.PrepareShutdown();}
   catch(Exception e){Debug.Print("[Gunships V11.7 Radio] teardown hook: "+e);}
  }
  public static void BeforeEndedFlag(Mission __instance,bool __0){if(__0)BeforeEnd(__instance);}
 }
 public sealed class TestOrigin:BasicBattleAgentOrigin,IAgentOriginBase {
  readonly IBattleCombatant combatant;
  public TestOrigin(BasicCharacterObject c,IBattleCombatant b):base(c){combatant=b;}
  IBattleCombatant IAgentOriginBase.BattleCombatant{get{return combatant;}}
 }
 public sealed class RadioCombatant:IBattleCombatant {
  readonly IBattleCombatant source;
  public RadioCombatant(IBattleCombatant source){if(source==null)throw new ArgumentNullException("source");this.source=source;}
  public TextObject Name{get{return new TextObject("Republic reinforcements");}}
  public BattleSideEnum Side{get{return source.Side;}}
  public BasicCultureObject BasicCulture{get{return source.BasicCulture;}}
  public BasicCharacterObject General{get{return source.General;}}
  public Tuple<uint,uint> PrimaryColorPair{get{return source.PrimaryColorPair;}}
  public Banner Banner{get{return source.Banner;}}
  public BattleEnvironment CurrentBattleEnvironment{get{return source.CurrentBattleEnvironment;}}
  public int GetTacticsSkillAmount(){return source.GetTacticsSkillAmount();}
  public int GetNumberOfMissionReadyTroops(){return 0;}
  public bool IsUnderPlayersCommand(BattleSideEnum side){return side==Side;}
 }
 public sealed class RadioOrigin:BasicBattleAgentOrigin,IAgentOriginBase {
  readonly IBattleCombatant combatant;
  public RadioOrigin(BasicCharacterObject c,IBattleCombatant b):base(c){combatant=b;}
  IBattleCombatant IAgentOriginBase.BattleCombatant{get{return combatant;}}
  bool IAgentOriginBase.IsUnderPlayersCommand{get{return true;}}
  bool IAgentOriginBase.IsInSameArmyAsPlayer{get{return true;}}
 }
 public static class CrewRestraints {
  static readonly Harmony HarmonyInstance=new Harmony("SeparatistCrisis.LAAT.CrewRestraints");
  static readonly HashSet<MethodBase> Patched=new HashSet<MethodBase>();
  public static bool NoDisplacement(Agent victimAgent,ref bool __result){
   if(victimAgent==null)return true;
   var input=victimAgent.GetComponent<GunnerInput>();
   if(input==null||!input.Restrained)return true;
   __result=false;return false;
  }
  public static bool GuardShot(Mission __instance,Agent shooterAgent,ref Vec3 position,ref Vec3 velocity,ref Mat3 orientation){
   if(shooterAgent==null)return true;
   var control=shooterAgent.GetComponent<GunnerInput>();if(control==null||!control.Restrained)return true;
   var target=control.Target;if(target==null||!target.IsActive())return false;
   if(control.Bubble){if(!control.BubbleReady)return false;position=control.BubbleMuzzle;} var end=target.GetChestGlobalPosition();var direction=end-position;float distance=direction.Length;
   if(distance<.3f||velocity.LengthSquared<1f)return false;direction.Normalize();
   float hitDist;WeakGameEntity hit;
   var flags=BodyFlags.CommonCollisionExcludeFlagsForMissile|BodyFlags.AgentOnly;
   if(__instance.Scene.RayCastForClosestEntityOrTerrain(position,end,out hitDist,out hit,.015f,flags)&&hitDist<distance-.08f)return false;
   float agentDist;var first=__instance.RayCastForClosestAgent(position,end,shooterAgent.Index,.04f,out agentDist);
   if(first!=null&&first!=target&&(first.Team==null||shooterAgent.Team==null||!shooterAgent.Team.IsEnemyOf(first.Team)))return false;
   var original=velocity.NormalizedCopy();float dot=Vec3.DotProduct(original,direction);
   // Only correct modest native aim deviations. Never send a shot backward or through cover.
   if(control.Bubble&&Vec3.DotProduct(control.BubbleForward,direction)<.995f)return false; if(dot<.70f)return false;
   var axis=Vec3.CrossProduct(original,direction);
   if(axis.LengthSquared>.000001f){axis.Normalize();orientation.RotateAboutAnArbitraryVector(ref axis,(float)Math.Acos(Math.Max(-1f,Math.Min(1f,dot))));}
   velocity=direction*velocity.Length;
   return true;
  }
  public static void Install(){
   var models=MissionGameModels.Current;
   if(models==null||models.AgentApplyDamageModel==null)throw new InvalidOperationException("No mission damage model");
   var type=models.AgentApplyDamageModel.GetType();
   var shot=AccessTools.Method(typeof(Mission),"OnAgentShootMissile");if(shot!=null&&!Patched.Contains(shot)){HarmonyInstance.Patch(shot,prefix:new HarmonyMethod(typeof(CrewRestraints).GetMethod("GuardShot")));Patched.Add(shot);}
   foreach(string name in new string[]{"DecideAgentKnockedBackByBlow","DecideAgentKnockedDownByBlow","DecideAgentDismountedByBlow"}){
    var method=AccessTools.Method(type,name);
    if(method==null||method.IsAbstract)throw new InvalidOperationException("Missing restraint hook "+name);
    if(Patched.Contains(method))continue;
    HarmonyInstance.Patch(method,prefix:new HarmonyMethod(typeof(CrewRestraints).GetMethod("NoDisplacement")));
    Patched.Add(method);Debug.Print("[Gunships V11.7 Radio] scoped restraint hook "+method.DeclaringType.FullName+"."+name);
   }
  }
 }
 public sealed class GunnerInput:AgentComponent {
  public volatile bool AttackHeld; public volatile bool Restrained; public Agent Target; public bool Bubble, BubbleReady; public Vec3 BubbleMuzzle, BubbleForward;
  public GunnerInput(Agent agent):base(agent){}
  public override void OnAIInputSet(ref Agent.EventControlFlag events,ref Agent.MovementControlFlag movement,ref Vec2 input){
   if(!Restrained)return;
   input=Vec2.Zero; events &= ~(Agent.EventControlFlag.Jump|Agent.EventControlFlag.Mount|Agent.EventControlFlag.Dismount|Agent.EventControlFlag.Kick);
   movement=AttackHeld?Agent.MovementControlFlag.AttackDown:Agent.MovementControlFlag.None;
  }
 }
 public sealed class LaatCrewMachine:UsableMachine {
  public override TextObject GetActionTextForStandingPoint(UsableMissionObject point){return new TextObject("LAAT crew station");}
  public override TextObject GetDescriptionText(WeakGameEntity entity,Agent agent){return new TextObject("LAAT crew platform");}
  protected override float GetDetachmentWeightAux(BattleSideEnum side){return 0f;}
 }
 public sealed class LaatGunnerStation:StandingPoint{
  Formation previous;
  protected override void OnInit(){base.OnInit();LockUserFrames=false;LockUserPositions=false;}
  public override bool IsUsableByAgent(Agent a){return MovingAgent==null&&a!=null&&a.Character!=null&&VehicleProfile.IsGunner(a.Character.StringId)&&base.IsUsableByAgent(a);}
  public override void OnUse(Agent a,sbyte boneIndex){
   if(MovingAgent!=null||a==null)return;
   LockUserPositions=false;LockUserFrames=false;SetAreUserPositionsUpdatedInTheMachineTick(true);AddMovingAgent(a);a.IsLookDirectionLocked=false;
   previous=a.Formation;a.SetDetachableFromFormation(true);if(previous!=null)a.Formation=null;
   a.SetWatchState(Agent.WatchState.Alarmed);
  }
  public void Release(){
   var a=MovingAgent;if(a==null)return;
   if(a.IsActive()&&previous!=null)a.Formation=previous;
   if(a.IsActive()){a.SetForceAttachedEntity(WeakGameEntity.Invalid);a.SetExcludedFromGravity(false,false);a.ClearTargetFrame();}RemoveMovingAgent(a);LockUserPositions=false;LockUserFrames=false;
  }
  public void ForgetOccupant(){var a=MovingAgent;if(a!=null)RemoveMovingAgent(a);previous=null;LockUserPositions=false;LockUserFrames=false;}
  public override void OnEndMission(){ForgetOccupant();base.OnEndMission();}
 }
 public sealed class EngineAudio {
  SoundEvent sound;int mode=-1;bool failed;float retryAt;
  public void Stop(){
   if(sound!=null){try{if(sound.IsValid){if(sound.IsPlaying())sound.Stop();else sound.Release();}}catch{}sound=null;}
   mode=-1;
  }
  public void Tick(Scene scene,Vec3 position,Vec3 velocity,float speed,float target,float clock){
   if(failed)return;
   int next=speed<.05f&&target<.05f?0:target>speed+.08f?1:target<speed-.08f?3:2;
   try{
    if(mode!=next){Stop();mode=next;retryAt=0f;}
    if(sound==null||!sound.IsValid||(!sound.IsPlaying()&&clock>=retryAt)){
     if(sound!=null){if(sound.IsValid)sound.Release();sound=null;}
     string name=next==0?"idle":next==1?"accel":next==2?"cruise":"decel";
     int id=SoundEvent.GetEventIdFromString("swsc/laat/"+name);if(id<0){failed=true;return;}sound=SoundEvent.CreateEvent(id,scene);
     if(sound==null||!sound.IsValid){failed=true;Debug.Print("[Gunships V11.7 Radio] engine event unavailable: "+name);Stop();return;}
     bool played=sound.PlayInPosition(position);if(!played){failed=true;Stop();return;}retryAt=clock+.5f;
    }
    sound.SetPosition(position);sound.SetVelocity(velocity);
   }catch(Exception e){failed=true;Debug.Print("[Gunships V11.7 Radio] engine audio disabled: "+e.Message);Stop();}
  }
 }
 public static class VehicleDamage {
  static bool installed;
  public static void Install(){
   if(installed)return;
   try{
    var method=AccessTools.Method(typeof(Mission),"MissileHitCallback");
    if(method==null)throw new InvalidOperationException("Missile callback unavailable");
    new Harmony("SeparatistCrisis.LAAT.HullDamage").Patch(method,postfix:new HarmonyMethod(typeof(VehicleDamage).GetMethod("Hit")));
    installed=true;
   }catch(Exception e){Debug.Print("[Gunships V11.7 Radio] hull damage hook unavailable: "+e.Message);}
  }
  public static void Hit(Mission __instance,Agent attacker,Agent victim,GameEntity hitEntity,ref AttackCollisionData collisionData){
   if(attacker==null||victim!=null||hitEntity==null)return;
   try{var logic=__instance.GetMissionBehavior<GunshipLogic>();if(logic!=null)logic.DamageHull(attacker,hitEntity,collisionData.MissileTotalDamage);}
   catch(Exception e){Debug.Print("[Gunships V11.7 Radio] hull damage: "+e.Message);}
  }
 }
 public sealed class RadioHudVM:ViewModel {
  string status="",detail="";
  bool visible,cooling; string cooldownText="";
  [DataSourceProperty] public bool IsCooling{get{return cooling;}set{if(cooling==value)return;cooling=value;OnPropertyChangedWithValue(value,"IsCooling");}}
  [DataSourceProperty] public string CooldownText{get{return cooldownText;}set{if(cooldownText==value)return;cooldownText=value;OnPropertyChangedWithValue(value,"CooldownText");}}
  [DataSourceProperty] public string Status{get{return status;}set{if(status==value)return;status=value;OnPropertyChangedWithValue(value,"Status");}}
  [DataSourceProperty] public string Detail{get{return detail;}set{if(detail==value)return;detail=value;OnPropertyChangedWithValue(value,"Detail");}}
  [DataSourceProperty] public bool IsVisible{get{return visible;}set{if(visible==value)return;visible=value;OnPropertyChangedWithValue(value,"IsVisible");}}
 }
 public sealed class GunshipLogic:MissionLogic{



  readonly List<Agent> queued=new List<Agent>();
  readonly List<Ship> ships=new List<Ship>();
  readonly HashSet<int> seen=new HashSet<int>();
  static readonly FieldInfo OrderField=AccessTools.Field(typeof(Formation),"_movementOrder");
  bool disabled,ending;float time;
  readonly RadioSortie radio=new RadioSortie();
  static RadioSettings radioSettings;static bool radioSettingsLoaded;
  public static void LoadRadioSettings(){if(radioSettingsLoaded)return;radioSettingsLoaded=true;try{var bin=System.IO.Path.GetDirectoryName(typeof(GunshipLogic).Assembly.Location);var module=System.IO.Path.GetFullPath(System.IO.Path.Combine(bin,"..",".."));radioSettings=RadioSettings.Load(System.IO.Path.Combine(module,"ModuleData","Abilities"));Debug.Print("[Radio] loaded XML ability "+radioSettings.Name);}catch(Exception e){Debug.Print("[Radio] disabled: "+e.Message);}}
  bool RadioCapacity(){return radioSettings!=null&&radioSettings.HasCapacity(Mission.AllAgents.Count,DefaultBattleMissionAgentSpawnLogic.MaxNumberOfAgentsForMission);}
  Agent radioPilot;
  Vec2 radioGoal,radioExit,radioHeading;
  float radioDeadline,radioApproachDistance,radioExitDistance,radioCruiseHeight=RadioFlight.CruiseHeight;
  static CrewLayout.Point[] RadioSeats(){var seats=new CrewLayout.Point[RadioFlight.PassengerCount];for(int i=0;i<seats.Length;i++)seats[i]=new CrewLayout.Point(.976f*RadioFlight.Side(i),RadioFlight.Row(i),1.704f);return seats;}
  static readonly CrewLayout.Point[] TransportSeats=RadioSeats(); static CrewLayout.Point[] Seats(Ship s){return s.Radio?TransportSeats:VehicleProfile.Slots(s.Pilot.Character.StringId);}
  static int CrewCount(Ship s){return Seats(s).Length;}
  void RadioSay(string msg){Say("Radio: "+msg);}
  bool RadioGround(Vec2 xy,out Vec3 point){
   point=new Vec3(xy.x,xy.y,0f);
   if(!Mission.IsPositionInsideBoundaries(xy))return false;
   float h=Mission.Scene.GetTerrainHeight(xy,true);
   if(float.IsNaN(h)||float.IsInfinity(h))return false;
   point.z=h+.08f;
   var sample=point;
   if(Mission.Scene.GetNavigationMeshForPosition(ref sample)==UIntPtr.Zero)return false;
   return true;
  }
  bool RadioPads(Vec2 center,Vec2 heading,out Vec3[] pads,Ship ignore){
   pads=new Vec3[RadioFlight.PassengerCount];var side=new Vec2(heading.y,-heading.x);Vec3 mid;
   if(!RadioGround(center,out mid))return false;
   for(int i=0;i<pads.Length;i++){
    var p=center+side*(RadioFlight.Side(i)*4.6f)+heading*(RadioFlight.Row(i)*1.65f);
    if(!RadioGround(p,out pads[i])||Math.Abs(pads[i].z-mid.z)>1.1f)return false;
    foreach(var a in Mission.Agents){
     if(a==null||!a.IsActive())continue;
     if(ignore!=null&&(a==ignore.Pilot||a==ignore.Mount||a==ignore.Cockpit||Array.IndexOf(ignore.Crew,a)>=0))continue;
     if((a.Position-pads[i]).LengthSquared<2.25f)return false;
    }
   }
   return true;
  }
  GameEntity radioMarker,radioInvalidMarker;
  float radioMarkerNext,radioReadyAt,radioDepartHeight;
  bool radioMarkerFailed;
  bool RadioAim(Agent player,out Vec3 hit){
   hit=Vec3.Zero;
   var screen=TaleWorlds.ScreenSystem.ScreenManager.TopScreen as TaleWorlds.MountAndBlade.View.Screens.MissionScreen;
   Vec3 normal;
   if(screen!=null&&screen.GetProjectedMousePositionOnGround(out hit,out normal,BodyFlags.None,true)){
    var delta=hit-player.Position;float distance=delta.Length;
    if(distance>radioSettings.MaxDistance&&distance>.01f){
     var dir=delta.AsVec2;if(dir.LengthSquared<.01f)return false;dir.Normalize();var xy=player.Position.AsVec2+dir*radioSettings.MaxDistance;
     return RadioGround(xy,out hit);
    }
    return true;
   }
   Vec3 eye=player.GetEyeGlobalPosition(),look=player.LookDirection;
   if(look.LengthSquared<.01f)return false;
   look.Normalize();float dist;WeakGameEntity entity;
   return Mission.Scene.RayCastForClosestEntityOrTerrain(eye,eye+look*radioSettings.MaxDistance,out dist,out hit,out entity,0f,BodyFlags.None);
  }
  void HideRadioMarker(){
   if(radioMarker!=null)radioMarker.SetVisibilityExcludeParents(false);
   if(radioInvalidMarker!=null)radioInvalidMarker.SetVisibilityExcludeParents(false);
  }
  void UpdateRadioMarker(){
   if(radio.Phase!=RadioPhase.Targeting){HideRadioMarker();return;}
   if(radioMarkerFailed||time<radioMarkerNext)return;radioMarkerNext=time+.05f;
   try{
    var player=Mission.MainAgent;Vec3 hit,ground;
    if(player==null||!player.IsActive()||!RadioAim(player,out hit)){HideRadioMarker();return;}
    bool valid=RadioGround(hit.AsVec2,out ground)&&Math.Abs(hit.z-ground.z)<2f&&SpawnClear(hit.AsVec2)&&(hit-player.Position).Length>=radioSettings.MinDistance;
    if(radioMarker==null){
     var mesh=MetaMesh.GetCopy("order_flag_a",true,true);var invalid=MetaMesh.GetCopy("order_unavailable",true,true);
     if(mesh==null||invalid==null)throw new InvalidOperationException("Native marker assets missing");
     radioMarker=GameEntity.CreateEmpty(Mission.Scene,false,true,false);radioMarker.SetMobility(GameEntity.Mobility.Dynamic);radioMarker.AddMultiMesh(mesh,true);
     radioInvalidMarker=GameEntity.CreateEmpty(Mission.Scene,false,true,false);radioInvalidMarker.SetMobility(GameEntity.Mobility.Dynamic);radioInvalidMarker.AddMultiMesh(invalid,true);
    }
    var frame=MatrixFrame.Identity;frame.origin=valid?ground:hit;frame.origin.z+=.1f;
    var scale=new Vec3(1.5f,1.5f,1.5f);frame.Scale(ref scale);
    var entity=valid?radioMarker:radioInvalidMarker;entity.SetGlobalFrame(ref frame,true);radioMarker.SetVisibilityExcludeParents(valid);radioInvalidMarker.SetVisibilityExcludeParents(!valid);
   }catch(Exception e){radioMarkerFailed=true;HideRadioMarker();Log("radio marker unavailable "+e.Message);}
  }
  RadioHudVM radioHud;
  TaleWorlds.Engine.GauntletUI.GauntletLayer radioHudLayer;
  TaleWorlds.Engine.GauntletUI.GauntletMovieIdentifier radioHudMovie;
  TaleWorlds.ScreenSystem.ScreenBase radioHudScreen;
  bool radioHudFailed,radioHudLoaded;
  float radioHudNext;
  void CloseRadioHud(){
   if(radioHud!=null)radioHud.IsVisible=false;
   if(radioHudLayer!=null&&radioHudScreen!=null)CleanupStep("radio HUD remove",()=>radioHudScreen.RemoveLayer(radioHudLayer));
   if(radioHudLoaded&&radioHudLayer!=null)CleanupStep("radio HUD movie",()=>radioHudLayer.ReleaseMovie(radioHudMovie));
   if(radioHud!=null)CleanupStep("radio HUD VM",()=>radioHud.OnFinalize());
   radioHudLayer=null;radioHudScreen=null;radioHud=null;radioHudLoaded=false;
  }
  void UpdateRadioHud(){
   if(radioHudFailed||time<radioHudNext)return;radioHudNext=time+.15f;
   try{
    bool show=radioSettings!=null&&Game.Current!=null&&Game.Current.GameType!=null&&!(Game.Current.GameType is Campaign)&&Mission.MainAgent!=null&&Mission.MainAgent.IsActive();
    if(!show){if(radioHud!=null)radioHud.IsVisible=false;return;}
    if(radioHudLayer==null){
     var screen=TaleWorlds.ScreenSystem.ScreenManager.TopScreen as TaleWorlds.MountAndBlade.View.Screens.MissionScreen;
     if(screen==null)return;
     radioHudScreen=screen;radioHud=new RadioHudVM();
     radioHudLayer=new TaleWorlds.Engine.GauntletUI.GauntletLayer("SWSC Radio HUD",20,false);
     radioHudMovie=radioHudLayer.LoadMovie("SWSC_RadioHUD",radioHud);radioHudLoaded=true;screen.AddLayer(radioHudLayer);
     Log("radio HUD loaded");
    }
    radioHud.IsVisible=true;radioHud.IsCooling=radio.Phase==RadioPhase.Spent;radioHud.CooldownText=radioHud.IsCooling?Math.Max(0,(int)Math.Ceiling(radioReadyAt-time)).ToString():"";
    switch(radio.Phase){
     case RadioPhase.Available: radioHud.Status="READY";radioHud.Detail="F9  |  Request 6 clone troopers";break;
     case RadioPhase.Targeting: radioHud.Status="SELECT LANDING ZONE";radioHud.Detail="F9 Confirm   /   F10 Cancel";break;
     case RadioPhase.Inbound: radioHud.Status="LAAT INBOUND";radioHud.Detail="Stand clear of landing zone";break;
     case RadioPhase.Outbound: radioHud.Status="LAAT DEPARTING";radioHud.Detail="Reinforcement sortie ending";break;
     default: radioHud.Status="RECHARGING  "+Math.Max(0,(int)Math.Ceiling(radioReadyAt-time))+"s";radioHud.Detail="Radio available after cooldown";break;
    }
   }catch(Exception e){radioHudFailed=true;Log("radio HUD unavailable: "+e.Message);CloseRadioHud();}
  }
  void RadioInput(){
   if(radio.Phase==RadioPhase.Spent&&time>=radioReadyAt)radio.Reset();
   if(TaleWorlds.InputSystem.Input.IsKeyPressed(TaleWorlds.InputSystem.InputKey.F10)&&radio.Phase==RadioPhase.Targeting){radio.Cancel();RadioSay("Call cancelled.");return;}
   if(!TaleWorlds.InputSystem.Input.IsKeyPressed(TaleWorlds.InputSystem.InputKey.F9))return;
   if(radioSettings==null){RadioSay("Ability XML unavailable.");return;}
   if(Game.Current==null||Game.Current.GameType==null||Game.Current.GameType is Campaign){RadioSay("Prototype is restricted to custom battles.");return;}
   var player=Mission.MainAgent;if(player==null||!player.IsActive()||player.Team==null||player.Origin==null||player.Origin.BattleCombatant==null)return;
   if(radio.Select()){RadioSay(radioSettings.Name+": aim at clear ground and press F9 again. F10 cancels.");return;}
   if(radio.Phase!=RadioPhase.Targeting){RadioSay("Transport busy or radio cooling down.");return;}
   if(!RadioCapacity()){RadioSay("Insufficient safe agent capacity for six reinforcements.");return;}
   Vec3 hitPoint;
   if(!RadioAim(player,out hitPoint)){
    RadioSay("No ground target. Aim down at clear ground.");return;
   }
   var target=hitPoint.AsVec2;Vec3 mid;
   if((hitPoint-player.Position).Length<radioSettings.MinDistance||!RadioGround(target,out mid)||Math.Abs(hitPoint.z-mid.z)>1.2f||!SpawnClear(target)){
    RadioSay("Invalid landing zone; choose open ground clear of the transport.");return;
   }
   Vec2 heading=target-player.Position.AsVec2;if(heading.LengthSquared<.1f)return;heading.Normalize();
   Vec3[] pads;

   Vec3 start=Vec3.Zero;bool found=false;float best=-1f;
   // Choose a valid distant in-bounds entry, not automatically the closest edge.
   for(int i=0;i<16;i++){
    float angle=(float)(2*Math.PI*i/16);var dir=new Vec2((float)Math.Cos(angle),(float)Math.Sin(angle));
    float far=0f;
    for(float step=12f;step<=300f;step+=12f){if(!Mission.IsPositionInsideBoundaries(target+dir*step))break;far=step;}
    for(float step=far-8f;step>=12f;step-=12f){
     var xy=target+dir*step;
     float score=RadioEntry.Score(step,(xy-player.Position.AsVec2).Length);
     if(score<=best)continue;
     Vec3 candidate;if(!SpawnClear(xy)||!RadioGround(xy,out candidate))continue;
     var facing=target-xy;facing.Normalize();
     if(!RadioPads(target,facing,out pads,null))continue;
     best=score;start=candidate;heading=facing;found=true;break;
    }
   }
   if(!found){RadioSay("No safe approach and landing pads; select a different landing zone.");return;}
   radioCruiseHeight=RadioEntry.Height((start.AsVec2-target).Length,(start.AsVec2-player.Position.AsVec2).Length);
   Log("radio entry distance to zone="+(start.AsVec2-target).Length+" to player="+(start.AsVec2-player.Position.AsVec2).Length+" cruise height="+radioCruiseHeight);
   var exit=start.AsVec2; // Prefer a forward fly-through; fall back to the original entry if the far side is blocked.
   for(float step=12f;step<=2000f;step+=4f){var ahead=target+heading*step;if(!Mission.IsPositionInsideBoundaries(ahead))break;var candidate=ahead-heading*8f;Vec3 exitGround;if(step>=24f&&SpawnClear(candidate)&&RadioGround(candidate,out exitGround))exit=candidate;}
   var ch=MBObjectManager.Instance.GetObject<BasicCharacterObject>(radioSettings.TransportTroop);
   if(ch==null||!VehicleProfile.IsPilot(ch.StringId)||MBObjectManager.Instance.GetObject<BasicCharacterObject>(radioSettings.PassengerTroop)==null||!VehicleProfile.IsGunner(radioSettings.PassengerTroop)){RadioSay("Missing or unsupported transport troop definition.");return;}
   if(!radio.Confirm(true))return;
   HideRadioMarker();radioLandingTiming.Reset();radioDepartHeight=0f;radioReadyAt=time+(radioSettings==null?30f:radioSettings.Cooldown);
   radioGoal=target;radioExit=exit;radioHeading=heading;radioApproachDistance=(start.AsVec2-target).Length;radioDeadline=time+Math.Max(45f,(start.AsVec2-target).Length/5f+30f);
   try{
    radioPilot=SpawnOne(ch,new Equipment(ch.FirstBattleEquipment),player.Team,new RadioCombatant(player.Origin.BattleCombatant),start,heading,"radio transport",true);
    RadioSay("LAAT inbound. Stand clear of the landing zone.");
   }catch(Exception e){radio.Finish();RadioSay("Deployment failed: "+e.Message);}
  }
  void RadioDeparture(Ship s){
   s.Released=true;radio.Finish();radioReadyAt=time+(radioSettings==null?30f:radioSettings.Cooldown);for(int i=0;i<CrewCount(s);i++){var a=s.Crew[i];if(a==null||!a.IsActive())continue;if(s.Stations[i]!=null)CleanupStep("radio seat",()=>s.Stations[i].ForgetOccupant());DetachForEnd(a);CleanupStep("radio passenger",()=>a.FadeOut(true,false));s.Crew[i]=null;}
   CleanupStep("radio audio",()=>s.Engine.Stop());
   DetachForEnd(s.Cockpit);DetachForEnd(s.Pilot);DetachForEnd(s.Mount);
   if(s.Deck!=null)CleanupStep("radio deck",()=>s.Deck.SetPhysicsState(false,false));
   if(s.Hull!=null)CleanupStep("radio hull",()=>s.Hull.SetPhysicsState(false,false));
   if(s.Platform!=null)CleanupStep("radio platform",()=>s.Platform.SetPhysicsState(false,true));
   if(s.Visual!=null)CleanupStep("radio visual",()=>s.Visual.SetVisibilityExcludeParents(false));
   if(s.Cockpit!=null&&s.Cockpit.IsActive())CleanupStep("radio cockpit",()=>s.Cockpit.FadeOut(true,false));
   if(s.Pilot!=null&&s.Pilot.IsActive())CleanupStep("radio pilot",()=>s.Pilot.FadeOut(true,true));
   RadioSay("Transport departed.");
  }
  readonly RadioLandingTiming radioLandingTiming=new RadioLandingTiming();
  void RadioProgress(Ship s){
   if(!s.Radio)return;
   if(s.Released||s.Pilot!=radioPilot)return;
   if(!s.Ready){if(time>radioDeadline)RadioDeparture(s);return;}
   float distance=(s.Frame.origin.AsVec2-(radio.Phase==RadioPhase.Outbound?radioExit:radioGoal)).Length;
   if(radio.Phase==RadioPhase.Outbound){if(distance<3f&&s.Speed<1f||time>radioDeadline)RadioDeparture(s);return;}
   if(radio.Phase!=RadioPhase.Inbound)return;
   if(time>radioDeadline){
    // Abort without creating additional troops; return existing crew aboard.
    RadioSay("Landing aborted; transport is returning with its passengers.");radioDepartHeight=RadioEntry.PathHeight((s.Frame.origin.AsVec2-radioGoal).Length,radioApproachDistance,0f,false,radioCruiseHeight);radio.Arrive(true,true);radioExitDistance=(radioExit-s.Frame.origin.AsVec2).Length;radioDeadline=time+Math.Max(40f,(radioExit-s.Frame.origin.AsVec2).Length/5f+25f);return;
   }
   if(distance>2.05f||s.Speed>.15f||RadioEntry.PathHeight(distance,radioApproachDistance,0f,false,radioCruiseHeight)>.15f){radioLandingTiming.Observe(false,time);return;}
   var heading=NoseBasis(s.Frame.rotation.f.AsVec2);Vec3[] pads;
   if(!RadioPads(s.Frame.origin.AsVec2,heading,out pads,s)){radioLandingTiming.Observe(false,time);return;}
   if(!radioLandingTiming.Observe(true,time))return;
   if(!radio.Arrive(true,true))return;
   int released=0;
   for(int i=0;i<CrewCount(s);i++){
    var a=s.Crew[i];if(a==null||!a.IsActive())continue;
    var input=s.Inputs[i];if(input!=null){input.Restrained=false;input.AttackHeld=false;input.Target=null;}
    if(s.Stations[i]!=null)s.Stations[i].ForgetOccupant();
    a.SetHasOnAiInputSetCallback(false);a.SetForceAttachedEntity(WeakGameEntity.Invalid);a.ClearTargetFrame();
    a.SetExcludedFromGravity(false,false);a.SetIsPhysicsForceClosed(false);a.SetMaximumSpeedLimit(-1f,false);
    a.SetAgentFlags(s.RadioCrewFlags[i]);a.TeleportToPosition(pads[i]);a.Formation=a.Team.GetFormation(FormationClass.Ranged);
    a.SetIsAIPaused(false);a.SetAutomaticTargetSelection(true);a.ResetEnemyCaches();a.ForceAiBehaviorSelection();
    a.SetFiringOrder(FiringOrder.RangedWeaponUsageOrderEnum.FireAtWill);
    s.Crew[i]=null;s.Inputs[i]=null;s.ScriptedCarry[i]=false;released++;
   }
   s.Speed=0f;radioLandingTiming.Deploy(time);radioDepartHeight=0f;radioExitDistance=(radioExit-s.Frame.origin.AsVec2).Length;radioDeadline=time+Math.Max(40f,(radioExit-s.Frame.origin.AsVec2).Length/5f+25f);
   RadioSay(released+" clones deployed. Holding briefly before departure.");
  }

  sealed class Ship {
   public bool Radio;public AgentFlag[] RadioCrewFlags=new AgentFlag[8]; public Agent Pilot,Mount,Cockpit,LastAttacker; public float Speed,HoverClock,CockpitDriftSince,HullHealth=1500f;public bool CockpitScripted,PendingLoss;public float FlightPitch,FlightBank,YawRate;public Vec2 TravelDirection,OrbitCenter;public int OrbitLane,OrbitSide;public float OrbitNext,OrbitReverseAt;public bool OrbitActive,OrbitValid;public Agent OrbitTarget;public EngineAudio Engine=new EngineAudio();
   public Agent[] Crew=new Agent[8]; public GunnerInput[] Inputs=new GunnerInput[8]; public float[] Phase=new float[8],NextTrigger=new float[8],EmptySince=new float[8],NextPoseReset=new float[8]; public int[] Shots=new int[8]; public Agent[] Targets=new Agent[8]; public int[] Recoveries=new int[8];
   public GameEntity Deck,Platform,Hull,Visual; public GameEntity[] Bubbles=new GameEntity[2]; public float[] BubbleYaw=new float[2],BubblePitch=new float[2]; public float BubbleClock; public float[] NextLos=new float[8]; public Agent[] LosTarget=new Agent[8]; public bool[] CachedLos=new bool[8]; public List<SoundEvent> BubbleSounds=new List<SoundEvent>(); public LaatCrewMachine Machine; public LaatGunnerStation[] Stations=new LaatGunnerStation[8]; public bool Released; public Vec3 Home; public float FlightOffset; public float LastMotionTime; public int DriftCount; public float[] NextRecovery=new float[8]; public float[] DriftSince=new float[8]; public bool[] ScriptedCarry=new bool[8]; public float[] AnchorError=new float[8];
   public MatrixFrame Frame;
   public float SpawnAt,NextTick,NextLog;
   public bool Ready,Failed; public bool FlightStarted; public OrderType LastOrder; public bool[] ClearShot=new bool[8]; public bool[] WasBlocked=new bool[8]; public float[] AimDot=new float[8]; public int[] Blocked=new int[8];
  }
  Vec2 FormationOffset(Ship s){
   Vec2 sum=Vec2.Zero;int count=0;
   foreach(var other in ships)if(!other.Released&&other.Pilot!=null&&other.Pilot.Formation==s.Pilot.Formation){sum+=other.Home.AsVec2;count++;}
   return count>0?s.Home.AsVec2-sum*(1f/count):Vec2.Zero;
  }
  bool SafeShipStep(Ship s,Vec2 next){
   foreach(var other in ships){
    if(other==s||other.Released||other.Failed)continue;
    var p=other.Frame.origin.AsVec2;
    if(!FlightSpacing.SafeStep((s.Frame.origin.AsVec2-p).LengthSquared,(next-p).LengthSquared))return false;
   }return true;
  }
  bool SpawnClear(Vec2 p){
   if(!Mission.IsPositionInsideBoundaries(p))return false;
   foreach(var other in ships)if(!other.Released&&(other.Frame.origin.AsVec2-p).LengthSquared<FlightSpacing.Separation*FlightSpacing.Separation)return false;
   return true;
  }
  void CleanupStep(string label,Action step){try{step();}catch(Exception e){Log("shutdown "+label+": "+e.Message);}}
  void DetachForEnd(Agent a){
   if(a==null||!a.IsActive())return;
   var input=a.GetComponent<GunnerInput>();
   if(input!=null){input.AttackHeld=false;input.Target=null;input.Restrained=false;}
   CleanupStep("agent callback",()=>a.SetHasOnAiInputSetCallback(false));
   CleanupStep("agent attach",()=>a.SetForceAttachedEntity(WeakGameEntity.Invalid));
   CleanupStep("agent target",()=>a.ClearTargetFrame());
   CleanupStep("agent gravity",()=>a.SetExcludedFromGravity(false,false));
   CleanupStep("agent physics",()=>a.SetIsPhysicsForceClosed(false));
  }
  public void PrepareShutdown(){
   if(ending)return;ending=true;disabled=true;queued.Clear();CloseRadioHud();CleanupStep("radio marker",HideRadioMarker);
   Log("shutdown begin "+ships.Count);
   foreach(var s in ships){
    s.Released=true;
    CleanupStep("audio",()=>s.Engine.Stop()); HideBubbles(s);
    for(int i=0;i<CrewCount(s);i++){
     int slot=i;
     if(s.Stations[slot]!=null)CleanupStep("station",()=>s.Stations[slot].ForgetOccupant());
     DetachForEnd(s.Crew[slot]);
    }
    DetachForEnd(s.Cockpit);DetachForEnd(s.Pilot);DetachForEnd(s.Mount);
    if(s.Deck!=null)CleanupStep("deck",()=>s.Deck.SetPhysicsState(false,false));
    if(s.Hull!=null)CleanupStep("hull",()=>s.Hull.SetPhysicsState(false,false));
   }
   // No native skirmish cache remains.
   Log("shutdown complete");
  }
  void Log(string s){if(s.StartsWith("anchor=")||s.Contains(" native shot gunner ")||s.Contains(" lower="))return;Debug.Print("[Gunships V11.7 Radio] "+s);}
  void Say(string s){Log(s);InformationManager.DisplayMessage(new InformationMessage("[Gunships V11.7 Radio] "+s));}
  public override void OnAgentBuild(Agent agent,Banner banner){
   base.OnAgentBuild(agent,banner);
   if(agent!=null&&agent.IsHuman&&agent.Character!=null&&VehicleProfile.IsPilot(agent.Character.StringId)&&!seen.Contains(agent.Index)){
    seen.Add(agent.Index);queued.Add(agent);
   }
  }
  Agent SpawnOne(BasicCharacterObject c,Equipment e,Team team,IBattleCombatant combatant,Vec3 pos,Vec2 dir,string role,bool radioOrigin=false){
   Log("spawn "+role+" at "+pos);
   IAgentOriginBase origin=radioOrigin?(IAgentOriginBase)new RadioOrigin(c,combatant):new TestOrigin(c,combatant);var build=new AgentBuildData(origin).Team(team).Controller(AgentControllerType.AI).Equipment(e).FixedEquipment(true).InitialPosition(ref pos).InitialDirection(ref dir);
   if(radioOrigin)build.IsReinforcement(true);
   var a=Mission.SpawnAgent(build);
   if(a==null)throw new InvalidOperationException("SpawnAgent returned null: "+role);
   a.WieldInitialWeapons();return a;
  }
  static Vec2 NoseBasis(Vec2 direction){var result=new Vec2(VehicleFacing.LocalForward(direction.x),VehicleFacing.LocalForward(direction.y));if(result.LengthSquared>.00001f)result.Normalize();return result;}
  static void SetVehicleHeading(ref MatrixFrame frame,Vec2 travelHeading){
   var f=NoseBasis(travelHeading);frame.rotation.s=new Vec3(f.y,-f.x,0);frame.rotation.f=new Vec3(f.x,f.y,0);frame.rotation.u=new Vec3(0,0,1);
  }
  Vec3 Point(Ship s,float x,float y,float z){
   var p=new Vec3(x,y,z);return s.Frame.TransformToParent(ref p);
  }
  GameEntity Body(PhysicsShape shape,MatrixFrame frame,string label){
   var material=PhysicsMaterial.GetFromName("stone");
   if(!material.IsValid)throw new InvalidOperationException("stone physics material invalid");
   var e=GameEntity.CreateEmpty(Mission.Scene,false,true,false);
   if(e==null)throw new InvalidOperationException("CreateEmpty returned null");
   e.SetMobility(GameEntity.Mobility.Stationary);
   e.SetGlobalFrame(ref frame,true);
   e.AddPhysics(0f,Vec3.Zero,shape,Vec3.Zero,Vec3.Zero,material,true,0);
   e.AddBodyFlags(BodyFlags.NotDestructible|BodyFlags.TwoSided,false);
   e.SetPhysicsState(true,false);
   Log(label+" resource="+shape.GetName()+" triangles="+shape.TriangleMeshCount()+" flags="+e.BodyFlag);
   return e;
  }
  void Attach(Agent pilot){
   if(pilot==null||!pilot.IsActive()||pilot.MountAgent==null)return;
   var mount=pilot.MountAgent;
   string id=pilot.Character.StringId;var deck=PhysicsShape.GetFromResource(VehicleProfile.Deck(id),true);
   var hull=PhysicsShape.GetFromResource(VehicleProfile.Hull(id),true);
   if(deck==null||hull==null){Say("Missing compiled collision resource; no crew attached.");return;}
   if(deck.TriangleMeshCount()==0||hull.TriangleMeshCount()==0){Say("Collision resources have no triangle geometry.");return;}
   var f=mount.GetMovementDirection();if(f.LengthSquared<.001f)f=new Vec2(0,1);else f.Normalize();
   var frame=MatrixFrame.Identity;
   frame.origin=mount.Position;SetVehicleHeading(ref frame,f);frame.rotation.u=new Vec3(0,0,1);
   var original=frame.origin;var side=new Vec2(f.y,-f.x);
   if(!SpawnClear(original.AsVec2)){
    bool found=false;
    for(int n=1;n<=24&&!found;n++){
     var q=original.AsVec2+side*FlightSpacing.Lane(n);
     if(!SpawnClear(q))continue;
     frame.origin=new Vec3(q.x,q.y,original.z+Mission.Scene.GetTerrainHeight(q,true)-Mission.Scene.GetTerrainHeight(original.AsVec2,true));found=true;
    }
    if(!found){Say("No safe LAAT spawn space");return;}
   }
   frame.origin.z+=VehicleSkirmish.Lift;if(pilot==radioPilot)frame.origin.z+=radioCruiseHeight;
   int lane=0;foreach(var other in ships)if(other.Pilot!=null&&other.Pilot.Team==pilot.Team)lane++;
   var s=new Ship{Radio=pilot==radioPilot,OrbitLane=lane,Pilot=pilot,Mount=mount,Frame=frame,Home=frame.origin,SpawnAt=time+1f,LastMotionTime=time,HoverClock=pilot.Index*.37f};
   var visualMesh=MetaMesh.GetCopy(!s.Radio&&!VehicleProfile.IsSith(id)?"swsc_laat_v3_airframe":VehicleProfile.Visual(id),true,true);
   if(visualMesh==null){Say("Missing independent gunship visual. Import swsc_laat_vehicle_visual first.");return;}
   s.Visual=GameEntity.CreateEmpty(Mission.Scene,false,true,false);s.Visual.SetMobility(GameEntity.Mobility.Dynamic);s.Visual.AddMultiMesh(visualMesh,true);s.Visual.SetGlobalFrame(ref frame,true);
   ships.Add(s); if(!s.Radio&&!VehicleProfile.IsSith(id))CreateBubbles(s);
   if((mount.Position-frame.origin).LengthSquared>.04f)mount.TeleportToPosition(frame.origin);
   Log("vehicle "+pilot.Index+" spawn="+frame.origin);
   pilot.SetIsAIPaused(true);mount.SetMaximumSpeedLimit(0,false);
   mount.SetIsPhysicsForceClosed(true);mount.SetExcludedFromGravity(true,false);
   pilot.SetIsPhysicsForceClosed(true);pilot.SetExcludedFromGravity(true,false);
   pilot.SetMortalityState(Agent.MortalityState.Invulnerable);mount.SetMortalityState(Agent.MortalityState.Invulnerable);
   mount.BaseHealthLimit=s.HullHealth;mount.HealthLimit=s.HullHealth;mount.Health=s.HullHealth;s.TravelDirection=f;
   pilot.SetRidingOrder(RidingOrder.RidingOrderEnum.Mount);
   pilot.AgentVisuals.GetEntity().SetVisibilityExcludeParents(false);mount.AgentVisuals.GetEntity().SetVisibilityExcludeParents(false);
   s.Deck=Body(deck,frame,"deck");
   s.Hull=Body(hull,frame,"hull");
   s.Platform=GameEntity.Instantiate(Mission.Scene,s.Radio?"swsc_laat_radio_platform":VehicleProfile.Platform(id),frame,true);
   if(s.Platform==null)throw new InvalidOperationException("LAAT platform prefab missing");
   s.Machine=s.Platform.GetFirstScriptOfType<LaatCrewMachine>();
   if(s.Machine==null||s.Machine.StandingPoints.Count!=CrewCount(s))throw new InvalidOperationException("Vehicle platform seat count mismatch");
   // Keep prefab root enabled; marker meshes use editor-only visibility.
   Log("platform physics separate from standing points; deck flags="+s.Deck.BodyFlag);
   // Associate each native seat with the exact slot, independent of prefab child enumeration order.
   var used=new HashSet<StandingPoint>();
   for(int i=0;i<CrewCount(s);i++){
    var p=Point(s,Seats(s)[i].X,Seats(s)[i].Y,1.704f);
    LaatGunnerStation best=null;float dist=100f;
    foreach(var sp in s.Machine.StandingPoints){var seat=sp as LaatGunnerStation;if(seat==null||used.Contains(seat))continue;float dd=(seat.GameEntity.GlobalPosition-p).LengthSquared;if(dd<dist){dist=dd;best=seat;}}
    if(best==null||dist>.04f)throw new InvalidOperationException("Seat coordinates mismatch "+i+" distance="+dist);
    used.Add(best);s.Stations[i]=best;
   }
   Say("Native standing-point platform instantiated; "+CrewCount(s)+" seats located.");
  }
  void SpawnCrew(Ship s){
   // Separate raw physics ray and native agent ground-height validation. Do
   // not create a single gunner unless all 4 positions meet the gate.
   bool ok=true;
   foreach(var slot in Seats(s)){
    var p=Point(s,slot.X,slot.Y,1.704f);
    var start=p+new Vec3(0,0,.55f);var end=p-new Vec3(0,0,.65f);
    float dist;WeakGameEntity entity;
    bool hit=Mission.Scene.RayCastForClosestEntityOrTerrain(start,end,out dist,out entity,0f,BodyFlags.None);
    float h=Mission.Scene.GetGroundHeightAtPosition(start,BodyFlags.CommonCollisionExcludeFlagsForAgent);
    Log("deck check: expected="+p.z+" ray="+hit+" distance="+dist+" agentGround="+h);
    if(!hit||Math.Abs(dist-.566f)>.22f||Math.Abs(h-p.z)>.22f)ok=false;
   }
   if(!ok){s.Failed=true;Say("Deck failed native collision checks. Gunners deliberately not spawned.");return;}
   if(!s.Radio&&Mission.AllAgents.Count+CrewCount(s)+1>=DefaultBattleMissionAgentSpawnLogic.MaxNumberOfAgentsForMission){s.Failed=true;Say("Insufficient agent capacity for gunship crew.");return;} CrewRestraints.Install();VehicleDamage.Install();
   if(s.Radio&&!RadioCapacity()){s.Failed=true;RadioSay("Agent capacity changed before boarding; sortie aborted.");return;}
   var gun=MBObjectManager.Instance.GetObject<BasicCharacterObject>(s.Radio?radioSettings.PassengerTroop:VehicleProfile.Gunner(s.Pilot.Character.StringId));
   if(gun==null||s.Pilot.Origin==null||s.Pilot.Origin.BattleCombatant==null){s.Failed=true;Say("No valid gunner or battle combatant.");return;}
   for(int i=0;i<CrewCount(s);i++){
    var slot=Seats(s)[i];var p=Point(s,slot.X,slot.Y,slot.Z+.1f);
    var d=s.Frame.rotation.s.AsVec2*(slot.X>0?1f:-1f);
    var a=SpawnOne(gun,new Equipment(gun.FirstBattleEquipment),s.Pilot.Team,s.Pilot.Origin.BattleCombatant,p,d,"gunner "+i,s.Radio);
    s.Crew[i]=a;s.RadioCrewFlags[i]=a.GetAgentFlags();
    a.SetMaximumSpeedLimit(0f,false); a.SetAgentFlags(a.GetAgentFlags()&~(AgentFlag.CanRide|AgentFlag.CanRetreat|AgentFlag.CanWander|AgentFlag.CanGetScared));
    a.SetFiringOrder(FiringOrder.RangedWeaponUsageOrderEnum.FireAtWill);
    a.TryToWieldWeaponInSlot(EquipmentIndex.Weapon0,Agent.WeaponWieldActionType.Instant,true);
    a.SetAutomaticTargetSelection(true);
    a.ResetEnemyCaches();a.ForceAiBehaviorSelection(); var control=new GunnerInput(a);a.AddComponent(control);a.SetHasOnAiInputSetCallback(true);s.Inputs[i]=control;s.Phase[i]=time+i*.13f;control.Restrained=true; control.Bubble=!s.Radio&&!VehicleProfile.IsSith(s.Pilot.Character.StringId)&&(i==0||i==2); if(control.Bubble)a.AgentVisuals.GetEntity().SetVisibilityExcludeParents(false);
    s.Stations[i].OnUse(a,-1);
    // Bind once at the floor. No world-space target frame or periodic snapping while attached.
    a.ClearTargetFrame();a.TeleportToPosition(Point(s,slot.X,slot.Y,1.704f));
    a.SetForceAttachedEntity(s.Deck.WeakEntity);a.SetExcludedFromGravity(true,false);
    Log("carrier "+i+" parent="+a.IsAgentParentEntitySameAs(s.Deck));
    Log("seat "+i+" nativeOccupant="+(s.Stations[i].MovingAgent==a));
    Log("gunner "+i+" actual="+a.Position+" target="+p+" weapon="+a.GetPrimaryWieldedItemIndex());
   }
   SpawnCockpit(s);
   s.FlightOffset=s.Home.z-Mission.Scene.GetTerrainHeight(s.Home.AsVec2,true);if(s.Radio){s.FlightOffset-=radioCruiseHeight;radioApproachDistance=(s.Home.AsVec2-radioGoal).Length;}s.LastMotionTime=time;s.Ready=true;Say(s.Radio?"Radio transport loaded with six passengers.":"Gunship deployed with "+CrewCount(s)+" gunners. Command its formation normally.");
  }
  void SpawnCockpit(Ship s){
   try{
    var c=MBObjectManager.Instance.GetObject<BasicCharacterObject>(VehicleProfile.Cockpit(s.Pilot.Character.StringId));
    if(c==null){Log("cockpit pilot definition missing");return;}
    var seat=VehicleProfile.CockpitSeat(s.Pilot.Character.StringId);var p=Point(s,seat.X,seat.Y,seat.Z);
    var facing=NoseBasis(s.Frame.rotation.f.AsVec2);
    var a=SpawnOne(c,new Equipment(c.FirstBattleEquipment),s.Pilot.Team,s.Pilot.Origin.BattleCombatant,p,facing,"cockpit pilot",s.Radio);
    s.Cockpit=a;a.SetDetachableFromFormation(true);if(a.Formation!=null)a.Formation=null;
    a.SetMaximumSpeedLimit(0f,false);a.SetIsAIPaused(true);
    a.SetAgentFlags(a.GetAgentFlags()&~(AgentFlag.CanRide|AgentFlag.CanRetreat|AgentFlag.CanWander|AgentFlag.CanGetScared));
    var control=new GunnerInput(a);control.Restrained=true;a.AddComponent(control);
    a.SetHasOnAiInputSetCallback(true);
    a.SetMortalityState(Agent.MortalityState.Mortal);
    a.ClearTargetFrame();a.SetExcludedFromGravity(true,false);a.TeleportToPosition(p);
    a.SetForceAttachedEntity(s.Deck.WeakEntity);
    var sit=ActionIndexCache.Create("act_sit_1");
    Log("cockpit seated action accepted="+a.SetActionChannel(0,ref sit,true));
    Log("cockpit pilot spawned "+a.Index+" at "+a.Position+" intended="+p);
   }catch(Exception e){Log("cockpit spawn failed: "+e);}
  }
  void CarryCockpit(Ship s){
   var a=s.Cockpit;if(a==null||!a.IsActive())return;
   var seat=VehicleProfile.CockpitSeat(s.Pilot.Character.StringId);var p=Point(s,seat.X,seat.Y,seat.Z);var f=NoseBasis(s.Frame.rotation.f.AsVec2);
   if(!s.CockpitScripted&&(a.Position-p).LengthSquared>.16f){
    if(s.CockpitDriftSince<=0)s.CockpitDriftSince=time;
    else if(time-s.CockpitDriftSince>.30f){
     a.SetForceAttachedEntity(WeakGameEntity.Invalid);a.ClearTargetFrame();s.CockpitScripted=true;Log("cockpit scripted carrier fallback");
    }
   }else if(!s.CockpitScripted)s.CockpitDriftSince=0f;
   if(s.CockpitScripted&&(a.Position-p).LengthSquared>.0004f)a.TeleportToPosition(p);
   a.SetMovementDirection(ref f);a.LookDirection=new Vec3(f.x,f.y,0f);
  }
  public void DamageHull(Agent attacker,GameEntity hit,float rawDamage){
   foreach(var s in ships){
    if(!s.Ready||s.Released||s.PendingLoss||s.Hull==null||s.Pilot==null||s.Pilot.Team==null||attacker.Team==null||!s.Pilot.Team.IsEnemyOf(attacker.Team))continue;
    if(hit.WeakEntity!=s.Hull.WeakEntity&&(s.Deck==null||hit.WeakEntity!=s.Deck.WeakEntity))continue;
    if(float.IsNaN(rawDamage)||float.IsInfinity(rawDamage))return;
    float damage=rawDamage<=0f?20f:Math.Max(1f,Math.Min(250f,rawDamage));s.HullHealth=Math.Max(0f,s.HullHealth-damage);s.LastAttacker=attacker;
    if(s.Mount!=null&&s.Mount.IsActive())s.Mount.Health=Math.Max(1f,s.HullHealth);
    Log("hostile hull impact "+damage+" remaining="+s.HullHealth);
    if(s.HullHealth<=0)s.PendingLoss=true;
    return;
   }
  }
  void KillProxy(Agent a,Agent attacker){
   if(a==null||!a.IsActive())return;
   a.SetMortalityState(Agent.MortalityState.Mortal);
   var blow=new Blow(attacker==null?-1:attacker.Index);blow.InflictedDamage=10000;blow.GlobalPosition=a.Position;
   a.Die(blow,Agent.KillInfo.Invalid);
  }
  public override void OnAgentRemoved(Agent affectedAgent,Agent affectorAgent,AgentState agentState,KillingBlow blow){
   base.OnAgentRemoved(affectedAgent,affectorAgent,agentState,blow);
   foreach(var s in ships)if(!s.Released&&s.Cockpit==affectedAgent&&(agentState==AgentState.Killed||agentState==AgentState.Unconscious)){s.PendingLoss=true;s.LastAttacker=affectorAgent;Log("cockpit pilot lost");}
  }
  bool HasClearShot(Agent a,Agent target,bool muzzleCheck){
   if(a==null||target==null||!target.IsActive())return false;
   Vec3 end=target.GetChestGlobalPosition();
   var bubble=a.GetComponent<GunnerInput>();Vec3 eye=bubble!=null&&bubble.Bubble?bubble.BubbleMuzzle:a.GetEyeGlobalPosition();
   Vec3 direction=end-eye;if(direction.LengthSquared<.25f)return false;
   Vec3 start=eye+direction.NormalizedCopy()*.08f;
   // Exclude agent-only retention barriers, not the physical hull or terrain.
   float hitDist;WeakGameEntity hit;
   var flags=BodyFlags.CommonCollisionExcludeFlagsForMissile|BodyFlags.AgentOnly;
   if(Mission.Scene.RayCastForClosestEntityOrTerrain(start,end,out hitDist,out hit,.015f,flags)&&hitDist<(end-start).Length-.08f)return false;
   if(muzzleCheck){
    var weapon=a.GetWeaponEntityFromEquipmentSlot(EquipmentIndex.Weapon0);
    if(!weapon.IsValid)return false;
    var frame=weapon.GetGlobalFrame();
    var local=new Vec3(.006924f,.035580f,.861425f);
    var tip=frame.TransformToParent(ref local);
    var barrel=tip-frame.origin;
    // Require a clear path along the barrel and from its muzzle to the enemy.
    if(barrel.LengthSquared<.01f||barrel.LengthSquared>4f)return false;
    if(Mission.Scene.RayCastForClosestEntityOrTerrain(frame.origin,tip,out hitDist,out hit,.015f,flags)&&hitDist<barrel.Length-.025f)return false;
    start=tip;
    if(Mission.Scene.RayCastForClosestEntityOrTerrain(start,end,out hitDist,out hit,.015f,flags)&&hitDist<(end-start).Length-.08f)return false;
   }
   float agentDistance;
   var first=Mission.RayCastForClosestAgent(start,end,a.Index,.04f,out agentDistance);
   return first==null||first==target||(first.Team!=null&&a.Team!=null&&a.Team.IsEnemyOf(first.Team));
  }
  Agent NearestEnemy(Ship s){
   Agent best=null;float ds=1000000f;
   foreach(var a in Mission.Agents){
    if(a==null||!a.IsActive()||!a.IsHuman||a.Team==null||s.Pilot.Team==null||!s.Pilot.Team.IsEnemyOf(a.Team))continue;
    var v=a.Position-s.Frame.origin;float n=v.AsVec2.LengthSquared;if(n<ds){ds=n;best=a;}
   }return best;
  }
  bool SkirmishGoal(Ship s,out Vec2 goal,out Vec2 facing){
   goal=s.Frame.origin.AsVec2;facing=NoseBasis(s.Frame.rotation.f.AsVec2);
   if(!s.OrbitActive){
    s.OrbitActive=true;s.OrbitSide=1;s.OrbitNext=0f;s.OrbitReverseAt=0f;s.OrbitTarget=null;s.OrbitValid=false;
    Log("vehicle skirmish lane="+s.OrbitLane+" radius="+VehicleSkirmish.Radius(s.OrbitLane));
   }
   if(time>=s.OrbitNext){
    s.OrbitNext=time+.5f;
    if(s.OrbitTarget==null||!s.OrbitTarget.IsActive()){
     s.OrbitTarget=NearestEnemy(s);
    }
    var target=s.OrbitTarget;
    if(target==null){s.OrbitValid=false;return false;}
    var center=target.Position.AsVec2;
    var formation=target.Formation;
    if(formation!=null&&formation.CountOfUnits>0)center=formation.CachedMedianPosition.AsVec2;
    if(!s.OrbitValid){s.OrbitCenter=center;s.OrbitValid=true;}
    else s.OrbitCenter+=(center-s.OrbitCenter)*.25f;
   }
   if(!s.OrbitValid)return false;
   var radial=goal-s.OrbitCenter;float dx,dy;
   VehicleSkirmish.Heading(radial.x,radial.y,VehicleSkirmish.Radius(s.OrbitLane),s.OrbitSide,out dx,out dy);
   var dir=new Vec2(dx,dy);var next=goal+dir*16f;
   if(!Mission.IsPositionInsideBoundaries(next)){
    if(time>=s.OrbitReverseAt){
     VehicleSkirmish.Heading(radial.x,radial.y,VehicleSkirmish.Radius(s.OrbitLane),-s.OrbitSide,out dx,out dy);
     var reverse=new Vec2(dx,dy);
     if(Mission.IsPositionInsideBoundaries(goal+reverse*16f)){s.OrbitSide=-s.OrbitSide;s.OrbitReverseAt=time+8f;dir=reverse;next=goal+dir*16f;}
    }
    if(!Mission.IsPositionInsideBoundaries(next)){
     dir=s.OrbitCenter-goal;if(dir.LengthSquared<.01f)return false;dir.Normalize();
     next=goal+dir*8f;if(!Mission.IsPositionInsideBoundaries(next))return false;
    }
   }
   goal=next;facing=dir;s.FlightStarted=true;return true;
  }
  bool FlightGoal(Ship s,out Vec2 goal,out Vec2 facing){
   goal=s.Frame.origin.AsVec2;facing=NoseBasis(s.Frame.rotation.f.AsVec2);
   if(s.Radio){if(radio.Phase==RadioPhase.Outbound&&radioLandingTiming.HoldDeparture(time))return false;goal=radio.Phase==RadioPhase.Outbound?radioExit:radioGoal;var delta=goal-s.Frame.origin.AsVec2;if(delta.LengthSquared>4f){delta.Normalize();facing=delta;}else facing=radioHeading;return true;}
   var form=s.Pilot.Formation;
   if(form==null||OrderField==null)return false;
   var order=(MovementOrder)OrderField.GetValue(form);var type=order.OrderType;
   if(type!=s.LastOrder){Log("formation order "+type);s.LastOrder=type;}
   if(type!=OrderType.Charge&&type!=OrderType.ChargeWithTarget&&type!=OrderType.Advance)s.OrbitActive=false;
   if(type==OrderType.None||type==OrderType.StandYourGround)return false;
   if(type==OrderType.Charge||type==OrderType.ChargeWithTarget||type==OrderType.Advance){
    return SkirmishGoal(s,out goal,out facing);
   }else if(type==OrderType.FollowMe){
    var p=Mission.MainAgent;if(p==null||!p.IsActive())return false;
    var dir=p.GetMovementDirection();if(dir.LengthSquared<.001f)dir=facing;else dir.Normalize();
    goal=p.Position.AsVec2-dir*12f+FormationOffset(s);facing=dir;
   }else{
    if(!form.OrderPositionIsValid)return false;
    goal=form.OrderPosition+FormationOffset(s);
    var delta=goal-s.Frame.origin.AsVec2;if(delta.LengthSquared>4f){delta.Normalize();facing=delta;}
    else if(form.Direction.LengthSquared>.01f)facing=form.Direction;
   }
   if(!Mission.IsPositionInsideBoundaries(goal))return false;
   if((goal-s.Frame.origin.AsVec2).LengthSquared>4f||type==OrderType.Charge||type==OrderType.ChargeWithTarget||type==OrderType.FollowMe)s.FlightStarted=true;
   return s.FlightStarted;
  }
  void MoveShip(Ship s,float elapsed){
   if(s.Released||s.PendingLoss||s.Failed||!s.Ready||s.Mount==null||!s.Mount.IsActive()||s.Pilot==null||!s.Pilot.IsActive()||s.Pilot.MountAgent!=s.Mount)return;
   // Independent kinematic authority; never read back mount position into the platform.
   float dt=Math.Min(.05f,Math.Max(0f,elapsed));
   Vec2 goal,heading;bool move=FlightGoal(s,out goal,out heading);
   {
    var next=s.Frame.origin;var delta=goal-next.AsVec2;float distance=delta.Length;
    float targetSpeed=0f;
    var nose=NoseBasis(s.Frame.rotation.f.AsVec2);
    if(move&&distance>2f){
     delta.Normalize();
     float align=nose.x*delta.x+nose.y*delta.y;
     targetSpeed=Math.Min(FlightPolish.MaxSpeed,(float)Math.Sqrt(2f*FlightPolish.Braking*(distance-2f)))*FlightSpacing.TurnSpeed(align);
     if(s.Radio&&radio.Phase==RadioPhase.Inbound)targetSpeed=Math.Min(targetSpeed,RadioLandingTiming.ApproachSpeed(distance,radioApproachDistance));
    }
    s.TravelDirection=nose;
    float previousSpeed=s.Speed;s.Speed=FlightPolish.Speed(s.Speed,targetSpeed,dt);
    float stepLength=s.Speed*dt;if(move)stepLength=Math.Min(stepLength,Math.Max(0f,distance-2f));
    var xy=next.AsVec2+s.TravelDirection*stepLength;
    if(Mission.IsPositionInsideBoundaries(xy)&&SafeShipStep(s,xy)){next.x=xy.x;next.y=xy.y;}else{s.Speed=0f;targetSpeed=0f;}
    s.HoverClock+=dt;
    s.Engine.Tick(Mission.Scene,next+new Vec3(0,0,3f),new Vec3(s.TravelDirection.x*s.Speed,s.TravelDirection.y*s.Speed,0f),s.Speed,targetSpeed,s.HoverClock);
    float terrain=Mission.Scene.GetTerrainHeight(next.AsVec2,true);
    if(!float.IsNaN(terrain)&&!float.IsInfinity(terrain)){
     float desired=terrain+s.FlightOffset+FlightPolish.Bob(s.HoverClock,s.Speed)+FlightAltitude.Extra(time-s.LastMotionTime,s.Radio);if(s.Radio){bool leaving=radio.Phase==RadioPhase.Outbound;float h=RadioEntry.PathHeight((next.AsVec2-(leaving?radioExit:radioGoal)).Length,leaving?radioExitDistance:radioApproachDistance,radioDepartHeight,leaving,radioCruiseHeight);desired=terrain+s.FlightOffset+h+FlightPolish.Bob(s.HoverClock,s.Speed)*.15f*(h/radioCruiseHeight);}
     next.z=desired;
     var yaw=NoseBasis(s.Frame.rotation.f.AsVec2);
     bool steering=move&&heading.LengthSquared>.01f;float error=0f;
     if(steering){
      heading.Normalize();error=(float)Math.Atan2(yaw.x*heading.y-yaw.y*heading.x,yaw.x*heading.x+yaw.y*heading.y);
     }
     float angle=FlightSteering.Step(ref s.YawRate,error,s.Speed,dt,steering);
     float turnRate=dt>.00001f?angle/dt:0f;
     if(Math.Abs(angle)>.000001f){
      float c=(float)Math.Cos(angle),sn=(float)Math.Sin(angle);
      yaw=new Vec2(yaw.x*c-yaw.y*sn,yaw.x*sn+yaw.y*c);
      var f=yaw;s.Mount.SetMovementDirection(ref f);s.Pilot.SetMovementDirection(ref f);
     }
     // Reset the level yaw basis each frame so pitch and roll never accumulate.
     SetVehicleHeading(ref s.Frame,yaw);
     float accel=dt>.00001f?(s.Speed-previousSpeed)/dt:0f;
     s.FlightPitch=FlightPolish.Smooth(s.FlightPitch,FlightPolish.Pitch(s.HoverClock,s.Speed,accel),dt);
     s.FlightBank=FlightPolish.Smooth(s.FlightBank,FlightPolish.Bank(s.HoverClock,s.Speed,turnRate),dt);
     s.Frame.rotation.RotateAboutSide(s.FlightPitch);s.Frame.rotation.RotateAboutForward(s.FlightBank);
     s.Frame.origin=next;var frame=s.Frame;
     s.Visual.SetGlobalFrame(ref frame,false);s.Deck.SetGlobalFrame(ref frame,false);s.Hull.SetGlobalFrame(ref frame,false);s.Platform.SetGlobalFrame(ref frame,false);
    }
   }
   // The hidden mount is only the formation/health proxy. It cannot determine visible altitude.
   var mountError=s.Mount.Position.AsVec2-s.Frame.origin.AsVec2;
   if(mountError.LengthSquared>.16f){
    s.Mount.TeleportToPosition(s.Frame.origin);s.DriftCount++;
   }
   CarryCockpit(s);
   // Fallback is exclusive: if native attachment was demonstrably ineffective,
   // carry that passenger once per simulation step, never on a 5Hz correction timer.
   for(int i=0;i<CrewCount(s);i++){
    var a=s.Crew[i];if(a==null||!a.IsActive()||!s.ScriptedCarry[i])continue;
    var slot=Seats(s)[i];var anchor=Point(s,slot.X,slot.Y,1.704f);
    if((a.Position-anchor).LengthSquared>.0004f)a.TeleportToPosition(anchor);
   }
  }
  public override void OnPreMissionTick(float dt){
   base.OnPreMissionTick(dt);
   if(disabled||Mission.Mode!=MissionMode.Battle)return;if(Mission.MissionEnded||Mission.IsMissionEnding){PrepareShutdown();return;}
   try{foreach(var s in ships)MoveShip(s,dt);}
   catch(Exception e){disabled=true;Say("Transport stopped: "+e.Message);Log(e.ToString());}
  }

  static float ClampBubble(float x,float lo,float hi){return Math.Max(lo,Math.Min(hi,x));}
  void CreateBubbles(Ship s){
   for(int b=0;b<2;b++){
    string n=b==0?"swsc_laat_v3_port":"swsc_laat_v3_starboard";
    var mm=MetaMesh.GetCopy(n,true,true);if(mm==null)throw new InvalidOperationException("Missing bubble visual "+n);
    var e=GameEntity.CreateEmpty(Mission.Scene,false,true,false);e.SetMobility(GameEntity.Mobility.Dynamic);e.AddMultiMesh(mm,true);s.Bubbles[b]=e;
   }
   UpdateBubbles(s);
  }
  void HideBubbles(Ship s){
   foreach(var b in s.Bubbles)if(b!=null)CleanupStep("bubble visual",()=>b.SetVisibilityExcludeParents(false));
   foreach(var sound in s.BubbleSounds)try{if(sound.IsValid){sound.Stop();sound.Release();}}catch{}
   s.BubbleSounds.Clear();
  }
  void PlayBubbleSound(Ship s,Vec3 p){
   try{int id=SoundEvent.GetEventIdFromString("swsc/laat/bubble_fire");if(id<0)return;var snd=SoundEvent.CreateEvent(id,Mission.Scene);if(snd!=null&&snd.IsValid){if(snd.PlayInPosition(p))s.BubbleSounds.Add(snd);else snd.Release();}}catch(Exception e){Log("bubble audio: "+e.Message);}
  }
  bool BubbleInArc(Ship s,int i,Agent target){
   float sign=i==0?1f:-1f;var v=target.GetChestGlobalPosition()-Point(s,sign*3.121f,-3.459f,2.460f);
   float x=Vec3.DotProduct(v,s.Frame.rotation.s),y=Vec3.DotProduct(v,s.Frame.rotation.f),z=Vec3.DotProduct(v,s.Frame.rotation.u);
   double yaw=Math.Atan2(y,x)-Math.Atan2(-.158825f,sign*.780125f);
   while(yaw>Math.PI)yaw-=2*Math.PI;while(yaw<-Math.PI)yaw+=2*Math.PI;
   double pitch=Math.Atan2(z,Math.Sqrt(x*x+y*y))*180/Math.PI;
   return Math.Abs(yaw)<=Math.PI/6&&pitch>=-42&&pitch<=15;
  }
  void UpdateBubbles(Ship s){
   if(s.Bubbles[0]==null)return; float dt=ClampBubble(time-s.BubbleClock,0f,.1f);s.BubbleClock=time;
   for(int j=s.BubbleSounds.Count-1;j>=0;j--){var snd=s.BubbleSounds[j];if(snd==null||!snd.IsValid||!snd.IsPlaying()){if(snd!=null&&snd.IsValid)snd.Release();s.BubbleSounds.RemoveAt(j);}}
   for(int b=0;b<2;b++){
    int i=b==0?0:2;float sign=b==0?1f:-1f;
    var ent=s.Bubbles[b];if(ent==null)continue;
    var control=s.Inputs[i];var agent=s.Crew[i];var target=s.Targets[i];
    var center=Point(s,sign*3.121f,-3.459f,2.460f);
    var baseLocal=new Vec3(sign*.780125f,-.158825f,-.076471f);
    float baseYaw=(float)Math.Atan2(baseLocal.y,baseLocal.x),basePitch=(float)Math.Atan2(baseLocal.z,Math.Sqrt(baseLocal.x*baseLocal.x+baseLocal.y*baseLocal.y));
    float yaw=0f,pitch=0f;bool ready=false;
    if(target!=null&&target.IsActive()){
     var v=target.GetChestGlobalPosition()-center;
     float x=Vec3.DotProduct(v,s.Frame.rotation.s),y=Vec3.DotProduct(v,s.Frame.rotation.f),z=Vec3.DotProduct(v,s.Frame.rotation.u);
     float dy=(float)Math.Atan2(y,x)-baseYaw;
     while(dy>Math.PI)dy-=2f*(float)Math.PI;while(dy<-Math.PI)dy+=2f*(float)Math.PI;
     float dp=(float)Math.Atan2(z,Math.Sqrt(x*x+y*y));
     const float rad=(float)Math.PI/180f;
     yaw=ClampBubble(dy,-30f*rad,30f*rad);pitch=ClampBubble(dp,-42f*rad,15f*rad)-basePitch;
     ready=Math.Abs(dy-yaw)<.04f&&Math.Abs(dp-(pitch+basePitch))<.04f;
    }
    float goalYaw=yaw,goalPitch=pitch; float blend=1f-(float)Math.Exp(-5f*dt); const float radians=(float)Math.PI/180f; s.BubbleYaw[b]+=ClampBubble((goalYaw-s.BubbleYaw[b])*blend,-50f*radians*dt,50f*radians*dt);s.BubblePitch[b]+=ClampBubble((goalPitch-s.BubblePitch[b])*blend,-40f*radians*dt,40f*radians*dt); yaw=s.BubbleYaw[b];pitch=s.BubblePitch[b];ready=ready&&Math.Abs(yaw-goalYaw)<.025f&&Math.Abs(pitch-goalPitch)<.025f; var frame=s.Frame;frame.origin=center;
    Vec3 axis=s.Frame.rotation.u;frame.rotation.RotateAboutAnArbitraryVector(ref axis,yaw);
    float angle=baseYaw+yaw;
    Vec3 horiz=s.Frame.rotation.s*(float)Math.Cos(angle)+s.Frame.rotation.f*(float)Math.Sin(angle);
    axis=Vec3.CrossProduct(horiz,s.Frame.rotation.u).NormalizedCopy();
    frame.rotation.RotateAboutAnArbitraryVector(ref axis,pitch);
    ent.SetGlobalFrame(ref frame,false);
    if(control!=null&&control.Bubble){
     var local=baseLocal;var muzzle=frame.TransformToParent(ref local);var dir=(muzzle-center).NormalizedCopy();
     control.BubbleForward=dir;control.BubbleMuzzle=muzzle+dir*.055f;control.BubbleReady=ready&&agent!=null&&agent.IsActive();
     if(agent!=null&&agent.IsActive())agent.AgentVisuals.GetEntity().SetVisibilityExcludeParents(false);
     else ent.SetVisibilityExcludeParents(false);
    }
   }
  }
  void UpdateShip(Ship s){
   if(s.Released)return;
   UpdateBubbles(s);
   if(s.PendingLoss||s.Failed||s.Mount==null||!s.Mount.IsActive()||s.Pilot==null||!s.Pilot.IsActive()||s.Pilot.MountAgent!=s.Mount){
    if(s.Radio){RadioDeparture(s);return;}
    s.Released=true;s.Engine.Stop(); HideBubbles(s);
    for(int i=0;i<CrewCount(s);i++){
     var a=s.Crew[i];var c=s.Inputs[i];if(c==null||!c.Restrained)continue;
     c.Restrained=false;c.AttackHeld=false;c.Target=null;if(s.Stations[i]!=null)s.Stations[i].Release();
     if(a!=null&&a.IsActive()){a.SetMaximumSpeedLimit(-1f,false);if(c.Bubble)a.AgentVisuals.GetEntity().SetVisibilityExcludeParents(true);}
    }
    if(s.Visual!=null)s.Visual.SetVisibilityExcludeParents(false);
    if(s.Deck!=null)s.Deck.SetPhysicsState(false,false);if(s.Hull!=null)s.Hull.SetPhysicsState(false,false);
    if(s.PendingLoss){Say("LAAT destroyed.");try{KillProxy(s.Cockpit,s.LastAttacker);KillProxy(s.Pilot,s.LastAttacker);KillProxy(s.Mount,s.LastAttacker);}catch(Exception e){Log("loss cleanup: "+e);}}
    return;
   }
   if(s.Pilot.AgentVisuals.GetEntity().GetVisibilityExcludeParents())s.Pilot.AgentVisuals.GetEntity().SetVisibilityExcludeParents(false);
   if(s.Mount.AgentVisuals.GetEntity().GetVisibilityExcludeParents())s.Mount.AgentVisuals.GetEntity().SetVisibilityExcludeParents(false);
   if(!s.Ready){if(time>=s.SpawnAt)SpawnCrew(s);return;}
   if(s.Radio&&time>=s.NextLog){s.NextLog=time+2f;Log("radio altitude="+(s.Frame.origin.z-Mission.Scene.GetTerrainHeight(s.Frame.origin.AsVec2,true))+" speed="+s.Speed);}
   if(!s.Radio&&time>=s.NextLog&&time>=s.NextTick)Log("anchor="+s.Frame.origin+" mount="+s.Mount.Position+" driftCorrections="+s.DriftCount+" flight="+s.FlightStarted);
   for(int i=0;i<CrewCount(s);i++){
    var a=s.Crew[i];if(a==null||!a.IsActive()){if(s.Inputs[i]!=null)s.Inputs[i].AttackHeld=false;continue;}
    var slot=Seats(s)[i];var anchor=Point(s,slot.X,slot.Y,1.704f);
    var delta=a.Position-anchor;s.AnchorError[i]=delta.Length;
    if(!s.ScriptedCarry[i]){
     if(s.AnchorError[i]>.35f){
      if(s.DriftSince[i]<=0)s.DriftSince[i]=time;
      else if(time-s.DriftSince[i]>.30f){
       a.SetForceAttachedEntity(WeakGameEntity.Invalid);a.ClearTargetFrame();
       a.TeleportToPosition(anchor);a.SetExcludedFromGravity(true,false);s.ScriptedCarry[i]=true;s.Recoveries[i]++;
       Log("carrier fallback "+i+" error="+s.AnchorError[i]);
      }
     }else s.DriftSince[i]=0;
    }
    var target=s.Targets[i];var control=s.Inputs[i];
    if(control!=null){
     var lowerType=a.GetCurrentActionType(0);
     if((lowerType==Agent.ActionCodeType.Fall||lowerType==Agent.ActionCodeType.Jump||lowerType==Agent.ActionCodeType.JumpStart||lowerType==Agent.ActionCodeType.JumpEnd||lowerType==Agent.ActionCodeType.JumpEndHard)&&time>=s.NextPoseReset[i]){
      a.SetExcludedFromGravity(true,false);var idle=ActionIndexCache.Create("act_idle_unarmed_1");a.SetActionChannel(0,ref idle,true);
      s.NextPoseReset[i]=time+.35f;Log("ship "+s.Pilot.Index+" gunner "+i+" corrected lower-body "+lowerType);
     }
     bool hold=s.Radio||(s.Pilot.Formation!=null&&s.Pilot.Formation.FiringOrder.OrderType==OrderType.HoldFire);
     if(target!=s.LosTarget[i]||time>=s.NextLos[i]){s.LosTarget[i]=target;s.NextLos[i]=time+.10f+i*.009f;s.CachedLos[i]=target!=null&&target.IsActive()&&HasClearShot(a,target,false);} bool clear=!hold&&target!=null&&target.IsActive()&&s.CachedLos[i]&&(!control.Bubble||control.BubbleReady);
     s.ClearShot[i]=clear;control.Target=clear?target:null;
     var weapon=a.WieldedWeapon;
     if(weapon.IsEmpty){control.AttackHeld=false;continue;}
     if(weapon.Ammo<=0){
      control.Target=null;
      var reserve=a.Equipment[EquipmentIndex.Weapon1];int amount=reserve.IsEmpty?0:reserve.Amount;
      if(s.EmptySince[i]<=0)s.EmptySince[i]=time;
      control.AttackHeld=amount>0;
      if(amount>0&&time-s.EmptySince[i]>4f){
       int requested=Math.Min(amount,(int)weapon.MaxAmmo);
       if(requested>0){
        a.SetReloadAmmoInSlot(EquipmentIndex.Weapon0,EquipmentIndex.Weapon1,(short)requested);
        int loaded=a.WieldedWeapon.Ammo;
        if(loaded>0){
         int remaining=a.Equipment[EquipmentIndex.Weapon1].Amount;
         int expected=Math.Max(0,amount-loaded);
         if(remaining>expected)a.SetWeaponAmountInSlot(EquipmentIndex.Weapon1,(short)expected,true);
         var lower=ActionIndexCache.Create("act_swsc_paladin_test_lower");a.SetActionChannel(1,ref lower,true);
         control.AttackHeld=false;s.NextTrigger[i]=time+.65f;
         Log("ship "+s.Pilot.Index+" gunner "+i+" recovered stalled reload, loaded="+loaded+" reserve="+a.Equipment[EquipmentIndex.Weapon1].Amount);
        }
       }
       s.EmptySince[i]=time;
      }
      s.Phase[i]=time;continue;
     }
     if(s.EmptySince[i]>0){s.EmptySince[i]=0f;control.AttackHeld=false;s.NextTrigger[i]=time+.25f;}
     if(!clear){
      a.ResetLookAgent();
      if(control.AttackHeld&&a.GetCurrentActionType(1)==Agent.ActionCodeType.ReadyRanged){
       var lower=ActionIndexCache.Create("act_swsc_paladin_test_lower");a.SetActionChannel(1,ref lower,true);s.Blocked[i]++;
      }
      control.AttackHeld=false;s.Phase[i]=time;
     }else{
      Vec3 aim=(target.GetChestGlobalPosition()-a.GetEyeGlobalPosition()).NormalizedCopy();
      Vec2 gunHeading=aim.AsVec2;if(gunHeading.LengthSquared>.001f){gunHeading.Normalize();a.SetMovementDirection(ref gunHeading);}
      a.SetLookAgent(target);a.LookDirection=aim;
      if(time>=s.NextTrigger[i]){
       if(!control.AttackHeld){control.AttackHeld=true;s.Phase[i]=time;}
       else if(GunnerCycle.Release(clear,a.GetCurrentActionType(1)==Agent.ActionCodeType.ReadyRanged,time-s.Phase[i])){
        control.AttackHeld=false;s.NextTrigger[i]=time+.65f;
       }else if(time-s.Phase[i]>3.5f&&a.GetCurrentActionType(1)!=Agent.ActionCodeType.Reload){
        var lower=ActionIndexCache.Create("act_swsc_paladin_test_lower");a.SetActionChannel(1,ref lower,true);control.AttackHeld=false;s.NextTrigger[i]=time+.3f;s.Blocked[i]++;
       }
      }
     }
    }
   }
   if(s.Radio)return;if(time<s.NextTick)return;s.NextTick=time+.45f;bool report=false;
   for(int i=0;i<CrewCount(s);i++){
    var a=s.Crew[i];if(a==null||!a.IsActive())continue;
    Agent enemy=null;float best=250f*250f;int count=0;var side=s.Frame.rotation.s*(Seats(s)[i].X>0?1f:-1f);
    foreach(var other in Mission.Agents){
     if(other==null||!other.IsActive()||!other.IsHuman||other.Team==null||a.Team==null||!a.Team.IsEnemyOf(other.Team))continue;
     count++;var v=other.Position-a.Position;float ds=v.LengthSquared;
     // Prefer outward targets, but don't make gunners blind to all other enemies.
     float dot=v.x*side.x+v.y*side.y;if(dot<=0)continue;float score=ds;
     if(score<best&&(!s.Inputs[i].Bubble||BubbleInArc(s,i,other))&&HasClearShot(a,other,false)){best=score;enemy=other;}
    }
    if(enemy!=s.Targets[i]){s.Targets[i]=enemy;if(enemy!=null){a.SetTargetAgent(enemy);a.ResetAiWaitBeforeShootFactor();}}
    if(a.GetPrimaryWieldedItemIndex()!=EquipmentIndex.Weapon0)a.TryToWieldWeaponInSlot(EquipmentIndex.Weapon0,Agent.WeaponWieldActionType.Instant,false);
    if(report)Log("ship "+s.Pilot.Index+" gunner "+i+" lower="+a.GetCurrentActionType(0)+" reserve="+a.Equipment[EquipmentIndex.Weapon1].Amount+" pos="+a.Position+" target="+(enemy==null?"none":enemy.Index.ToString())+" enemies="+count+" action="+a.GetCurrentActionType(1)+" ammo="+a.WieldedWeapon.Ammo+" reload="+a.WieldedWeapon.ReloadPhase+" trigger="+s.Inputs[i].AttackHeld+" shots="+s.Shots[i]+" recoveries="+s.Recoveries[i]+" anchorError="+s.AnchorError[i]+" parent="+a.IsAgentParentEntitySameAs(s.Deck)+" scriptedCarry="+s.ScriptedCarry[i]+" clearLOS="+s.ClearShot[i]+" aimDot="+s.AimDot[i]+" blocked="+s.Blocked[i]);
   }
   if(report)s.NextLog=time+2f;
  }
  void ImproveTracer(Agent agent){
   if(agent==null)return;
   try{
    var missiles=Mission.MissilesList;
    for(int i=missiles.Count-1;i>=0;i--){
     var missile=missiles[i];if(missile.ShooterAgent!=agent)continue;
     var w=missile.Weapon;var ammo=w.AmmoWeapon;
     bool red=(!ammo.IsEmpty&&ammo.Item!=null&&ammo.Item.StringId=="swsc_test_red_bolts")||(!w.IsEmpty&&w.Item!=null&&w.Item.StringId=="swsc_test_red_bolts");
     if(!red)return;
     var entity=missile.Entity;if(entity==null)return;
     entity.SetEnforcedMaximumLodLevel(0);entity.SetDoNotCheckVisibility(true);
     return;
    }
   }catch(Exception e){Log("tracer visibility: "+e.Message);}
  }
  public override void OnAgentShootMissile(Agent agent,EquipmentIndex weaponIndex,Vec3 position,Vec3 velocity,Mat3 orientation,bool hasRigidBody,int forcedMissileIndex){
   base.OnAgentShootMissile(agent,weaponIndex,position,velocity,orientation,hasRigidBody,forcedMissileIndex);ImproveTracer(agent);
   foreach(var s in ships)for(int i=0;i<CrewCount(s);i++)if(s.Crew[i]==agent){s.Shots[i]++;s.NextTrigger[i]=time+.65f;s.Inputs[i].AttackHeld=false;if(s.Inputs[i].Bubble)PlayBubbleSound(s,position);Log("ship "+s.Pilot.Index+" native shot gunner "+i+" count="+s.Shots[i]+" velocity="+velocity+" target="+(s.Targets[i]==null?"none":s.Targets[i].Position.ToString())+" aimDot="+s.AimDot[i]);}
  }
  protected override void OnEndMission(){PrepareShutdown();base.OnEndMission();}
  public override void OnMissionTick(float dt){
   base.OnMissionTick(dt);time+=dt;if(disabled||Mission.Mode!=MissionMode.Battle)return;if(Mission.MissionEnded||Mission.IsMissionEnding){PrepareShutdown();return;}
   try{
    try{RadioInput();UpdateRadioMarker();UpdateRadioHud();}catch(Exception e){radio.Finish();radioReadyAt=time+(radioSettings==null?30f:radioSettings.Cooldown);HideRadioMarker();RadioSay("Request failed: "+e.Message);Log(e.ToString());}if(queued.Count>0){var snapshot=queued.ToArray();queued.Clear();foreach(var a in snapshot){if(a!=null&&a.IsActive()&&a.MountAgent!=null)Attach(a);else if(a!=null&&a.IsActive())queued.Add(a);}}
    foreach(var s in ships){UpdateShip(s);RadioProgress(s);}
   }catch(Exception e){disabled=true;Say("Stopped: "+e.Message);Log(e.ToString());}
  }
 }
}










































