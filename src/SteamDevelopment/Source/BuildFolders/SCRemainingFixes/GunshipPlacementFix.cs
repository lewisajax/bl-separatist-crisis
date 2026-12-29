using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using TaleWorlds.Library;

namespace SCRemainingFixes {
 public static class GunshipPlacementFix {
  private const int CandidateCount = 168;
  public static void Install(Harmony h) {
   try {
    var type = AccessTools.TypeByName("SeparatistCrisis.GunshipTest.GunshipLogic");
    var target = type == null ? null : AccessTools.Method(type, "Attach");
    if (target == null) throw new InvalidOperationException("Missing gunship Attach");
    h.Patch(target, transpiler: new HarmonyMethod(typeof(GunshipPlacementFix), nameof(ExpandSearch)));
    Debug.Print("[SC LAAT] Multi-row placement installed");
   } catch (Exception ex) {
    Debug.Print("[SC LAAT] Placement patch not installed: " + ex);
   }
  }
  public static IEnumerable<CodeInstruction> ExpandSearch(IEnumerable<CodeInstruction> instructions) {
   var code = instructions.ToList();
   var lane = code.Select((x,i) => new {x,i}).Where(z => z.x.opcode == OpCodes.Call && z.x.operand is MethodInfo m && m.Name == "Lane" && m.DeclaringType.FullName == "SeparatistCrisis.GunshipTest.FlightSpacing").Select(z=>z.i).ToArray();
   if (lane.Length != 1) throw new InvalidOperationException("Unexpected Attach lane pattern");
   int k = lane[0];
   if (k+2 >= code.Count || !(code[k+1].operand is MethodInfo mul) || mul.Name != "op_Multiply" || mul.DeclaringType != typeof(Vec2) || !mul.GetParameters().Select(p=>p.ParameterType).SequenceEqual(new[]{typeof(Vec2),typeof(float)}) || !(code[k+2].operand is MethodInfo add) || add.Name != "op_Addition" || add.DeclaringType != typeof(Vec2))
    throw new InvalidOperationException("Unexpected Attach candidate expression");
   var bounds = code.Select((x,i)=>new {x,i}).Where(z=>z.i>k && z.i<k+100 && z.i+1<code.Count && z.x.opcode==OpCodes.Ldc_I4_S && Convert.ToInt32(z.x.operand)==24 && (code[z.i+1].opcode==OpCodes.Bgt_S || code[z.i+1].opcode==OpCodes.Bgt)).Select(z=>z.i).ToArray();
   if (bounds.Length != 1) throw new InvalidOperationException("Unexpected Attach loop bound");
   // Replace Lane(index) * lateral with GridOffset(lateral,index), preserving the evaluation stack.
   code[k].opcode = OpCodes.Nop;
   code[k].operand = null;
   code[k+1].opcode = OpCodes.Call;
   code[k+1].operand = AccessTools.Method(typeof(GunshipPlacementFix),nameof(GridOffset));
   code[bounds[0]].opcode = OpCodes.Ldc_I4;
   code[bounds[0]].operand = CandidateCount;
   return code;
  }
  // Six concentric square perimeters. The stock SpawnClear still enforces its 22m separation and the mission boundary.
  public static Vec2 GridOffset(Vec2 lateral,int index) {
   int ring=1;
   int pos=index-1;
   while (pos>=8*ring) { pos-=8*ring; ring++; }
   int side=2*ring;
   int x,y;
   if (pos<side) { x=-ring+pos; y=-ring; }
   else if (pos<2*side) { x=ring; y=-ring+pos-side; }
   else if (pos<3*side) { x=ring-(pos-2*side); y=ring; }
   else { x=-ring; y=ring-(pos-3*side); }
   const float spacing=24f;
   var depth=new Vec2(-lateral.y,lateral.x);
   return lateral*(x*spacing)+depth*(y*spacing);
  }
 }
}