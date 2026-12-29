using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using SeparatistCrisis.Behaviors;
using SeparatistCrisis.BountyHunting;
using SeparatistCrisis.BountyHunting.UI;
using SeparatistCrisis.ObjectTypes;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ScreenSystem;

namespace SCBountyBoardGuard;

public sealed class Entry : MBSubModuleBase
{
	private static FieldInfo _fActiveBounties;

	private static FieldInfo _fCachedMemberLimit;

	private static FieldInfo _fMemberLimitVersion;

	private static FieldInfo _fCachedPrisonerLimit;

	private static FieldInfo _fPrisonerLimitVersion;

	protected override void OnSubModuleLoad()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected Obj, but got Unknown
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected Obj, but got Unknown
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected Obj, but got Unknown
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected Obj, but got Unknown
		//IL_01a9: Expected Obj, but got Unknown
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Expected Obj, but got Unknown
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Expected Obj, but got Unknown
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Expected Obj, but got Unknown
		base.OnSubModuleLoad();
		RepairTerrainShader();
		try
		{
			Harmony val = new Harmony("sc.bountyboard.and.shipcap.guard");
			_fActiveBounties = AccessTools.Field(typeof(BountyHunterBehavior), "_activeBounties");
			_fCachedMemberLimit = AccessTools.Field(typeof(PartyBase), "_cachedPartyMemberSizeLimit");
			_fMemberLimitVersion = AccessTools.Field(typeof(PartyBase), "_partyMemberSizeLastCheckVersion");
			_fCachedPrisonerLimit = AccessTools.Field(typeof(PartyBase), "_cachedPrisonerSizeLimit");
			_fPrisonerLimitVersion = AccessTools.Field(typeof(PartyBase), "_prisonerSizeLastCheckVersion");
			MethodInfo methodInfo = AccessTools.Method(AccessTools.TypeByName("SeparatistCrisis.Map.SCMapBarGlobalLayer"), "OnTick", (Type[])null, (Type[])null);
			if (methodInfo != null)
			{
				val.Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(Entry), "IsolateBountyBoardTick", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			MethodInfo methodInfo2 = AccessTools.Method(typeof(BountyBoardScreen), "OnInitialize", (Type[])null, (Type[])null);
			if (methodInfo2 != null)
			{
				val.Patch((MethodBase)methodInfo2, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, new HarmonyMethod(typeof(Entry), "BountyBoardInitFinalizer", (Type[])null));
			}
			MethodInfo methodInfo3 = AccessTools.Method(typeof(BountyBoardScreen), "OnFrameTick", (Type[])null, (Type[])null);
			if (methodInfo3 != null)
			{
				val.Patch((MethodBase)methodInfo3, (HarmonyMethod)null, new HarmonyMethod(typeof(Entry), "BountyBoardEscapeClose", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			}
			MethodInfo methodInfo4 = AccessTools.Method(typeof(BountyBoardVM), "RefreshList", (Type[])null, (Type[])null);
			if (methodInfo4 != null)
			{
				val.Patch((MethodBase)methodInfo4, new HarmonyMethod(typeof(Entry), "PruneBrokenBounties", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, new HarmonyMethod(typeof(Entry), "BountyRefreshFinalizer", (Type[])null));
			}
			MethodInfo methodInfo5 = AccessTools.Method(typeof(SpaceShipCampaignBehavior), "MakeActiveShip", new Type[3]
			{
				typeof(Hero),
				typeof(SpaceShip),
				typeof(Settlement)
			}, (Type[])null);
			if (methodInfo5 != null)
			{
				val.Patch((MethodBase)methodInfo5, (HarmonyMethod)null, new HarmonyMethod(typeof(Entry), "InvalidatePartyLimitAfterShipChange", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			}
			MethodInfo methodInfo6 = AccessTools.Method(typeof(SpaceShipCampaignBehavior), "BuyShipFromSettlement", new Type[3]
			{
				typeof(Settlement),
				typeof(Hero),
				typeof(SpaceShip)
			}, (Type[])null);
			if (methodInfo6 != null)
			{
				val.Patch((MethodBase)methodInfo6, (HarmonyMethod)null, new HarmonyMethod(typeof(Entry), "InvalidatePartyLimitAfterBuy", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			}
			MethodInfo methodInfo7 = AccessTools.Method(typeof(SpaceShipCampaignBehavior), "SellShipToSettlement", new Type[3]
			{
				typeof(Hero),
				typeof(Settlement),
				typeof(SpaceShip)
			}, (Type[])null);
			if (methodInfo7 != null)
			{
				val.Patch((MethodBase)methodInfo7, (HarmonyMethod)null, new HarmonyMethod(typeof(Entry), "InvalidatePartyLimitAfterSell", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			}
			Debug.Print("[SC Guard] Installed BountyBoard guard and Ship PartySizeLimit cache refresh. Shared engine shaders left unchanged.", 0, Debug.DebugColor.Green);
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Guard] Install error: " + ex, 0, Debug.DebugColor.Red);
		}
	}

	public static bool IsolateBountyBoardTick(object __instance)
	{
		ScreenBase topScreen = ScreenManager.TopScreen;
		if (topScreen == null || topScreen.GetType().Name != "BountyBoardScreen")
		{
			return true;
		}
		try
		{
			object obj = AccessTools.Field(__instance.GetType(), "_dataSource")?.GetValue(__instance);
			if (obj != null)
			{
				AccessTools.Property(obj.GetType(), "IsEnabled")?.SetValue(obj, false);
			}
			if (AccessTools.Field(__instance.GetType(), "_gauntletLayer")?.GetValue(__instance) is ScreenLayer screenLayer)
			{
				screenLayer.InputRestrictions.ResetInputRestrictions();
			}
		}
		catch
		{
		}
		return false;
	}

	public static void PruneBrokenBounties(BountyBoardVM __instance)
	{
		try
		{
			List<BountyTarget> list = ((AccessTools.Field(typeof(BountyBoardVM), "_behavior")?.GetValue(__instance) is BountyHunterBehavior obj) ? (_fActiveBounties?.GetValue(obj) as List<BountyTarget>) : null);
			if (list != null)
			{
				int num = list.RemoveAll((BountyTarget b) => b == null || b.TargetHero == null || b.TargetHero.CharacterObject == null);
				if (num > 0)
				{
					BountyLogger.Log($"[SC Guard] Pruned {num} invalid bounty entry(ies) before opening BountyBoard.");
				}
			}
		}
		catch (Exception ex)
		{
			BountyLogger.Log("[SC Guard] PruneBrokenBounties error: " + ex.Message);
		}
	}

	public static Exception BountyRefreshFinalizer(Exception __exception)
	{
		if (__exception != null)
		{
			BountyLogger.Log("[SC Guard] Suppressed BountyBoardVM.RefreshList exception: " + __exception);
		}
		return null;
	}

	public static Exception BountyBoardInitFinalizer(Exception __exception)
	{
		if (__exception != null)
		{
			BountyLogger.Log("[SC Guard] Caught BountyBoardScreen.OnInitialize exception to prevent freeze: " + __exception);
			try
			{
				if (Game.Current?.GameStateManager?.ActiveState is BountyBoardState)
				{
					Game.Current.GameStateManager.PopState();
				}
			}
			catch
			{
			}
		}
		return null;
	}

	public static void BountyBoardEscapeClose()
	{
		try
		{
			if (Input.IsKeyReleased(InputKey.Escape) && Game.Current?.GameStateManager?.ActiveState is BountyBoardState)
			{
				Game.Current.GameStateManager.PopState();
			}
		}
		catch
		{
		}
	}

	private static void InvalidateParty(Hero hero)
	{
		try
		{
			PartyBase partyBase = hero?.PartyBelongedTo?.Party;
			if (partyBase == null && hero == Hero.MainHero)
			{
				partyBase = MobileParty.MainParty?.Party;
			}
			if (partyBase != null)
			{
				_fCachedMemberLimit?.SetValue(partyBase, 0);
				_fMemberLimitVersion?.SetValue(partyBase, -1);
				_fCachedPrisonerLimit?.SetValue(partyBase, 0);
				_fPrisonerLimitVersion?.SetValue(partyBase, -1);
				partyBase.SetVisualAsDirty();
			}
		}
		catch
		{
		}
	}

	public static void InvalidatePartyLimitAfterShipChange(Hero hero)
	{
		InvalidateParty(hero);
	}

	public static void InvalidatePartyLimitAfterBuy(Hero hero)
	{
		InvalidateParty(hero);
	}

	public static void InvalidatePartyLimitAfterSell(Hero hero)
	{
		InvalidateParty(hero);
	}

	private static void RepairTerrainShader()
	{
	}
}
