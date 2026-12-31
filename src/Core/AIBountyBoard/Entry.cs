using System;
using System.Reflection;
using HarmonyLib;
using SeparatistCrisis.BountyScore;
using SeparatistCrisis.BountyHunting;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.AIBountyBoard
{
public sealed class Entry : MBSubModuleBase
{
	protected override void OnSubModuleLoad()
	{
		base.OnSubModuleLoad();
		Harmony harmony = new Harmony("sc.ai.wanted.board");
		try
		{
			Board.ListField = AccessTools.Field(typeof(BountyHunterBehavior), "_activeBounties");
			MethodInfo methodInfo = AccessTools.Method(typeof(ScoreBehavior), "SetScore", new Type[2]
			{
				typeof(Hero),
				typeof(int)
			});
			MethodInfo methodInfo2 = AccessTools.Method(typeof(BountyHunterBehavior), "TurnInBounty", new Type[1] { typeof(BountyTarget) });
			MethodInfo methodInfo3 = AccessTools.Method(typeof(BountyHunterBehavior), "GetActiveBounties");
			if (Board.ListField == null || methodInfo == null || methodInfo2 == null || methodInfo3 == null)
			{
				throw new MissingMethodException("AI bounty integration targets");
			}
			harmony.Patch(methodInfo, null, new HarmonyMethod(typeof(Board), "ScoreChanged"));
			harmony.Patch(methodInfo2, new HarmonyMethod(typeof(Board), "BeforeTurnIn"), new HarmonyMethod(typeof(Board), "TurnedIn"));
			harmony.Patch(methodInfo3, new HarmonyMethod(typeof(Board), "Refresh"));
			BountyRepair.Install();
			BountyRuntime.Install();
			BountyLocation.Install(); Difficulty.Install();
			Debug.Print("[SC AI Bounty] Live AI score board hooks installed.");
		}
		catch (Exception ex)
		{
			harmony.UnpatchAll(harmony.Id);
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

}
