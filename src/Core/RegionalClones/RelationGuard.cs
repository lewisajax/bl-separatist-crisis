using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.Library;

namespace SeparatistCrisis.RegionalClones
{
	public static class RelationGuard
	{
		private const string Owner = "sc.relation.guard.v18";

		public static void Install()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Expected Obj, but got Unknown
			//IL_00cd: Expected Obj, but got Unknown
			try
			{
				MethodInfo methodInfo = AccessTools.Method(typeof(ChangeRelationAction), "ApplyInternal", (Type[])null, (Type[])null);
				if (methodInfo == null || !methodInfo.IsStatic || methodInfo.ReturnType != typeof(void) || methodInfo.GetParameters().Length != 5 || methodInfo.GetParameters()[0].ParameterType != typeof(Hero) || methodInfo.GetParameters()[1].ParameterType != typeof(Hero))
				{
					throw new InvalidOperationException("Unexpected ApplyInternal signature.");
				}
				new Harmony("sc.relation.guard.v18").Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(RelationGuard), "ValidInputs", (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(RelationGuard), "Transpiler", (Type[])null), (HarmonyMethod)null);
			}
			catch (Exception ex)
			{
				Log("INSTALL FAILED: " + ex);
			}
		}

		public static bool ValidInputs(Hero __0, Hero __1)
		{
			if (__0 != null && __1 != null)
			{
				return true;
			}
			return false;
		}

		public static bool ValidEffectivePair(Hero original1, Hero original2, Hero effective1, Hero effective2)
		{
			if (effective1 != null && effective2 != null)
			{
				return true;
			}
			return false;
		}

		public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
		{
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Expected Obj, but got Unknown
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Expected Obj, but got Unknown
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Expected Obj, but got Unknown
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Expected Obj, but got Unknown
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_025a: Expected Obj, but got Unknown
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Expected Obj, but got Unknown
			List<CodeInstruction> list = instructions.ToList();
			MethodInfo resolve = AccessTools.Method(typeof(DiplomacyModel), "GetHeroesForEffectiveRelation", (Type[])null, (Type[])null);
			MethodInfo relation = AccessTools.Method(typeof(CharacterRelationManager), "GetHeroRelation", new Type[2]
			{
				typeof(Hero),
				typeof(Hero)
			}, (Type[])null);
			if (resolve == null || relation == null)
			{
				throw new InvalidOperationException("Relationship APIs not found.");
			}
			int[] array = (from i in Enumerable.Range(0, list.Count - 3)
				where CodeInstructionExtensions.Calls(list[i], resolve) && IsLocalLoad(list[i + 1]) && IsLocalLoad(list[i + 2]) && CodeInstructionExtensions.Calls(list[i + 3], relation)
				select i).ToArray();
			if (array.Length != 1)
			{
				throw new InvalidOperationException("Relationship IL pattern changed; refusing unsafe injection.");
			}
			int num = array[0] + 1;
			CodeInstruction val = list[num];
			CodeInstruction val2 = list[num + 1];
			if (val.blocks.Count != 0 || val2.blocks.Count != 0)
			{
				throw new InvalidOperationException("Unexpected exception boundary in relation update.");
			}
			CodeInstruction val3 = list.Last();
			if (val3.opcode != OpCodes.Ret)
			{
				throw new InvalidOperationException("Expected terminal return.");
			}
			FieldInfo field = typeof(CodeInstruction).GetField("labels");
			if (field == null)
			{
				throw new InvalidOperationException("Cannot inspect Harmony labels.");
			}
			IEnumerable source = (IEnumerable)field.GetValue(val3);
			object[] retTargets = source.Cast<object>().ToArray();
			if (retTargets.Length == 0)
			{
				throw new InvalidOperationException("Terminal return has no branch label.");
			}
			CodeInstruction[] array2 = (from x in list.Take(num)
				where (x.opcode == OpCodes.Brfalse || x.opcode == OpCodes.Brfalse_S) && retTargets.Any((object t) => object.Equals(t, x.operand))
				select x).ToArray();
			if (array2.Length != 1 || ((ICollection)field.GetValue(val)).Count != 0)
			{
				throw new InvalidOperationException("Unexpected control flow; refusing unsafe injection.");
			}
			list.InsertRange(num, new CodeInstruction[6]
			{
				new CodeInstruction(OpCodes.Ldarg_0, (object)null),
				new CodeInstruction(OpCodes.Ldarg_1, (object)null),
				new CodeInstruction(val.opcode, val.operand),
				new CodeInstruction(val2.opcode, val2.operand),
				new CodeInstruction(OpCodes.Call, (object)AccessTools.Method(typeof(RelationGuard), "ValidEffectivePair", (Type[])null, (Type[])null)),
				new CodeInstruction(OpCodes.Brfalse, array2[0].operand)
			});
			return list;
		}

		private static bool IsLocalLoad(CodeInstruction i)
		{
			if (!(i.opcode == OpCodes.Ldloc) && !(i.opcode == OpCodes.Ldloc_S) && !(i.opcode == OpCodes.Ldloc_0) && !(i.opcode == OpCodes.Ldloc_1) && !(i.opcode == OpCodes.Ldloc_2))
			{
				return i.opcode == OpCodes.Ldloc_3;
			}
			return true;
		}

		private static void Log(string message)
		{
			try
			{
				Debug.Print("[SC Relation Guard] " + message);
			}
			catch (Exception)
			{
			}
		}
	}
}
