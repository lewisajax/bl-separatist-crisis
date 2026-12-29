using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.Core;

namespace SCSiegeDefence;

public sealed class CampaignPolish : CampaignBehaviorBase
{
	private static readonly ConditionalWeakTable<BannerEditorState, Clan> Targets = new ConditionalWeakTable<BannerEditorState, Clan>();

	private static bool IsMand(string id)
	{
		if (!(id == "death_watch"))
		{
			return id == "new_mandalorians";
		}
		return true;
	}

	private static bool Ruler()
	{
		if (Hero.MainHero != null)
		{
			return Clan.PlayerClan?.Kingdom?.Leader == Hero.MainHero;
		}
		return false;
	}

	private static bool Allow(Clan c)
	{
		if (Ruler() && c != null && c.Kingdom == Clan.PlayerClan.Kingdom && !c.IsEliminated)
		{
			return c.Leader != null;
		}
		return false;
	}

	internal static void Install()
	{
		Harmony harmony = new Harmony("separatistcrisis.v16.campaign.polish");
		try
		{
			MethodInfo methodInfo = AccessTools.DeclaredMethod(typeof(DefaultSettlementLoyaltyModel), "GetSettlementLoyaltyChangeDueToOwnerCulture");
			if (methodInfo == null)
			{
				throw new MissingMethodException("owner culture loyalty");
			}
			harmony.Patch(methodInfo, new HarmonyMethod(typeof(CampaignPolish), "OwnerCulture"));
			MethodInfo methodInfo2 = AccessTools.Method(typeof(BannerEditorVM), "SetClanRelatedRules");
			MethodInfo methodInfo3 = AccessTools.Method(typeof(BannerEditorState), "GetClan");
			MethodInfo methodInfo4 = AccessTools.Method(typeof(BannerEditorState), "GetCharacter");
			if (methodInfo2 == null || methodInfo3 == null || methodInfo4 == null)
			{
				throw new MissingMethodException("banner editor");
			}
			harmony.Patch(methodInfo2, new HarmonyMethod(typeof(CampaignPolish), "AllowColor"));
			harmony.Patch(methodInfo3, null, new HarmonyMethod(typeof(CampaignPolish), "ClanTarget"));
			harmony.Patch(methodInfo4, null, new HarmonyMethod(typeof(CampaignPolish), "CharacterTarget"));
		}
		catch (Exception ex)
		{
			harmony.UnpatchAll(harmony.Id);
			Log("campaign polish hooks failed: " + ex);
		}
	}

	public static bool OwnerCulture(Town town)
	{
		CultureObject cultureObject = town?.Settlement?.OwnerClan?.Culture;
		CultureObject cultureObject2 = town?.Settlement?.Culture;
		if (cultureObject != null && cultureObject2 != null && IsMand(cultureObject.StringId))
		{
			return !IsMand(cultureObject2.StringId);
		}
		return true;
	}

	public static void AllowColor(ref bool canChangeBackgroundColor)
	{
		if (Clan.PlayerClan != null)
		{
			canChangeBackgroundColor = true;
		}
	}

	public static void ClanTarget(BannerEditorState __instance, ref Clan __result)
	{
		if (Targets.TryGetValue(__instance, out Clan value) && Allow(value))
		{
			__result = value;
		}
	}

	public static void CharacterTarget(BannerEditorState __instance, ref CharacterObject __result)
	{
		if (Targets.TryGetValue(__instance, out Clan value) && Allow(value))
		{
			__result = value.Leader.CharacterObject;
		}
	}

	public override void SyncData(IDataStore store)
	{
	}

	public override void RegisterEvents()
	{
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, Session);
	}

	private void Session(CampaignGameStarter starter)
	{
		try
		{
			starter.AddGameMenuOption("town", "sc_v16_faction_banners", "Manage faction clan banners", (MenuCallbackArgs a) => Ruler(), (MenuCallbackArgs a) =>
			{
				ChooseClan();
			});
		}
		catch (Exception ex)
		{
			Log("banner menu registration: " + ex);
		}
	}

	private static void ChooseClan()
	{
		if (!Ruler())
		{
			return;
		}
		List<InquiryElement> list = (from c in Clan.PlayerClan.Kingdom.Clans.Where(Allow)
			select new InquiryElement(c, c.Name.ToString(), null)).ToList();
		if (list.Count == 0)
		{
			return;
		}
		MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData("Faction clan banners", "Choose a clan in your faction to edit its banner.", list, isExitShown: true, 1, 1, "Edit banner", "Cancel", (List<InquiryElement> selected) =>
		{
			if (selected.Count != 1 || !(selected[0].Identifier is Clan clan) || !Allow(clan))
			{
				return;
			}
			try
			{
				GameStateManager gameStateManager = Game.Current.GameStateManager;
				BannerEditorState bannerEditorState = gameStateManager.CreateState<BannerEditorState>();
				Targets.Add(bannerEditorState, clan);
				gameStateManager.PushState(bannerEditorState);
			}
			catch (Exception ex)
			{
				Log("banner editor open: " + ex);
			}
		}, (List<InquiryElement> _) =>
		{
		}, "", isSeachAvailable: true));
	}

	private static void Log(string text)
	{
		try
		{
			File.AppendAllText(Path.Combine(Path.GetDirectoryName(typeof(CampaignPolish).Assembly.Location), "sc_campaign_v16.log"), DateTime.UtcNow.ToString("O") + " " + text + Environment.NewLine);
		}
		catch
		{
		}
	}
}
