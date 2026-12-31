using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.MountAndBlade.View.Tableaus;

namespace SeparatistCrisis.SiegeDefence
{
	internal sealed class DroidCreationFinal : CampaignBehaviorBase
	{
		private string savedRaceName;

		private List<string> heroRaceIds;

		private List<string> heroRaceNames;

		private static int tableauDepth;

		private static int tableauRace;

		private static bool tableauFemale;

		public override void RegisterEvents()
		{
			CampaignEvents.OnCharacterCreationIsOverEvent.AddNonSerializedListener(this, OnCreation);
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSession);
		}

		public override void SyncData(IDataStore store)
		{
			if (store.IsSaving)
			{
				CaptureRace();
				CaptureAll();
			}
			store.SyncData("sc_player_race_name_v1", ref savedRaceName);
			store.SyncData("sc_living_hero_ids_v1", ref heroRaceIds);
			store.SyncData("sc_living_hero_races_v1", ref heroRaceNames);
		}

		private void OnCreation(int stage)
		{
			if (stage >= 0)
			{
				CaptureRace();
				RaceCompanions.EnsurePlayerHead();
			}
		}

		private void OnSession(CampaignGameStarter starter)
		{
			RestoreAll();
			RestoreRace();
			RaceCompanions.EnsurePlayerHead(returnItems: true);
		}

		private void CaptureRace()
		{
			string value = RaceName(Hero.MainHero);
			if (!string.IsNullOrEmpty(value))
			{
				savedRaceName = value;
			}
		}

