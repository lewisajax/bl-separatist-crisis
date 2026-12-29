using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using TaleWorlds.ModuleManager;

namespace SeparatistCrisis.BountyHunting;

public static class BountyDefinitionRegistry
{
	private static List<BountyDefinition> _definitions = new List<BountyDefinition>();

	public static IReadOnlyList<BountyDefinition> Definitions => _definitions;

	public static BountyDefinition GetById(string id)
	{
		return _definitions.FirstOrDefault((BountyDefinition d) => d.Id == id);
	}

	public static void LoadDefinitions()
	{
		_definitions = new List<BountyDefinition>();
		string text;
		try
		{
			text = Path.Combine(ModuleHelper.GetModuleFullPath(SubModule.Name), "ModuleData", "BountyDefinitions.xml");
		}
		catch (Exception arg)
		{
			BountyLogger.Log($"BountyDefinitionRegistry.LoadDefinitions: ABORT — could not resolve module path via ModuleHelper: {arg}. Falling back to hardcoded defaults.");
			LoadHardcodedDefaults();
			return;
		}
		if (!File.Exists(text))
		{
			BountyLogger.Log("BountyDefinitionRegistry.LoadDefinitions: file not found at '" + text + "'. Falling back to hardcoded defaults.");
			LoadHardcodedDefaults();
			return;
		}
		try
		{
			XDocument xDocument = XDocument.Load(text);
			foreach (XElement item in xDocument.Root?.Elements("BountyDefinition") ?? Enumerable.Empty<XElement>())
			{
				BountyDefinition bountyDefinition = ParseDefinition(item);
				if (bountyDefinition != null)
				{
					_definitions.Add(bountyDefinition);
				}
			}
			BountyLogger.Log($"BountyDefinitionRegistry.LoadDefinitions: loaded {_definitions.Count} definition(s) from '{text}'.");
		}
		catch (Exception arg2)
		{
			BountyLogger.Log($"BountyDefinitionRegistry.LoadDefinitions: EXCEPTION parsing '{text}': {arg2}. Falling back to hardcoded defaults.");
			LoadHardcodedDefaults();
			return;
		}
		if (_definitions.Count == 0)
		{
			BountyLogger.Log("BountyDefinitionRegistry.LoadDefinitions: file parsed but produced zero definitions. Falling back to hardcoded defaults.");
			LoadHardcodedDefaults();
		}
	}

	private static BountyDefinition ParseDefinition(XElement el)
	{
		try
		{
			BountyDefinition bountyDefinition = new BountyDefinition
			{
				Id = (string)el.Attribute("id"),
				Name = (((string)el.Element("Name")) ?? ((string)el.Attribute("id"))),
				Description = (((string)el.Element("Description")) ?? "")
			};
			if (string.IsNullOrEmpty(bountyDefinition.Id))
			{
				BountyLogger.Log("BountyDefinitionRegistry.ParseDefinition: skipped a <BountyDefinition> with no 'id' attribute.");
				return null;
			}
			string text = ((string)el.Attribute("spawnType")) ?? ((string)el.Element("SpawnType"));
			if (!Enum.TryParse<BountySpawnType>(text, out var result))
			{
				BountyLogger.Log("BountyDefinitionRegistry.ParseDefinition: '" + bountyDefinition.Id + "' has invalid/missing spawnType '" + text + "' — skipped.");
				return null;
			}
			bountyDefinition.SpawnType = result;
			XElement xElement = el.Element("ValueRange");
			if (xElement != null)
			{
				bountyDefinition.MinValue = ((int?)xElement.Attribute("min")) ?? bountyDefinition.MinValue;
				bountyDefinition.MaxValue = ((int?)xElement.Attribute("max")) ?? bountyDefinition.MaxValue;
			}
			XElement xElement2 = el.Element("ExpiryDaysRange");
			if (xElement2 != null)
			{
				bountyDefinition.MinExpiryDays = ((int?)xElement2.Attribute("min")) ?? bountyDefinition.MinExpiryDays;
				bountyDefinition.MaxExpiryDays = ((int?)xElement2.Attribute("max")) ?? bountyDefinition.MaxExpiryDays;
			}
			XElement xElement3 = el.Element("Settlements");
			if (xElement3 != null)
			{
				foreach (XElement item in xElement3.Elements("SettlementId"))
				{
					string text2 = (string)item;
					if (!string.IsNullOrWhiteSpace(text2))
					{
						bountyDefinition.SettlementIds.Add(text2.Trim());
					}
				}
			}
			XElement xElement4 = el.Element("HeroTemplate");
			if (xElement4 != null)
			{
				bountyDefinition.Template = ParseHeroTemplate(xElement4);
			}
			bountyDefinition.ExistingLordId = (string)el.Element("ExistingLordId");
			if (string.IsNullOrWhiteSpace(bountyDefinition.ExistingLordId))
			{
				bountyDefinition.ExistingLordId = null;
			}
			bountyDefinition.FactionId = (string)el.Element("FactionId");
			if (string.IsNullOrWhiteSpace(bountyDefinition.FactionId))
			{
				bountyDefinition.FactionId = null;
			}
			bountyDefinition.TargetFactionId = (string)el.Element("TargetFactionId");
			if (string.IsNullOrWhiteSpace(bountyDefinition.TargetFactionId))
			{
				bountyDefinition.TargetFactionId = null;
			}
			bountyDefinition.BountyFactionId = (string)el.Element("BountyFactionId");
			if (string.IsNullOrWhiteSpace(bountyDefinition.BountyFactionId))
			{
				bountyDefinition.BountyFactionId = null;
			}
			bountyDefinition.PatrolCenterSettlementId = (string)el.Element("PatrolCenterSettlementId");
			bountyDefinition.PatrolRadius = ((float?)el.Element("PatrolRadius")) ?? bountyDefinition.PatrolRadius;
			XElement xElement5 = el.Element("Troop");
			if (xElement5 != null)
			{
				string text3 = (string)xElement5.Attribute("id");
				if (!string.IsNullOrWhiteSpace(text3))
				{
					bountyDefinition.TroopId = text3.Trim();
				}
				bountyDefinition.TroopCount = ((int?)xElement5.Attribute("count")) ?? bountyDefinition.TroopCount;
			}
			bountyDefinition.ThugCount = ((int?)el.Element("ThugCount")) ?? bountyDefinition.ThugCount;
			return bountyDefinition;
		}
		catch (Exception arg)
		{
			BountyLogger.Log($"BountyDefinitionRegistry.ParseDefinition: EXCEPTION parsing one <BountyDefinition> element: {arg}");
			return null;
		}
	}

