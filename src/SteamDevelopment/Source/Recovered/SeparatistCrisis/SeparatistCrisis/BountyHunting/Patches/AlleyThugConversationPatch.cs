using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SandBox.Conversation.MissionLogics;
using SandBox.Missions.MissionLogics;
using SeparatistCrisis.PatchTools;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.BountyHunting.Patches;

public sealed class AlleyThugConversationPatch : PatchClass<AlleyThugConversationPatch, MissionAlleyHandler>
{
	protected override IEnumerable<Patch> Prepare()
	{
		yield return new PatchClass<AlleyThugConversationPatch, MissionAlleyHandler>.Prefix("CheckAndTriggerConversationWithRivalThugPrefix", "CheckAndTriggerConversationWithRivalThug");
	}

	private static bool CheckAndTriggerConversationWithRivalThugPrefix(object ____rivalThugAgentsAndAgentNavigators, object ____conversationTriggeredAlleys)
	{
		if (Campaign.Current.ConversationManager.IsConversationFlowActive || Agent.Main == null)
		{
			return false;
		}
		BountyHunterBehavior bountyHunterBehavior = Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>();
		IDictionary dictionary = (IDictionary)____rivalThugAgentsAndAgentNavigators;
		IDictionary dictionary2 = (IDictionary)____conversationTriggeredAlleys;
		foreach (DictionaryEntry item in dictionary)
		{
			Agent agent = (Agent)item.Key;
			dynamic value = item.Value;
			Alley alley = (Alley)value.MemberOfAlley;
			if (!agent.IsActive() || alley == null || !dictionary2.Contains(alley) || (bool)dictionary2[alley] || agent.GetDistanceTo(Agent.Main) >= 5f || !(bool)value.CanSeeAgent(Agent.Main))
			{
				continue;
			}
			Agent agent2 = agent;
			BountyTarget bounty = bountyHunterBehavior?.FindActiveAlleyBountyForAlley(alley);
			if (bounty?.TargetHero?.CharacterObject != null)
			{
				Agent agent3 = Mission.Current.Agents.FirstOrDefault((Agent a) => a.IsActive() && a.Character == bounty.TargetHero.CharacterObject);
				if (agent3 != null)
				{
					agent2 = agent3;
					BountyLogger.Log($"[Harmony/AlleyThugConversationPatch] Redirecting alley conversation to bounty boss '{bounty.TargetHero.Name}' (alley '{alley.Tag}') instead of a random thug.");
				}
				else
				{
					BountyLogger.Log($"[Harmony/AlleyThugConversationPatch] Alley '{alley.Tag}' belongs to bounty target '{bounty.TargetHero.Name}', but no active Agent for them was found — falling back to the random thug.");
				}
			}
			Mission.Current.GetMissionBehavior<MissionConversationLogic>().StartConversation(agent2, setActionsInstantly: false);
			dictionary2[alley] = true;
			break;
		}
		return false;
	}
}
