using System.Reflection;
using HarmonyLib;
using SeparatistCrisis.ObjectTypes;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.SetOverride;

public static class EquipmentSetOverride
{
	public static MethodInfo AllEquipments = AccessTools.PropertyGetter(typeof(BasicCharacterObject), "AllEquipments");

	public static void AssignEquipment(AgentBuildData agentBuildData)
	{
		if (agentBuildData == null)
		{
			return;
		}
		IAgentOriginBase agentOrigin = agentBuildData.AgentOrigin;
		if (agentOrigin.BattleCombatant == null)
		{
			return;
		}
		BasicCultureObject basicCulture = agentOrigin.BattleCombatant.BasicCulture;
		BasicCharacterObject basicCharacterObject = agentOrigin.BattleCombatant.General;
		if (basicCharacterObject == null && agentBuildData.AgentTeam.Leader != null)
		{
			basicCharacterObject = agentBuildData.AgentTeam.Leader.Character;
		}
		if (AssignedSet.Find(agentBuildData.AgentCharacter) != null && basicCulture != null && basicCharacterObject != null)
		{
			int setIndex = SetAssignments.Instance.GetSetIndex(basicCharacterObject, basicCulture);
			MBReadOnlyList<Equipment> mBReadOnlyList = (MBReadOnlyList<Equipment>)AllEquipments.Invoke(agentBuildData.AgentCharacter, new object[0]);
			Equipment equipment = ((mBReadOnlyList != null && mBReadOnlyList.Count >= setIndex) ? mBReadOnlyList[setIndex].Clone() : null);
			if (equipment != null)
			{
				agentBuildData.Equipment(equipment);
			}
		}
	}
}
