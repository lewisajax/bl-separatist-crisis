using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.GunshipTest
{
	public sealed class ArenaServicePlacement : MissionLogic
	{
		private bool ending;

		public override void OnMissionTick(float dt)
		{
			if (!ending && ArenaAndMercenaries.TrainingQueued)
			{
				Campaign current = Campaign.Current;
				if ((current == null || !current.ConversationManager.IsConversationInProgress) && Mission.Agents.Any((Agent a) => a.Character?.StringId == "sc_wandering_force_adept"))
				{
					ending = true;
					Mission.EndMission();
				}
			}
		}
	}
}