		private static bool B1Piece(Equipment eq, EquipmentIndex index)
		{
			if (eq == null)
			{
				return false;
			}
			ItemObject item = eq[index].Item;
			if (item == null)
			{
				return false;
			}
			string stringId = item.StringId;
			if (!string.IsNullOrEmpty(stringId))
			{
				if (!stringId.StartsWith("sc_b1_", StringComparison.OrdinalIgnoreCase) && !stringId.StartsWith("b1_", StringComparison.OrdinalIgnoreCase))
				{
					return stringId.StartsWith("swsc_b1_", StringComparison.OrdinalIgnoreCase);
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

		private void RestoreRace()
		{
			Hero mainHero = Hero.MainHero;
			if (mainHero != null && mainHero.CharacterObject != null)
			{
				if (string.IsNullOrEmpty(savedRaceName) && mainHero.CharacterObject.Race == TaleWorlds.Core.FaceGen.GetRaceOrDefault("human") && (B1Evidence(mainHero.BattleEquipment) || B1Evidence(mainHero.CivilianEquipment)))
				{
					savedRaceName = "b1_droid";
				}
				ApplyRace(mainHero, savedRaceName);
			}
		}

		private static string RaceName(Hero hero)
		{
			if (hero == null || hero.CharacterObject == null)
			{
				return null;
			}
			string[] raceNames = TaleWorlds.Core.FaceGen.GetRaceNames();
			int race = hero.CharacterObject.Race;
			if (raceNames == null || race < 0 || race >= raceNames.Length)
			{
				return null;
			}
			return raceNames[race];
		}

		private void CaptureAll()
		{
			heroRaceIds = new List<string>();
			heroRaceNames = new List<string>();
			MBReadOnlyList<Hero> allAliveHeroes = Hero.AllAliveHeroes;
			if (allAliveHeroes != null)
			{
				for (int i = 0; i < allAliveHeroes.Count; i++)
				{
					Hero hero = allAliveHeroes[i];
					string text = RaceName(hero);
					if (hero != null && !string.IsNullOrEmpty(hero.StringId) && !string.IsNullOrEmpty(text))
					{
						heroRaceIds.Add(hero.StringId);
						heroRaceNames.Add(text);
					}
				}
			}
			Hero mainHero = Hero.MainHero;
			string text2 = RaceName(mainHero);
			if (mainHero != null && !string.IsNullOrEmpty(text2) && !heroRaceIds.Contains(mainHero.StringId))
			{
				heroRaceIds.Add(mainHero.StringId);
				heroRaceNames.Add(text2);
			}
		}

		private static void ApplyRace(Hero hero, string name)
		{
			if (hero == null || hero.CharacterObject == null || string.IsNullOrEmpty(name))
			{
				return;
			}
			string[] raceNames = TaleWorlds.Core.FaceGen.GetRaceNames();
			if (raceNames == null)
			{
				return;
			}
			for (int i = 0; i < raceNames.Length; i++)
			{
				if (string.Equals(raceNames[i], name, StringComparison.Ordinal))
				{
					if (hero.CharacterObject.Race != i)
					{
						hero.CharacterObject.Race = i;
					}
					break;
				}
			}
		}

		private void RestoreAll()
		{
			if (heroRaceIds == null || heroRaceNames == null || heroRaceIds.Count != heroRaceNames.Count)
			{
				return;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
			for (int i = 0; i < heroRaceIds.Count; i++)
			{
				if (!string.IsNullOrEmpty(heroRaceIds[i]) && !string.IsNullOrEmpty(heroRaceNames[i]))
				{
					dictionary[heroRaceIds[i]] = heroRaceNames[i];
				}
			}
			MBReadOnlyList<Hero> allAliveHeroes = Hero.AllAliveHeroes;
			if (allAliveHeroes != null)
			{
				for (int j = 0; j < allAliveHeroes.Count; j++)
				{
					Hero hero = allAliveHeroes[j];
					if (hero != null && dictionary.TryGetValue(hero.StringId, out var value))
					{
						ApplyRace(hero, value);
					}
				}
			}
			Hero mainHero = Hero.MainHero;
			if (mainHero != null && dictionary.TryGetValue(mainHero.StringId, out var value2))
			{
				savedRaceName = value2;
				ApplyRace(mainHero, value2);
			}
		}

		private static bool CustomRace(int race)
		{
			string[] raceNames = TaleWorlds.Core.FaceGen.GetRaceNames();
			if (raceNames != null && race >= 0 && race < raceNames.Length)
			{
				return !string.Equals(raceNames[race], "human", StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}

		public static void InstallRaceVisualGuards()
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected Obj, but got Unknown
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Expected Obj, but got Unknown
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Expected Obj, but got Unknown
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Expected Obj, but got Unknown
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Expected Obj, but got Unknown
			//IL_0181: Expected Obj, but got Unknown
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Expected Obj, but got Unknown
			Harmony val = new Harmony("sc.core.race.visuals");
			try
			{
				MethodInfo methodInfo = AccessTools.Method(typeof(MissionFaceCacheView), "CheckForSimilarFacesFromCache", (Type[])null, (Type[])null);
				MethodInfo methodInfo2 = AccessTools.Method(typeof(MissionFaceCacheView), "ComputeSimilarityOfFace", (Type[])null, (Type[])null);
				MethodInfo methodInfo3 = AccessTools.Method(typeof(Agent), "EquipItemsFromSpawnEquipment", (Type[])null, (Type[])null);
				MethodInfo methodInfo4 = AccessTools.Method(typeof(CharacterTableau), "RefreshCharacterTableau", new Type[1] { typeof(Equipment) }, (Type[])null);
				MethodInfo methodInfo5 = AccessTools.Method(typeof(AgentVisuals), "Refresh", new Type[3]
				{
					typeof(bool),
					typeof(AgentVisualsData),
					typeof(bool)
				}, (Type[])null);
				if (methodInfo != null)
				{
					val.Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(DroidCreationFinal), "FaceCachePrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				if (methodInfo2 != null)
				{
					val.Patch((MethodBase)methodInfo2, (HarmonyMethod)null, new HarmonyMethod(typeof(DroidCreationFinal), "FaceSimilarityPostfix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
				}
				if (methodInfo3 != null)
				{
					val.Patch((MethodBase)methodInfo3, new HarmonyMethod(typeof(DroidCreationFinal), "AgentEquipPrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				if (methodInfo4 != null && methodInfo5 != null)
				{
					val.Patch((MethodBase)methodInfo4, new HarmonyMethod(typeof(DroidCreationFinal), "TableauBegin", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, new HarmonyMethod(typeof(DroidCreationFinal), "TableauEnd", (Type[])null));
					val.Patch((MethodBase)methodInfo5, new HarmonyMethod(typeof(DroidCreationFinal), "VisualRefreshPrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
			}
			catch (Exception ex)
			{
				Debug.Print("[SC race visuals] " + ex.Message);
			}
		}

		public static bool FaceCachePrefix(FaceGenerationParams newFaceGen, ref int __result)
		{
			if (!CustomRace(newFaceGen.CurrentRace))
			{
				return true;
			}
			__result = -1;
			return false;
		}

		public static void FaceSimilarityPostfix(FaceGenerationParams f0, FaceGenerationParams f1, ref float __result)
		{
			if (f0.CurrentRace != f1.CurrentRace)
			{
				__result = float.PositiveInfinity;
			}
		}

		public static void AgentEquipPrefix(Agent __instance, ref bool useFaceCache, ref int faceCacheID)
		{
			if (__instance != null && __instance.Character != null && CustomRace(__instance.Character.Race))
			{
				useFaceCache = false;
				faceCacheID = -1;
			}
		}

		public static void TableauBegin(int ____race, bool ____isFemale)
		{
			tableauDepth++;
			if (tableauDepth == 1)
			{
				tableauRace = ____race;
				tableauFemale = ____isFemale;
			}
		}

		public static Exception TableauEnd(Exception __exception)
		{
			if (tableauDepth > 0)
			{
				tableauDepth--;
			}
			return __exception;
		}

		public static void VisualRefreshPrefix(AgentVisualsData data, ref bool forceUseFaceCache)
		{
			if (data == null || !CustomRace(data.RaceData))
			{
				return;
			}
			forceUseFaceCache = false;
			if (tableauDepth != 1 || data.RaceData != tableauRace)
			{
				return;
			}
			try
			{
				string[] raceNames = TaleWorlds.Core.FaceGen.GetRaceNames();
				if (raceNames == null || tableauRace < 0 || tableauRace >= raceNames.Length)
				{
					return;
				}
				Monster monster = TaleWorlds.Core.FaceGen.GetMonster(raceNames[tableauRace]);
				if (monster != null)
				{
					MBActionSet actionSetWithSuffix = MBGlobals.GetActionSetWithSuffix(monster, tableauFemale, "_warrior");
					if (actionSetWithSuffix.IsValid)
					{
						data.Monster(monster);
						data.ActionSet(actionSetWithSuffix);
					}
				}
			}
			catch (Exception)
			{
			}
		}
	}
}
