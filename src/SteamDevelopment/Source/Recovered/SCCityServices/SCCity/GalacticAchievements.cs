using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace SCCity;

public sealed class GalacticAchievements : CampaignBehaviorBase
{
	private readonly Dictionary<string, int> values = new Dictionary<string, int>(StringComparer.Ordinal);

	private readonly HashSet<string> unlocked = new HashSet<string>(StringComparer.Ordinal);

	private readonly HashSet<string> claimed = new HashSet<string>(StringComparer.Ordinal);

	private readonly HashSet<string> progressionGranted = new HashSet<string>(StringComparer.Ordinal);

	private readonly List<GalacticAchievement> definitions = new List<GalacticAchievement>();

	private string serialized = "";

	private bool loaded;

	public static GalacticAchievements Current => Campaign.Current?.GetCampaignBehavior<GalacticAchievements>();

	public IReadOnlyList<GalacticAchievement> Definitions
	{
		get
		{
			Load();
			return definitions;
		}
	}

	public int PartyCapacityBonus => Definitions.Where(Claimed).Sum((GalacticAchievement a) => a.PartyCapacity);

	public bool SecretClickAvailable => Definitions.Any((GalacticAchievement a) => a.Metric == "secret_clicks" && !Claimed(a));

	private void Load()
	{
		if (loaded)
		{
			return;
		}
		loaded = true;
		try
		{
			string fullPath = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(typeof(GalacticAchievements).Assembly.Location), "..", "..", "ModuleData", "sc_achievements.xml"));
			HashSet<string> hashSet = new HashSet<string>();
			foreach (XElement item in XDocument.Load(fullPath).Root.Elements("Achievement"))
			{
				GalacticAchievement galacticAchievement = new GalacticAchievement
				{
					Id = (string?)item.Attribute("id"),
					Category = (string?)item.Attribute("category"),
					Tier = (string?)item.Attribute("tier"),
					Name = (string?)item.Attribute("name"),
					Description = (string?)item.Attribute("description"),
					Metric = (string?)item.Attribute("metric"),
					Target = (int)item.Attribute("target"),
					Credits = (int)item.Attribute("credits"),
					Renown = (int)item.Attribute("renown"),
					Hidden = (bool)item.Attribute("hidden"),
					PartyCapacity = ((int?)item.Attribute("partycapacity")).GetValueOrDefault(),
					FocusPoints = ((int?)item.Attribute("focuspoints")).GetValueOrDefault(),
					AttributePoints = ((int?)item.Attribute("attributepoints")).GetValueOrDefault()
				};
				if (string.IsNullOrEmpty(galacticAchievement.Id) || string.IsNullOrEmpty(galacticAchievement.Metric) || galacticAchievement.Target < 1 || galacticAchievement.Credits < 0 || galacticAchievement.Renown < 0 || galacticAchievement.PartyCapacity < 0 || galacticAchievement.FocusPoints < 0 || galacticAchievement.AttributePoints < 0 || galacticAchievement.Id.Any((char c) => !char.IsLetterOrDigit(c) && c != '_') || !hashSet.Add(galacticAchievement.Id))
				{
					throw new InvalidDataException("Invalid achievement " + galacticAchievement.Id);
				}
				definitions.Add(galacticAchievement);
			}
		}
		catch (Exception ex)
		{
			definitions.Clear();
			Debug.Print("[SC Achievements] Definitions unavailable: " + ex.Message);
		}
	}

	public override void SyncData(IDataStore d)
	{
		if (d.IsSaving)
		{
			serialized = string.Join(";", (from x in values
				orderby x.Key
				select "v:" + x.Key + ":" + x.Value).Concat(from x in unlocked
				orderby x
				select "u:" + x).Concat(from x in claimed
				orderby x
				select "c:" + x).Concat(from x in progressionGranted
				orderby x
				select "p:" + x));
		}
		d.SyncData("sc_galactic_achievements_v1", ref serialized);
		if (!d.IsLoading)
		{
			return;
		}
		values.Clear();
		unlocked.Clear();
		claimed.Clear();
		progressionGranted.Clear();
		string[] array = (serialized ?? "").Split(new char[1] { ';' });
		for (int num = 0; num < array.Length; num++)
		{
			string[] array2 = array[num].Split(new char[1] { ':' });
			if (array2.Length == 3 && array2[0] == "v" && int.TryParse(array2[2], out var result) && result >= 0)
			{
				values[array2[1]] = result;
			}
			else if (array2.Length == 2 && array2[0] == "u")
			{
				unlocked.Add(array2[1]);
			}
			else if (array2.Length == 2 && array2[0] == "c")
			{
				claimed.Add(array2[1]);
				unlocked.Add(array2[1]);
			}
			else if (array2.Length == 2 && array2[0] == "p")
			{
				progressionGranted.Add(array2[1]);
			}
		}
	}

	public override void RegisterEvents()
	{
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);
		CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, Snapshot);
		CampaignEvents.MapEventEnded.AddNonSerializedListener(this, BattleEnd);
		CampaignEvents.OnSettlementOwnerChangedEvent.AddNonSerializedListener(this, SettlementChanged);
		CampaignEvents.OnQuestCompletedEvent.AddNonSerializedListener(this, QuestCompleted);
	}

	private void OnSessionLaunched(CampaignGameStarter c)
	{
		Load();
		Snapshot();
	}

	public int Value(string key)
	{
		if (!values.TryGetValue(key, out var value))
		{
			return 0;
		}
		return value;
	}

	public bool Unlocked(GalacticAchievement a)
	{
		return unlocked.Contains(a.Id);
	}

	public bool Claimed(GalacticAchievement a)
	{
		return claimed.Contains(a.Id);
	}

	public void SecretClick()
	{
		GalacticAchievement galacticAchievement = Definitions.FirstOrDefault((GalacticAchievement x) => x.Metric == "secret_clicks");
		if (galacticAchievement != null && !Claimed(galacticAchievement))
		{
			if (!Unlocked(galacticAchievement))
			{
				Add("secret_clicks");
			}
			if (Unlocked(galacticAchievement))
			{
				Claim(galacticAchievement);
			}
		}
	}

	private void ApplyPendingProgressionRewards()
	{
		HeroDeveloper heroDeveloper = Hero.MainHero?.HeroDeveloper;
		if (heroDeveloper == null || !heroDeveloper.IsDeveloperInitialized)
		{
			return;
		}
		foreach (GalacticAchievement item in Definitions.Where((GalacticAchievement x) => Claimed(x) && !progressionGranted.Contains(x.Id) && (x.FocusPoints > 0 || x.AttributePoints > 0)))
		{
			if (item.FocusPoints > 0)
			{
				heroDeveloper.UnspentFocusPoints += item.FocusPoints;
			}
			if (item.AttributePoints > 0)
			{
				heroDeveloper.UnspentAttributePoints += item.AttributePoints;
			}
			progressionGranted.Add(item.Id);
		}
	}

	private void Set(string key, int n)
	{
		if (n > Value(key))
		{
			values[key] = n;
			Check(key);
		}
	}

	public void Add(string key, int n = 1)
	{
		if (n > 0)
		{
			Set(key, (int)Math.Min(2147483647L, (long)Value(key) + (long)n));
		}
	}

	private void Check(string key)
	{
		foreach (GalacticAchievement item in Definitions.Where((GalacticAchievement a) => a.Metric == key && Value(key) >= a.Target))
		{
			if (unlocked.Add(item.Id))
			{
				InformationManager.DisplayMessage(new InformationMessage("Achievement unlocked: " + item.Name + " | Reward available: " + item.RewardText));
			}
		}
	}

	public void Snapshot()
	{
		try
		{
			Hero mainHero = Hero.MainHero;
			Clan playerClan = Clan.PlayerClan;
			if (mainHero != null && playerClan != null)
			{
				Set("wealth", mainHero.Gold);
				Set("party", MobileParty.MainParty?.MemberRoster.TotalManCount ?? 0);
				if (playerClan.Kingdom != null && playerClan.Kingdom.RulingClan == playerClan)
				{
					Set("ruler", 1);
				}
				string[] array = values.Keys.ToArray();
				foreach (string key in array)
				{
					Check(key);
				}
				ApplyPendingProgressionRewards();
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Achievements] Snapshot: " + ex.Message);
		}
	}

	private void BattleEnd(MapEvent e)
	{
		try
		{
			if (e == null || e.WinningSide < BattleSideEnum.Defender || e.DefeatedSide < BattleSideEnum.Defender)
			{
				return;
			}
			MapEventSide mapEventSide = e.GetMapEventSide(e.WinningSide);
			MapEventSide mapEventSide2 = e.GetMapEventSide(e.DefeatedSide);
			if (mapEventSide != null && mapEventSide2 != null && mapEventSide.IsMainPartyAmongParties())
			{
				Add("wins");
				int healthyTroopCountAtMapEventStart = mapEventSide.HealthyTroopCountAtMapEventStart;
				int healthyTroopCountAtMapEventStart2 = mapEventSide2.HealthyTroopCountAtMapEventStart;
				if (healthyTroopCountAtMapEventStart > 0 && healthyTroopCountAtMapEventStart2 >= 3L * (long)healthyTroopCountAtMapEventStart)
				{
					Add("outnumbered");
				}
				if (healthyTroopCountAtMapEventStart > 0 && healthyTroopCountAtMapEventStart2 >= 5L * (long)healthyTroopCountAtMapEventStart)
				{
					Add("impossible");
				}
				switch (Clan.PlayerClan?.Kingdom?.StringId)
				{
				case "galactic_republic":
					Add("republic");
					break;
				case "separatist":
					Add("separatist");
					break;
				case "death_watch":
				case "neutral_systems":
					Add("mandalore");
					break;
				case "hutt":
					Add("hutt");
					break;
				}
				Snapshot();
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Achievements] Battle: " + ex.Message);
		}
	}

	private void SettlementChanged(Settlement s, bool open, Hero newOwner, Hero oldOwner, Hero capturer, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail detail)
	{
		if (s != null && (s.IsTown || s.IsCastle) && capturer == Hero.MainHero && detail == ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail.BySiege)
		{
			Add("captures");
		}
	}

	private void QuestCompleted(QuestBase q, QuestBase.QuestCompleteDetails result)
	{
		if (result == QuestBase.QuestCompleteDetails.Success && q != null && q.GetType().FullName == "SeparatistCrisis.BountyHunting.BountyQuest")
		{
			Add("bounties");
		}
	}

	public bool Claim(GalacticAchievement a)
	{
		if (a == null || !Unlocked(a) || Claimed(a) || Hero.MainHero == null)
		{
			return false;
		}
		claimed.Add(a.Id);
		try
		{
			if (a.Credits > 0)
			{
				GiveGoldAction.ApplyBetweenCharacters(null, Hero.MainHero, a.Credits);
			}
			if (a.Renown > 0)
			{
				GainRenownAction.Apply(Hero.MainHero, a.Renown);
			}
			ApplyPendingProgressionRewards();
			InformationManager.DisplayMessage(new InformationMessage("Achievement reward claimed: " + a.Name + " | " + a.RewardText));
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Achievements] Reward delivery: " + ex.Message);
		}
		return true;
	}
}
