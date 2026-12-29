using System;
using System.Reflection;
using HarmonyLib;
using SeparatistCrisis.Behaviors;
using SeparatistCrisis.ObjectTypes;
using SeparatistCrisis.ViewModels;
using SeparatistCrisis.Views;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets;
using TaleWorlds.MountAndBlade.View;

namespace SeparatistCrisis.Force;

public sealed class Entry : MBSubModuleBase
{
	protected override void OnSubModuleLoad()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected Obj, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected Obj, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected Obj, but got Unknown
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected Obj, but got Unknown
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Expected Obj, but got Unknown
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Expected Obj, but got Unknown
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected Obj, but got Unknown
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Expected Obj, but got Unknown
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Expected Obj, but got Unknown
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Expected Obj, but got Unknown
		base.OnSubModuleLoad();
		Harmony val = new Harmony("SeparatistCrisis.Force.v1");
		val.Patch((MethodBase)AccessTools.Method(typeof(AbilityHero), "Find", new Type[1] { typeof(BasicCharacterObject) }, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(ForceRuntime), "SupplyWheel", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
		val.Patch((MethodBase)AccessTools.Method(typeof(AbilitiesLogic), "OnMissionTick", (Type[])null, (Type[])null), new HarmonyMethod(typeof(ForceRuntime), "Tick", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		val.Patch((MethodBase)AccessTools.Method(typeof(SubModule), "OnGameEnd", (Type[])null, (Type[])null), new HarmonyMethod(typeof(ForceRuntime), "CoreGameEnd", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		val.Patch((MethodBase)AccessTools.Method(typeof(MissionGauntletMainAgentAbilityEquipView), "OnToggleItem", (Type[])null, (Type[])null), new HarmonyMethod(typeof(ForceRuntime), "WheelSelect", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		val.Patch((MethodBase)AccessTools.Method(typeof(MissionGauntletMainAgentAbilityEquipView), "OnMissionScreenTick", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(ForceHud), "ScreenTick", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
		val.Patch((MethodBase)AccessTools.Method(typeof(MissionGauntletMainAgentAbilityEquipView), "OnMissionScreenFinalize", (Type[])null, (Type[])null), new HarmonyMethod(typeof(ForceHud), "FinalizeScreen", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		MethodInfo methodInfo = AccessTools.Method(typeof(ViewCreatorManager), "CollectMissionBehaviors", (Type[])null, (Type[])null);
		if (methodInfo != null)
		{
			val.Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(ForceRuntime), "AttachMissionBehaviors", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
		}
		MethodInfo methodInfo2 = AccessTools.Method(typeof(MainAgentAbilityEquipVM), "OnToggle", (Type[])null, (Type[])null);
		if (methodInfo2 != null)
		{
			val.Patch((MethodBase)methodInfo2, (HarmonyMethod)null, new HarmonyMethod(typeof(ForceIcons), "AssignWheelIcons", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
		}
		MethodInfo methodInfo3 = AccessTools.Method(typeof(ItemTypeVisualBrushWidget), "OnLateUpdate", (Type[])null, (Type[])null);
		if (methodInfo3 != null)
		{
			val.Patch((MethodBase)methodInfo3, new HarmonyMethod(typeof(ForceIcons), "ApplyCustomBrush", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		MethodInfo methodInfo4 = AccessTools.Method(typeof(LordConversationsCampaignBehavior), "conversation_wanderer_preintroduction_on_condition", (Type[])null, (Type[])null);
		if (methodInfo4 != null)
		{
			val.Patch((MethodBase)methodInfo4, new HarmonyMethod(typeof(CompanionDialogFix), "PreIntroductionPrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		MethodInfo methodInfo5 = AccessTools.Method(typeof(LordConversationsCampaignBehavior), "conversation_wanderer_introduction_on_condition", (Type[])null, (Type[])null);
		if (methodInfo5 != null)
		{
			val.Patch((MethodBase)methodInfo5, new HarmonyMethod(typeof(CompanionDialogFix), "IntroductionPrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		Debug.Print("[SC Force v2.3] Installed campaign powers, HUD, custom wheel icons, companion dialog crash fix, native hits, mission injector, and teardown guard.");
	}

	protected override void OnGameStart(Game game, IGameStarter starter)
	{
		base.OnGameStart(game, starter);
		((CampaignGameStarter)((starter is CampaignGameStarter) ? starter : null))?.AddBehavior(ForceStudy.Current = new ForceStudy());
	}

	public override void OnGameEnd(Game game)
	{
		ForceStudy.Current = null;
		base.OnGameEnd(game);
	}
}
