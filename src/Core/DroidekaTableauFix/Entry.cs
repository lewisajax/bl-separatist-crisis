using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.Tableaus;

namespace SeparatistCrisis.DroidekaTableauFix
{
	public sealed class Entry : MBSubModuleBase
	{
		protected override void OnSubModuleLoad()
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Expected Obj, but got Unknown
			//IL_0280: Unknown result type (might be due to invalid IL or missing references)
			//IL_028d: Expected Obj, but got Unknown
			//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ae: Expected Obj, but got Unknown
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cf: Expected Obj, but got Unknown
			base.OnSubModuleLoad();
			Harmony val = new Harmony("sc.droideka.independent.tableau");
			try
			{
				Type type = AccessTools.TypeByName("SeparatistCrisis.DroidekaPreview.Entry");
				if (type == null)
				{
					throw new TypeLoadException("SeparatistCrisis.DroidekaPreview.Entry");
				}
				Render.Attach = (Action<GameEntity, Scene, float>)Delegate.CreateDelegate(typeof(Action<GameEntity, Scene, float>), AccessTools.Method(type, "Attach", new Type[3]
				{
					typeof(GameEntity),
					typeof(Scene),
					typeof(float)
				}, (Type[])null));
				MethodInfo methodInfo = AccessTools.Method(typeof(CharacterTableau), "OnTick", new Type[1] { typeof(float) }, (Type[])null);
				MethodInfo methodInfo2 = AccessTools.Method(typeof(CharacterTableau), "OnFinalize", Type.EmptyTypes, (Type[])null);
				MethodInfo methodInfo3 = AccessTools.Method(typeof(AgentVisuals), "Create", new Type[5]
				{
					typeof(AgentVisualsData),
					typeof(string),
					typeof(bool),
					typeof(bool),
					typeof(bool)
				}, (Type[])null);
				MethodInfo methodInfo4 = AccessTools.Method(typeof(AgentVisuals), "Refresh", new Type[3]
				{
					typeof(bool),
					typeof(AgentVisualsData),
					typeof(bool)
				}, (Type[])null);
				MethodInfo methodInfo5 = AccessTools.Method(type, "VisualPostfix", (Type[])null, (Type[])null);
				MethodInfo methodInfo6 = AccessTools.Method(type, "RefreshPostfix", (Type[])null, (Type[])null);
				if (methodInfo == null || methodInfo2 == null || methodInfo3 == null || methodInfo4 == null || methodInfo5 == null || methodInfo6 == null)
				{
					throw new MissingMethodException("Droideka tableau hooks");
				}
				string[] array = new string[8] { "_equipment", "_tableauScene", "_initialSpawnFrame", "_mainCharacterRotation", "_charStringId", "_agentVisuals", "_oldAgentVisuals", "_isFinalized" };
				foreach (string text in array)
				{
					if (AccessTools.Field(typeof(CharacterTableau), text) == null)
					{
						throw new MissingFieldException(text);
					}
				}
				val.Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(Render), "Tick", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
				val.Patch((MethodBase)methodInfo2, new HarmonyMethod(typeof(Render), "FinalizeTableau", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				val.Patch((MethodBase)methodInfo5, new HarmonyMethod(typeof(Render), "SkipLegacy", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				val.Patch((MethodBase)methodInfo6, new HarmonyMethod(typeof(Render), "SkipLegacy", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				Debug.Print("[SC Droideka Tableau] Independent scene preview installed.");
			}
			catch (Exception ex)
			{
				val.UnpatchAll(val.Id);
				Debug.Print("[SC Droideka Tableau] Installation rolled back: " + ex);
			}
		}
	}
}
