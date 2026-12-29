using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using SeparatistCrisis.BountyHunting;
using SeparatistCrisis.CampaignSystem;
using SeparatistCrisis.ObjectTypes;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.ScreenSystem;

namespace SeparatistCrisis.ShaderSync;

internal static class CrisisCityPresentation
{
	private static readonly Harmony H;

	private static bool bounty;

	private static bool ship;

	private static bool stock;

	internal static void Install()
	{
		try
		{
			if (!bounty)
			{
				MethodInfo original = AccessTools.Method(typeof(GameStateManager), "PushState", new Type[2]
				{
					typeof(GameState),
					typeof(int)
				});
				H.Patch(original, new HarmonyMethod(typeof(CrisisCityPresentation), "SimpleBoard"));
				MethodInfo original2 = AccessTools.Method(typeof(BountyHunterBehavior), "GenerateBounty", new Type[1] { typeof(bool) });
				H.Patch(original2, new HarmonyMethod(typeof(CrisisCityPresentation), "EnsureDefinitions"));
				H.Patch(AccessTools.Method(typeof(BountyHunterBehavior), "OnSessionLaunched"), null, new HarmonyMethod(typeof(CrisisCityPresentation), "SeedEmptyBoard"));
				bounty = true;
			}
			if (!ship)
			{
				Type type = AccessTools.TypeByName("SeparatistCrisis.ShipMenu.ShipThumbnailCache");
				if (type != null)
				{
					H.Patch(AccessTools.Method(type, "CreateShipBaseEntity"), null, new HarmonyMethod(typeof(CrisisCityPresentation), "FitShip"));
					ship = true;
				}
			}
			if (!stock)
			{
				Type type2 = AccessTools.TypeByName("SCCity.ShipRepair");
				if (type2 != null)
				{
					H.Patch(AccessTools.Method(type2, "Restock"), new HarmonyMethod(typeof(CrisisCityPresentation), "Restock"));
					stock = true;
				}
			}
			Debug.Print("[SC City UI] Simple bounty board " + bounty + ", ship framing " + ship + ", stock rules " + stock);
		}
		catch (Exception ex)
		{
			Debug.Print("[SC City UI] " + ex);
		}
	}

	private static void EnsureDefinitions()
	{
		try
		{
			if (BountyDefinitionRegistry.Definitions.Count == 0)
			{
				BountyDefinitionRegistry.LoadDefinitions();
				Debug.Print("[SC Bounty] Definitions loaded before generation.");
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Bounty] Definition loading failed: " + ex.Message);
		}
	}

