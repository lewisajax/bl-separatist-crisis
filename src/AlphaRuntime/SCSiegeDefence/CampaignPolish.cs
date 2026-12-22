using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Runtime.CompilerServices;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.Core;
using TaleWorlds.Library;
namespace SCSiegeDefence {
 public sealed class CampaignPolish:CampaignBehaviorBase {
  static readonly ConditionalWeakTable<BannerEditorState,Clan> Targets=new ConditionalWeakTable<BannerEditorState,Clan>();
  static bool IsMand(string id)=>id=="death_watch"||id=="new_mandalorians";
  static bool Ruler()=>Hero.MainHero!=null&&Clan.PlayerClan?.Kingdom?.Leader==Hero.MainHero;
  static bool Allow(Clan c)=>Ruler()&&c!=null&&c.Kingdom==Clan.PlayerClan.Kingdom&&!c.IsEliminated&&c.Leader!=null;
  internal static void Install(){
   var h=new Harmony("separatistcrisis.v16.campaign.polish");
   try {
    var method=AccessTools.DeclaredMethod(typeof(DefaultSettlementLoyaltyModel),"GetSettlementLoyaltyChangeDueToOwnerCulture");
    if(method==null) throw new MissingMethodException("owner culture loyalty");
    h.Patch(method,prefix:new HarmonyMethod(typeof(CampaignPolish),nameof(OwnerCulture)));
    var rules=AccessTools.Method(typeof(BannerEditorVM),"SetClanRelatedRules");
    var clan=AccessTools.Method(typeof(BannerEditorState),"GetClan");
    var character=AccessTools.Method(typeof(BannerEditorState),"GetCharacter");
    if(rules==null||clan==null||character==null) throw new MissingMethodException("banner editor");
    h.Patch(rules,prefix:new HarmonyMethod(typeof(CampaignPolish),nameof(AllowColor)));
    h.Patch(clan,postfix:new HarmonyMethod(typeof(CampaignPolish),nameof(ClanTarget)));
    h.Patch(character,postfix:new HarmonyMethod(typeof(CampaignPolish),nameof(CharacterTarget)));
    
   } catch(Exception e){h.UnpatchAll(h.Id);Log("campaign polish hooks failed: "+e);}
  }
  public static bool OwnerCulture(Town town){
   var a=town?.Settlement?.OwnerClan?.Culture;var b=town?.Settlement?.Culture;
   return a==null||b==null||!IsMand(a.StringId)||!IsMand(b.StringId);
  }
  public static void AllowColor(ref bool canChangeBackgroundColor){if(Clan.PlayerClan!=null)canChangeBackgroundColor=true;}
  public static void ClanTarget(BannerEditorState __instance,ref Clan __result){if(Targets.TryGetValue(__instance,out var c)&&Allow(c))__result=c;}
  public static void CharacterTarget(BannerEditorState __instance,ref CharacterObject __result){if(Targets.TryGetValue(__instance,out var c)&&Allow(c))__result=c.Leader.CharacterObject;}
  public override void SyncData(IDataStore store){}
  public override void RegisterEvents(){
   CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this,Session);

  }
  void Session(CampaignGameStarter starter){
   try{starter.AddGameMenuOption("town","sc_v16_faction_banners","Manage faction clan banners",a=>Ruler(),a=>ChooseClan(),false,-1);}catch(Exception e){Log("banner menu registration: "+e);}
  }
  static void ChooseClan(){
   if(!Ruler())return;
   var items=Clan.PlayerClan.Kingdom.Clans.Where(Allow).Select(c=>new InquiryElement(c,c.Name.ToString(),null)).ToList();
   if(items.Count==0)return;
   MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData("Faction clan banners","Choose a clan in your faction to edit its banner.",items,true,1,1,"Edit banner","Cancel",selected=>{
    if(selected.Count!=1||!(selected[0].Identifier is Clan c)||!Allow(c))return;
    try{var manager=Game.Current.GameStateManager;var state=manager.CreateState<BannerEditorState>();Targets.Add(state,c);manager.PushState(state);}
    catch(Exception e){Log("banner editor open: "+e);}
   },_=>{},isSeachAvailable:true));
  }
  static void Log(string text){
   try{var dir=Path.GetDirectoryName(typeof(CampaignPolish).Assembly.Location);File.AppendAllText(Path.Combine(dir,"sc_campaign_v16.log"),DateTime.UtcNow.ToString("O")+" "+text+Environment.NewLine);}catch{}
  }
 }
}