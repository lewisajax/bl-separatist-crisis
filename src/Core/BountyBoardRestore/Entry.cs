using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.BountyBoardRestore
{
	public class Entry : MBSubModuleBase
	{
		protected override void OnSubModuleLoad()
		{
			base.OnSubModuleLoad();
			UnpatchSimpleBoard("OnSubModuleLoad");
		}

		protected override void OnBeforeInitialModuleScreenSetAsRoot()
		{
			base.OnBeforeInitialModuleScreenSetAsRoot();
			UnpatchSimpleBoard("OnBeforeInitialModuleScreenSetAsRoot");
		}

		protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
		{
			base.OnGameStart(game, gameStarterObject);
			UnpatchSimpleBoard("OnGameStart");
		}

		private static void UnpatchSimpleBoard(string stage)
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Expected Obj, but got Unknown
			try
			{
				MethodInfo methodInfo = AccessTools.Method(typeof(GameStateManager), "PushState", new Type[2]
				{
					typeof(GameState),
					typeof(int)
				}, (Type[])null);
				if (methodInfo == null)
				{
					return;
				}
				HarmonyLib.Patches patchInfo = Harmony.GetPatchInfo((MethodBase)methodInfo);
				if (patchInfo == null || patchInfo.Prefixes == null)
				{
					return;
				}
				Harmony val = new Harmony("sc.bountyboard.restore");
				int num = 0;
				foreach (Patch prefix in patchInfo.Prefixes)
				{
					if (prefix != null)
					{
						string text = prefix.owner ?? "";
						string text2 = ((prefix.PatchMethod != null) ? prefix.PatchMethod.Name : "");
						if (text == "separatistcrisis.citypresentation" || text2 == "SimpleBoard")
						{
							val.Unpatch((MethodBase)methodInfo, prefix.PatchMethod);
							num++;
						}
					}
				}
				if (num > 0)
				{
					Debug.Print("[SC BountyRestore] (" + stage + ") Unpatched " + num + " SimpleBoard hijack prefix(es) from GameStateManager.PushState.");
				}
			}
			catch (Exception ex)
			{
				Debug.Print("[SC BountyRestore] (" + stage + ") Error: " + ex.Message);
			}
		}
	}
}
