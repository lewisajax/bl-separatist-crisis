using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace SeparatistCrisis.Force;

internal static class ForcePerks
{
	private static PerkObject[] DamageChoices()
	{
		return new PerkObject[11]
		{
			DefaultPerks.Bow.BowControl,
			DefaultPerks.Bow.Bodkin,
			DefaultPerks.Bow.RapidFire,
			DefaultPerks.Bow.MerryMen,
			DefaultPerks.Bow.Trainer,
			DefaultPerks.Bow.Discipline,
			DefaultPerks.Bow.SkirmishPhaseMaster,
			DefaultPerks.Bow.BullsEye,
			DefaultPerks.Bow.HorseMaster,
			DefaultPerks.Bow.QuickDraw,
			DefaultPerks.Bow.Deadshot
		};
	}

	private static PerkObject[] CooldownChoices()
	{
		return new PerkObject[10]
		{
			DefaultPerks.Bow.DeadAim,
			DefaultPerks.Bow.NockingPoint,
			DefaultPerks.Bow.QuickAdjustments,
			DefaultPerks.Bow.MountedArchery,
			DefaultPerks.Bow.StrongBows,
			DefaultPerks.Bow.HunterClan,
			DefaultPerks.Bow.EagleEye,
			DefaultPerks.Bow.RenownedArcher,
			DefaultPerks.Bow.DeepQuivers,
			DefaultPerks.Bow.RangersSwiftness
		};
	}

	internal static void Configure()
	{
		PerkObject[] array = DamageChoices();
		PerkObject[] array2 = CooldownChoices();
		for (int i = 0; i < array.Length; i++)
		{
			PerkObject perkObject = array[i];
			PerkObject perkObject2 = ((i < array2.Length) ? array2[i] : null);
			string text = ((i == array.Length - 1) ? "Mastery" : (i + 1).ToString());
			perkObject.Initialize("Force Power " + text, DefaultSkills.Bow, (int)perkObject.RequiredSkillValue, perkObject2, "+5% damage with all Force powers.", PartyRole.Personal, 0f, EffectIncrementType.Add);
			perkObject2?.Initialize("Force Recovery " + text, DefaultSkills.Bow, (int)perkObject2.RequiredSkillValue, perkObject, "All Force power cooldowns are reduced by 2 seconds (minimum 2 seconds).", PartyRole.Personal, 0f, EffectIncrementType.Add);
		}
		Debug.Print("[SC Force v1] Configured ten native Force perk pairs and final damage mastery.");
	}

	internal static float DamageMultiplier(Hero hero)
	{
		if (hero != null)
		{
			return 1f + 0.05f * (float)DamageChoices().Count((PerkObject p) => hero.GetPerkValue(p));
		}
		return 1f;
	}

	internal static float Recovery(Hero hero)
	{
		if (hero != null)
		{
			return 2f * (float)CooldownChoices().Count((PerkObject p) => hero.GetPerkValue(p));
		}
		return 0f;
	}
}
