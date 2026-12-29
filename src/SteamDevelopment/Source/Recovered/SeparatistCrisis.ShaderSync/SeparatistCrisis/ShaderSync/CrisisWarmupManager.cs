using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.CustomBattle;
using TaleWorlds.MountAndBlade.CustomBattle.CustomBattle;

namespace SeparatistCrisis.ShaderSync;

internal sealed class CrisisWarmupManager : CustomGameManager
{
	internal static bool Active;

	private static bool IsHeavyVehicleTroop(string id)
	{
		if (string.IsNullOrEmpty(id))
		{
			return false;
		}
		string text = id.ToLowerInvariant();
		if (!text.Contains("gunship") && !text.Contains("laat") && !text.Contains("barc") && !text.Contains("walker") && !text.Contains("atrt") && !text.Contains("atst") && !text.Contains("droideka") && !text.Contains("dka_"))
		{
			return text.Contains("cockpit");
		}
		return true;
	}

	private BasicCharacterObject Find(string id)
	{
		return Game.Current.ObjectManager.GetObject<BasicCharacterObject>(id);
	}

	private void Add(CustomBattleCombatant army, string id, int count)
	{
		BasicCharacterObject basicCharacterObject = Find(id);
		if (basicCharacterObject != null)
		{
			army.AddCharacter(basicCharacterObject, count);
		}
		else
		{
			Debug.Print("[SC Warmup] Skipped missing troop: " + id);
		}
	}

	public override void OnLoadFinished()
	{
		IsLoaded = true;
		try
		{
			BasicCharacterObject clone = Find("republic_clone_trooper");
			BasicCharacterObject basicCharacterObject = Find("separatist_b1_battle_droid");
			if (clone == null || basicCharacterObject == null || clone.Culture == null || basicCharacterObject.Culture == null)
			{
				throw new InvalidOperationException("Required warmup troops not loaded.");
			}
			CustomBattleCombatant customBattleCombatant = new CustomBattleCombatant(new TextObject("Republic shader patrol"), clone.Culture, clone.Culture.Banner ?? new Banner());
			CustomBattleCombatant customBattleCombatant2 = new CustomBattleCombatant(new TextObject("Separatist shader patrol"), basicCharacterObject.Culture, basicCharacterObject.Culture.Banner ?? new Banner());
			customBattleCombatant.Side = BattleSideEnum.Attacker;
			customBattleCombatant2.Side = BattleSideEnum.Defender;
			customBattleCombatant.SetGeneral(clone);
			customBattleCombatant2.SetGeneral(basicCharacterObject);
			Game.Current.PlayerTroop = clone;
			HashSet<string> cultures = new HashSet<string>(new string[25]
			{
				"republic", "jedi", "212_battalion", "104_battalion", "501_legion", "327_star", "21_nova", "9_assault", "91_recon", "kamino",
				"separatist", "new_mandalorians", "neutral_systems", "death_watch", "hutt", "naboo", "geonosis", "zygerria", "nimbus", "mountain_bandits",
				"desert_bandits", "sea_raiders", "forest_bandits", "steppe_bandits", "looters"
			}, StringComparer.OrdinalIgnoreCase);
			BasicCharacterObject[] array = (from t in Game.Current.ObjectManager.GetObjectTypeList<BasicCharacterObject>()
				where t != null && t.IsSoldier && t.Culture != null && cultures.Contains(t.Culture.StringId) && !t.StringId.Contains("_qa_") && !t.StringId.Contains("template") && !t.StringId.Contains("_test") && !IsHeavyVehicleTroop(t.StringId)
				group t by t.StringId into g
				select g.First()).ToArray();
			BasicCharacterObject[] array2 = array;
			foreach (BasicCharacterObject basicCharacterObject2 in array2)
			{
				Add(customBattleCombatant, basicCharacterObject2.StringId, 1);
			}
			if (!array.Any((BasicCharacterObject t) => t.StringId == clone.StringId))
			{
				Add(customBattleCombatant, clone.StringId, 1);
			}
			BasicCharacterObject[] array3 = array.Where((BasicCharacterObject t) => t.StringId.StartsWith("separatist_b1_", StringComparison.OrdinalIgnoreCase)).ToArray();
			BasicCharacterObject basicCharacterObject3 = ((array3.Length == 0) ? basicCharacterObject : array3[MBRandom.RandomInt(array3.Length)]);
			customBattleCombatant2.SetGeneral(basicCharacterObject3);
			Add(customBattleCombatant2, basicCharacterObject3.StringId, 1);
			Add(customBattleCombatant, "swsc_clone_gunship_pilot", 1);
			Add(customBattleCombatant, "swsc_sith_gunship_pilot", 1);
			Add(customBattleCombatant, "swsc_clone_barc_trooper", 1);
			Add(customBattleCombatant, "sc_qa_warmup_barc_red", 1);
			Add(customBattleCombatant, "9_clone_arf_atrt_pilot", 1);
			Add(customBattleCombatant, "sc_atst_pilot", 1);
			Add(customBattleCombatant, "separatist_droideka_test", 1);
			Debug.Print("[SC Warmup] Distinct infantry roster (plus 7 vehicle troops): " + array.Length);
			CustomBattleData customBattleData = new CustomBattleData
			{
				GameTypeStringId = "Battle",
				SceneId = "Alderaan_battlemap_04",
				SeasonId = "summer",
				TimeOfDay = 12f,
				PlayerCharacter = clone,
				PlayerSideGeneralCharacter = clone,
				PlayerParty = customBattleCombatant,
				EnemyParty = customBattleCombatant2,
				IsPlayerAttacker = true,
				IsPlayerGeneral = true,
				SceneLevel = ""
			};
			MethodInfo methodInfo = (from a in AppDomain.CurrentDomain.GetAssemblies()
				select a.GetType("SeparatistCrisis.Missions.SCCustomBattles", throwOnError: false)).FirstOrDefault((Type t) => t != null)?.GetMethod("StartGame", BindingFlags.Static | BindingFlags.Public, null, new Type[1] { typeof(CustomBattleData) }, null);
			if (methodInfo == null)
			{
				throw new MissingMethodException("Separatist Crisis custom battle entry point");
			}
			if (customBattleCombatant.Side == customBattleCombatant2.Side || customBattleCombatant.NumberOfAllMembers <= 0 || customBattleCombatant2.NumberOfAllMembers <= 0)
			{
				throw new InvalidOperationException("Warmup requires two populated opposing sides.");
			}
			Debug.Print("[SC Warmup] Starting opposing armies: " + customBattleCombatant.Side.ToString() + " " + customBattleCombatant.NumberOfAllMembers + " vs " + customBattleCombatant2.Side.ToString() + " " + customBattleCombatant2.NumberOfAllMembers);
			methodInfo.Invoke(null, new object[1] { customBattleData });
		}
		catch (Exception ex)
		{
			Active = false;
			Debug.Print("[SC Warmup] Unable to start: " + ex);
			InformationManager.DisplayMessage(new InformationMessage("Shader warmup could not start. See game log."));
			base.OnLoadFinished();
		}
	}
}
