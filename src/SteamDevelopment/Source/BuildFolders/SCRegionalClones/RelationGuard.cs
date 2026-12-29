using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.ComponentInterfaces;

namespace SCRegionalClones
{
    // V18: minidump 44500 recovered CharacterRelationCampaignBehavior.DailyTickParty ->
    // ChangeRelationAction.ApplyInternal -> HeroRelations.GetHashCodes, effectiveHero2 == null.
    public static class RelationGuard
    {
        private const string Owner = "sc.relation.guard.v18";
        public static void Install()
        {
            try
            {
                var target = AccessTools.Method(typeof(ChangeRelationAction), "ApplyInternal");
                if (target == null || !target.IsStatic || target.ReturnType != typeof(void) ||
                    target.GetParameters().Length != 5 ||
                    target.GetParameters()[0].ParameterType != typeof(Hero) ||
                    target.GetParameters()[1].ParameterType != typeof(Hero))
                    throw new InvalidOperationException("Unexpected ApplyInternal signature.");
                var h = new Harmony(Owner);
                h.Patch(target, prefix: new HarmonyMethod(typeof(RelationGuard), nameof(ValidInputs)),
                    transpiler: new HarmonyMethod(typeof(RelationGuard), nameof(Transpiler)));
            }
            catch (Exception ex)
            {
                Log("INSTALL FAILED: " + ex);
            }
        }

        public static bool ValidInputs(Hero __0, Hero __1)
        {
            if (!ReferenceEquals(__0, null) && !ReferenceEquals(__1, null)) return true;
            return false;
        }

        // Called AFTER the original diplomacy model resolves the heroes and BEFORE relation read/write.
        // Invalid pairs abort this single action, avoiding both read and subsequent write/event dispatch.
        public static bool ValidEffectivePair(Hero original1, Hero original2, Hero effective1, Hero effective2)
        {
            if (!ReferenceEquals(effective1, null) && !ReferenceEquals(effective2, null)) return true;
            return false;
        }

        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var list = instructions.ToList();
            var resolve = AccessTools.Method(typeof(DiplomacyModel), "GetHeroesForEffectiveRelation");
            var relation = AccessTools.Method(typeof(CharacterRelationManager), "GetHeroRelation", new[] {typeof(Hero), typeof(Hero)});
            if (resolve == null || relation == null) throw new InvalidOperationException("Relationship APIs not found.");
            var matches = Enumerable.Range(0, list.Count - 3).Where(i =>
                list[i].Calls(resolve) && IsLocalLoad(list[i+1]) &&
                IsLocalLoad(list[i+2]) && list[i+3].Calls(relation)).ToArray();
            if (matches.Length != 1) throw new InvalidOperationException("Relationship IL pattern changed; refusing unsafe injection.");
            int pos = matches[0] + 1;
            var first = list[pos];
            var second = list[pos+1];
            if (first.blocks.Count != 0 || second.blocks.Count != 0)
                throw new InvalidOperationException("Unexpected exception boundary in relation update.");
            // The native relationChange==0 branch already targets the terminal return.
            // Reuse that exact verified target; no new labels or framework emit dependency.
            var ret = list.Last();
            if (ret.opcode != OpCodes.Ret) throw new InvalidOperationException("Expected terminal return.");
            var labelsField = typeof(CodeInstruction).GetField("labels");
            if (labelsField == null) throw new InvalidOperationException("Cannot inspect Harmony labels.");
            var retLabels = (System.Collections.IEnumerable)labelsField.GetValue(ret);
            var retTargets = retLabels.Cast<object>().ToArray();
            if (retTargets.Length == 0) throw new InvalidOperationException("Terminal return has no branch label.");
            var exits = list.Take(pos).Where(x =>
                (x.opcode == OpCodes.Brfalse || x.opcode == OpCodes.Brfalse_S) &&
                retTargets.Any(t => Equals(t, x.operand))).ToArray();
            if (exits.Length != 1 || ((System.Collections.ICollection)labelsField.GetValue(first)).Count != 0)
                throw new InvalidOperationException("Unexpected control flow; refusing unsafe injection.");
            list.InsertRange(pos, new[] {
                new CodeInstruction(OpCodes.Ldarg_0), new CodeInstruction(OpCodes.Ldarg_1),
                new CodeInstruction(first.opcode, first.operand),
                new CodeInstruction(second.opcode, second.operand),
                new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(RelationGuard), nameof(ValidEffectivePair))),
                new CodeInstruction(OpCodes.Brfalse, exits[0].operand)
            });
            return list;
        }

        private static bool IsLocalLoad(CodeInstruction i) =>
            i.opcode == OpCodes.Ldloc || i.opcode == OpCodes.Ldloc_S ||
            i.opcode == OpCodes.Ldloc_0 || i.opcode == OpCodes.Ldloc_1 ||
            i.opcode == OpCodes.Ldloc_2 || i.opcode == OpCodes.Ldloc_3;

        private static void Log(string message)
        {
            try { TaleWorlds.Library.Debug.Print("[SC Relation Guard] " + message, 0, TaleWorlds.Library.Debug.DebugColor.White, 17592186044416UL); }
            catch (Exception) { }
        }
    }
}

