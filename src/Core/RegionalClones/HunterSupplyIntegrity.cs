using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.RegionalClones
{
	internal static class HunterSupplyIntegrity
	{
		internal static void Install()
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Expected Obj, but got Unknown
			new Harmony("sc.bounty.hunter.readiness").Patch((MethodBase)AccessTools.Method(typeof(EncounterManager), "StartPartyEncounter", new Type[2]
			{
				typeof(PartyBase),
				typeof(PartyBase)
			}, (Type[])null), new HarmonyMethod(typeof(HunterSupplyIntegrity), "ReadyToInitiate", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}

		private static bool CustomQuestParty(MobileParty p)
		{
			if (p != null && p.IsActive && p != MobileParty.MainParty && p.IsCurrentlyUsedByAQuest)
			{
				return p.PartyComponent is CustomPartyComponent;
			}
			return false;
		}

		private static bool Legacy(MobileParty p)
		{
			if (!CustomQuestParty(p))
			{
				return false;
			}
			string text = p.Name?.ToString();
			if (text != null && text.StartsWith("Bounty Hunters (", StringComparison.Ordinal))
			{
				return text.EndsWith(" Contract)", StringComparison.Ordinal);
			}
			return false;
		}

		private static bool CurrentHunter(MobileParty p)
		{
			if (!CustomQuestParty(p))
			{
				return false;
			}
			string text = p.Name?.ToString();
			if (!(text == "Mandalorian Bounty Hunters"))
			{
				return text?.StartsWith("Mandalorian Elite Hunters ", StringComparison.Ordinal) ?? false;
			}
			return true;
		}

		private static void Feed(MobileParty p)
		{
			if (p == null || p.MapEvent != null || p.MemberRoster.TotalManCount <= 0)
			{
				return;
			}
			float num = Math.Max(0f, 0f - p.FoodChange);
			float num2 = Math.Max(25f, Math.Max(p.MemberRoster.TotalManCount, num * 3f));
			if (p.Food >= num2 * 0.5f)
			{
				return;
			}
			ItemObject itemObject = MBObjectManager.Instance.GetObject<ItemObject>("sc_bandit_dry_rations");
			if (itemObject == null || !itemObject.IsFood)
			{
				itemObject = MBObjectManager.Instance.GetObject<ItemObject>("grain");
			}
			if (itemObject == null || !itemObject.IsFood)
			{
				itemObject = MBObjectManager.Instance.GetObjectTypeList<ItemObject>().FirstOrDefault((ItemObject i) => i.IsFood);
			}
			if (itemObject != null)
			{
				p.ItemRoster.AddToCounts(itemObject, Math.Max(1, Math.Min(500, (int)Math.Ceiling(num2 - p.Food))));
			}
		}

		internal static void Reconcile()
		{
			if (Campaign.Current == null || MobileParty.MainParty == null)
			{
				return;
			}
			foreach (MobileParty item in MobileParty.All.Where((MobileParty p) => Legacy(p) || CurrentHunter(p)).ToList())
			{
				if (item.MapEvent == null && item != PlayerEncounter.EncounteredMobileParty)
				{
					if (Legacy(item) && item.MemberRoster.TotalHealthyCount == 0 && item.PrisonRoster.TotalManCount == 0)
					{
						DestroyPartyAction.Apply(null, item);
					}
					else
					{
						Feed(item);
					}
				}
			}
		}

		public static bool ReadyToInitiate(PartyBase __0, PartyBase __1)
		{
			MobileParty mobileParty = __0?.MobileParty;
			if (__1 != PartyBase.MainParty || (!CurrentHunter(mobileParty) && !Legacy(mobileParty)) || mobileParty.MapEvent != null)
			{
				return true;
			}
			Feed(mobileParty);
			if (mobileParty.MemberRoster.TotalHealthyCount >= Math.Max(1, (int)Math.Ceiling((float)mobileParty.MemberRoster.TotalManCount * 0.5f)))
			{
				return true;
			}
			mobileParty.SetMoveModeHold();
			return false;
		}
	}
}
