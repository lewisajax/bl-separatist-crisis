using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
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
		base.OnSubModuleLoad();
		RepairTerrainShader();
		try
		{
			var h = new Harmony("sc.bountyboard.and.shipcap.guard");

			_fActiveBounties = AccessTools.Field(typeof(BountyHunterBehavior), "_activeBounties");
			_fCachedMemberLimit = AccessTools.Field(typeof(PartyBase), "_cachedPartyMemberSizeLimit");
			_fMemberLimitVersion = AccessTools.Field(typeof(PartyBase), "_partyMemberSizeLastCheckVersion");
			_fCachedPrisonerLimit = AccessTools.Field(typeof(PartyBase), "_cachedPrisonerSizeLimit");
			_fPrisonerLimitVersion = AccessTools.Field(typeof(PartyBase), "_prisonerSizeLastCheckVersion");

			var mMapBarTick = AccessTools.Method(AccessTools.TypeByName("SeparatistCrisis.Map.SCMapBarGlobalLayer"), "OnTick");
			if (mMapBarTick != null)
				h.Patch(mMapBarTick, prefix: new HarmonyMethod(typeof(Entry), nameof(IsolateBountyBoardTick)));

			var mInit = AccessTools.Method(typeof(BountyBoardScreen), "OnInitialize");
			if (mInit != null)
				h.Patch(mInit, finalizer: new HarmonyMethod(typeof(Entry), nameof(BountyBoardInitFinalizer)));

			var mTick = AccessTools.Method(typeof(BountyBoardScreen), "OnFrameTick");
			if (mTick != null)
				h.Patch(mTick, postfix: new HarmonyMethod(typeof(Entry), nameof(BountyBoardEscapeClose)));

			var mRefresh = AccessTools.Method(typeof(BountyBoardVM), "RefreshList");
			if (mRefresh != null)
				h.Patch(mRefresh,
					prefix: new HarmonyMethod(typeof(Entry), nameof(PruneBrokenBounties)),
					finalizer: new HarmonyMethod(typeof(Entry), nameof(BountyRefreshFinalizer)));

			var mMakeActive = AccessTools.Method(typeof(SpaceShipCampaignBehavior), "MakeActiveShip", new[] { typeof(Hero), typeof(SpaceShip), typeof(Settlement) });
			if (mMakeActive != null)
				h.Patch(mMakeActive, postfix: new HarmonyMethod(typeof(Entry), nameof(InvalidatePartyLimitAfterShipChange)));

			var mBuy = AccessTools.Method(typeof(SpaceShipCampaignBehavior), "BuyShipFromSettlement", new[] { typeof(Settlement), typeof(Hero), typeof(SpaceShip) });
			if (mBuy != null)
				h.Patch(mBuy, postfix: new HarmonyMethod(typeof(Entry), nameof(InvalidatePartyLimitAfterBuy)));

			var mSell = AccessTools.Method(typeof(SpaceShipCampaignBehavior), "SellShipToSettlement", new[] { typeof(Hero), typeof(Settlement), typeof(SpaceShip) });
			if (mSell != null)
				h.Patch(mSell, postfix: new HarmonyMethod(typeof(Entry), nameof(InvalidatePartyLimitAfterSell)));

			var mChangeKingdom = AccessTools.Method(AccessTools.TypeByName("TaleWorlds.CampaignSystem.Actions.ChangeKingdomAction"), "ApplyInternal");
			if (mChangeKingdom != null)
				h.Patch(mChangeKingdom, prefix: new HarmonyMethod(typeof(Entry), nameof(GuardChangeKingdomApplyInternal)));

			Debug.Print("[SC Guard] Installed BountyBoard guard, Ship PartySizeLimit cache refresh, Terrain shader auto-repair, and ChangeKingdomAction guard.", 0, Debug.DebugColor.Green);
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Guard] Install error: " + ex, 0, Debug.DebugColor.Red);
		}
	}

	public static bool IsolateBountyBoardTick(object __instance)
	{
		ScreenBase top = ScreenManager.TopScreen;
		if (top == null || top.GetType().Name != "BountyBoardScreen")
			return true;

		try
		{
			object ds = AccessTools.Field(__instance.GetType(), "_dataSource")?.GetValue(__instance);
			if (ds != null)
				AccessTools.Property(ds.GetType(), "IsEnabled")?.SetValue(ds, false);
			if (AccessTools.Field(__instance.GetType(), "_gauntletLayer")?.GetValue(__instance) is ScreenLayer layer)
				layer.InputRestrictions.ResetInputRestrictions();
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
			var bh = AccessTools.Field(typeof(BountyBoardVM), "_behavior")?.GetValue(__instance) as BountyHunterBehavior;
			var raw = bh != null ? _fActiveBounties?.GetValue(bh) as List<BountyTarget> : null;
			if (raw != null)
			{
				int removed = raw.RemoveAll(b => b == null || b.TargetHero == null || b.TargetHero.CharacterObject == null);
				if (removed > 0)
					BountyLogger.Log($"[SC Guard] Pruned {removed} invalid bounty entry(ies) before opening BountyBoard.");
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
			BountyLogger.Log("[SC Guard] Suppressed BountyBoardVM.RefreshList exception: " + __exception);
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
					Game.Current.GameStateManager.PopState(0);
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
				Game.Current.GameStateManager.PopState(0);
		}
		catch
		{
		}
	}

	private static void InvalidateParty(Hero hero)
	{
		try
		{
			PartyBase p = hero?.PartyBelongedTo?.Party;
			if (p == null && hero == Hero.MainHero)
				p = MobileParty.MainParty?.Party;
			if (p == null)
				return;

			_fCachedMemberLimit?.SetValue(p, 0);
			_fMemberLimitVersion?.SetValue(p, -1);
			_fCachedPrisonerLimit?.SetValue(p, 0);
			_fPrisonerLimitVersion?.SetValue(p, -1);
			p.SetVisualAsDirty();
		}
		catch
		{
		}
	}

	public static void InvalidatePartyLimitAfterShipChange(Hero hero) => InvalidateParty(hero);
	public static void InvalidatePartyLimitAfterBuy(Hero hero) => InvalidateParty(hero);
	public static void InvalidatePartyLimitAfterSell(Hero hero) => InvalidateParty(hero);

	public static bool GuardChangeKingdomApplyInternal(Clan clan, object newKingdom, object detail)
	{
		try
		{
			if (clan == null)
			{
				Debug.Print("[SC Guard] Blocked ChangeKingdomAction.ApplyInternal with null clan.", 0, Debug.DebugColor.Yellow);
				return false;
			}

			string detailName = detail?.ToString() ?? string.Empty;
			bool isLeaveAction = detailName.IndexOf("Leave", StringComparison.OrdinalIgnoreCase) >= 0;
			if (isLeaveAction && clan.Kingdom == null)
			{
				Debug.Print($"[SC Guard] Blocked {detailName} for clan '{clan.StringId}' with null Kingdom.", 0, Debug.DebugColor.Yellow);
				return false;
			}

			if (detailName == "LeaveKingdom" && clan.Kingdom?.Leader == null)
			{
				Debug.Print($"[SC Guard] Blocked LeaveKingdom for clan '{clan.StringId}' with null Kingdom.Leader.", 0, Debug.DebugColor.Yellow);
				return false;
			}

			if (detailName == "LeaveWithRebellion" && clan.Kingdom == null)
			{
				Debug.Print($"[SC Guard] Blocked LeaveWithRebellion for clan '{clan.StringId}' with null Kingdom.", 0, Debug.DebugColor.Yellow);
				return false;
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Guard] ChangeKingdomAction guard check error: " + ex.Message, 0, Debug.DebugColor.Yellow);
		}
		return true;
	}

	private static void RepairTerrainShader()
	{
		try
		{
			string loc = Assembly.GetExecutingAssembly().Location;
			if (string.IsNullOrEmpty(loc))
				return;
			string dir = Path.GetDirectoryName(loc);
			string root = dir == null ? null : Directory.GetParent(dir)?.Parent?.Parent?.Parent?.FullName;
			if (string.IsNullOrEmpty(root))
				return;
			string shader = Path.Combine(root, "Shaders", "Sources", "terrain_pixel_functions.rsh");
			if (!File.Exists(shader))
				return;
			string source = File.ReadAllText(shader);
			const string guard = "final_world_space_normal = final_world_space_normal * rsqrt(max(dot(final_world_space_normal, final_world_space_normal), 1e-12f));";
			if (source.Contains(guard))
				return;
			const string pattern = @"(?m)(final_world_space_normal\s*=\s*lerp\(final_world_space_normal,\s*node_normal,\s*vista_blend_weight\s*\);\s*\r?\n[ \t]*)final_world_space_normal\s*=\s*normalize\(final_world_space_normal\);";
			if (Regex.Matches(source, pattern).Count != 1)
				return;
			string backup = shader + ".sc-backup-" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
			if (!File.Exists(backup))
				File.Copy(shader, backup, false);
			byte[] bytes = File.ReadAllBytes(shader);
			bool bom = bytes.Length >= 3 && bytes[0] == 239 && bytes[1] == 187 && bytes[2] == 191;
			File.WriteAllText(shader, Regex.Replace(source, pattern, "$1" + guard), new UTF8Encoding(bom));
			Debug.Print("[SC Guard] Auto-repaired terrain_pixel_functions.rsh (division-by-zero normal guard applied).", 0, Debug.DebugColor.Green);
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Guard] Terrain shader auto-repair skipped: " + ex.Message, 0, Debug.DebugColor.Yellow);
		}
	}
}
