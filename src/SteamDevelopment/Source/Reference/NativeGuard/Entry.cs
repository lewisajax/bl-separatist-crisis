using TaleWorlds.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;
using TaleWorlds.Library;
namespace SCNativeGuard {
 public sealed class Entry:MBSubModuleBase {
  protected override void OnGameStart(Game game, IGameStarter starter){
   base.OnGameStart(game,starter);
   var campaign=starter as CampaignGameStarter;
   if(campaign!=null)campaign.AddModel(new Longevity());
  }
  public override void OnMissionBehaviorInitialize(Mission m){
   base.OnMissionBehaviorInitialize(m);
   if(GameNetwork.IsMultiplayer)return;
   int n=0;
   foreach(var id in new[]{"sc_force_saber_blue","sc_force_saber_green","sc_force_saber_yellow"}){
    var item=MBObjectManager.Instance.GetObject<ItemObject>(id);
    if(item==null||item.Weapons==null)continue;
    foreach(var usage in item.Weapons){usage.WeaponFlags|=WeaponFlags.CanBlockRanged;n++;}
   }
   if(n>0)m.AddMissionBehavior(new Defense());
   Debug.Print("[SC Native Guard] ranged block usages="+n);
  }
 }
 public sealed class Longevity:DefaultHeroDeathProbabilityCalculationModel {
  public static bool Protected(float age){return age<250f;}
  public override float CalculateHeroDeathProbability(Hero hero){
   return Protected(hero.Age)?0f:base.CalculateHeroDeathProbability(hero);
  }
 }
 public sealed class Defense:MissionLogic {
  public override void OnAgentBuild(Agent a,Banner banner){
   if(a==null||!a.IsHuman||!a.IsAIControlled||a.Character==null)return;
   switch(a.Character.StringId){
    case "sc_jedi_padawan":case "sc_jedi_knight":case "sc_jedi_guardian":
    case "sc_jedi_consular":case "sc_jedi_sentinel":case "sc_jedi_master":break;
    default:return;
   }
   var props=a.AgentDrivenProperties;
   if(props==null)return;
   props.AiUseShieldAgainstEnemyMissileProbability=1f;
   props.AiRaiseShieldDelayTimeBase=0.05f;
   props.AiDefendWithShieldDecisionChanceValue=1f;
   a.UpdateCustomDrivenProperties();
  }
 }
}
