using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using Bannerlord.UIExtenderEx;
using Bannerlord.UIExtenderEx.ViewModels;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.ViewModelCollection.Inventory;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.Tableaus;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.Flight
{
	internal static class Packs
	{
		private sealed class Extra
		{
			internal EquipmentElement Item;
		}

		private sealed class PreviewState
		{
			public string Id;

			public int Revision;
		}

		internal static AccessoryCampaign Save;

		internal static UIExtender UI;

		internal static readonly ConditionalWeakTable<InventoryLogic, Dictionary<Hero, EquipmentElement>> Pending = new ConditionalWeakTable<InventoryLogic, Dictionary<Hero, EquipmentElement>>();

		internal static readonly ConditionalWeakTable<SPInventoryVM, AccessoryVM> Views = new ConditionalWeakTable<SPInventoryVM, AccessoryVM>();

		internal static WeakReference<AccessoryVM> Current;

		internal static readonly ConditionalWeakTable<SPItemVM, AccessoryVM> DragOwners = new ConditionalWeakTable<SPItemVM, AccessoryVM>();

		private static readonly ConditionalWeakTable<Equipment, Extra> Attached = new ConditionalWeakTable<Equipment, Extra>();

		private static readonly ConditionalWeakTable<CharacterTableau, PreviewState> Previews = new ConditionalWeakTable<CharacterTableau, PreviewState>();

		private static int revision;

		private static bool rebuildHook;

		internal static bool IsPack(EquipmentElement e)
		{
			if (!(e.Item?.StringId == "sw_jet_mando"))
			{
				return e.Item?.StringId == "sw_jet_clone";
			}
			return true;
		}

		internal static void Error(Exception e)
		{
			try
			{
				File.AppendAllText(System.IO.Path.Combine(Swtc.ModuleDir, "sc_accessories.log"), e?.ToString() + Environment.NewLine);
			}
			catch
			{
			}
		}

		internal static EquipmentElement Read(Hero hero, InventoryLogic logic = null)
		{
			if (hero != null && Save != null)
			{
				if (logic != null && Pending.TryGetValue(logic, out var value) && value.TryGetValue(hero, out var value2))
				{
					return value2;
				}
				if (Save.slots.TryGetValue(hero, out value2))
				{
					return value2;
				}
			}
			return default;
		}

		internal static EquipmentElement Troop(string id)
		{
			object obj;
			if (id == null || !id.StartsWith("212_clone_airborne_", StringComparison.Ordinal))
			{
				switch (id)
				{
				default:
					obj = null;
					break;
				case "sc_hemp_mando_fettelite":
				case "sc_goal_death_watch_0":
				case "sc_goal_death_watch_1":
					obj = "sw_jet_mando";
					break;
				}
			}
			else
			{
				obj = "sw_jet_clone";
			}
			string text = (string)obj;
			if (text == null)
			{
				return default;
			}
			ItemObject itemObject = MBObjectManager.Instance.GetObject<ItemObject>(text);
			if (itemObject != null)
			{
				return new EquipmentElement(itemObject);
			}
			return default;
		}

		internal static void Draw(MBAgentVisuals v, EquipmentElement e)
		{
			if (v == null || !IsPack(e))
			{
				return;
			}
			MetaMesh copy = MetaMesh.GetCopy(e.Item.MultiMeshName, showErrors: false, mayReturnNull: true);
			if (copy == null)
			{
				return;
			}
			try
			{
				v.AddMultiMesh(copy, MBAgentVisuals.GetBodyMeshIndex(EquipmentIndex.Cape));
			}
			finally
			{
				copy.ManualInvalidate();
			}
		}

		internal static string ForAgent(Agent a, Equipment eq)
		{
			if (eq.IsCivilian || eq.IsStealth || IsPack(eq[EquipmentIndex.Cape]))
			{
				return null;
			}
			EquipmentElement e = ((a.Character is CharacterObject { IsHero: not false } characterObject) ? Read(characterObject.HeroObject) : Troop(a.Character?.StringId));
			if (!IsPack(e))
			{
				return null;
			}
			try
			{
				if (!rebuildHook)
				{
					Draw(a.AgentVisuals, e);
				}
			}
			catch (Exception e2)
			{
				Error(e2);
			}
			return e.Item.StringId;
		}

		private static void BeforeStats(Agent __0, Equipment __1)
		{
			try
			{
				if (__1 == null || __0 == null || !__0.IsHuman)
				{
					return;
				}
				Attached.Remove(__1);
				if (!__1.IsCivilian && !__1.IsStealth && !IsPack(__1[EquipmentIndex.Cape]))
				{
					EquipmentElement equipmentElement = ((__0.Character is CharacterObject { IsHero: not false } characterObject) ? Read(characterObject.HeroObject) : Troop(__0.Character?.StringId));
					if (IsPack(equipmentElement))
					{
						Attached.Add(__1, new Extra
						{
							Item = equipmentElement
						});
					}
				}
			}
			catch (Exception e)
			{
				Error(e);
			}
		}

		private static void ExtraArmor(Equipment __instance, ref float __result)
		{
			if (Attached.TryGetValue(__instance, out var value))
			{
				__result += value.Item.GetModifiedBodyArmor();
			}
		}

		private static void ExtraWeight(Equipment __instance, bool __0, ref float __result)
		{
			if (__0 && Attached.TryGetValue(__instance, out var value))
			{
				__result += value.Item.GetEquipmentElementWeight();
			}
		}

		private static void ArmorLabel(SPInventoryVM __instance)
		{
			if (__instance.IsBattleMode && Views.TryGetValue(__instance, out var value) && IsPack(value.Selected))
			{
				__instance.CurrentCharacterBodyArmor += value.Selected.GetModifiedBodyArmor();
			}
		}

		private static void WeightLabel(SPInventoryVM __instance)
		{
			if (__instance.IsBattleMode && Views.TryGetValue(__instance, out var value) && IsPack(value.Selected) && float.TryParse(__instance.CurrentCharacterTotalEncumbrance, out var result))
			{
				__instance.CurrentCharacterTotalEncumbrance = (result + value.Selected.GetEquipmentElementWeight()).ToString("0.0");
			}
		}

		internal static void Invalidate()
		{
			revision++;
		}

		private static void PreviewTick(CharacterTableau __instance, string ____charStringId, AgentVisuals ____agentVisuals, AgentVisuals ____oldAgentVisuals, ref bool ____isVisualsDirty)
		{
			try
			{
				if (____agentVisuals == null && ____oldAgentVisuals == null)
				{
					return;
				}
				PreviewState orCreateValue = Previews.GetOrCreateValue(__instance);
				if (orCreateValue.Id == ____charStringId && orCreateValue.Revision == revision)
				{
					return;
				}
				bool flag = orCreateValue.Revision != revision;
				bool flag2 = orCreateValue.Id != ____charStringId;
				orCreateValue.Id = ____charStringId;
				orCreateValue.Revision = revision;
				if (flag2)
				{
					if (____agentVisuals != null && ____agentVisuals.GetCharacterObjectID() != orCreateValue.Id)
					{
						____agentVisuals.SetCharacterObjectID(orCreateValue.Id);
						____isVisualsDirty = true;
					}
					if (____oldAgentVisuals != null && ____oldAgentVisuals.GetCharacterObjectID() != orCreateValue.Id)
					{
						____oldAgentVisuals.SetCharacterObjectID(orCreateValue.Id);
						____isVisualsDirty = true;
					}
				}
				if (flag && !string.IsNullOrEmpty(orCreateValue.Id))
				{
					____isVisualsDirty = true;
				}
			}
			catch (Exception e)
			{
				Error(e);
			}
		}

		private static void Equipped(Agent __instance)
		{
			try
			{
				if (__instance != null && __instance.IsHuman && __instance.SpawnEquipment != null)
				{
					Equipment spawnEquipment = __instance.SpawnEquipment;
					BeforeStats(__instance, spawnEquipment);
					if (Attached.TryGetValue(spawnEquipment, out var value))
					{
						Draw(__instance.AgentVisuals, value.Item);
					}
				}
			}
			catch (Exception e)
			{
				Error(e);
			}
		}

		internal static void Init()
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			Harmony harmony = new Harmony("SeparatistCrisis.Core.Accessories");
			Hook(typeof(InventoryLogic), "DoneLogic", "Done");
			Hook(typeof(InventoryLogic), "ResetLogic", "Reset", pre: true);
			Hook(typeof(InventoryLogic), "IsThereAnyChanges", "Changed");
			Hook(typeof(SPInventoryVM), "UpdateCharacterEquipment", "Refresh");
			Hook(typeof(SPInventoryVM), "EquipEquipment", "Equip", pre: true);
			Hook(typeof(SPInventoryVM), "ExecuteTransferWithParameters", "Drop", pre: true);
			UI = UIExtender.Create("SeparatistCrisis.Accessories");
			UI.Register((IEnumerable<Type>)new Type[2]
			{
				typeof(AccessoryVM),
				typeof(AccessorySlot)
			});
			UI.Enable();
			Hook(typeof(AgentVisuals), "AddArmorMultiMeshesToAgentEntity", "Preview");
			Hook(typeof(AgentDrivenProperties), "InitializeDrivenProperties", "BeforeStats", pre: true);
			Hook(typeof(Equipment), "GetHumanBodyArmorSum", "ExtraArmor");
			Hook(typeof(Equipment), "GetTotalWeightOfArmor", "ExtraWeight");
			Hook(typeof(SPInventoryVM), "UpdateCharacterArmorValues", "ArmorLabel");
			Hook(typeof(SPInventoryVM), "RefreshCharacterTotalWeight", "WeightLabel");
			Hook(typeof(Agent), "EquipItemsFromSpawnEquipment", "Equipped");
			rebuildHook = true;
			Hook(typeof(CharacterTableau), "OnTick", "PreviewTick", pre: true);
			void Hook(Type type, string name, string method, bool pre = false)
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected Obj, but got Unknown
				HarmonyMethod val = new HarmonyMethod(typeof(Packs), method, (Type[])null);
				harmony.Patch((MethodBase)AccessTools.Method(type, name, (Type[])null, (Type[])null), pre ? val : null, pre ? null : val, (HarmonyMethod)null, (HarmonyMethod)null);
			}
		}

		private static void Preview(AgentVisuals __instance, AgentVisualsData ____data)
		{
			try
			{
				Equipment equipment = ____data?.EquipmentData;
				if (equipment == null || equipment.IsCivilian || equipment.IsStealth || IsPack(equipment[EquipmentIndex.Cape]))
				{
					return;
				}
				string characterObjectID = __instance.GetCharacterObjectID();
				EquipmentElement e = Troop(characterObjectID);
				if (Current != null && Current.TryGetTarget(out var target) && target.Matches(characterObjectID, equipment))
				{
					e = target.Selected;
				}
				else if (!string.IsNullOrEmpty(characterObjectID) && Save != null && Save.slots.Count > 0)
				{
					CharacterObject characterObject = MBObjectManager.Instance.GetObject<CharacterObject>(characterObjectID);
					if (characterObject != null && characterObject.IsHero)
					{
						e = Read(characterObject.HeroObject);
					}
				}
				if (IsPack(e))
				{
					Draw(____data.AgentVisuals, e);
				}
			}
			catch (Exception e2)
			{
				Error(e2);
			}
		}

		private static void Done(InventoryLogic __instance, bool __result)
		{
			if (!__result || Save == null || !Pending.TryGetValue(__instance, out var value))
			{
				return;
			}
			foreach (KeyValuePair<Hero, EquipmentElement> item in value)
			{
				if (IsPack(item.Value))
				{
					Save.slots[item.Key] = item.Value;
				}
				else
				{
					Save.slots.Remove(item.Key);
				}
			}
			Pending.Remove(__instance);
			Invalidate();
		}

		private static void Reset(InventoryLogic __instance)
		{
			Pending.Remove(__instance);
			Invalidate();
		}

		private static void Changed(InventoryLogic __instance, ref bool __result)
		{
			if (Pending.TryGetValue(__instance, out var value) && value.Count > 0)
			{
				__result = true;
			}
		}

		private static void Refresh(SPInventoryVM __instance)
		{
			if (Views.TryGetValue(__instance, out var value))
			{
				((BaseViewModelMixin<SPInventoryVM>)value).OnRefresh();
			}
		}

		private static bool Drop(SPInventoryVM __instance, SPItemVM __0, int __1, string __2)
		{
			if (!Views.TryGetValue(__instance, out var value))
			{
				return __2 != "SCAccessory";
			}
			if (__0 != null && DragOwners.TryGetValue(__0, out var value2))
			{
				if (__2 == "PlayerInventory" && value2 == value && value.IsAccessoryDrag(__0))
				{
					value.Apply(default);
				}
				return false;
			}
			if (__2 != "SCAccessory")
			{
				return true;
			}
			if (__0 != null && __0.InventorySide == InventoryLogic.InventorySide.PlayerInventory && IsPack(__0.ItemRosterElement.EquipmentElement) && __0.IsTransferable)
			{
				value.Apply(__0.ItemRosterElement.EquipmentElement);
			}
			else
			{
				AccessoryVM.Note("Drag a jetpack from your party inventory.");
			}
			return false;
		}

		private static bool Equip(SPInventoryVM __instance, SPItemVM __0)
		{
			if (__0 == null || !IsPack(__0.ItemRosterElement.EquipmentElement) || !Views.TryGetValue(__instance, out var value))
			{
				return true;
			}
			if (DragOwners.TryGetValue(__0, out var _))
			{
				return false;
			}
			if (__0.InventorySide == InventoryLogic.InventorySide.PlayerInventory)
			{
				value.Apply(__0.ItemRosterElement.EquipmentElement);
			}
			else
			{
				AccessoryVM.Note("Move the jetpack to your inventory first.");
			}
			return false;
		}
	}
}
