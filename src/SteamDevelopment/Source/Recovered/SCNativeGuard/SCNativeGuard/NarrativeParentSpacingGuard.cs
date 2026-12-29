using System;
using System.Collections;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.View;

namespace SCNativeGuard;

public static class NarrativeParentSpacingGuard
{
	private static bool _installed;

	private static FieldInfo _visualsField;

	public static void Install()
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected Obj, but got Unknown
		if (_installed)
		{
			return;
		}
		try
		{
			Type type = AccessTools.TypeByName("SandBox.GauntletUI.CharacterCreation.CharacterCreationNarrativeStageView");
			if (type == null)
			{
				Debug.Print("[SC Native Guard] NarrativeParentSpacingGuard: CharacterCreationNarrativeStageView not found.");
				return;
			}
			_visualsField = AccessTools.Field(type, "_currentMenuAgentVisuals");
			MethodInfo methodInfo = AccessTools.Method(type, "RefreshAgentVisuals", (Type[])null, (Type[])null);
			if (_visualsField == null || methodInfo == null)
			{
				Debug.Print("[SC Native Guard] NarrativeParentSpacingGuard: required field/method missing.");
				return;
			}
			new Harmony("sc.nativeguard.narrative_spacing").Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(NarrativeParentSpacingGuard), "PostfixRefresh", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			_installed = true;
			Debug.Print("[SC Native Guard] NarrativeParentSpacingGuard installed.");
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Native Guard] NarrativeParentSpacingGuard failed: " + ex);
		}
	}

	public static void PostfixRefresh(object __instance)
	{
		try
		{
			if (__instance == null || _visualsField == null || !(_visualsField.GetValue(__instance) is IList { Count: >=2, Count: var count } list))
			{
				return;
			}
			MatrixFrame[] array = new MatrixFrame[count];
			for (int i = 0; i < count; i++)
			{
				object? obj = list[i];
				AgentVisuals val = (AgentVisuals)((obj is AgentVisuals) ? obj : null);
				if (val != null)
				{
					array[i] = val.GetFrame();
				}
			}
			bool flag = false;
			for (int j = 0; j < count; j++)
			{
				if (flag)
				{
					break;
				}
				for (int k = j + 1; k < count; k++)
				{
					Vec3 vec = array[j].origin - array[k].origin;
					vec.z = 0f;
					if (vec.LengthSquared < 0.16f)
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				return;
			}
			float num = -0.425f * (float)(count - 1);
			for (int l = 0; l < count; l++)
			{
				object? obj2 = list[l];
				AgentVisuals val2 = (AgentVisuals)((obj2 is AgentVisuals) ? obj2 : null);
				if (val2 != null)
				{
					MatrixFrame frame = val2.GetFrame();
					frame.origin.x = num + (float)l * 0.85f;
					frame.origin.y = 0f;
					frame.origin.z = 0f;
					val2.GetEntity()?.SetFrame(ref frame);
				}
			}
			Debug.Print($"[SC Native Guard] Unstacked {count} overlapping narrative characters (spacing={0.85f}m).");
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Native Guard] NarrativeParentSpacingGuard postfix error: " + ex.Message);
		}
	}
}
