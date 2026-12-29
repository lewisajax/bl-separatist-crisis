using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Library;

namespace SeparatistCrisis.Behaviors;

internal abstract class SCVillageSceneBehavior : CampaignBehaviorBase
{
	private readonly string _sceneName;

	private readonly string _configuration;

	private HashSet<string> _villages = new HashSet<string>(StringComparer.Ordinal);

	protected SCVillageSceneBehavior(string sceneName, string configuration)
	{
		_sceneName = sceneName;
		_configuration = configuration;
	}

	public override void RegisterEvents()
	{
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);
		CampaignEvents.BeforeSettlementEnteredEvent.AddNonSerializedListener(this, BeforeSettlementEntered);
	}

	public override void SyncData(IDataStore dataStore)
	{
	}

	internal static HashSet<string> ReadAssignmentTargets(string path, string sceneName)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		if (!File.Exists(path))
		{
			return hashSet;
		}
		XmlDocument xmlDocument = new XmlDocument
		{
			XmlResolver = null
		};
		xmlDocument.Load(path);
		if (xmlDocument.DocumentElement?.Name != "VillageSceneAssignments" || xmlDocument.DocumentElement.GetAttribute("scene") != sceneName)
		{
			return hashSet;
		}
		foreach (XmlNode item in xmlDocument.DocumentElement.SelectNodes("Village"))
		{
			string text = item.Attributes?["id"]?.Value;
			if (!string.IsNullOrEmpty(text))
			{
				hashSet.Add(text);
			}
		}
		return hashSet;
	}

	private void OnSessionLaunched(CampaignGameStarter starter)
	{
		string fullPath = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(typeof(SubModule).Assembly.Location), "..", ".."));
		string path = Path.Combine(fullPath, "SceneObj", _sceneName, "scene.xscene");
		if (!File.Exists(path))
		{
			Debug.Print("SC villages: prepared scene missing: " + _sceneName + "; leaving existing scenes in place.");
			return;
		}
		_villages = ReadAssignmentTargets(Path.Combine(fullPath, "ModuleData", _configuration), _sceneName);
		int num = 0;
		foreach (Settlement item in Settlement.All)
		{
			if (Refresh(item))
			{
				num++;
			}
		}
		Debug.Print($"SC villages: applied {_sceneName} to {num} configured villages.");
	}

	private void BeforeSettlementEntered(MobileParty party, Settlement settlement, Hero hero)
	{
		if (party == MobileParty.MainParty)
		{
			Refresh(settlement);
		}
	}

	private bool Refresh(Settlement settlement)
	{
		if (settlement == null || !settlement.IsVillage || !_villages.Contains(settlement.StringId))
		{
			return false;
		}
		Location location = settlement.LocationComplex?.GetLocationWithId("village_center");
		if (location == null)
		{
			return false;
		}
		ApplyScene(location, _sceneName);
		return true;
	}

	internal static void ApplyScene(Location location, string sceneName)
	{
		for (int i = 0; i < 4; i++)
		{
			location.SetSceneName(i, sceneName);
		}
	}
}
