using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace SeparatistCrisis.SiegeDefence
{
    // Real native campaign objects: no aliasing or renaming Crafting.
    internal static class Specialization
    {
        internal const string AviationId = "sc_aviation";
        internal const string DualWieldingId = "sc_dual_wielding";
        internal const string ForceAlchemyId = "sc_force_alchemy";
        internal static CharacterAttribute Attribute;
        internal static SkillObject Aviation, DualWielding, ForceAlchemy;
        internal static readonly Dictionary<PerkObject, PerkObject> AviationPerkMigration = new Dictionary<PerkObject, PerkObject>();

        internal static void RegisterSkills()
        {
            var manager = Game.Current.ObjectManager;
            Attribute = manager.RegisterPresumedObject(new CharacterAttribute("sc_specialization"));
            Attribute.Initialize(new TextObject("{=sc_specialization}Specialization"), new TextObject("{=sc_specialization_desc}Advanced combat, piloting and Force disciplines."), new TextObject("{=sc_specialization_abbr}SPC"));
            Aviation = manager.RegisterPresumedObject(new SkillObject(AviationId)).Initialize(new TextObject("{=sc_aviation}Aviation"), new TextObject("{=sc_aviation_desc}Proficiency in speeders, gunships and jetpacks. Improves vehicle handling and airborne combat."), new[] { Attribute });
            DualWielding = manager.RegisterPresumedObject(new SkillObject(DualWieldingId)).Initialize(new TextObject("{=sc_dual_wielding}Dual Wielding"), new TextObject("{=sc_dual_wielding_desc}Combat with a weapon in each hand. Combat progression is not active until the dual-wield module is ready."), new[] { Attribute });
            ForceAlchemy = manager.RegisterPresumedObject(new SkillObject(ForceAlchemyId)).Initialize(new TextObject("{=sc_force_alchemy}Force Alchemy"), new TextObject("{=sc_force_alchemy_desc}The study of Force-infused materials and artifacts. Progression is reserved for the future alchemy system."), new[] { Attribute });
            AviationPerkMigration.Clear();
        }

        // Preserve the old aviation tier order and selected alternatives using a new, independent perk ID.
        internal static void RegisterAviationPerks()
        {
            if (Aviation == null) throw new InvalidOperationException("Specialization skills not registered");
            var manager = Game.Current.ObjectManager;
            AviationPerkMigration.Clear();
            var groups = manager.GetObjectTypeList<PerkObject>().Where(p => p.Skill == DefaultSkills.Crafting)
                .GroupBy(p => p.RequiredSkillValue).OrderBy(g => g.Key).ToArray();
            foreach (var tier in groups)
            {
                var old = tier.OrderBy(p => p.StringId, StringComparer.Ordinal).ToArray();
                var fresh = new PerkObject[old.Length];
                for (int i = 0; i < old.Length; i++)
                    fresh[i] = manager.RegisterPresumedObject(new PerkObject("sc_aviation_perk_" + ((int)tier.Key).ToString("D3") + "_" + i));
                for (int i = 0; i < old.Length; i++)
                {
                    int partner = Array.IndexOf(old, old[i].AlternativePerk);
                    bool training = i % 2 == 1;
                    fresh[i].Initialize(training ? "Flight Training" : "Flight Control", Aviation, (int)tier.Key,
                        partner >= 0 ? fresh[partner] : null,
                        training ? "+10% Aviation experience while piloting" : "+6 effective Aviation skill while piloting",
                        PartyRole.Personal, training ? 0.1f : 6f, training ? EffectIncrementType.AddFactor : EffectIncrementType.Add);
                    AviationPerkMigration.Add(old[i], fresh[i]);
                }
            }
        }

        // Run once for saves that previously used Crafting as Aviation. Transfer only legacy aviation progression.
        internal static void InitializeHero(Hero hero, bool transferLegacy)
        {
            if (hero == null || hero.HeroDeveloper == null || Attribute == null || Aviation == null) return;
            var dev = hero.HeroDeveloper;
            if (hero.GetAttributeValue(Attribute) == 0) dev.AddAttribute(Attribute, 2, false);
            if (!transferLegacy) return;
            var old = DefaultSkills.Crafting;
            if (AviationPerkMigration.Count == 0) throw new InvalidOperationException("Aviation perk mapping missing; legacy data left untouched");
            MethodInfo xpSetter = AccessTools.Method(typeof(HeroDeveloper), "SetSkillXp", new[] { typeof(PropertyObject), typeof(float) });
            MethodInfo perkSetter = AccessTools.Method(typeof(Hero), "SetPerkValueInternal", new[] { typeof(PerkObject), typeof(bool) });
            if (xpSetter == null || perkSetter == null) throw new MissingMethodException("Legacy specialization migration API");
            int oldLevel = hero.GetSkillValue(old);
            int oldFocus = dev.GetFocus(old);
            float oldXp = dev.GetSkillXp(old);
            if (oldLevel > hero.GetSkillValue(Aviation)) hero.SetSkillValue(Aviation, oldLevel);
            xpSetter.Invoke(dev, new object[] { Aviation, Math.Max(dev.GetSkillXp(Aviation), oldXp) });
            if (oldFocus > dev.GetFocus(Aviation)) dev.AddFocus(Aviation, oldFocus - dev.GetFocus(Aviation), false);
            foreach (var pair in AviationPerkMigration)
            {
                if (!hero.GetPerkValue(pair.Key)) continue;
                dev.AddPerk(pair.Value);
                perkSetter.Invoke(hero, new object[] { pair.Key, false });
            }
            if (oldFocus > 0) dev.RemoveFocus(old, oldFocus);
            hero.SetSkillValue(old, 0);
            dev.InitializeSkillXp(old);
        }
    }
}
