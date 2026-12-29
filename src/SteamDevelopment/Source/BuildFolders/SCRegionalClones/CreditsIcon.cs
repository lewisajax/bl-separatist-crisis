using System;
using System.Collections.Generic;
using HarmonyLib;
using TD = TaleWorlds.TwoDimension;
namespace SCRegionalClones {
 internal static class CreditsIcon {
  static readonly HashSet<string> names=new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
   @"General\Icons\Coin@2x", @"SPGeneral\InventoryPartyExtension\Extension\gold_icon",
   @"Inventory\icon_gold", @"Barter\Gold"
  };
  static readonly Dictionary<string,TD.Sprite> cache=new Dictionary<string,TD.Sprite>();
  internal static void Install() {
   try {
    var m=AccessTools.Method(typeof(TD.SpriteData),"GetSprite",new[]{typeof(string)});
    if(m!=null)new Harmony("sc.regionalclones.credits").Patch(m,postfix:new HarmonyMethod(typeof(CreditsIcon),nameof(Replace)));
   } catch {}
  }
  public static void Replace(string __0,ref TD.Sprite __result) {
   if(__result==null||__0==null||!names.Contains(__0.Replace('/','\\')))return;
   try {
    var key=__0+"|"+__result.Width+"|"+__result.Height;
    if(!cache.TryGetValue(key,out var icon)) {
     var art=HudArt.Load("credits","Currency");
     if(art==null)return;
     icon=new CultureSprite("sc_credits",art.Texture,__result.Width,__result.Height);
     cache[key]=icon;
    }
    __result=icon;
   } catch {}
  }
  internal static void Clear(){cache.Clear();}
 }
}