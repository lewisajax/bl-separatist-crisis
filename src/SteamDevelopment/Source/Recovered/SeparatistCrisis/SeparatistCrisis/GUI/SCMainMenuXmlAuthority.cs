#define TRACE
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Xml;
using Bannerlord.UIExtenderEx;

namespace SeparatistCrisis.GUI;

internal static class SCMainMenuXmlAuthority
{
	private const string ModuleId = "SeparatistCrisis.Core";

	private static readonly Type[] LegacyInitialScreenPatches = new Type[6]
	{
		typeof(SCMainMenuLogoPatch),
		typeof(SCMainMenuWarSailsLogoHidePatch),
		typeof(SCMainMenuTypographyPatch),
		typeof(SCMainMenuPanelPatch),
		typeof(SCMainMenuAnnouncementRemovePatch),
		typeof(SCMainMenuFixedHoverFramePatch)
	};

	public static bool Apply(UIExtender extender)
	{
		if (extender == null)
		{
			throw new ArgumentNullException("extender");
		}
		string text = LocateOverride();
		if (text == null)
		{
			Log("No module-owned InitialScreen.xml found; keeping C# prefab patches enabled.");
			return false;
		}
		if (!Validate(text, out string reason))
		{
			Log("XML override not accepted (" + reason + "); keeping C# prefab patches enabled. " + text);
			return false;
		}
		Type[] legacyInitialScreenPatches = LegacyInitialScreenPatches;
		foreach (Type type in legacyInitialScreenPatches)
		{
			extender.Disable(type);
		}
		Log("XML-authoritative InitialScreen enabled; disabled " + LegacyInitialScreenPatches.Length + " redundant prefab patches. Source: " + text);
		return true;
	}

	private static string LocateOverride()
	{
		List<string> list = new List<string>();
		try
		{
			list.Add(Path.GetDirectoryName(typeof(SCMainMenuXmlAuthority).Assembly.Location));
		}
		catch
		{
		}
		list.Add(AppDomain.CurrentDomain.BaseDirectory);
		try
		{
			list.Add(Environment.CurrentDirectory);
		}
		catch
		{
		}
		foreach (string item in list)
		{
			if (string.IsNullOrEmpty(item))
			{
				continue;
			}
			DirectoryInfo directoryInfo;
			try
			{
				directoryInfo = new DirectoryInfo(Path.GetFullPath(item));
			}
			catch
			{
				continue;
			}
			int num = 0;
			while (directoryInfo != null && num < 12)
			{
				if (string.Equals(directoryInfo.Name, "SeparatistCrisis.Core", StringComparison.OrdinalIgnoreCase))
				{
					string text = Path.Combine(directoryInfo.FullName, "GUI", "Prefabs", "InitialScreen.xml");
					if (File.Exists(text))
					{
						return text;
					}
				}
				string text2 = Path.Combine(directoryInfo.FullName, "Modules", "SeparatistCrisis.Core", "GUI", "Prefabs", "InitialScreen.xml");
				if (File.Exists(text2))
				{
					return text2;
				}
				num++;
				directoryInfo = directoryInfo.Parent;
			}
		}
		return null;
	}

	private static bool Validate(string path, out string reason)
	{
		reason = "";
		try
		{
			XmlReaderSettings settings = new XmlReaderSettings
			{
				DtdProcessing = DtdProcessing.Prohibit,
				XmlResolver = null,
				MaxCharactersInDocument = 5000000L
			};
			XmlDocument xmlDocument = new XmlDocument
			{
				XmlResolver = null
			};
			using (XmlReader reader = XmlReader.Create(path, settings))
			{
				xmlDocument.Load(reader);
			}
			if (xmlDocument.DocumentElement == null || xmlDocument.DocumentElement.Name != "Prefab" || xmlDocument.SelectSingleNode("/Prefab/Window") == null)
			{
				reason = "not a complete Prefab/Window document";
				return false;
			}
			string[] array = new string[4] { "//BrushWidget[@Brush='SC.Menu.InitialMenu.Logo']", "//*[@Sprite='sc_menu_panel']", "//*[@Brush='SC.Menu.HoverFrame']", "//TextWidget[@Brush='SC.Menu.InitialMenuButtonBrush.SansRegular']" };
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (xmlDocument.SelectSingleNode(text) == null)
				{
					reason = "missing already-patched marker: " + text;
					return false;
				}
			}
			string[] array3 = new string[5] { "//BrushWidget[@Brush='InitialMenu.Logo']", "//BrushWidget[@Brush='InitialMenu.Logo.WarSails' and not(@IsVisible='false')]", "//*[@Sprite='General\\InitialMenu\\main_menu_texture' and not(Children/Widget[@Sprite='sc_menu_panel'])]", "//InitialScreenAnnouncement[not(@IsVisible='false')]", "//ButtonWidget[@Command.Click='ExecuteAction']/Children/ListPanel[@UpdateChildrenStates='true' and not(.//*[@Brush='SC.Menu.HoverFrame'])]" };
			string[] array4 = array3;
			foreach (string text2 in array4)
			{
				if (xmlDocument.SelectSingleNode(text2) != null)
				{
					reason = "unapplied original patch target: " + text2;
					return false;
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			reason = ex.GetType().Name + ": " + ex.Message;
			return false;
		}
	}

	private static void Log(string message)
	{
		Trace.WriteLine("[SC XML Authority] " + message);
	}
}
