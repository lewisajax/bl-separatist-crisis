using System;
using System.Reflection;
using SeparatistCrisis.GUI;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.Core;

namespace SeparatistCrisis.Behaviors;

public sealed class SCFactionIdentityBehavior : CampaignBehaviorBase
{
	public override void RegisterEvents()
	{
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);
		CampaignEvents.OnClanChangedKingdomEvent.AddNonSerializedListener(this, OnClanChangedKingdom);
	}

	public override void SyncData(IDataStore dataStore)
	{
	}

	private void OnSessionLaunched(CampaignGameStarter starter)
	{
		SCBannerCatalog.EnsureLoaded(BannerManager.Instance);
		foreach (Kingdom item in Kingdom.All)
		{
			ApplyKingdom(item);
		}
		foreach (Clan item2 in Clan.All)
		{
			if (item2.Kingdom == null)
			{
				ApplyClanIdentity(item2, Clan.PlayerClan, item2.Culture);
			}
		}
	}

	private void OnClanChangedKingdom(Clan clan, Kingdom oldKingdom, Kingdom newKingdom, ChangeKingdomAction.ChangeKingdomActionDetail detail, bool showNotification)
	{
		if (newKingdom != null)
		{
			ApplyKingdom(newKingdom);
		}
		else
		{
			ApplyClanIdentity(clan, Clan.PlayerClan, clan.Culture);
		}
	}

	internal static bool TryGetIdentity(string culture, out uint color, out int palette, out int icon)
	{
		switch (culture)
		{
		case "jedi":
		case "104_battalion":
		case "212_battalion":
		case "501_legion":
		case "republic":
		case "327_star":
		case "91_recon":
		case "kamino":
		case "21_nova":
		case "9_assault":
		case "naboo":
			color = 4280842439u;
			palette = 9001;
			icon = 9101;
			return true;
		case "separatist":
		case "geonosis":
		case "zygerria":
		case "nimbus":
			color = 4286979890u;
			palette = 9002;
			icon = 9102;
			return true;
		case "neutral_systems":
		case "death_watch":
		case "new_mandalorians":
			color = 4286926264u;
			palette = 9003;
			icon = 9103;
			return true;
		case "hutt":
			color = 4293305642u;
			palette = 9004;
			icon = 9104;
			return true;
		default:
			color = 0u;
			palette = 0;
			icon = 0;
			return false;
		}
	}

	internal static string BannerCode(int palette, int icon)
	{
		return $"11.{palette}.{palette}.4345.4345.764.764.1.0.0.{icon}.9005.9005.512.512.764.764.1.0.0";
	}

	internal static bool TryGetCultureAppearance(CultureObject culture, out uint color, out uint color2, out string code)
	{
		color = (color2 = 0u);
		code = null;
		if (culture == null)
		{
			return false;
		}
		if (TryGetIdentity(culture.StringId, out color, out var palette, out var icon))
		{
			if (!SCBannerCatalog.IsRegistered(BannerManager.Instance))
			{
				return false;
			}
			color2 = 4294243572u;
			code = BannerCode(palette, icon);
			return true;
		}
		switch (culture.StringId)
		{
		case "looters":
		case "sea_raiders":
		case "desert_bandits":
		case "mountain_bandits":
		case "steppe_bandits":
		case "forest_bandits":
			if (culture.Banner == null)
			{
				return false;
			}
			color = culture.Color;
			color2 = culture.Color2;
			code = culture.Banner.Serialize();
			return true;
		default:
			return false;
		}
	}

	private static void Set(object owner, string property, object value)
	{
		PropertyInfo property2 = owner.GetType().GetProperty(property, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		if (property2?.GetSetMethod(nonPublic: true) == null)
		{
			throw new MissingMemberException(owner.GetType().FullName, property);
		}
		property2.SetValue(owner, value, null);
	}

	internal static void ApplyKingdom(Kingdom kingdom)
	{
		ApplyIdentity(kingdom, Clan.PlayerClan);
	}

	internal static void ApplyIdentity(Kingdom kingdom, Clan playerClan)
	{
		if (kingdom == null || (playerClan != null && kingdom.RulingClan == playerClan) || !TryGetCultureAppearance(kingdom.Culture, out uint color, out uint color2, out string code))
		{
			return;
		}
		Set(kingdom, "Color", color);
		Set(kingdom, "Color2", color2);
		Set(kingdom, "PrimaryBannerColor", color);
		Set(kingdom, "SecondaryBannerColor", color2);
		Set(kingdom, "Banner", new Banner(code));
		foreach (Clan clan in kingdom.Clans)
		{
			ApplyClanIdentity(clan, playerClan, kingdom.Culture);
		}
	}

	internal static void ApplyClanIdentity(Clan clan, Clan playerClan, CultureObject hostCulture)
	{
		if (clan == null || clan == playerClan || !TryGetCultureAppearance(hostCulture, out uint color, out uint color2, out string code))
		{
			return;
		}
		Set(clan, "Color", color);
		Set(clan, "Color2", color2);
		clan.UpdateBannerColor(color, color2);
		Set(clan, "Banner", new Banner(code));
		foreach (WarPartyComponent warPartyComponent in clan.WarPartyComponents)
		{
			warPartyComponent.Party.SetVisualAsDirty();
		}
	}
}
