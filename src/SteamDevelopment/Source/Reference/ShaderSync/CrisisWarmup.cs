using System;
using System.Linq;
using System.Reflection;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.CustomBattle;
using TaleWorlds.MountAndBlade.CustomBattle.CustomBattle;
namespace SeparatistCrisis.ShaderSync {
 internal sealed class CrisisWarmupManager : CustomGameManager {
  internal static bool Active;
  private BasicCharacterObject Find(string id) { return Game.Current.ObjectManager.GetObject<BasicCharacterObject>(id); }
  private void Add(CustomBattleCombatant army,string id,int count) {
   var troop=Find(id);
   if(troop!=null)army.AddCharacter(troop,count);
   else Debug.Print("[SC Warmup] Skipped missing troop: "+id);
  }
  public override void OnLoadFinished() {
   IsLoaded=true;
   try {
    var clone=Find("republic_clone_trooper");
    var droid=Find("separatist_b1_battle_droid");
    if(clone==null||droid==null||clone.Culture==null||droid.Culture==null)throw new InvalidOperationException("Required warmup troops not loaded.");
    var republic=new CustomBattleCombatant(new TextObject("Republic shader patrol"),clone.Culture,clone.Culture.Banner??new Banner());
    var cis=new CustomBattleCombatant(new TextObject("Separatist shader patrol"),droid.Culture,droid.Culture.Banner??new Banner());
    republic.Side=BattleSideEnum.Attacker;cis.Side=BattleSideEnum.Defender; republic.SetGeneral(clone);cis.SetGeneral(droid); Game.Current.PlayerTroop=clone;
    var cultures=new System.Collections.Generic.HashSet<string>(new[]{"republic","jedi","212_battalion","104_battalion","501_legion","327_star","21_nova","9_assault","91_recon","kamino","separatist","new_mandalorians","neutral_systems","death_watch","hutt","naboo","geonosis","zygerria","nimbus","mountain_bandits","desert_bandits","sea_raiders","forest_bandits","steppe_bandits","looters"},StringComparer.OrdinalIgnoreCase);
    var troops=Game.Current.ObjectManager.GetObjectTypeList<BasicCharacterObject>().Where(t=>t!=null&&t.IsSoldier&&t.Culture!=null&&cultures.Contains(t.Culture.StringId)&&!t.StringId.Contains("_qa_")&&!t.StringId.Contains("template")&&!t.StringId.Contains("_test")).GroupBy(t=>t.StringId).Select(g=>g.First()).ToArray();
    foreach(var t in troops) Add(republic,t.StringId,1);
    if(!troops.Any(t=>t.StringId==clone.StringId)) Add(republic,clone.StringId,1);
    var opponents=troops.Where(t=>t.StringId.StartsWith("separatist_b1_",StringComparison.OrdinalIgnoreCase)).ToArray();
    var opponent=opponents.Length==0?droid:opponents[MBRandom.RandomInt(opponents.Length)];
    cis.SetGeneral(opponent);
    Add(cis,opponent.StringId,1);
    Debug.Print("[SC Warmup] Distinct troop roster: "+troops.Length);
    var data=new CustomBattleData {
     GameTypeStringId=CustomBattleHelper.DefaultBattleGameTypeStringId,SceneId="Alderaan_battlemap_04",SeasonId="summer",TimeOfDay=12f,
     PlayerCharacter=clone,PlayerSideGeneralCharacter=clone,PlayerParty=republic,EnemyParty=cis,
     IsPlayerAttacker=true,IsPlayerGeneral=true,SceneLevel=""
    };
    var helper=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("SeparatistCrisis.Missions.SCCustomBattles",false)).FirstOrDefault(t=>t!=null);
    var start=helper?.GetMethod("StartGame",BindingFlags.Public|BindingFlags.Static,null,new[]{typeof(CustomBattleData)},null);
    if(start==null)throw new MissingMethodException("Separatist Crisis custom battle entry point");
    if(republic.Side==cis.Side||republic.NumberOfAllMembers<=0||cis.NumberOfAllMembers<=0)throw new InvalidOperationException("Warmup requires two populated opposing sides."); Debug.Print("[SC Warmup] Starting opposing armies: "+republic.Side+" "+republic.NumberOfAllMembers+" vs "+cis.Side+" "+cis.NumberOfAllMembers);
    start.Invoke(null,new object[]{data});
   }catch(Exception e) {
    Active=false;Debug.Print("[SC Warmup] Unable to start: "+e);
    InformationManager.DisplayMessage(new InformationMessage("Shader warmup could not start. See game log."));
    base.OnLoadFinished();
   }
  }
 }
 internal sealed class WarmupMonitor : MissionLogic {
  float elapsed,interval; bool seen,notified; int quiet;
  public override void OnMissionTick(float dt) {
   elapsed+=dt;interval+=dt;if(interval<5f)return;interval=0f;
   try {
    int jobs=Utilities.GetNumberOfShaderCompilationsInProgress();
    Debug.Print("[SC Warmup] Seconds="+(int)elapsed+" pending="+jobs);
    if(jobs>0){seen=true;quiet=0;}else quiet++;
    if(!notified && elapsed>=30f && quiet>=3) {
      notified=true;
      InformationManager.DisplayMessage(new InformationMessage(seen?"Shader warmup queue is empty. You may leave this battle.":"No pending shader jobs reported. Move and fire to warm more variants, then leave when ready."));
    }
   }catch(Exception e){Debug.Print("[SC Warmup] Queue query: "+e.Message);}
  }
  protected override void OnEndMission(){CrisisWarmupManager.Active=false;base.OnEndMission();}
 }
}

