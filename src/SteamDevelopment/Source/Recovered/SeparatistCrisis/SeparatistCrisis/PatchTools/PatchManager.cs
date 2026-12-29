using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using SeparatistCrisis.BountyHunting.Patches;
using SeparatistCrisis.Patches;

namespace SeparatistCrisis.PatchTools;

public sealed class PatchManager
{
	private readonly PatchClass.Patch[] _patches;

	private static readonly PatchClass[] _mainPatchClasses = new PatchClass[10]
	{
		new OnNewGameCreatedPatch(),
		new OnNewGameCreatedPartialFollowUpPatch(),
		new InitializeSandboxXMLsPatch(),
		new GetGameKeyCategoriesListPatch(),
		new SpawnAgentPatch(),
		new MapScreenPatches(),
		new TradeBoundPatch(),
		new CampaignObjectManagerOnGameLoadedPatch(),
		new CampaignObjectManagerOnInitPatch(),
		new CampaignSetLoadingParamsPatch()
	};

	private static readonly PatchClass[] _campaignPatchClasses = new PatchClass[7]
	{
		new AiPatrollingBehaviorSafetyPatch(),
		new DoCaptureHeroesPatch(),
		new AlleyModelPatch(),
		new AlleyFightEndPatch(),
		new AlleyThugConversationPatch(),
		new MapBarBountyButtonPatch(),
		new PlayerIsAtSeaConversationPatch()
	};

	public static PatchManager? MainInstance { get; private set; }

	public static PatchManager? CampaignInstance { get; private set; }

	public static IReadOnlyList<PatchClass> MainPatchClasses => _mainPatchClasses;

	public static IReadOnlyList<PatchClass> CampaignPatchClasses => _campaignPatchClasses;

	public IReadOnlyList<PatchClass.Patch> Patches => _patches;

	public Harmony Harmony { get; init; }

	public static void ApplyMainPatches(string harmonyId)
	{
		if (MainInstance != null)
		{
			throw new InvalidOperationException("Cannot call PatchManager.ApplyMainPatches more than once!");
		}
		MainInstance = new PatchManager(harmonyId);
	}

	public static void ApplyCampaignPatches(string harmonyId)
	{
		if (CampaignInstance == null)
		{
			CampaignInstance = new PatchManager(harmonyId, useMainPatches: false);
		}
	}

	public static void RemoveCampaignPatches()
	{
		if (CampaignInstance == null)
		{
			throw new InvalidOperationException("Cannot call PatchManager.RemoveCampaignPatches before calling PatchManager.ApplyCampaignPatches!");
		}
		foreach (PatchClass.Patch patch in CampaignInstance.Patches)
		{
			patch.Remove(CampaignInstance.Harmony);
		}
		CampaignInstance = null;
	}

	private PatchManager(string harmonyId, bool useMainPatches = true)
	{
		Harmony = new Harmony(harmonyId);
		_patches = (useMainPatches ? _mainPatchClasses : _campaignPatchClasses).SelectMany((PatchClass pc) => pc.Patches).ToArray();
		PatchClass.Patch[] patches = _patches;
		foreach (PatchClass.Patch patch in patches)
		{
			patch.Apply(Harmony);
		}
	}
}
