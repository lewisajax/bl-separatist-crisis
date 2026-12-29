using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
namespace SCRegionalClones {
 public static class EliteRules {
  internal static readonly string[] B1={"sc_b1_fresh_recruit","separatist_b1_battle_droid","separatist_b1_battle_droid_veteran","separatist_b1_security_droid","separatist_b1_security_droid_veteran","separatist_b1_droid_commander"};
  internal static readonly string[] Watch={"sc_death_watch_recruit","sc_death_watch_volunteer"};
  internal static readonly string[] Mando={"sc_new_mandalorians_recruit","sc_new_mandalorians_volunteer","sc_goal_mando_guard_0","sc_goal_mando_guard_1","sc_goal_mando_guard_2"};
  static readonly Dictionary<string,string[]> ClanLines=new Dictionary<string,string[]> {
   {"separatist_army",new[]{"separatist_b1_battle_droid_enforcer","separatist_b1_grapple_droid"}},
   {"new_mandalorians",new[]{"sc_goal_mando_royal_0","sc_goal_mando_royal_1","sc_goal_mando_royal_2","sc_goal_mando_royal_3","sc_goal_mando_royal_4","sc_goal_mando_royal_5"}}
  };
  static readonly string[] WatchElite={"sc_goal_death_watch_0","sc_goal_death_watch_1","sc_goal_death_watch_2","sc_goal_death_watch_3"};
  static readonly string[] CisElite={"separatist_b1_battle_droid_enforcer","separatist_b1_grapple_droid"};
  internal static string[] Line(Clan clan){
   if(clan==null)return null;
   string[] line;
   if(Logic.Lines.TryGetValue(clan.StringId,out line)||ClanLines.TryGetValue(clan.StringId,out line))return line;
   // Shared culture defaults until dedicated clan troop trees are authored.
   switch(clan.Culture?.StringId){
    case "separatist":return CisElite;
    case "death_watch":return WatchElite;
    case "new_mandalorians":return ClanLines["new_mandalorians"];
    default:return null;
   }
  }
  static readonly Dictionary<string,string[]> AiClanLines=new Dictionary<string,string[]>{
   {"separatist_army",new[]{"separatist_b1_battle_droid_enforcer","separatist_b1_grapple_droid","separatist_b1a_air_battle_droid","separatist_b1a_air_battle_droid_veteran","sw_bx_commando_droid","sc_goal_bx_saboteur","sc_goal_bx_assassin","sc_goal_bx_captain","sc_goal_bx_security","sc_goal_bx_diplomat","sc_goal_bx_scout","sc_goal_bx_scout_veteran"}},
   {"techno_union",new[]{"swsc_b2_damaged","swsc_b2_standard","swsc_b2_super_battle_droid"}},
   {"trade_defence_force",new[]{"separatist_b1_heavy_battle_droid","separatist_b1_heavy_battle_droid_aa","separatist_b1_heavy_battle_droid_veteran"}},
   {"house_vizsla",new[]{"sc_goal_death_watch_2","sc_goal_death_watch_3"}},
   {"house_kryze",new[]{"sc_goal_death_watch_nite_0","sc_goal_death_watch_nite_1"}},
   {"clan_fett",new[]{"sc_hemp_mando_fett","sc_hemp_mando_fettelite"}},
   {"new_mandalorians",new[]{"sc_goal_mando_royal_0","sc_goal_mando_royal_1","sc_goal_mando_royal_2","sc_goal_mando_royal_3","sc_goal_mando_royal_4","sc_goal_mando_royal_5"}}
  };
  internal static string[] AiLine(Clan clan){
   if(clan==null)return null;string[] line;
   return Logic.Lines.TryGetValue(clan.StringId,out line)||AiClanLines.TryGetValue(clan.StringId,out line)?line:null;
  }
  internal static bool AiOwn(Clan clan,CharacterObject troop){
   if(clan==null||troop==null||troop.IsHero)return false;
   if(Logic.Lines.ContainsKey(clan.StringId)&&troop.Culture?.StringId==clan.StringId)return true;
   var line=AiLine(clan);return line!=null&&line.Contains(troop.StringId);
  }
  static string Family(string culture){
   if(culture==null)return null;
   if(culture=="republic"||Logic.Lines.ContainsKey(culture))return "republic";
   if(culture=="separatist")return "separatist";
   if(culture=="death_watch"||culture=="new_mandalorians")return "mandalorian";
   return null;
  }
  internal static bool Allowed(Clan clan,CharacterObject subject){
   if(clan==null||subject==null||subject.IsHero)return true;
   if(AiOwn(clan,subject))return true;
   if(Logic.Lines.ContainsKey(subject.Culture?.StringId??"")||AiClanLines.Values.Any(l=>l.Contains(subject.StringId)))return false;
   string from=Family(clan.Culture?.StringId),to=Family(subject.Culture?.StringId);
   return from==null||to==null||from==to;
  }
  public static bool RecruitGate(MobileParty side1Party,CharacterObject subject,Hero individual){
   if(side1Party==null||side1Party==MobileParty.MainParty||!side1Party.IsLordParty)return true;
   return Allowed(side1Party.LeaderHero?.Clan,subject);
  }
  public static void FilterUpgradeTargets(PartyBase party,object __result){
   if(party?.MobileParty==null||party.MobileParty==MobileParty.MainParty||!party.MobileParty.IsLordParty)return;
   var list=__result as System.Collections.IList;if(list==null)return;
   for(int i=list.Count-1;i>=0;i--){var entry=list[i];if(entry==null)continue;
    var field=entry.GetType().GetField("UpgradeTarget");var target=field?.GetValue(entry) as CharacterObject;
    if(target!=null&&!Allowed(party.LeaderHero?.Clan,target))list.RemoveAt(i);
   }
  }

