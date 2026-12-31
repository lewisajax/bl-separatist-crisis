using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.SiegeDefence
{
	internal sealed class DroidMarketsAndWanderers : CampaignBehaviorBase
	{
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, Session);
			CampaignEvents.WeeklyTickEvent.AddNonSerializedListener(this, Weekly);
		}

		public override void SyncData(IDataStore store)
		{
		}

		private void Session(CampaignGameStarter starter)
		{
			try
			{
				RaceCompanions.MigrateCompanionNames();
			}
			catch (Exception ex)
			{
				Hooks.Log("Wanderer name migration: " + ex);
			}
			Weekly();
			try
			{
				CompanionsCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<CompanionsCampaignBehavior>();
				MethodInfo methodInfo = AccessTools.Method(typeof(CompanionsCampaignBehavior), "CreateCompanionAndAddToSettlement", (Type[])null, (Type[])null);
				if (campaignBehavior == null || methodInfo == null)
				{
					return;
				}
				foreach (Town item in Town.AllTowns.Where((Town t) => t.Settlement != Hero.MainHero.CurrentSettlement && t.Settlement.SiegeEvent == null && !t.Settlement.HeroesWithoutParty.Any((Hero h) => h.IsWanderer && h.CompanionOf == null)).ToList().Take(12))
				{
					methodInfo.Invoke(campaignBehavior, new object[1] { item.Settlement });
				}
			}
			catch (Exception ex2)
			{
				Hooks.Log("Wanderer catch-up: " + ex2);
			}
		}

		private void Weekly()
		{
			try
			{
				FactionWanderers.CorrectExisting();
			}
			catch (Exception ex)
			{
				Hooks.Log("Wanderer placement: " + ex);
			}
			try
			{
				List<ItemObject> first = (from i in MBObjectManager.Instance.GetObjectTypeList<ItemObject>()
					where i.Value > 0 && (i.StringId.StartsWith("swsc_b2_head_cover") || i.StringId.StartsWith("swsc_b2_heavy_plating") || i.StringId == "sc_b2_wrist_rocket_launcher" || i.StringId == "sc_b2_rocket_charge" || i.StringId == "sw_mg_head" || i.StringId == "sw_mg_plating" || i.StringId == "sw_bx_head" || i.StringId == "sw_bx_plating" || i.StringId == "dka_frame" || i.StringId == "dka_head_cover")
					select i).ToList();
				string[] roles = new string[8] { "security", "commander", "marksman", "heavy", "enforcer", "grapple", "air", "veteran" };
				foreach (Town item in Town.AllTowns.Where((Town t) => t.Culture.StringId == "separatist" && t.Settlement.SiegeEvent == null))
				{
					int index = (int)((uint)item.StringId.Aggregate(0, (int a, char c) => a * 31 + c) % (uint)roles.Length);
					foreach (ItemObject item2 in first.Concat(from i in MBObjectManager.Instance.GetObjectTypeList<ItemObject>()
						where i.ArmorComponent != null && i.Value > 0 && i.StringId.StartsWith("sc_b1_" + roles[index] + "_") && !i.StringId.Contains("_sc_")
						select i))
					{
						if (item.Settlement.ItemRoster.GetItemNumber(item2) < 1)
						{
							item.Settlement.ItemRoster.AddToCounts(item2, 1);
						}
					}
				}
			}
			catch (Exception ex2)
			{
				Hooks.Log("Droid market stocking: " + ex2);
			}
		}
	}
}