	private static void SeedEmptyBoard(BountyHunterBehavior __instance)
	{
		try
		{
			if (__instance.GetActiveBounties().Any((BountyTarget b) => !b.IsPlayerBounty) || __instance.GetCapturedAwaitingTurnIn().Any() || BountyDefinitionRegistry.Definitions.Count == 0)
			{
				return;
			}
			MethodInfo methodInfo = AccessTools.Method(typeof(BountyHunterBehavior), "GenerateBounty", new Type[1] { typeof(bool) });
			for (int num = 0; num < 6; num++)
			{
				if (Enumerable.Count(__instance.GetActiveBounties(), (BountyTarget b) => !b.IsPlayerBounty) >= 3)
				{
					break;
				}
				methodInfo.Invoke(__instance, new object[1] { true });
			}
			Debug.Print("[SC Bounty] Empty board initialized: " + Enumerable.Count(__instance.GetActiveBounties(), (BountyTarget b) => !b.IsPlayerBounty) + " named contracts.");
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Bounty] Seed failed: " + ex);
		}
	}

	private static bool SimpleBoard(GameState gameState)
	{
		if (gameState == null || gameState.GetType().FullName != "SeparatistCrisis.BountyHunting.UI.BountyBoardState")
		{
			return true;
		}
		try
		{
			if (Settlement.CurrentSettlement != null && Settlement.CurrentSettlement.IsTown)
			{
				OpenBountyPopup();
				Debug.Print("[SC Bounty] Opened bounty inquiry popup instead of custom screen.");
			}
			else
			{
				InformationManager.DisplayMessage(new InformationMessage("Visit a town to browse bounty contracts."));
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Bounty] Simple board unavailable: " + ex);
			InformationManager.DisplayMessage(new InformationMessage("The bounty board is temporarily unavailable. Try Local Patrol Contract."));
		}
		return false;
	}

	private static void OpenBountyPopup()
	{
		Type servicesType = AccessTools.TypeByName("SCCity.Services");
		object services = AccessTools.Field(servicesType, "Instance")?.GetValue(null);
		if (services == null)
		{
			GameMenu.SwitchToMenu("sc_postings");
			return;
		}
		BountyHunterBehavior jobs = Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>();
		if (jobs == null)
		{
			ShowEmptyBoard("Bounty service is not available.");
			return;
		}
		MethodInfo valid = AccessTools.Method(servicesType, "Valid");
		MethodInfo methodInfo = AccessTools.Method(servicesType, "Kind");
		MethodInfo describe = AccessTools.Method(servicesType, "Describe");
		List<InquiryElement> list = new List<InquiryElement>();
		foreach (BountyTarget item in (from b in jobs.GetCapturedAwaitingTurnIn().Concat(jobs.GetActiveBounties())
			where (bool)valid.Invoke(null, new object[1] { b })
			select b).Take(15))
		{
			string title = (string)methodInfo.Invoke(null, new object[1] { item }) + " - " + item.TargetHero.Name?.ToString() + " (" + item.BountyValue + " credits)";
			string hint = (string)describe.Invoke(null, new object[2]
			{
				item,
				Settlement.CurrentSettlement.Name.ToString()
			});
			list.Add(new InquiryElement(item.TrackerId, title, null, isEnabled: true, hint));
		}
		if (list.Count == 0)
		{
			ShowEmptyBoard("No named contracts available. Check back later.");
			return;
		}
		MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData("Bounty Board", "Select a bounty to review its contract.", list, isExitShown: true, 1, 1, "Review", "Close", (List<InquiryElement> selected) =>
		{
			if (selected == null || selected.Count == 0)
			{
				return;
			}
			try
			{
				BountyTarget b = jobs.FindBountyByTrackerId(selected[0].Identifier as string);
				if (b == null || !(bool)valid.Invoke(null, new object[1] { b }))
				{
					ShowEmptyBoard("This contract is no longer available.");
				}
				else
				{
					string text = (string)describe.Invoke(null, new object[2]
					{
						b,
						Settlement.CurrentSettlement.Name.ToString()
					});
					bool open = (bool)AccessTools.Property(servicesType, "Open").GetValue(services);
					InformationManager.ShowInquiry(new InquiryData("Bounty Contract", text, isAffirmativeOptionShown: true, isNegativeOptionShown: true, open ? "Manage contract" : "Accept", "Back", () =>
					{
						try
						{
							if (open)
							{
								GameMenu.SwitchToMenu("sc_local_bounty");
							}
							else if (Settlement.CurrentSettlement != null && Settlement.CurrentSettlement.IsTown && (bool)valid.Invoke(null, new object[1] { b }))
							{
								AccessTools.Field(servicesType, "preview").SetValue(services, b.TrackerId);
								AccessTools.Method(servicesType, "Take").Invoke(services, new object[1]);
							}
						}
						catch (Exception ex2)
						{
							Debug.Print("[SC Bounty] Accept fallback: " + ex2);
							GameMenu.SwitchToMenu("sc_postings");
						}
					}, () =>
					{
						OpenBountyPopup();
					}), pauseGameActiveState: true);
				}
			}
			catch (Exception ex)
			{
				Debug.Print("[SC Bounty] Review fallback: " + ex);
				GameMenu.SwitchToMenu("sc_postings");
			}
		}, (List<InquiryElement> _) =>
		{
		}, "", isSeachAvailable: true), pauseGameActiveState: true);
	}

	private static void ShowEmptyBoard(string text)
	{
		InformationManager.ShowInquiry(new InquiryData("Bounty Board", text, isAffirmativeOptionShown: true, isNegativeOptionShown: true, "Local Patrol Contract", "Close", () =>
		{
			GameMenu.SwitchToMenu("sc_local_bounty");
		}, () =>
		{
		}), pauseGameActiveState: true);
	}

	private static ScreenLayer Layer(object screen)
	{
		object obj = AccessTools.Field(screen.GetType(), "_gauntletLayer")?.GetValue(screen);
		return (ScreenLayer)((obj is ScreenLayer) ? obj : null);
	}

	private static void Focus(object __instance)
	{
		try
		{
			ScreenLayer screenLayer = Layer(__instance);
			if (screenLayer != null)
			{
				screenLayer.IsFocusLayer = true;
				ScreenManager.TrySetFocus(screenLayer);
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Bounty] focus: " + ex.Message);
		}
	}

	private static void Unfocus(object __instance)
	{
		try
		{
			ScreenLayer screenLayer = Layer(__instance);
			if (screenLayer != null)
			{
				ScreenManager.TryLoseFocus(screenLayer);
				screenLayer.IsFocusLayer = false;
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Bounty] unfocus: " + ex.Message);
		}
	}

	private static void FitShip(GameEntity __result, ref Camera camera)
	{
		try
		{
			if (!(__result == null) && !(camera == null))
			{
				MatrixFrame globalFrame = __result.GetGlobalFrame();
				Vec3 boundingBoxMin = __result.GetBoundingBoxMin();
				Vec3 boundingBoxMax = __result.GetBoundingBoxMax();
				Vec3 vec = globalFrame.TransformToParent((boundingBoxMin + boundingBoxMax) * 0.5f);
				Vec3 globalScale = __result.GetGlobalScale();
				float num = (boundingBoxMax - boundingBoxMin).Length * 0.5f * Math.Max(Math.Abs(globalScale.x), Math.Max(Math.Abs(globalScale.y), Math.Abs(globalScale.z)));
				if (!(num <= 0f) && !float.IsNaN(num) && !float.IsInfinity(num))
				{
					float num2 = Math.Max(0.3f, num * 3.9f);
					MatrixFrame frame = camera.Frame;
					frame.origin = vec + frame.rotation.u * num2;
					camera.Frame = frame;
					camera.SetFovHorizontal(0.95f, 1.4222223f, 0.01f, Math.Max(100f, num2 + num * 4f));
					Debug.Print("[SC Shipyard] fitted thumbnail radius " + num);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Shipyard] fit fallback: " + ex.Message);
		}
	}

	private static bool Restock()
	{
		try
		{
			SCCampaignObjectManager sCCampaignObjectManager = SCCampaign.Current?.CampaignObjectManager;
			if (sCCampaignObjectManager == null)
			{
				return false;
			}
			List<SpaceShip> list = SpaceShip.All.ToList();
			if (list.Count == 0)
			{
				return false;
			}
			List<SpaceShip> list2 = list.Where((SpaceShip p) => p.StringId != "z_wing").ToList();
			SpaceShip rare = list.FirstOrDefault((SpaceShip p) => p.StringId == "z_wing");
			if (list2.Count == 0)
			{
				return true;
			}
			int num = 0;
			foreach (Settlement town in Settlement.All.Where((Settlement t) => t.IsTown))
			{
				if (!sCCampaignObjectManager.SettlementShips.TryGetValue(town, out MBList<SpaceShip> value))
				{
					value = new MBList<SpaceShip>();
					sCCampaignObjectManager.SettlementShips[town] = value;
				}
				List<SpaceShip> list3 = list2.Where((SpaceShip p) => p.Culture == null || p.Culture == town.Culture).ToList();
				if (list3.Count == 0)
				{
					list3 = list2;
				}
				while (((List<SpaceShip>)value).Count < 2)
				{
					SpaceShip spaceShip = ((rare != null && !value.Any((SpaceShip p) => p.Name?.ToString() == rare.Name?.ToString()) && MBRandom.RandomInt(100) < 12) ? rare : list3[MBRandom.RandomInt(list3.Count)]);
					SpaceShip spaceShip2 = SpaceShip.CopyFrom(spaceShip);
					spaceShip2.BasePrisonerEscapeChance = spaceShip.BasePrisonerEscapeChance;
					spaceShip2.Location = town;
					((List<SpaceShip>)value).Add(spaceShip2);
					num++;
				}
			}
			Debug.Print("[SC Ships] Restocked " + num + " ships, min 2; Z-Wing 12 percent per vacant slot.");
			return false;
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Ships] Restock failed: " + ex.Message);
			return false;
		}
	}

	static CrisisCityPresentation()
	{
		H = new Harmony("separatistcrisis.citypresentation");
	}
}
