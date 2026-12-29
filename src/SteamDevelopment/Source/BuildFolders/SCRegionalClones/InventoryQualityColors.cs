using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.CampaignSystem.ViewModelCollection.Inventory;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets.Inventory;

namespace SCRegionalClones {
 internal static class InventoryQualityColors {
  static readonly Dictionary<string,ItemQuality> qualities = new Dictionary<string,ItemQuality>();
  sealed class Row { public TextWidget? Text; public Brush? Original; public Brush? Applied; public ItemQuality Quality; public bool Busy; }
  static readonly ConditionalWeakTable<InventoryItemTupleWidget,Row> rows = new ConditionalWeakTable<InventoryItemTupleWidget,Row>();
  public static void Clear() => qualities.Clear();
  public static void Install() {
   var h=new Harmony("sc.inventory.quality.colors");
   var vm=typeof(SPItemVM); var widget=typeof(InventoryItemTupleWidget);
   var record=new HarmonyMethod(typeof(InventoryQualityColors),nameof(Record));
   foreach(var ctor in vm.GetConstructors()) h.Patch(ctor,postfix:record);
   h.Patch(AccessTools.Method(vm,"RefreshWith"),prefix:new HarmonyMethod(typeof(InventoryQualityColors),nameof(BeforeRefresh)),postfix:record);
   h.Patch(AccessTools.Method(vm,"RefreshValues"),postfix:record);
   var apply=new HarmonyMethod(typeof(InventoryQualityColors),nameof(Apply));
   foreach(var name in new[]{"set_ItemID","set_NameTextWidget","OnConnectedToRoot","RefreshState"}) {
    var method=AccessTools.DeclaredMethod(widget,name);
    if(method!=null) h.Patch(method,postfix:apply);
   }
  }
  static void BeforeRefresh(SPItemVM itemVM) => Record(itemVM);
  static void Record(SPItemVM __instance) {
   if(__instance==null || string.IsNullOrEmpty(__instance.StringId)) return;
   var modifier=__instance.ItemRosterElement.EquipmentElement.ItemModifier;
   qualities[__instance.StringId]=modifier?.ItemQuality ?? ItemQuality.Common;
  }
  static Color Tint(ItemQuality q) {
   switch(q) {
    case ItemQuality.Poor: return new Color(.64f,.66f,.70f,1f);
    case ItemQuality.Inferior: return new Color(.82f,.67f,.51f,1f);
    case ItemQuality.Fine: return new Color(.47f,.86f,.63f,1f);
    case ItemQuality.Masterwork: return new Color(.63f,.52f,1f,1f);
    case ItemQuality.Legendary: return new Color(1f,.79f,.42f,1f);
    default: return new Color(1f,1f,1f,1f);
   }
  }
  static void Apply(InventoryItemTupleWidget __instance) {
   var text=__instance.NameTextWidget;
   if(text==null || text.Brush==null) return;
   var row=rows.GetValue(__instance,_=>new Row());
   if(row.Busy) return;
   var quality=ItemQuality.Common;
   if(!string.IsNullOrEmpty(__instance.ItemID) && qualities.TryGetValue(__instance.ItemID,out var q)) quality=q;
   if(row.Text!=text || (text.Brush!=row.Applied && text.Brush!=row.Original)) {
    row.Text=text; row.Original=text.Brush; row.Applied=null;
   }
   if(row.Original==null || (row.Applied!=null && row.Quality==quality && text.Brush==row.Applied)) return;
   if(quality==ItemQuality.Common && row.Applied==null) return;
   row.Busy=true;
   try {
    if(quality==ItemQuality.Common) {text.Brush=row.Original; row.Applied=null; row.Quality=quality; return;}
    var b=row.Original.Clone(); var color=Tint(quality);
    b.FontColor=color; b.GetStyleOrDefault("Pressed").FontColor=color;
    row.Applied=b; row.Quality=quality; text.Brush=b;
   } finally {row.Busy=false;}
  }
 }
}
