using System;
using System.Reflection;
using HarmonyLib;
using SCBountyScore;
using SeparatistCrisis.BountyHunting;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SCAIBountyBoard;

public sealed class Entry : MBSubModuleBase
{
	protected override void OnSubModuleLoad()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected Obj, but got Unknown
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected Obj, but got Unknown
		//IL_0126: Expected Obj, but got Unknown
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected Obj, but got Unknown
		base.OnSubModuleLoad();
		Harmony val = new Harmony("sc.ai.wanted.board");
		try
		{
			Board.ListField = AccessTools.Field(typeof(BountyHunterBehavior), "_activeBounties");
			MethodInfo methodInfo = AccessTools.Method(typeof(ScoreBehavior), "SetScore", new Type[2]
			{
				typeof(Hero),
				typeof(int)
			}, (Type[])null);
			MethodInfo methodInfo2 = AccessTools.Method(typeof(BountyHunterBehavior), "TurnInBounty", new Type[1] { typeof(BountyTarget) }, (Type[])null);
			MethodInfo methodInfo3 = AccessTools.Method(typeof(BountyHunterBehavior), "GetActiveBounties", (Type[])null, (Type[])null);
			if (Board.ListField == null || methodInfo == null || methodInfo2 == null || methodInfo3 == null)
			{
				throw new MissingMethodException("AI bounty integration targets");
			}
			val.Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(Board), "ScoreChanged", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			val.Patch((MethodBase)methodInfo2, new HarmonyMethod(typeof(Board), "BeforeTurnIn", (Type[])null), new HarmonyMethod(typeof(Board), "TurnedIn", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			val.Patch((MethodBase)methodInfo3, new HarmonyMethod(typeof(Board), "Refresh", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			BountyRepair.Install();
			BountyRuntime.Install();
			BountyLocation.Install();
			Debug.Print("[SC AI Bounty] Live AI score board hooks installed.");
		}
		catch (Exception ex)
		{
			val.UnpatchAll(val.Id);
			Debug.Print("[SC AI Bounty] Installation rolled back: " + ex);
		}
	}

	protected override void OnGameStart(Game game, IGameStarter starter)
	{
		base.OnGameStart(game, starter);
		if (starter is CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddBehavior(new Board());
		}
	}
}
