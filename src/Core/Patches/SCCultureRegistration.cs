using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;
using TaleWorlds.Localization;

namespace SeparatistCrisis.Patches
{
    /// <summary>
    /// Registers only the four established Separatist Crisis starting cultures.
    /// Bannerlord 1.3 introduced CharacterCreationCampaignBehavior registration,
    /// whereas older versions expose CharacterCreationContentBase.GetCultures().
    /// Only the method available in the running game is patched.
    /// </summary>
    internal static class SCCultureRegistration
    {
        internal static readonly string[] CultureIds =
        {
            "republic", "separatist", "new_mandalorians", "hutt"
        };

        private static Harmony _harmony;

        internal static void Install()
        {
            if (_harmony != null)
                return;

            var harmony = new Harmony("bannerlord.separatistcrisis.culture-registration");
            const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic |
                                       BindingFlags.Instance | BindingFlags.Static;

            // First prefer Bannerlord 1.3's character-creation registration pipeline.
            Type behavior = AccessTools.TypeByName(
                "TaleWorlds.CampaignSystem.CampaignBehaviors.CharacterCreationCampaignBehavior");
            if (behavior == null)
                behavior = AccessTools.TypeByName("TaleWorlds.CampaignSystem.CharacterCreationCampaignBehavior");

            MethodInfo registration = behavior?.GetMethod(
                "InitializeCharacterCreationCultures", flags);

            if (registration != null && registration.GetParameters().Length == 1)
            {
                MethodInfo prefix = typeof(SCCultureRegistration).GetMethod(
                    nameof(RegisterModernCultures), flags);
                harmony.Patch(registration, prefix: new HarmonyMethod(prefix));
                Console.WriteLine("[SC Cultures] 1.3+ character-creation registration enabled.");
            }
            else
            {
                // Pre-1.3 culture enumeration path. Do not replace the entire
                // SandboxCharacterCreationContent or the player's selected culture.
                Type legacyContentType = AccessTools.TypeByName(
                    "TaleWorlds.CampaignSystem.CharacterCreationContent.CharacterCreationContentBase");
                MethodInfo oldGetCultures = legacyContentType == null
                    ? null
                    : AccessTools.Method(legacyContentType, "GetCultures");
                if (oldGetCultures == null)
                {
                    Console.WriteLine("[SC Cultures] WARNING: no supported culture registration hook was found.");
                    return;
                }
                MethodInfo prefix = typeof(SCCultureRegistration).GetMethod(
                    nameof(RegisterLegacyCultures), flags);
                harmony.Patch(oldGetCultures, prefix: new HarmonyMethod(prefix));
                Console.WriteLine("[SC Cultures] pre-1.3 culture enumeration enabled.");
            }

            // Native SortCultureList can assume all six original cultures exist.
            // Our culture order is explicit: Republic / Separatist / Mandalorian / Hutt.
            Type stage = AccessTools.TypeByName(
                "TaleWorlds.CampaignSystem.ViewModelCollection.CharacterCreation.CharacterCreationCultureStageVM");
            MethodInfo sorter = stage?.GetMethod("SortCultureList", flags);
            if (sorter != null)
            {
                MethodInfo prefix = typeof(SCCultureRegistration).GetMethod(
                    nameof(BypassVanillaCultureSorter), flags);
                harmony.Patch(sorter, prefix: new HarmonyMethod(prefix));
            }

            _harmony = harmony;
        }

        private static List<CultureObject> FindCultures()
        {
            var all = MBObjectManager.Instance.GetObjectTypeList<CultureObject>();
            var result = CultureIds
                .Select(id => all.FirstOrDefault(c => c.StringId == id))
                .ToList();
            if (result.Any(c => c == null))
            {
                for (int i = 0; i < result.Count; ++i)
                    if (result[i] == null)
                        Console.WriteLine("[SC Cultures] Missing CultureObject: " + CultureIds[i]);
                return null;
            }
            return result;
        }

        // Harmony __0 binds the first argument without depending on its parameter name.
        // Leave vanilla behavior intact if the custom cultures aren't ready.
        private static bool RegisterModernCultures(object __0)
        {
            var cultures = FindCultures();
            if (cultures == null || __0 == null)
                return true;

            object content = __0.GetType().GetProperty("CharacterCreationContent",
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                ?.GetValue(__0, null);
            if (content == null)
                return true;

            MethodInfo add = content.GetType().GetMethods(BindingFlags.Public |
                BindingFlags.NonPublic | BindingFlags.Instance)
                .FirstOrDefault(m => m.Name == "AddCharacterCreationCulture" &&
                    m.GetParameters().Length == 3 &&
                    m.GetParameters()[0].ParameterType.IsAssignableFrom(typeof(CultureObject)) &&
                    m.GetParameters()[1].ParameterType == typeof(int) &&
                    m.GetParameters()[2].ParameterType == typeof(int));
            if (add == null)
            {
                Console.WriteLine("[SC Cultures] WARNING: AddCharacterCreationCulture API not found; using Native fallback.");
                return true;
            }

            foreach (CultureObject culture in cultures)
                add.Invoke(content, new object[] { culture, 1, 10 });

            Console.WriteLine("[SC Cultures] Registered Republic, Separatists, Mandalorians and Hutt Cartel.");
            return false;
        }

        private static bool RegisterLegacyCultures(ref IEnumerable<CultureObject> __result)
        {
            var cultures = FindCultures();
            if (cultures == null)
                return true;
            __result = cultures;
            return false;
        }

        private static bool BypassVanillaCultureSorter() => false;
    }
}
