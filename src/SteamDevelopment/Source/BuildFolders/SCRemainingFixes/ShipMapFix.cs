using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.CampaignSystem.Party;

namespace SCRemainingFixes {
 internal static class ShipMapFix {
  internal static void Install(Harmony h) {
   InstallFleetRefresh(h);
   var visual = AccessTools.TypeByName("SeparatistCrisis.PartyVisuals.SCMobilePartyVisual");
   var target = visual == null ? null : AccessTools.Method(visual, "AddShipToPartyIcon", new [] { typeof(PartyBase) });
   if (target == null) { Debug.Print("[SC Ship Map] Ship icon method not found; patch not applied."); return; }
   try {
    h.Patch(target, transpiler: new HarmonyMethod(typeof(ShipMapFix), nameof(UseOwnedMesh)), postfix: new HarmonyMethod(typeof(ShipMapFix), nameof(SyncInitialVisibility)));
    Debug.Print("[SC Ship Map] Installed per-party mesh ownership, fallback scale and spawn visibility.");
   } catch (Exception ex) {
    Debug.Print("[SC Ship Map] Patch failed: " + ex);
   }
  }
  private static void InstallFleetRefresh(Harmony h) {
   try {
    var t=typeof(SeparatistCrisis.Behaviors.SpaceShipCampaignBehavior);
    var m=AccessTools.Method(t,"MakeActiveShip",new[]{typeof(TaleWorlds.CampaignSystem.Hero),typeof(SeparatistCrisis.ObjectTypes.SpaceShip),typeof(TaleWorlds.CampaignSystem.Settlements.Settlement)});
    if(m!=null) h.Patch(m,postfix:new HarmonyMethod(typeof(ShipMapFix),nameof(RefreshSelectedShip)));
    foreach(var eventName in new[]{"OnSessionLaunched","DailyTickEvent"}) { var evt=AccessTools.Method(t,eventName); if(evt!=null) h.Patch(evt,postfix:new HarmonyMethod(typeof(ShipMapFix),nameof(SeedShipStock))); }
    Debug.Print("[SC Fleet] Active ship visual refresh and stock guarantee installed.");
   } catch(Exception ex) {Debug.Print("[SC Fleet] Refresh hook failed: "+ex.Message);}
  }
  private static readonly Dictionary<string,string> NewShipYards = new Dictionary<string,string> {
   {"sc_tie_advanced","town_GR1"}, {"sc_imperial_shuttle","town_GR_NB1"}, {"sc_falcon","town_GR_CR1"}, {"sc_decimator","town_HC2"}, {"sc_heavy_cruiser","town_GR_CR1"}
  };
  private static bool IsHull(SeparatistCrisis.ObjectTypes.SpaceShip ship,string id) {
   return ship!=null && (ship.StringId==id || ship.StringId.StartsWith(id+"-",StringComparison.Ordinal));
  }
  public static void SeedShipStock() {
   try {
    var manager=SeparatistCrisis.CampaignSystem.SCCampaign.Current?.CampaignObjectManager;
    if(manager==null || manager.SettlementShips==null || manager.HeroShips==null || manager.SettlementShips.Count==0) return;
    foreach(var pair in NewShipYards) {
     var template=SeparatistCrisis.ObjectTypes.SpaceShip.All.FirstOrDefault(s=>s.StringId==pair.Key);
     if(template==null) continue;
     if(manager.SettlementShips.Values.Any(list=>list!=null && list.Any(s=>IsHull(s,pair.Key)))) continue;
     if(manager.HeroShips.Values.Any(list=>list!=null && list.Any(s=>IsHull(s,pair.Key)))) continue;
     var town=TaleWorlds.CampaignSystem.Settlements.Settlement.All.FirstOrDefault(s=>s.StringId==pair.Value && s.IsTown);
     if(town==null || !manager.SettlementShips.TryGetValue(town,out var stock) || stock==null) continue;
     var ship=SeparatistCrisis.ObjectTypes.SpaceShip.CopyFrom(template);
     ship.Location=town;
     stock.Add(ship);
     Debug.Print("[SC Fleet] Stocked "+template.Name+" at "+town.Name);
    }
   } catch(Exception ex) {Debug.Print("[SC Fleet] Stock check failed: "+ex.Message);}
  }
  public static void RefreshSelectedShip(TaleWorlds.CampaignSystem.Hero hero, SeparatistCrisis.ObjectTypes.SpaceShip ship) {
   if(hero==TaleWorlds.CampaignSystem.Hero.MainHero && ship!=null && ship.IsActive)
    MobileParty.MainParty?.Party?.SetVisualAsDirty();
  }
  // GetMultiMesh returns the named engine resource; GetCopy creates a separate mesh 
  // instance before it is attached to a party and later removed with that entity.
  public static MetaMesh OwnedMesh(string name) {
   var mesh = MetaMesh.GetCopy(string.IsNullOrEmpty(name) ? "v_wing" : name, false, true);
   if (mesh == null && name != "v_wing") {
    Debug.Print("[SC Ship Map] Missing map icon mesh: " + name + "; using v_wing.");
    mesh = MetaMesh.GetCopy("v_wing", false, true);
   }
   return mesh;
  }
  public static void AttachOwnedMesh(GameEntity entity, MetaMesh mesh, bool updateVisMask) {
   if (entity != null && mesh != null) entity.AddMultiMesh(mesh, updateVisMask);
   else Debug.Print("[SC Ship Map] Ship icon missing; skipped unsafe mesh attachment.");
  }
  public static IEnumerable<CodeInstruction> UseOwnedMesh(IEnumerable<CodeInstruction> instructions) {
   var codes = instructions.ToList();
   var original = AccessTools.Method(typeof(MetaMesh), nameof(MetaMesh.GetMultiMesh), new[] { typeof(string) });
   var replacement = AccessTools.Method(typeof(ShipMapFix), nameof(OwnedMesh));
   var calls = codes.Where(i => i.Calls(original)).ToList();
   var attach = AccessTools.Method(typeof(GameEntity), nameof(GameEntity.AddMultiMesh), new [] { typeof(MetaMesh), typeof(bool) });
   var attachCalls = codes.Where(i => i.Calls(attach)).ToList();
   var scales = codes.Where(i => i.opcode == OpCodes.Ldc_R4 && i.operand is float && (float)i.operand == 1f).ToList();
   // The live target has exactly one such call and one 1.0 fallback scale. 
   // Don't guess at any changed method body.
   if (calls.Count != 1 || scales.Count != 1 || attachCalls.Count != 1) {
    Debug.Print("[SC Ship Map] Unexpected icon IL; leaving original method intact.");
    return codes;
   }
   calls[0].opcode = OpCodes.Call;
   calls[0].operand = replacement;
   attachCalls[0].opcode = OpCodes.Call;
   attachCalls[0].operand = AccessTools.Method(typeof(ShipMapFix), nameof(AttachOwnedMesh));
   scales[0].operand = 0.25f;
   return codes;
  }
  // A freshly rebuilt ship must not flash opaque while its owning party is fading.
  public static void SyncInitialVisibility(object __instance, PartyBase party) {
   var entity = AccessTools.Property(__instance.GetType(), "ShipVisuals")?.GetValue(__instance) as GameEntity;
   if (entity == null || party == null) return;
   var alphaField = AccessTools.Field(__instance.GetType(), "_entityAlpha");
   if (alphaField == null) return;
   var alpha = (float)alphaField.GetValue(__instance);
   if (float.IsNaN(alpha) || float.IsInfinity(alpha)) alpha = party.IsVisible ? 1f : 0f;
   alpha = Math.Max(0f, Math.Min(1f, alpha));
   entity.SetAlpha(alpha);
   entity.SetVisibilityExcludeParents(party.IsVisible || alpha > 0f);
  }
 }
}
