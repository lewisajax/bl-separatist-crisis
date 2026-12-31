using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.CityServices
{
	public sealed class ForceLordReinforcements : CampaignBehaviorBase
	{
		private static readonly HashSet<string> Jedi = new HashSet<string>(StringComparer.Ordinal)
		{
			"yoda", "kenobi", "plo", "skywalker", "ahsoka", "secura", "mundi", "luminara", "barriss", "windu",
			"gallia"
		};

		private static readonly HashSet<string> Sith = new HashSet<string>(StringComparer.Ordinal) { "dooku", "ventress", "grievous" };

		public override void RegisterEvents()
		{
			CampaignEvents.DailyTickPartyEvent.AddNonSerializedListener(this, Daily);
		}

		public override void SyncData(IDataStore store)
		{
		}

		private void Daily(MobileParty p)
		{
			try
			{
				if (p == null || p == MobileParty.MainParty || !p.IsLordParty || !p.IsActive || p.MapEvent != null || p.LeaderHero == null || p.LeaderHero.IsPrisoner)
				{
					return;
				}
				string text = p.LeaderHero.CharacterObject?.StringId ?? "";
				string prefix = default;
				ref string reference = ref prefix;
				string text2;
				if (Jedi.Contains(text))
				{
					text2 = "sc_jedi_";
				}
				else
				{
					text2 = (Sith.Contains(text) ? "sc_sith_" : null);
				}
				reference = text2;
				if (prefix == null)
				{
					return;
				}
				TroopRoster memberRoster = p.MemberRoster;
				int partySizeLimit = p.Party.PartySizeLimit;
				if (partySizeLimit < 8 || memberRoster.TotalManCount < 8)
				{
					return;
				}
				int num = Math.Max(2, Math.Min(partySizeLimit, memberRoster.TotalManCount) / 4);
				int num2 = (from t in memberRoster.GetTroopRoster()
					where t.Character != null && t.Character.StringId.StartsWith(prefix, StringComparison.Ordinal)
					select t).Sum((TroopRosterElement t) => t.Number);
				int num3 = Math.Min(4, Math.Max(0, num - num2));
				for (int num4 = 0; num4 < num3; num4++)
				{
					int num5 = (num2 + num4) % 4;
					MBObjectManager instance = MBObjectManager.Instance;
					string text3 = prefix;
					string text4;
					if (text == "grievous")
					{
						text4 = ((num5 % 2 == 0) ? "knight" : "padawan");
					}
					else
					{
						text4 = num5 switch
						{
							3 => "knight", 
							0 => "apprentice", 
							_ => "padawan", 
						};
					}
					CharacterObject characterObject = instance.GetObject<CharacterObject>(text3 + text4);
					if (characterObject == null)
					{
						break;
					}
					if (memberRoster.TotalManCount >= partySizeLimit)
					{
						List<TroopRosterElement> list = (from t in memberRoster.GetTroopRoster()
							where t.Character != null && !t.Character.IsHero && t.Number > t.WoundedNumber && t.Character.Level <= 26 && !t.Character.StringId.StartsWith("sc_jedi_", StringComparison.Ordinal) && !t.Character.StringId.StartsWith("sc_sith_", StringComparison.Ordinal)
							orderby t.Character.Level
							select t).ToList();
						if (list.Count == 0)
						{
							break;
						}
						memberRoster.AddToCounts(list[0].Character, -1);
					}
					memberRoster.AddToCounts(characterObject, 1);
				}
			}
			catch (Exception ex)
			{
				Debug.Print("[SC Force Lords] " + ex.Message);
			}
		}
	}
}
