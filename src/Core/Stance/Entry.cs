using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Stance
{
	public sealed class Entry : MBSubModuleBase
	{
		private const string Id = "separatistcrisis.creationstance";

		protected override void OnSubModuleLoad()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Expected Obj, but got Unknown
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Expected Obj, but got Unknown
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Expected Obj, but got Unknown
			base.OnSubModuleLoad();
			try
			{
				MethodInfo methodInfo = AccessTools.DeclaredMethod(typeof(TaleWorlds.MountAndBlade.Module), "AddInitialStateOption", new Type[1] { typeof(InitialStateOption) }, (Type[])null);
				if (methodInfo != null)
				{
					new Harmony("separatistcrisis.hidebarcdiagnostic").Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(Entry), "FilterMenu", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
			}
			catch (Exception)
			{
			}
			Harmony val = new Harmony("separatistcrisis.creationstance");
			try
			{
				HarmonyMethod val2 = new HarmonyMethod(typeof(Entry), "Apply", (Type[])null);
				MethodInfo methodInfo2 = AccessTools.DeclaredMethod(typeof(CharacterCreationManager), "ModifyMenuCharacters", (Type[])null, (Type[])null);
				MethodInfo methodInfo3 = AccessTools.DeclaredMethod(typeof(CharacterCreationManager), "OnNarrativeMenuOptionSelected", (Type[])null, (Type[])null);
				if (methodInfo2 == null || methodInfo3 == null)
				{
					throw new MissingMethodException("Character creation hooks");
				}
				val.Patch((MethodBase)methodInfo2, (HarmonyMethod)null, val2, (HarmonyMethod)null, (HarmonyMethod)null);
				val.Patch((MethodBase)methodInfo3, (HarmonyMethod)null, val2, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			catch (Exception)
			{
				val.UnpatchAll("separatistcrisis.creationstance");
			}
		}

		public static bool FilterMenu(InitialStateOption initialStateOption)
		{
			if (initialStateOption != null)
			{
				return initialStateOption.Id != "sc_check_barc";
			}
			return true;
		}

		public static void Apply(CharacterCreationManager __instance)
		{
			NarrativeMenu currentMenu = __instance.CurrentMenu;
			if (currentMenu == null)
			{
				return;
			}
			foreach (NarrativeMenuCharacter character in currentMenu.Characters)
			{
				if (character == null || !character.IsHuman)
				{
					continue;
				}
				string stringId = character.StringId;
				if (stringId == null)
				{
					continue;
				}
				int length = stringId.Length;
				if (length <= 22)
				{
					if (length != 16)
					{
						if (length != 22 || !(stringId == "player_youth_character"))
						{
							continue;
						}
					}
					else
					{
						char c = stringId[0];
						if (c != 'f')
						{
							if (c != 'm' || !(stringId == "mother_character"))
							{
								continue;
							}
						}
						else if (!(stringId == "father_character"))
						{
							continue;
						}
					}
				}
				else if (length != 26)
				{
					if (length != 30 || !(stringId == "player_age_selection_character"))
					{
						continue;
					}
				}
				else
				{
					switch (stringId[7])
					{
					case 'c':
						if (!(stringId == "player_childhood_character"))
						{
							continue;
						}
						break;
					case 'e':
						if (!(stringId == "player_education_character"))
						{
							continue;
						}
						break;
					case 'a':
						if (!(stringId == "player_adulthood_character"))
						{
							continue;
						}
						break;
					default:
						continue;
					}
				}
				character.SetAnimationId("act_childhood_schooled");
			}
		}
	}
}
