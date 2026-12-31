using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.CloneTree
{
	public class Entry : MBSubModuleBase
	{
		private static readonly string[] ranks = new string[6] { "sc_clone_fresh_recruit", "republic_clone_recruit", "republic_clone_trooper", "republic_clone_corporal", "republic_clone_sergeant", "republic_clone_veteran" };

		protected override void OnSubModuleLoad()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Expected Obj, but got Unknown
			base.OnSubModuleLoad();
			if (typeof(Entry).Assembly.Location.IndexOf("wEditor", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return;
			}
			try
			{
				MethodInfo methodInfo = AccessTools.Method(AccessTools.TypeByName("SeparatistCrisis.Behaviors.SCRecruitmentPools"), "SelectId", new Type[3]
				{
					typeof(string),
					typeof(int),
					typeof(int)
				}, (Type[])null);
				new Harmony("sc.clone.tree").Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(Entry), "Rank", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
				Debug.Print("[SCCloneTree] ready");
			}
			catch (Exception ex)
			{
				Debug.Print("[SCCloneTree] " + ex.Message);
			}
		}

		private static void Rank(string __0, int __1, int __2, ref string __result)
		{
			if (__0 == "republic" && __1 % 3 != 1 && Array.IndexOf(ranks, __result) >= 0)
			{
				__result = ranks[Math.Max(1, Math.Min(6, __2)) - 1];
			}
		}
	}
}
