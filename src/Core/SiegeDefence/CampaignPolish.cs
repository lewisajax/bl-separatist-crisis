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

namespace SeparatistCrisis.SiegeDefence
{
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
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected Obj, but got Unknown
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Expected Obj, but got Unknown
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Expected Obj, but got Unknown
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Expected Obj, but got Unknown
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Expected Obj, but got Unknown
			Harmony val = new Harmony("separatistcrisis.v16.campaign.polish");
			try
			{
				MethodInfo methodInfo = AccessTools.DeclaredMethod(typeof(DefaultSettlementLoyaltyModel), "GetSettlementLoyaltyChangeDueToOwnerCulture", (Type[])null, (Type[])null);
				if (methodInfo == null)
				{
					throw new MissingMethodException("owner culture loyalty");
				}
				val.Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(CampaignPolish), "OwnerCulture", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				MethodInfo methodInfo2 = AccessTools.Method(typeof(BannerEditorVM), "SetClanRelatedRules", (Type[])null, (Type[])null);
				MethodInfo methodInfo3 = AccessTools.Method(typeof(BannerEditorState), "GetClan", (Type[])null, (Type[])null);
				MethodInfo methodInfo4 = AccessTools.Method(typeof(BannerEditorState), "GetCharacter", (Type[])null, (Type[])null);
				if (methodInfo2 == null || methodInfo3 == null || methodInfo4 == null)
				{
					throw new MissingMethodException("banner editor");
				}
				val.Patch((MethodBase)methodInfo2, new HarmonyMethod(typeof(CampaignPolish), "AllowColor", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				val.Patch((MethodBase)methodInfo3, (HarmonyMethod)null, new HarmonyMethod(typeof(CampaignPolish), "ClanTarget", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
				val.Patch((MethodBase)methodInfo4, (HarmonyMethod)null, new HarmonyMethod(typeof(CampaignPolish), "CharacterTarget", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			}
			catch (Exception ex)
			{
				val.UnpatchAll(val.Id);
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
			if (Targets.TryGetValue(__instance, out var value) && Allow(value))
			{
				__result = value;
			}
		}

		public static void CharacterTarget(BannerEditorState __instance, ref CharacterObject __result)
		{
			if (Targets.TryGetValue(__instance, out var value) && Allow(value))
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
}
