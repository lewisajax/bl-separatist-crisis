using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using SandBox.View;
using SandBox.View.Map;
using SandBox.View.Map.Managers;
using SeparatistCrisis.Map;
using SeparatistCrisis.PartyVisuals;
using SeparatistCrisis.PatchTools;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;

namespace SeparatistCrisis.Patches;

public class MapScreenPatches : PatchClass<MapScreenPatches, MapScreen>
{
	protected override IEnumerable<Patch> Prepare()
	{
		return new Patch[2]
		{
			new PatchClass<MapScreenPatches, MapScreen>.Transpiler("InitializeVisualsTranspiler", "InitializeVisuals"),
			new PatchClass<MapScreenPatches, MapScreen>.Prefix("StepSoundsPrefix", "StepSounds")
		};
	}

	private static IEnumerable<CodeInstruction> InitializeVisualsTranspiler(IEnumerable<CodeInstruction> instructions)
	{
		MethodInfo methodInfo = AccessTools.Method(typeof(SandBoxViewVisualManager), "AddEntityComponent", null, new Type[1] { typeof(MobilePartyVisualManager) });
		MethodInfo operand = AccessTools.Method(typeof(SandBoxViewVisualManager), "AddEntityComponent", null, new Type[1] { typeof(SCMobilePartyVisualManager) });
		MethodInfo methodInfo2 = AccessTools.Method(typeof(SandBoxViewVisualManager), "AddEntityComponent", null, new Type[1] { typeof(SettlementVisualManager) });
		MethodInfo operand2 = AccessTools.Method(typeof(SandBoxViewVisualManager), "AddEntityComponent", null, new Type[1] { typeof(SCSettlementVisualManager) });
		foreach (CodeInstruction instruction in instructions)
		{
			if (instruction.opcode == OpCodes.Callvirt && (MethodInfo)instruction.operand == methodInfo)
			{
				instruction.operand = operand;
			}
			if (instruction.opcode == OpCodes.Callvirt && (MethodInfo)instruction.operand == methodInfo2)
			{
				instruction.operand = operand2;
			}
		}
		return instructions;
	}

	private static bool StepSoundsPrefix(MapScreen __instance, MobileParty party)
	{
		if (party.IsVisible && party.MemberRoster.TotalManCount > 0)
		{
			SCMobilePartyVisual partyVisual = SCMobilePartyVisualManager.Current.GetPartyVisual(party.Party);
			if (partyVisual.HumanAgentVisuals != null)
			{
				TerrainType faceTerrainType = Campaign.Current.MapSceneWrapper.GetFaceTerrainType(party.CurrentNavigationFace);
				AgentVisuals agentVisuals = null;
				TerrainTypeSoundSlot soundType = TerrainTypeSoundSlot.Dismounted;
				if (partyVisual.CaravanMountAgentVisuals != null)
				{
					soundType = TerrainTypeSoundSlot.Caravan;
					agentVisuals = partyVisual.CaravanMountAgentVisuals;
				}
				else if (partyVisual.HumanAgentVisuals != null)
				{
					if (partyVisual.MountAgentVisuals != null)
					{
						soundType = TerrainTypeSoundSlot.Mounted;
						if (party.Army != null && party.AttachedParties.Count > 0)
						{
							soundType = TerrainTypeSoundSlot.ArmyMounted;
						}
						agentVisuals = partyVisual.MountAgentVisuals;
					}
					else
					{
						soundType = TerrainTypeSoundSlot.Dismounted;
						if (party.Army != null && party.AttachedParties.Count > 0)
						{
							soundType = TerrainTypeSoundSlot.ArmyDismounted;
						}
						agentVisuals = partyVisual.HumanAgentVisuals;
					}
				}
				if (party.AttachedTo == null)
				{
					MBMapScene.TickStepSound(__instance.MapScene, agentVisuals.GetVisuals(), (int)faceTerrainType, soundType, party.AttachedParties.Count);
				}
			}
		}
		return false;
	}
}