	private static string NormalizeSlotName(string rawSlotName)
	{
		if (string.IsNullOrEmpty(rawSlotName))
		{
			return rawSlotName;
		}
		if (rawSlotName.StartsWith("Item", StringComparison.OrdinalIgnoreCase) && rawSlotName.Length > 4 && int.TryParse(rawSlotName.Substring(4), out var result))
		{
			return $"Weapon{result}";
		}
		return rawSlotName;
	}

	private static string NormalizeItemId(string rawItemId)
	{
		if (string.IsNullOrEmpty(rawItemId))
		{
			return rawItemId;
		}
		if (!rawItemId.StartsWith("Item.", StringComparison.OrdinalIgnoreCase))
		{
			return rawItemId;
		}
		return rawItemId.Substring("Item.".Length);
	}

	private static HeroTemplate ParseHeroTemplate(XElement templateEl)
	{
		HeroTemplate heroTemplate = new HeroTemplate();
		string text = (string)templateEl.Element("CharacterTemplateId");
		if (!string.IsNullOrWhiteSpace(text))
		{
			heroTemplate.CharacterTemplateId = text.Trim();
		}
		heroTemplate.NameText = ((string)templateEl.Element("NameText")) ?? heroTemplate.NameText;
		XElement xElement = templateEl.Element("AgeRange");
		if (xElement != null)
		{
			heroTemplate.MinAge = ((int?)xElement.Attribute("min")) ?? heroTemplate.MinAge;
			heroTemplate.MaxAge = ((int?)xElement.Attribute("max")) ?? heroTemplate.MaxAge;
		}
		XElement xElement2 = templateEl.Element("Equipment");
		if (xElement2 != null && xElement2.Elements("Slot").Any())
		{
			foreach (XElement item in xElement2.Elements("Slot"))
			{
				string text2 = (string)item.Attribute("name");
				string text3 = (string)item.Attribute("item");
				if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3))
				{
					heroTemplate.EquipmentSlots[NormalizeSlotName(text2)] = NormalizeItemId(text3);
				}
			}
		}
		foreach (XElement item2 in templateEl.Elements("Equipment"))
		{
			string text4 = (string)item2.Attribute("slot");
			string text5 = (string)item2.Attribute("id");
			if (!string.IsNullOrEmpty(text4) && !string.IsNullOrEmpty(text5))
			{
				heroTemplate.EquipmentSlots[NormalizeSlotName(text4)] = NormalizeItemId(text5);
			}
		}
		XElement xElement3 = templateEl.Element("BodyProperties");
		if (xElement3 != null)
		{
			string text6 = (string)xElement3.Attribute("weight");
			string text7 = (string)xElement3.Attribute("build");
			string text8 = (string)xElement3.Attribute("key");
			if (!string.IsNullOrEmpty(text6) && !string.IsNullOrEmpty(text7) && !string.IsNullOrEmpty(text8))
			{
				heroTemplate.HasBodyProperties = true;
				heroTemplate.BodyPropertiesWeight = (float.TryParse(text6, out var result) ? result : 0.5f);
				heroTemplate.BodyPropertiesBuild = (float.TryParse(text7, out var result2) ? result2 : 0.5f);
				heroTemplate.BodyPropertiesKeyHex = text8.Trim();
			}
			else
			{
				BountyLogger.Log("BountyDefinitionRegistry.ParseHeroTemplate: <BodyProperties> element is missing one of weight/build/key — ignored.");
			}
		}
		return heroTemplate;
	}

	private static void LoadHardcodedDefaults()
	{
		_definitions = new List<BountyDefinition>
		{
			new BountyDefinition
			{
				Id = "wandering_lord_bounty",
				Name = "Wanted Criminal",
				SpawnType = BountySpawnType.Wandering,
				MinValue = 500,
				MaxValue = 5000,
				MinExpiryDays = 10,
				MaxExpiryDays = 30
			},
			new BountyDefinition
			{
				Id = "settlement_gang_bounty",
				Name = "Gang Leader",
				SpawnType = BountySpawnType.SettlementGang,
				MinValue = 500,
				MaxValue = 5000,
				MinExpiryDays = 10,
				MaxExpiryDays = 30,
				Template = new HeroTemplate
				{
					CharacterTemplateId = "jabba",
					NameText = "Gang Leader",
					MinAge = 25,
					MaxAge = 45
				}
			}
		};
		BountyLogger.Log($"BountyDefinitionRegistry.LoadHardcodedDefaults: loaded {_definitions.Count} built-in default definition(s).");
	}
}
