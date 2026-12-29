using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using SeparatistCrisis.Behaviors;
using SeparatistCrisis.CampaignSystem;
using SeparatistCrisis.ObjectTypes;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace SCRemainingFixes;

internal static class ShipMapFix
{
	private static readonly Dictionary<string, string> NewShipYards = new Dictionary<string, string>
	{
		{ "sc_tie_advanced", "town_GR1" },
		{ "sc_imperial_shuttle", "town_GR_NB1" },
		{ "sc_falcon", "town_GR_CR1" },
		{ "sc_decimator", "town_HC2" },
		{ "sc_heavy_cruiser", "town_GR_CR1" }
	};

	internal static void Install(Harmony h)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		InstallFleetRefresh(h);
		Type type = AccessTools.TypeByName("SeparatistCrisis.PartyVisuals.SCMobilePartyVisual");
		MethodInfo methodInfo = ((type == null) ? null : AccessTools.Method(type, "AddShipToPartyIcon", new Type[1] { typeof(PartyBase) }, (Type[])null));
		if (methodInfo == null)
		{
			Debug.Print("[SC Ship Map] Ship icon method not found; patch not applied.");
			return;
		}
		try
		{
			HarmonyMethod val = new HarmonyMethod(typeof(ShipMapFix), "UseOwnedMesh", (Type[])null);
			h.Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(ShipMapFix), "SyncInitialVisibility", (Type[])null), val, (HarmonyMethod)null);
			Debug.Print("[SC Ship Map] Installed per-party mesh ownership, fallback scale and spawn visibility.");
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Ship Map] Patch failed: " + ex);
		}
	}

	private static void InstallFleetRefresh(Harmony h)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected Obj, but got Unknown
		try
		{
			Type typeFromHandle = typeof(SpaceShipCampaignBehavior);
			MethodInfo methodInfo = AccessTools.Method(typeFromHandle, "MakeActiveShip", new Type[3]
			{
				typeof(Hero),
				typeof(SpaceShip),
				typeof(Settlement)
			}, (Type[])null);
			if (methodInfo != null)
			{
				h.Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(ShipMapFix), "RefreshSelectedShip", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			}
			string[] array = new string[2] { "OnSessionLaunched", "DailyTickEvent" };
			foreach (string text in array)
			{
				MethodInfo methodInfo2 = AccessTools.Method(typeFromHandle, text, (Type[])null, (Type[])null);
				if (methodInfo2 != null)
				{
					h.Patch((MethodBase)methodInfo2, (HarmonyMethod)null, new HarmonyMethod(typeof(ShipMapFix), "SeedShipStock", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
				}
			}
			Debug.Print("[SC Fleet] Active ship visual refresh and stock guarantee installed.");
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Fleet] Refresh hook failed: " + ex.Message);
		}
	}

	private static bool IsHull(SpaceShip ship, string id)
	{
		if (ship != null)
		{
			if (!(ship.StringId == id))
			{
				return ship.StringId.StartsWith(id + "-", StringComparison.Ordinal);
			}
			return true;
		}
		return false;
	}

	public static void SeedShipStock()
	{
		try
		{
			SCCampaignObjectManager sCCampaignObjectManager = SCCampaign.Current?.CampaignObjectManager;
			if (sCCampaignObjectManager == null || sCCampaignObjectManager.SettlementShips == null || sCCampaignObjectManager.HeroShips == null || sCCampaignObjectManager.SettlementShips.Count == 0)
			{
				return;
			}
			foreach (KeyValuePair<string, string> pair in NewShipYards)
			{
				SpaceShip spaceShip = SpaceShip.All.FirstOrDefault((SpaceShip s) => s.StringId == pair.Key);
				if (spaceShip != null && !sCCampaignObjectManager.SettlementShips.Values.Any((MBList<SpaceShip> list) => list?.Any((SpaceShip s) => IsHull(s, pair.Key)) ?? false) && !sCCampaignObjectManager.HeroShips.Values.Any((MBList<SpaceShip> list) => list?.Any((SpaceShip s) => IsHull(s, pair.Key)) ?? false))
				{
					Settlement settlement = Settlement.All.FirstOrDefault((Settlement s) => s.StringId == pair.Value && s.IsTown);
					if (settlement != null && sCCampaignObjectManager.SettlementShips.TryGetValue(settlement, out MBList<SpaceShip> value) && value != null)
					{
						SpaceShip spaceShip2 = SpaceShip.CopyFrom(spaceShip);
						spaceShip2.Location = settlement;
						value.Add(spaceShip2);
						Debug.Print("[SC Fleet] Stocked " + spaceShip.Name + " at " + settlement.Name);
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Fleet] Stock check failed: " + ex.Message);
		}
	}

	public static void RefreshSelectedShip(Hero hero, SpaceShip ship)
	{
		if (hero == Hero.MainHero && ship != null && ship.IsActive)
		{
			MobileParty.MainParty?.Party?.SetVisualAsDirty();
		}
	}

	public static MetaMesh OwnedMesh(string name)
	{
		MetaMesh copy = MetaMesh.GetCopy(string.IsNullOrEmpty(name) ? "v_wing" : name, showErrors: false, mayReturnNull: true);
		if (copy == null && name != "v_wing")
		{
			Debug.Print("[SC Ship Map] Missing map icon mesh: " + name + "; using v_wing.");
			copy = MetaMesh.GetCopy("v_wing", showErrors: false, mayReturnNull: true);
		}
		return copy;
	}

	public static void AttachOwnedMesh(GameEntity entity, MetaMesh mesh, bool updateVisMask)
	{
		if (entity != null && mesh != null)
		{
			entity.AddMultiMesh(mesh, updateVisMask);
		}
		else
		{
			Debug.Print("[SC Ship Map] Ship icon missing; skipped unsafe mesh attachment.");
		}
	}

	public static IEnumerable<CodeInstruction> UseOwnedMesh(IEnumerable<CodeInstruction> instructions)
	{
		List<CodeInstruction> list = instructions.ToList();
		MethodInfo original = AccessTools.Method(typeof(MetaMesh), "GetMultiMesh", new Type[1] { typeof(string) }, (Type[])null);
		MethodInfo operand = AccessTools.Method(typeof(ShipMapFix), "OwnedMesh", (Type[])null, (Type[])null);
		List<CodeInstruction> list2 = list.Where((CodeInstruction i) => CodeInstructionExtensions.Calls(i, original)).ToList();
		MethodInfo attach = AccessTools.Method(typeof(GameEntity), "AddMultiMesh", new Type[2]
		{
			typeof(MetaMesh),
			typeof(bool)
		}, (Type[])null);
		List<CodeInstruction> list3 = list.Where((CodeInstruction i) => CodeInstructionExtensions.Calls(i, attach)).ToList();
		List<CodeInstruction> list4 = list.Where((CodeInstruction i) => i.opcode == OpCodes.Ldc_R4 && i.operand is float && (float)i.operand == 1f).ToList();
		if (list2.Count != 1 || list4.Count != 1 || list3.Count != 1)
		{
			Debug.Print("[SC Ship Map] Unexpected icon IL; leaving original method intact.");
			return list;
		}
		list2[0].opcode = OpCodes.Call;
		list2[0].operand = operand;
		list3[0].opcode = OpCodes.Call;
		list3[0].operand = AccessTools.Method(typeof(ShipMapFix), "AttachOwnedMesh", (Type[])null, (Type[])null);
		list4[0].operand = 0.25f;
		return list;
	}

	public static void SyncInitialVisibility(object __instance, PartyBase party)
	{
		GameEntity gameEntity = AccessTools.Property(__instance.GetType(), "ShipVisuals")?.GetValue(__instance) as GameEntity;
		if (gameEntity == null || party == null)
		{
			return;
		}
		FieldInfo fieldInfo = AccessTools.Field(__instance.GetType(), "_entityAlpha");
		if (!(fieldInfo == null))
		{
			float num = (float)fieldInfo.GetValue(__instance);
			if (float.IsNaN(num) || float.IsInfinity(num))
			{
				num = (party.IsVisible ? 1f : 0f);
			}
			num = Math.Max(0f, Math.Min(1f, num));
			gameEntity.SetAlpha(num);
			gameEntity.SetVisibilityExcludeParents(party.IsVisible || num > 0f);
		}
	}
}
