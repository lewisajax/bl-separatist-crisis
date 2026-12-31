using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.BountyScore
{
	public class Entry : MBSubModuleBase
	{
		protected override void OnSubModuleLoad()
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			base.OnSubModuleLoad();
			var harmony = new Harmony("separatistcrisis.bountyscore");
            foreach (var type in AccessTools.GetTypesFromAssembly(typeof(Entry).Assembly))
                if (type.Namespace == typeof(Entry).Namespace)
                    harmony.CreateClassProcessor(type).Patch();
		}

		protected override void OnGameStart(Game game, IGameStarter starter)
		{
			base.OnGameStart(game, starter);
			if (starter is CampaignGameStarter campaignGameStarter)
			{
				ScoreBehavior scoreBehavior = new ScoreBehavior();
				campaignGameStarter.AddBehavior(scoreBehavior);
				scoreBehavior.RegisterDonationMenu(campaignGameStarter);
			}
		}
	}
}
