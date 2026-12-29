using System;
using System.IO;
using System.Reflection;
using System.Xml;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace SeparatistCrisis.GUI;

internal static class SCBannerCatalog
{
	private static Harmony _harmony;

	private static Func<string> _catalogFile = DefaultCatalogFile;

	private static string DefaultCatalogFile()
	{
		return Path.GetFullPath(Path.Combine(Path.GetDirectoryName(typeof(SubModule).Assembly.Location), "..", "..", "ModuleData", "sc_faction_banner_colors.xml"));
	}

	internal static void Install(Func<string> catalogFile = null)
	{
		if (catalogFile != null)
		{
			_catalogFile = catalogFile;
		}
		if (_harmony != null)
		{
			return;
		}
		Harmony harmony = new Harmony("SeparatistCrisis.BannerCatalog");
		MethodInfo[] methods = typeof(BannerManager).GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (MethodInfo methodInfo in methods)
		{
			if (methodInfo.Name == "LoadBannerIcons")
			{
				harmony.Patch(methodInfo, null, new HarmonyMethod(typeof(SCBannerCatalog), "AfterLoad"));
			}
		}
		_harmony = harmony;
	}

	private static void AfterLoad(BannerManager __instance)
	{
		EnsureLoaded(__instance);
	}

	internal static bool IsRegistered(BannerManager manager)
	{
		if (manager == null || BannerManager.GetColor(9001) != 4280842439u || BannerManager.GetColor(9002) != 4286979890u || BannerManager.GetColor(9003) != 4286926264u || BannerManager.GetColor(9004) != 4293305642u || BannerManager.GetColor(9005) != 4294243572u)
		{
			return false;
		}
		for (int i = 9101; i <= 9104; i++)
		{
			if (manager.GetIconDataFromIconId(i).MaterialName != "sc_faction_banner_icons")
			{
				return false;
			}
		}
		return true;
	}

	internal static void EnsureLoaded(BannerManager manager)
	{
		if (manager != null && !IsRegistered(manager))
		{
			string text = _catalogFile();
			if (!File.Exists(text))
			{
				Debug.Print("SC banners: catalog file missing: " + text);
				return;
			}
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(text);
			AccessTools.Method(typeof(BannerManager), "LoadBannerIconsFromXml").Invoke(manager, new object[1] { xmlDocument });
			Debug.Print(IsRegistered(manager) ? "SC banners: registered four culture emblems and five faction colours." : "SC banners: catalog registration failed; inspect custom banner IDs for conflicts.");
		}
	}
}
