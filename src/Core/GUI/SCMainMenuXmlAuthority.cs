// Separatist Crisis - one-time XML authority compatibility bridge.
// Add this file to the same project as SCMainMenuPatches.cs.
// Invoke Apply(extender) IMMEDIATELY AFTER extender.Enable(), before InitialScreen is opened.
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Bannerlord.UIExtenderEx;

namespace SeparatistCrisis.GUI
{
    internal static class SCMainMenuXmlAuthority
    {
        private const string ModuleId = "SeparatistCrisis.Core";
        private static readonly Type[] LegacyInitialScreenPatches =
        {
            typeof(SCMainMenuLogoPatch),
            typeof(SCMainMenuWarSailsLogoHidePatch),
            typeof(SCMainMenuTypographyPatch),
            typeof(SCMainMenuPanelPatch),
            typeof(SCMainMenuAnnouncementRemovePatch),
            typeof(SCMainMenuFixedHoverFramePatch)
        };

        // Safe fallback: if no complete and compatible XML override is available,
        // preserve every existing C# patch rather than silently replacing the UI.
        public static bool Apply(UIExtender extender)
        {
            if (extender == null) throw new ArgumentNullException(nameof(extender));

            string xmlPath = LocateOverride();
            if (xmlPath == null)
            {
                Log("No module-owned InitialScreen.xml found; keeping C# prefab patches enabled.");
                return false;
            }

            string reason;
            if (!Validate(xmlPath, out reason))
            {
                Log("XML override not accepted (" + reason + "); keeping C# prefab patches enabled. " + xmlPath);
                return false;
            }

            // UIExtenderEx supports disabling one type at a time after Enable().
            // The prefab is rebuilt on its next load, not retroactively on an open screen.
            foreach (Type patchType in LegacyInitialScreenPatches)
                extender.Disable(patchType);

            Log("XML-authoritative InitialScreen enabled; disabled " + LegacyInitialScreenPatches.Length +
                " redundant prefab patches. Source: " + xmlPath);
            return true;
        }

        private static string LocateOverride()
        {
            // No dependency on a particular Bannerlord ModuleManager API or current directory.
            // Resolve from running assembly location first, then the process directory.
            var startPoints = new List<string>();
            try { startPoints.Add(Path.GetDirectoryName(typeof(SCMainMenuXmlAuthority).Assembly.Location)); }
            catch { /* fall back */ }
            startPoints.Add(AppDomain.CurrentDomain.BaseDirectory);
            try { startPoints.Add(Environment.CurrentDirectory); } catch { /* fall back */ }

            foreach (string start in startPoints)
            {
                if (string.IsNullOrEmpty(start)) continue;
                DirectoryInfo cursor;
                try { cursor = new DirectoryInfo(Path.GetFullPath(start)); }
                catch { continue; }
                for (int i = 0; cursor != null && i < 12; i++, cursor = cursor.Parent)
                {
                    // Assembly is often already in Modules/SeparatistCrisis.Core/bin/...
                    if (string.Equals(cursor.Name, ModuleId, StringComparison.OrdinalIgnoreCase))
                    {
                        string direct = Path.Combine(cursor.FullName, "GUI", "Prefabs", "InitialScreen.xml");
                        if (File.Exists(direct)) return direct;
                    }
                    string fromGameRoot = Path.Combine(cursor.FullName, "Modules", ModuleId,
                        "GUI", "Prefabs", "InitialScreen.xml");
                    if (File.Exists(fromGameRoot)) return fromGameRoot;
                }
            }
            return null;
        }

        private static bool Validate(string path, out string reason)
        {
            reason = "";
            try
            {
                var settings = new XmlReaderSettings
                {
                    DtdProcessing = DtdProcessing.Prohibit,
                    XmlResolver = null,
                    MaxCharactersInDocument = 5000000
                };
                var doc = new XmlDocument { XmlResolver = null };
                using (var reader = XmlReader.Create(path, settings)) doc.Load(reader);
                if (doc.DocumentElement == null || doc.DocumentElement.Name != "Prefab" ||
                    doc.SelectSingleNode("/Prefab/Window") == null)
                {
                    reason = "not a complete Prefab/Window document";
                    return false;
                }

                // These markers show that the effective prefab ALREADY incorporates the
                // C# menu changes. Avoid disabling them on raw Native XML or partial exports.
                string[] required =
                {
                    "//BrushWidget[@Brush='SC.Menu.InitialMenu.Logo']",
                    "//*[@Sprite='sc_menu_panel']",
                    "//*[@Brush='SC.Menu.HoverFrame']",
                    "//TextWidget[@Brush='SC.Menu.InitialMenuButtonBrush.SansRegular']"
                };
                foreach (string xpath in required)
                {
                    if (doc.SelectSingleNode(xpath) == null)
                    {
                        reason = "missing already-patched marker: " + xpath;
                        return false;
                    }
                }
                string[] remainingVanillaNodes =
                {
                    "//BrushWidget[@Brush='InitialMenu.Logo']",
                    "//BrushWidget[@Brush='InitialMenu.Logo.WarSails' and not(@IsVisible='false')]",
                    "//*[@Sprite='General\\InitialMenu\\main_menu_texture']",
                    "//InitialScreenAnnouncement",
                    "//ButtonWidget[@Command.Click='ExecuteAction']/Children/ListPanel[@UpdateChildrenStates='true']"
                };
                foreach (string xpath in remainingVanillaNodes)
                {
                    if (doc.SelectSingleNode(xpath) != null)
                    {
                        reason = "unapplied original patch target: " + xpath;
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
            // Trace is intentionally non-fatal and does not spam red in-game notices.
            System.Diagnostics.Trace.WriteLine("[SC XML Authority] " + message);
        }
    }
}
