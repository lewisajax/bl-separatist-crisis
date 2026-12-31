using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using TaleWorlds.Library;

namespace SeparatistCrisis.RemainingFixes
{
	public static class GunshipPlacementFix
	{
		private const int CandidateCount = 168;

		public static void Install(Harmony h)
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Expected Obj, but got Unknown
			try
			{
				Type type = AccessTools.TypeByName("SeparatistCrisis.GunshipTest.GunshipLogic");
				MethodInfo methodInfo = ((type == null) ? null : AccessTools.Method(type, "Attach", (Type[])null, (Type[])null));
				if (methodInfo == null)
				{
					throw new InvalidOperationException("Missing gunship Attach");
				}
				h.Patch((MethodBase)methodInfo, (HarmonyMethod)null, (HarmonyMethod)null, new HarmonyMethod(typeof(GunshipPlacementFix), "ExpandSearch", (Type[])null), (HarmonyMethod)null);
				Debug.Print("[SC LAAT] Multi-row placement installed");
			}
			catch (Exception ex)
			{
				Debug.Print("[SC LAAT] Placement patch not installed: " + ex);
			}
		}

		public static IEnumerable<CodeInstruction> ExpandSearch(IEnumerable<CodeInstruction> instructions)
		{
			List<CodeInstruction> code = instructions.ToList();
			int[] array = (from z in code.Select((CodeInstruction x, int i) => new { x, i })
				where z.x.opcode == OpCodes.Call && z.x.operand is MethodInfo { Name: "Lane" } methodInfo3 && methodInfo3.DeclaringType.FullName == "SeparatistCrisis.GunshipTest.FlightSpacing"
				select z.i).ToArray();
			if (array.Length != 1)
			{
				throw new InvalidOperationException("Unexpected Attach lane pattern");
			}
			int k = array[0];
			if (k + 2 >= code.Count || !(code[k + 1].operand is MethodInfo methodInfo) || methodInfo.Name != "op_Multiply" || methodInfo.DeclaringType != typeof(Vec2) || !(from p in methodInfo.GetParameters()
				select p.ParameterType).SequenceEqual(new Type[2]
			{
				typeof(Vec2),
				typeof(float)
			}) || !(code[k + 2].operand is MethodInfo methodInfo2) || methodInfo2.Name != "op_Addition" || methodInfo2.DeclaringType != typeof(Vec2))
			{
				throw new InvalidOperationException("Unexpected Attach candidate expression");
			}
			int[] array2 = (from z in code.Select((CodeInstruction x, int i) => new { x, i })
				where z.i > k && z.i < k + 100 && z.i + 1 < code.Count && z.x.opcode == OpCodes.Ldc_I4_S && Convert.ToInt32(z.x.operand) == 24 && (code[z.i + 1].opcode == OpCodes.Bgt_S || code[z.i + 1].opcode == OpCodes.Bgt)
				select z.i).ToArray();
			if (array2.Length != 1)
			{
				throw new InvalidOperationException("Unexpected Attach loop bound");
			}
			code[k].opcode = OpCodes.Nop;
			code[k].operand = null;
			code[k + 1].opcode = OpCodes.Call;
			code[k + 1].operand = AccessTools.Method(typeof(GunshipPlacementFix), "GridOffset", (Type[])null, (Type[])null);
			code[array2[0]].opcode = OpCodes.Ldc_I4;
			code[array2[0]].operand = 168;
			return code;
		}

		public static Vec2 GridOffset(Vec2 lateral, int index)
		{
			int i = 1;
			int num;
			for (num = index - 1; num >= 8 * i; i++)
			{
				num -= 8 * i;
			}
			int num2 = 2 * i;
			int num3;
			int num4;
			if (num < num2)
			{
				num3 = -i + num;
				num4 = -i;
			}
			else if (num < 2 * num2)
			{
				num3 = i;
				num4 = -i + num - num2;
			}
			else if (num < 3 * num2)
			{
				num3 = i - (num - 2 * num2);
				num4 = i;
			}
			else
			{
				num3 = -i;
				num4 = i - (num - 3 * num2);
			}
			Vec2 vec = new Vec2(0f - lateral.y, lateral.x);
			return lateral * ((float)num3 * 24f) + vec * ((float)num4 * 24f);
		}
	}
}
