using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.Behaviors;

internal sealed class SCEquipmentCleanup : CampaignBehaviorBase
{
	private static bool installed;

	private static readonly MethodInfo SetNotMerchandise = AccessTools.PropertySetter(typeof(ItemObject), "NotMerchandise");

	private static readonly MethodInfo GetEquipments = AccessTools.PropertyGetter(typeof(BasicCharacterObject), "AllEquipments");

	internal static bool Blocked(ItemObject item)
	{
		if (item != null && !SCEquipmentCatalog.ConversionItems.Contains(item.StringId))
		{
			if (!SCEquipmentCatalog.NativeEquipment.Contains(item.StringId))
			{
				return item.IsCraftedWeapon;
			}
			return true;
		}
		return false;
	}

	internal static void Install()
	{
		if (installed)
		{
			return;
		}
		Harmony harmony = new Harmony("separatistcrisis.equipment.cleanup");
		foreach (MethodInfo item in from m in AccessTools.GetDeclaredMethods(typeof(InventoryLogic))
			where m.Name == "Initialize"
			select m)
		{
			harmony.Patch(item, new HarmonyMethod(typeof(SCEquipmentCleanup), "BeforeInventory"));
		}
		harmony.Patch(AccessTools.Method(typeof(Equipment), "GetRandomEquipmentElements"), null, new HarmonyMethod(typeof(SCEquipmentCleanup), "AfterRandomEquipment"));
		installed = true;
	}

	private static void BeforeInventory(object[] __args)
	{
		foreach (object obj in __args)
		{
			if (obj is ItemRoster roster)
			{
				CleanRoster(roster);
			}
		}
	}

	private static void AfterRandomEquipment(Equipment __result)
	{
		CleanEquipment(__result);
	}

	internal static void PrepareDefinitions()
	{
		foreach (ItemObject objectType in MBObjectManager.Instance.GetObjectTypeList<ItemObject>())
		{
			if (Blocked(objectType))
			{
				SetNotMerchandise.Invoke(objectType, new object[1] { true });
			}
		}
		if (Game.Current?.GameType is Campaign)
		{
			foreach (CharacterObject objectType2 in MBObjectManager.Instance.GetObjectTypeList<CharacterObject>())
			{
				foreach (Equipment item in (IEnumerable<Equipment>)GetEquipments.Invoke(objectType2, null))
				{
					CleanEquipment(item);
				}
			}
		}
		else
		{
			foreach (BasicCharacterObject objectType3 in MBObjectManager.Instance.GetObjectTypeList<BasicCharacterObject>())
			{
				foreach (Equipment item2 in (IEnumerable<Equipment>)GetEquipments.Invoke(objectType3, null))
				{
					CleanEquipment(item2);
				}
			}
		}
		Debug.Print("[SC Equipment] Native equipment removed from merchandise and character rosters; conversion items preserved.");
	}

	public override void RegisterEvents()
	{
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSession);
		CampaignEvents.DailyTickPartyEvent.AddNonSerializedListener(this, OnParty);
		CampaignEvents.DailyTickTownEvent.AddNonSerializedListener(this, OnTown);
		CampaignEvents.SettlementEntered.AddNonSerializedListener(this, OnEntered);
	}

	public override void SyncData(IDataStore dataStore)
	{
	}

	private void OnSession(CampaignGameStarter starter)
	{
		PrepareDefinitions();
		foreach (Settlement item in Settlement.All)
		{
			CleanRoster(item.ItemRoster);
		}
		foreach (MobileParty item2 in MobileParty.All)
		{
			OnParty(item2);
		}
		foreach (Hero allAliveHero in Hero.AllAliveHeroes)
		{
			CleanEquipment(allAliveHero.BattleEquipment);
			CleanEquipment(allAliveHero.CivilianEquipment);
			CleanEquipment(allAliveHero.StealthEquipment);
		}
	}

	private void OnParty(MobileParty party)
	{
		CleanRoster(party?.ItemRoster);
	}

	private void OnTown(Town town)
	{
		CleanRoster(town?.Settlement?.ItemRoster);
	}

	private void OnEntered(MobileParty party, Settlement settlement, Hero hero)
	{
		if (party == MobileParty.MainParty)
		{
			CleanRoster(settlement?.ItemRoster);
			CleanRoster(party.ItemRoster);
		}
	}

	internal static void CleanRoster(ItemRoster roster)
	{
		if (roster == null)
		{
			return;
		}
		foreach (ItemRosterElement item in roster.ToList())
		{
			if (Blocked(item.EquipmentElement.Item))
			{
				roster.AddToCounts(item.EquipmentElement, -item.Amount);
			}
		}
	}

	internal static void CleanEquipment(Equipment equipment)
	{
		if (equipment == null)
		{
			return;
		}
		for (int i = 0; i < 12; i++)
		{
			ItemObject item = equipment[i].Item;
			if (Blocked(item))
			{
				string text = null;
				switch (item.ItemType)
				{
				case ItemObject.ItemTypeEnum.HeadArmor:
					text = "sc_civilian_cap";
					break;
				case ItemObject.ItemTypeEnum.BodyArmor:
					text = "sc_civilian_suit";
					break;
				case ItemObject.ItemTypeEnum.HandArmor:
					text = "sc_civilian_gloves";
					break;
				case ItemObject.ItemTypeEnum.LegArmor:
					text = "sc_civilian_boots";
					break;
				case ItemObject.ItemTypeEnum.OneHandedWeapon:
				case ItemObject.ItemTypeEnum.TwoHandedWeapon:
				case ItemObject.ItemTypeEnum.Polearm:
					text = "ancient_vibrosword";
					break;
				case ItemObject.ItemTypeEnum.Bow:
				case ItemObject.ItemTypeEnum.Crossbow:
					text = "model_73_pistol";
					break;
				case ItemObject.ItemTypeEnum.Arrows:
				case ItemObject.ItemTypeEnum.Bolts:
					text = "blaster_bolt_medium_blue";
					break;
				}
				ItemObject itemObject = ((text == null) ? null : MBObjectManager.Instance.GetObject<ItemObject>(text));
				equipment[i] = ((itemObject == null) ? default(EquipmentElement) : new EquipmentElement(itemObject));
			}
		}
	}
}
