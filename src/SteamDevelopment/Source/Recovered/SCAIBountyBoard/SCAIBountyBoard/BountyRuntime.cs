using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using SeparatistCrisis.BountyHunting;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace SCAIBountyBoard;

public static class BountyRuntime
{
	private const string Prefix = "sc_procedural_";

	private static List<BountyTarget> Entries(BountyHunterBehavior behavior)
	{
		return AccessTools.Field(typeof(BountyHunterBehavior), "_activeBounties").GetValue(behavior) as List<BountyTarget>;
	}

	public static void Install()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected Obj, but got Unknown
		//IL_00c8: Expected Obj, but got Unknown
		Harmony val = new Harmony("sc.bounty.runtime.renewable");
		val.Patch((MethodBase)AccessTools.Method(typeof(BountyHunterBehavior), "GenerateBounty", (Type[])null, (Type[])null), new HarmonyMethod(typeof(BountyRuntime), "Reuse", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		HarmonyMethod val2 = new HarmonyMethod(typeof(BountyRuntime), "NameTarget", (Type[])null);
		val2.priority = 800;
		val.Patch((MethodBase)AccessTools.Method(typeof(BountyHunterBehavior), "ResolveDefinition", (Type[])null, (Type[])null), val2, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		val.Patch((MethodBase)AccessTools.Method(typeof(KillCharacterAction), "ApplyInternal", (Type[])null, (Type[])null), new HarmonyMethod(typeof(BountyRuntime), "BeforeKill", (Type[])null), new HarmonyMethod(typeof(BountyRuntime), "AfterKill", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
	}

	public static void Reuse(BountyHunterBehavior __instance)
	{
		if (!(AccessTools.Field(typeof(BountyHunterBehavior), "_usedDefinitionIds").GetValue(__instance) is List<string> list))
		{
			return;
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (list[num] != null && list[num].StartsWith("sc_procedural_", StringComparison.Ordinal))
			{
				list.RemoveAt(num);
			}
		}
	}

	public static bool NameTarget(BountyHunterBehavior __instance, BountyDefinition definition)
	{
		if (definition == null || definition.Id == null || !definition.Id.StartsWith("sc_procedural_", StringComparison.Ordinal))
		{
			return true;
		}
		if (definition.Template == null)
		{
			return false;
		}
		CharacterObject characterObject = MBObjectManager.Instance.GetObject<CharacterObject>(definition.Template.CharacterTemplateId);
		if (characterObject == null || characterObject.IsHero || characterObject.StringId.IndexOf("droid", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return false;
		}
		string stringId = characterObject.StringId;
		if (!stringId.StartsWith("weequay_pirates_") && !stringId.StartsWith("zygerrian_slavers_") && !stringId.StartsWith("trandoshan_slavers_") && !stringId.StartsWith("commerce_raiders_") && !stringId.StartsWith("quarren_raiders_") && !stringId.StartsWith("rogue_navy_") && !stringId.StartsWith("revenants_"))
		{
			return false;
		}
		List<Settlement> list = new List<Settlement>();
		foreach (Settlement item in Settlement.All)
		{
			if (item != null && item.IsTown && item.GatePosition.AsVec3().LengthSquared > 1f)
			{
				list.Add(item);
			}
		}
		if (list.Count == 0)
		{
			return false;
		}
		definition.PatrolCenterSettlementId = list[MBRandom.RandomInt(list.Count)].StringId;
		string[] array = "Aren,Brex,Cira,Davos,Elan,Fenn,Garik,Hara,Iven,Jessa,Kalen,Kesh,Lira,Marek,Nira,Orven,Pax,Renn,Sela,Tarin,Ulen,Vasha,Wren,Xaren,Yara,Zev".Split(new char[1] { ',' });
		string[] array2 = "Avar,Bex,Cass,Dral,Esk,Faro,Garr,Hesk,Irden,Jor,Korr,Lenn,Mor,Nash,Ordo,Pell,Qel,Rask,Sorn,Tess,Urak,Venn,Wex,Xalo,Yorr,Zann".Split(new char[1] { ',' });
		List<BountyTarget> list2 = Entries(__instance);
		for (int i = 0; i < 80; i++)
		{
			string text = array[MBRandom.RandomInt(array.Length)] + " " + array2[MBRandom.RandomInt(array2.Length)];
			bool flag = false;
			foreach (Hero allAliveHero in Hero.AllAliveHeroes)
			{
				if (allAliveHero.Name != null && string.Equals(allAliveHero.Name.ToString(), text, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					break;
				}
			}
			if (!flag && list2 != null)
			{
				foreach (BountyTarget item2 in list2)
				{
					if (item2 != null && item2.TargetHero != null && item2.TargetHero.Name != null && string.Equals(item2.TargetHero.Name.ToString(), text, StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				definition.Template.NameText = text;
				return true;
			}
		}
		return false;
	}

	public static void BeforeKill(Hero victim, Hero killer, KillCharacterAction.KillCharacterActionDetail actionDetail, ref BountyTarget __state)
	{
		if (Campaign.Current == null || victim == null || killer != Hero.MainHero || actionDetail != KillCharacterAction.KillCharacterActionDetail.Executed || !victim.IsAlive || victim.PartyBelongedToAsPrisoner != MobileParty.MainParty.Party)
		{
			return;
		}
		BountyHunterBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<BountyHunterBehavior>();
		if (campaignBehavior == null)
		{
			return;
		}
		List<BountyTarget> list = Entries(campaignBehavior);
		if (list == null)
		{
			return;
		}
		foreach (BountyTarget item in list)
		{
			if (item != null && !item.IsPlayerBounty && item.TargetHero == victim && (item.Status == BountyStatus.Active || item.Status == BountyStatus.Captured) && item.AssociatedQuest != null && item.AssociatedQuest.IsOngoing)
			{
				__state = item;
				break;
			}
		}
	}

	public static void AfterKill(Hero victim, BountyTarget __state)
	{
		if (__state == null || victim == null || !victim.IsDead || Campaign.Current == null)
		{
			return;
		}
		BountyHunterBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<BountyHunterBehavior>();
		if (campaignBehavior == null)
		{
			return;
		}
		List<BountyTarget> list = Entries(campaignBehavior);
		if (list != null && list.Contains(__state) && __state.AssociatedQuest != null && __state.AssociatedQuest.IsOngoing)
		{
			Type type = typeof(BountyRuntime).Assembly.GetType("SCAIBountyBoard.Board");
			if (type != null)
			{
				AccessTools.Method(type, "BeforeTurnIn", (Type[])null, (Type[])null)?.Invoke(null, new object[1] { campaignBehavior });
			}
			list.Remove(__state);
			GiveGoldAction.ApplyBetweenCharacters(null, Hero.MainHero, __state.BountyValue);
			__state.AssociatedQuest.NotifyBountyCaptured();
			__state.AssociatedQuest.CompleteBountyQuest(success: true);
			__state.TurnInRewardPending = true;
			__state.Status = BountyStatus.Captured;
			if (type != null)
			{
				AccessTools.Method(type, "TurnedIn", (Type[])null, (Type[])null)?.Invoke(null, new object[2] { campaignBehavior, __state });
			}
			campaignBehavior.MarkKilled(__state);
			InformationManager.DisplayMessage(new InformationMessage("Bounty collected: " + __state.BountyValue + " credits for executing " + victim.Name?.ToString() + ".", Colors.Green));
		}
	}
}
