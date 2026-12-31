using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;

namespace SeparatistCrisis.ProtonAudioFix
{
	public sealed class PlayerRacePersistence : CampaignBehaviorBase
	{
		private string raceName;

		private bool restored;

		public override void RegisterEvents()
		{
			CampaignEvents.OnGameLoadedEvent.AddNonSerializedListener(this, OnLoaded);
			CampaignEvents.OnGameLoadFinishedEvent.AddNonSerializedListener(this, Restore);
		}

		private static string NameOf(int race)
		{
			string[] raceNames = FaceGen.GetRaceNames();
			if (raceNames == null || race < 0 || race >= raceNames.Length)
			{
				return null;
			}
			return raceNames[race];
		}

		public override void SyncData(IDataStore dataStore)
		{
			if (dataStore.IsSaving && Hero.MainHero?.CharacterObject != null)
			{
				string value = NameOf(Hero.MainHero.CharacterObject.Race);
				if (!string.IsNullOrEmpty(value))
				{
					raceName = value;
				}
			}
			dataStore.SyncData("sc_pr31_player_race_name_v1", ref raceName);
		}

		private void OnLoaded(CampaignGameStarter starter)
		{
			Restore();
		}

		private static bool B1Piece(Equipment eq, EquipmentIndex slot)
		{
			string text = eq?[slot].Item?.StringId;
			if (!string.IsNullOrEmpty(text))
			{
				if (!text.StartsWith("sc_b1_", StringComparison.OrdinalIgnoreCase) && !text.StartsWith("b1_", StringComparison.OrdinalIgnoreCase))
				{
					return text.StartsWith("swsc_b1_", StringComparison.OrdinalIgnoreCase);
				}
				return true;
			}
			return false;
		}

		private static bool B1Evidence(Equipment eq)
		{
			if (B1Piece(eq, EquipmentIndex.NumAllWeaponSlots))
			{
				return B1Piece(eq, EquipmentIndex.Body);
			}
			return false;
		}

		private void Restore()
		{
			try
			{
				Hero mainHero = Hero.MainHero;
				CharacterObject characterObject = mainHero?.CharacterObject;
				if (characterObject == null)
				{
					return;
				}
				string[] raceNames = FaceGen.GetRaceNames();
				if (raceNames == null)
				{
					return;
				}
				if (string.IsNullOrEmpty(raceName) && characterObject.Race == 0 && (B1Evidence(mainHero.BattleEquipment) || B1Evidence(mainHero.CivilianEquipment)))
				{
					raceName = "b1_droid";
					ReleaseFix.Log("Legacy save recovery: confirmed B1 head and body armor equipped");
				}
				if (string.IsNullOrEmpty(raceName))
				{
					if (!restored)
					{
						ReleaseFix.Log("No saved race metadata; current race left unchanged: " + NameOf(characterObject.Race));
					}
					restored = true;
					return;
				}
				int num = Array.FindIndex(raceNames, (string n) => string.Equals(n, raceName, StringComparison.Ordinal));
				if (num < 0)
				{
					ReleaseFix.Once("unknown-race:" + raceName, "Unknown saved race " + raceName + "; left player unchanged");
					return;
				}
				if (characterObject.Race != num)
				{
					ReleaseFix.Log("Restoring player race " + NameOf(characterObject.Race) + " -> " + raceName);
					characterObject.Race = num;
				}
				else if (!restored)
				{
					ReleaseFix.Log("Player race verified " + raceName);
				}
				restored = true;
			}
			catch (Exception ex)
			{
				ReleaseFix.Log("Race restore failed: " + ex);
			}
		}
	}
}
