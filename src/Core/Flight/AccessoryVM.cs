using System;
using System.Collections.Generic;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.ViewModels;
using HarmonyLib;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.ViewModelCollection.Inventory;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace SeparatistCrisis.Flight
{
	[ViewModelMixin]
	public sealed class AccessoryVM : BaseViewModelMixin<SPInventoryVM>
	{
		private SPItemVM accessoryItem = new SPItemVM();

		private EquipmentElement displayed;

		private InventoryLogic Logic => (InventoryLogic)AccessTools.Field(typeof(SPInventoryVM), "_inventoryLogic").GetValue(base.ViewModel);

		private CharacterObject Character => (CharacterObject)AccessTools.Field(typeof(SPInventoryVM), "_currentCharacter").GetValue(base.ViewModel);

		private Hero Owner => Character?.HeroObject;

		internal EquipmentElement Selected => Packs.Read(Owner, Logic);

		[DataSourceProperty]
		public string AccessoryLabel
		{
			get
			{
				if (base.ViewModel == null || Character == null)
				{
					return "+ Equip";
				}
				if (base.ViewModel.IsBattleMode && Packs.IsPack(Character.FirstBattleEquipment[EquipmentIndex.Cape]))
				{
					return "Move pack";
				}
				string text = Selected.Item?.StringId;
				if (!(text == "sw_jet_mando"))
				{
					if (!(text == "sw_jet_clone"))
					{
						return "+ Equip";
					}
					return "Clone pack";
				}
				return "Mando pack";
			}
		}

		[DataSourceProperty]
		public SPItemVM AccessoryItem => accessoryItem;

		public AccessoryVM(SPInventoryVM vm)
			: base(vm)
		{
			Packs.Views.Remove(vm);
			Packs.Views.Add(vm, this);
			Packs.Current = new WeakReference<AccessoryVM>(this);
		}

		internal bool Matches(string id, Equipment eq)
		{
			CharacterObject character = Character;
			if (base.ViewModel != null && base.ViewModel.IsBattleMode && character != null)
			{
				if (!(id == character.StringId))
				{
					return eq == character.FirstBattleEquipment;
				}
				return true;
			}
			return false;
		}

		internal bool IsAccessoryDrag(SPItemVM item)
		{
			if (item == accessoryItem)
			{
				return Packs.IsPack(displayed);
			}
			return false;
		}

		public override void OnRefresh()
		{
			if (base.ViewModel == null)
			{
				return;
			}
			try
			{
				EquipmentElement equipmentElement = ((base.ViewModel.IsBattleMode && Character != null) ? Selected : default(EquipmentElement));
				if (!displayed.IsEqualTo(equipmentElement) || displayed.CosmeticItem != equipmentElement.CosmeticItem)
				{
					SPItemVM key = (equipmentElement.IsEmpty ? new SPItemVM() : new SPItemVM(Logic, Character.IsFemale, canCharacterUseItem: true, InventoryScreenHelper.GetActiveInventoryState()?.InventoryMode ?? InventoryScreenHelper.InventoryMode.Default, new ItemRosterElement(equipmentElement, 1), InventoryLogic.InventorySide.BattleEquipment, 0, EquipmentIndex.Cape));
					if (!equipmentElement.IsEmpty)
					{
						Packs.DragOwners.Add(key, this);
					}
					displayed = equipmentElement;
					accessoryItem = key;
					base.OnPropertyChanged("AccessoryItem");
				}
			}
			catch (Exception e)
			{
				Packs.Error(e);
			}
			base.OnPropertyChanged("AccessoryLabel");
		}

		public override void OnFinalize()
		{
			if (base.ViewModel != null)
			{
				Packs.Views.Remove(base.ViewModel);
			}
			if (Packs.Current != null && Packs.Current.TryGetTarget(out var target) && target == this)
			{
				Packs.Current = null;
			}
			base.OnFinalize();
		}

		internal static void Note(string s)
		{
			InformationManager.DisplayMessage(new InformationMessage(s));
		}

		private bool Allowed()
		{
			if (base.ViewModel == null || !base.ViewModel.IsBattleMode || Packs.Save == null || Owner == null || Logic == null || Logic.IsPreviewingItem || Logic.RightMemberRoster == null || Logic.OwnerParty != MobileParty.MainParty || Logic.RightMemberRoster.FindIndexOfTroop(Character) < 0)
			{
				Note("Select a hero in your party and switch to battle equipment.");
				return false;
			}
			return true;
		}

		[DataSourceMethod]
		public void ExecuteAccessory()
		{
			try
			{
				if (!Allowed())
				{
					return;
				}
				Hero hero = Owner;
				List<InquiryElement> list = new List<InquiryElement>();
				if (Packs.IsPack(Selected))
				{
					list.Add(new InquiryElement(EquipmentElement.Invalid, "Unequip accessory", null));
				}
				foreach (ItemRosterElement item in Logic.GetElementsInRoster(InventoryLogic.InventorySide.PlayerInventory))
				{
					EquipmentElement equipmentElement = item.EquipmentElement;
					if (item.Amount > 0 && Packs.IsPack(equipmentElement) && !equipmentElement.IsQuestItem)
					{
						list.Add(new InquiryElement(equipmentElement, equipmentElement.GetModifiedItemName().ToString() + "  ×" + item.Amount, null));
					}
				}
				if (Packs.IsPack(Character.FirstBattleEquipment[EquipmentIndex.Cape]))
				{
					EquipmentElement next = Character.FirstBattleEquipment[EquipmentIndex.Cape];
					if (next.IsQuestItem || Packs.IsPack(Selected))
					{
						Note("Remove the existing pack from the cloak slot first.");
						return;
					}
					AccessTools.Method(typeof(SPInventoryVM), "UnequipEquipment", (Type[])null, (Type[])null).Invoke(base.ViewModel, new object[1] { base.ViewModel.CharacterCloakSlot });
					if (!Packs.IsPack(Character.FirstBattleEquipment[EquipmentIndex.Cape]))
					{
						Apply(next);
					}
					return;
				}
				if (list.Count == 0)
				{
					Note("No jetpacks in party inventory. Choose a Clone or Mandalorian Jetpack.");
					return;
				}
				MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData("Accessories", hero.Name?.ToString() + "  /  " + (Selected.Item?.Name?.ToString() ?? "Empty"), list, isExitShown: true, 1, 1, "Apply", "Cancel", (List<InquiryElement> choices) =>
				{
					if (choices.Count == 1 && base.ViewModel != null && Owner == hero)
					{
						Apply((EquipmentElement)choices[0].Identifier);
					}
				}, null));
			}
			catch (Exception e)
			{
				Packs.Error(e);
				Note("Could not open Accessories.");
			}
		}

		internal void Apply(EquipmentElement next)
		{
			try
			{
				if (!Allowed())
				{
					return;
				}
				Hero owner = Owner;
				InventoryLogic logic = Logic;
				EquipmentElement selected = Selected;
				if (!next.IsEmpty && (!Packs.IsPack(next) || next.IsQuestItem))
				{
					return;
				}
				if (!next.IsEmpty && Packs.IsPack(Character.FirstBattleEquipment[EquipmentIndex.Cape]))
				{
					Note("Remove the jetpack from the cloak slot first.");
				}
				else
				{
					if (selected.IsEqualTo(next) && selected.CosmeticItem == next.CosmeticItem)
					{
						return;
					}
					ItemRoster itemRoster = (AccessTools.Field(typeof(InventoryLogic), "_rosters").GetValue(logic) as ItemRoster[])[1];
					if (!next.IsEmpty)
					{
						ItemRosterElement? itemRosterElement = logic.FindItemFromSide(InventoryLogic.InventorySide.PlayerInventory, next);
						if (!itemRosterElement.HasValue || itemRosterElement.GetValueOrDefault().Amount <= 0)
						{
							Note("This pack is no longer available.");
							return;
						}
					}
					Dictionary<Hero, EquipmentElement> orCreateValue = Packs.Pending.GetOrCreateValue(logic);
					if (!next.IsEmpty)
					{
						itemRoster.AddToCounts(next, -1);
					}
					try
					{
						if (!selected.IsEmpty)
						{
							itemRoster.AddToCounts(selected, 1);
						}
					}
					catch
					{
						if (!next.IsEmpty)
						{
							itemRoster.AddToCounts(next, 1);
						}
						throw;
					}
					if (Packs.Read(owner).IsEqualTo(next) && Packs.Read(owner).CosmeticItem == next.CosmeticItem)
					{
						orCreateValue.Remove(owner);
					}
					else
					{
						orCreateValue[owner] = next;
					}
					Packs.Invalidate();
					((BaseViewModelMixin<SPInventoryVM>)this).OnRefresh();
					AccessTools.Method(typeof(SPInventoryVM), "AfterReset", (Type[])null, (Type[])null).Invoke(base.ViewModel, new object[2] { logic, false });
				}
			}
			catch (Exception e)
			{
				Packs.Error(e);
				Note("Accessory update failed. Cancel inventory to reset.");
			}
		}
	}
}
