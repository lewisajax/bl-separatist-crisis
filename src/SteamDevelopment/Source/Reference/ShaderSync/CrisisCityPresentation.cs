using System;
using System.Linq;
using System.Collections.Generic;
using HarmonyLib;
using SeparatistCrisis.CampaignSystem;
using SeparatistCrisis.ObjectTypes;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.GameMenus;
using SeparatistCrisis.BountyHunting;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.ScreenSystem;
namespace SeparatistCrisis.ShaderSync {
 internal static class CrisisCityPresentation {
  private static readonly Harmony H=new Harmony("separatistcrisis.citypresentation");
  private static bool bounty,ship,stock;
  internal static void Install(){
   try{
    if(!bounty){
     var push=AccessTools.Method(typeof(GameStateManager),"PushState",new[]{typeof(GameState),typeof(int)});
     H.Patch(push,prefix:new HarmonyMethod(typeof(CrisisCityPresentation),nameof(SimpleBoard)));
     var generate=AccessTools.Method(typeof(BountyHunterBehavior),"GenerateBounty",new[]{typeof(bool)});
     H.Patch(generate,prefix:new HarmonyMethod(typeof(CrisisCityPresentation),nameof(EnsureDefinitions)));
     H.Patch(AccessTools.Method(typeof(BountyHunterBehavior),"OnSessionLaunched"),postfix:new HarmonyMethod(typeof(CrisisCityPresentation),nameof(SeedEmptyBoard)));
     bounty=true;}
    if(!ship){var t=AccessTools.TypeByName("SeparatistCrisis.ShipMenu.ShipThumbnailCache");if(t!=null){
     H.Patch(AccessTools.Method(t,"CreateShipBaseEntity"),postfix:new HarmonyMethod(typeof(CrisisCityPresentation),nameof(FitShip)));ship=true;}}
    if(!stock){var t=AccessTools.TypeByName("SCCity.ShipRepair");if(t!=null){
     H.Patch(AccessTools.Method(t,"Restock"),prefix:new HarmonyMethod(typeof(CrisisCityPresentation),nameof(Restock)));stock=true;}}
    Debug.Print("[SC City UI] Simple bounty board "+bounty+", ship framing "+ship+", stock rules "+stock);
   }catch(Exception e){Debug.Print("[SC City UI] "+e);}
  }
  private static void EnsureDefinitions(){
   try{if(BountyDefinitionRegistry.Definitions.Count==0){BountyDefinitionRegistry.LoadDefinitions();Debug.Print("[SC Bounty] Definitions loaded before generation.");}}
   catch(Exception e){Debug.Print("[SC Bounty] Definition loading failed: "+e.Message);}
  }
  private static void SeedEmptyBoard(BountyHunterBehavior __instance){
   try{
    if(__instance.GetActiveBounties().Any(b=>!b.IsPlayerBounty)||__instance.GetCapturedAwaitingTurnIn().Any())return;
    if(BountyDefinitionRegistry.Definitions.Count==0)return;
    var generate=AccessTools.Method(typeof(BountyHunterBehavior),"GenerateBounty",new[]{typeof(bool)});
    for(int i=0;i<6&&__instance.GetActiveBounties().Count(b=>!b.IsPlayerBounty)<3;i++)generate.Invoke(__instance,new object[]{true});
    Debug.Print("[SC Bounty] Empty board initialized: "+__instance.GetActiveBounties().Count(b=>!b.IsPlayerBounty)+" named contracts.");
   }catch(Exception e){Debug.Print("[SC Bounty] Seed failed: "+e);}
  }
  private static bool SimpleBoard(GameState gameState){
   if(gameState==null||gameState.GetType().FullName!="SeparatistCrisis.BountyHunting.UI.BountyBoardState")return true;
   try{
    if(Settlement.CurrentSettlement!=null&&Settlement.CurrentSettlement.IsTown){
     OpenBountyPopup();
     Debug.Print("[SC Bounty] Opened bounty inquiry popup instead of custom screen.");
    }else InformationManager.DisplayMessage(new InformationMessage("Visit a town to browse bounty contracts."));
   }catch(Exception e){
    Debug.Print("[SC Bounty] Simple board unavailable: "+e);
    InformationManager.DisplayMessage(new InformationMessage("The bounty board is temporarily unavailable. Try Local Patrol Contract."));
   }
   return false;
  }
  private static void OpenBountyPopup(){
   var servicesType=AccessTools.TypeByName("SCCity.Services");
   var services=AccessTools.Field(servicesType,"Instance")?.GetValue(null);
   if(services==null){GameMenu.SwitchToMenu("sc_postings");return;}
   var jobs=TaleWorlds.CampaignSystem.Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>();
   if(jobs==null){ShowEmptyBoard("Bounty service is not available.");return;}
   var valid=AccessTools.Method(servicesType,"Valid");var kind=AccessTools.Method(servicesType,"Kind");var describe=AccessTools.Method(servicesType,"Describe");
   var entries=new List<InquiryElement>();
   foreach(var b in jobs.GetCapturedAwaitingTurnIn().Concat(jobs.GetActiveBounties()).Where(b=>(bool)valid.Invoke(null,new object[]{b})).Take(15)){
    string text=(string)kind.Invoke(null,new object[]{b})+" - "+b.TargetHero.Name+" ("+b.BountyValue+" credits)";
    string hint=(string)describe.Invoke(null,new object[]{b,Settlement.CurrentSettlement.Name.ToString()});
    entries.Add(new InquiryElement(b.TrackerId,text,null,true,hint));
   }
   if(entries.Count==0){ShowEmptyBoard("No named contracts available. Check back later.");return;}
   MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData("Bounty Board","Select a bounty to review its contract.",entries,true,1,1,"Review","Close",selected=>{
     if(selected==null||selected.Count==0)return;
     try{
      var b=jobs.FindBountyByTrackerId(selected[0].Identifier as string);
      if(b==null||!(bool)valid.Invoke(null,new object[]{b})){ShowEmptyBoard("This contract is no longer available.");return;}
      string details=(string)describe.Invoke(null,new object[]{b,Settlement.CurrentSettlement.Name.ToString()});
      bool open=(bool)AccessTools.Property(servicesType,"Open").GetValue(services);
      InformationManager.ShowInquiry(new InquiryData("Bounty Contract",details,true,true,open?"Manage contract":"Accept","Back",()=>{
       try{
        if(open){GameMenu.SwitchToMenu("sc_local_bounty");return;}
        if(Settlement.CurrentSettlement==null||!Settlement.CurrentSettlement.IsTown||!(bool)valid.Invoke(null,new object[]{b}))return;
        AccessTools.Field(servicesType,"preview").SetValue(services,b.TrackerId);
        AccessTools.Method(servicesType,"Take").Invoke(services,new object[]{null});
       }catch(Exception e){Debug.Print("[SC Bounty] Accept fallback: "+e);GameMenu.SwitchToMenu("sc_postings");}
      },()=>OpenBountyPopup()),true);
     }catch(Exception e){Debug.Print("[SC Bounty] Review fallback: "+e);GameMenu.SwitchToMenu("sc_postings");}
   },_=>{},isSeachAvailable:true),true);
  }
  private static void ShowEmptyBoard(string text){
   InformationManager.ShowInquiry(new InquiryData("Bounty Board",text,true,true,"Local Patrol Contract","Close",()=>GameMenu.SwitchToMenu("sc_local_bounty"),()=>{}),true);
  }
  private static ScreenLayer Layer(object screen)=>AccessTools.Field(screen.GetType(),"_gauntletLayer")?.GetValue(screen) as ScreenLayer;
  private static void Focus(object __instance){try{var l=Layer(__instance);if(l!=null){l.IsFocusLayer=true;ScreenManager.TrySetFocus(l);}}catch(Exception e){Debug.Print("[SC Bounty] focus: "+e.Message);}}
  private static void Unfocus(object __instance){try{var l=Layer(__instance);if(l!=null){ScreenManager.TryLoseFocus(l);l.IsFocusLayer=false;}}catch(Exception e){Debug.Print("[SC Bounty] unfocus: "+e.Message);}}
  private static void FitShip(GameEntity __result,ref Camera camera){
   try{
    if(__result==null||camera==null)return;
    var frame=__result.GetGlobalFrame();
    var min=__result.GetBoundingBoxMin();var max=__result.GetBoundingBoxMax();
    var center=frame.TransformToParent((min+max)*0.5f);
    var scale=__result.GetGlobalScale();
    float radius=(max-min).Length*0.5f*Math.Max(Math.Abs(scale.x),Math.Max(Math.Abs(scale.y),Math.Abs(scale.z)));
    if(radius<=0f||float.IsNaN(radius)||float.IsInfinity(radius))return;
    float distance=Math.Max(0.3f,radius*3.9f);
    var cf=camera.Frame;cf.origin=center+cf.rotation.u*distance;camera.Frame=cf;
    camera.SetFovHorizontal(0.95f,512f/360f,0.01f,Math.Max(100f,distance+radius*4f));
    Debug.Print("[SC Shipyard] fitted thumbnail radius "+radius);
   }catch(Exception e){Debug.Print("[SC Shipyard] fit fallback: "+e.Message);}
  }
  private static bool Restock(){
   try{
    var manager=SCCampaign.Current?.CampaignObjectManager;if(manager==null)return false;
    var prototypes=SpaceShip.All.ToList();if(prototypes.Count==0)return false;
    var ordinary=prototypes.Where(p=>p.StringId!="z_wing").ToList();
    var rare=prototypes.FirstOrDefault(p=>p.StringId=="z_wing");if(ordinary.Count==0)return true;
    int added=0;
    foreach(var town in Settlement.All.Where(t=>t.IsTown)){
     if(!manager.SettlementShips.TryGetValue(town,out var ships)){ships=new MBList<SpaceShip>();manager.SettlementShips[town]=ships;}
     var pool=ordinary.Where(p=>p.Culture==null||p.Culture==town.Culture).ToList();if(pool.Count==0)pool=ordinary;
     while(ships.Count<2){
      bool allowRare=rare!=null&&!ships.Any(p=>p.Name?.ToString()==rare.Name?.ToString())&&MBRandom.RandomInt(100)<12;
      var p=allowRare?rare:pool[MBRandom.RandomInt(pool.Count)];
      var copy=SpaceShip.CopyFrom(p);copy.BasePrisonerEscapeChance=p.BasePrisonerEscapeChance;copy.Location=town;ships.Add(copy);added++;
     }
    }
    Debug.Print("[SC Ships] Restocked "+added+" ships, min 2; Z-Wing 12 percent per vacant slot.");
    return false;
   }catch(Exception e){Debug.Print("[SC Ships] Restock failed: "+e.Message);return false;}
  }
 }
}