  internal static string[] Regular(string culture){
   if(culture==null)return null;
   if(culture=="republic"||Logic.Lines.ContainsKey(culture))return Logic.Common;
   if(culture=="separatist")return B1;
   if(culture=="death_watch")return Watch;
   if(culture=="new_mandalorians")return Mando;
   return null;
  }
  internal static string[] SettlementRegular(Settlement s){
   if(s==null)return null;
   return Regular(s.MapFaction?.Culture?.StringId)??Regular(s.Culture?.StringId);
  }
  internal static CharacterObject Recruit(Settlement s){
   if(s==null||!s.IsTown)return null;
   if(Logic.Worlds.TryGetValue(s.StringId,out var worldClan)&&Logic.Lines.TryGetValue(worldClan,out var worldLine))
    return Logic.At(worldLine,1);
   if(s.OwnerClan==null)return null;
   var line=Line(s.OwnerClan);if(line==null)return null;
   return Logic.At(line,1);
  }
  internal static bool Friendly(Settlement s){
   return Recruit(s)!=null && Hero.MainHero!=null && Hero.MainHero.MapFaction!=null && s.MapFaction!=null && (Hero.MainHero.MapFaction==s.MapFaction||(Hero.MainHero.Clan.Kingdom==null&&!Hero.MainHero.MapFaction.IsAtWarWith(s.MapFaction)));
  }
 }
 public sealed class EliteRecruitmentBehavior:CampaignBehaviorBase {
  string saved="";
  Dictionary<string,int> used=new Dictionary<string,int>();
  const string Menu="sc_clan_elite_recruitment";
  const int Capacity=6;
  public override void RegisterEvents(){CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this,Menus);}
  public override void SyncData(IDataStore store){
   if(store.IsSaving)saved=string.Join(";",used.Select(k=>k.Key+"="+k.Value));
   store.SyncData("sc_clan_elite_stock_v1",ref saved);
   if(store.IsLoading){used.Clear();foreach(var e in (saved??"").Split(';')){var a=e.Split('=');int n;if(a.Length==2&&int.TryParse(a[1],out n))used[a[0]]=n;}}
  }
  string Key(Settlement s){return s.StringId+":"+((int)CampaignTime.Now.ToDays/3);}
  int Stock(Settlement s){int n;return used.TryGetValue(Key(s),out n)?Math.Max(0,Capacity-n):Capacity;}
  int Cost(CharacterObject c){return Math.Max(1,Campaign.Current.Models.PartyWageModel.GetTroopRecruitmentCost(c,Hero.MainHero).RoundedResultNumber);}
  void Menus(CampaignGameStarter c){
   c.AddGameMenuOption("town","sc_clan_elites","Recruit Elite Troops",a=>EliteRules.Friendly(Settlement.CurrentSettlement),a=>GameMenu.SwitchToMenu(Menu),false,4);
   c.AddGameMenu(Menu,"Elite recruitment - {SC_ELITE_CLAN}\n{SC_ELITE_TROOP}\nAvailable recruits: {SC_ELITE_STOCK}\nCost per recruit: {SC_ELITE_COST} credits",a=>{
    var s=Settlement.CurrentSettlement;var t=EliteRules.Recruit(s);
    MBTextManager.SetTextVariable("SC_ELITE_CLAN",s?.OwnerClan?.Name??new TextObject("Unavailable"));
    MBTextManager.SetTextVariable("SC_ELITE_TROOP",t?.Name??new TextObject("Unavailable"));
    MBTextManager.SetTextVariable("SC_ELITE_STOCK",s==null?0:Stock(s));
    MBTextManager.SetTextVariable("SC_ELITE_COST",t==null?0:Cost(t));
   });
   c.AddGameMenuOption(Menu,"sc_clan_elite_buy","Recruit one elite troop",a=>{
    var s=Settlement.CurrentSettlement;var t=EliteRules.Recruit(s);var party=MobileParty.MainParty;
    a.IsEnabled=EliteRules.Friendly(s)&&t!=null&&Stock(s)>0&&Hero.MainHero.Gold>=Cost(t)&&party!=null&&party.Party.NumberOfAllMembers<party.Party.PartySizeLimit;
    return true;
   },a=>{
    var s=Settlement.CurrentSettlement;var t=EliteRules.Recruit(s);var party=MobileParty.MainParty;
    if(!EliteRules.Friendly(s)||t==null||Stock(s)<=0||party==null||party.Party.NumberOfAllMembers>=party.Party.PartySizeLimit)return;
    int cost=Cost(t);if(Hero.MainHero.Gold<cost)return;
    int before=party.MemberRoster.GetTroopCount(t);party.MemberRoster.AddToCounts(t,1);if(party.MemberRoster.GetTroopCount(t)!=before+1)return;GiveGoldAction.ApplyBetweenCharacters(Hero.MainHero,null,cost,false);
    string key=Key(s);foreach(var old in used.Keys.Where(x=>x.StartsWith(s.StringId+":")&&x!=key).ToArray())used.Remove(old);int n;used.TryGetValue(key,out n);used[key]=n+1;
    GameMenu.SwitchToMenu(Menu);
   });
   c.AddGameMenuOption(Menu,"sc_clan_elite_back","Back",a=>true,a=>GameMenu.SwitchToMenu(Settlement.CurrentSettlement?.IsCastle==true?"castle":"town"),true);
  }
 }
}


