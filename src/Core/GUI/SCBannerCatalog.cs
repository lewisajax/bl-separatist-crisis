using System;
using System.IO;
using System.Reflection;
using System.Xml;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace SeparatistCrisis.GUI
{
    // BannerManager loads before a Campaign exists, and may reset its metadata
    // later. Register the same namespaced catalog at every official load boundary.
    internal static class SCBannerCatalog
    {
        private static Harmony _harmony;
        private static Func<string> _catalogFile = DefaultCatalogFile;
        private static string DefaultCatalogFile()
            => Path.GetFullPath(Path.Combine(Path.GetDirectoryName(typeof(SubModule).Assembly.Location),
                "..", "..", "ModuleData", "sc_faction_banner_colors.xml"));
        internal static void Install(Func<string> catalogFile = null)
        {
            if (catalogFile != null) _catalogFile = catalogFile;
            if (_harmony != null) return;
            var harmony = new Harmony("SeparatistCrisis.BannerCatalog");
            foreach (var method in typeof(BannerManager).GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                if (method.Name == "LoadBannerIcons")
                    harmony.Patch(method, postfix: new HarmonyMethod(typeof(SCBannerCatalog), nameof(AfterLoad)));
            _harmony = harmony;
        }
        private static void AfterLoad(BannerManager __instance) => EnsureLoaded(__instance);
        internal static bool IsRegistered(BannerManager manager)
        {
            if (manager == null || BannerManager.GetColor(9001) != 0xFF2878C7 ||
                BannerManager.GetColor(9002) != 0xFF861F32 || BannerManager.GetColor(9003) != 0xFF854DB8 ||
                BannerManager.GetColor(9004) != 0xFFE6A52A || BannerManager.GetColor(9005) != 0xFFF4F4F4) return false;
            for (int icon = 9101; icon <= 9104; icon++)
                if (manager.GetIconDataFromIconId(icon).MaterialName != "sc_faction_banner_icons") return false;
            return true;
        }
        internal static void EnsureLoaded(BannerManager manager)
        {
            if (manager == null || IsRegistered(manager)) return;
            string path = _catalogFile();
            if (!File.Exists(path))
            {
                Debug.Print("SC banners: catalog file missing: " + path);
                return;
            }
            var document = new XmlDocument();
            document.Load(path);
            AccessTools.Method(typeof(BannerManager), "LoadBannerIconsFromXml").Invoke(manager, new object[] { document });
            Debug.Print(IsRegistered(manager)
                ? "SC banners: registered four culture emblems and five faction colours."
                : "SC banners: catalog registration failed; inspect custom banner IDs for conflicts.");
        }
    }
}
