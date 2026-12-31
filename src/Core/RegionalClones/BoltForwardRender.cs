using System;
using System.IO;
using TaleWorlds.Engine;
using TaleWorlds.Engine.Options;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.RegionalClones
{
	internal static class BoltForwardRender
	{
		private static readonly string[] Names = new string[10] { "blaster_bolt_short_red", "blaster_bolt_short_green", "blaster_bolt_short_blue", "blaster_bolt_medium_red", "blaster_bolt_medium_green", "blaster_bolt_medium_blue", "blaster_bolt_long_red", "blaster_bolt_long_green", "blaster_bolt_long_blue", "blaster_bolt_stun" };

		private static readonly string LogPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "SC_BoltForwardRender.log");

		private static void Log(string s)
		{
			try
			{
				File.AppendAllText(LogPath, DateTime.Now.ToString("s") + " " + s + Environment.NewLine);
			}
			catch
			{
			}
		}

		internal static void Apply(Mission mission)
		{
			try
			{
				if (File.Exists(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(typeof(BoltForwardRender).Assembly.Location) ?? "", "SC_BoltForwardRender.disabled")))
				{
					Log("Disabled by local marker; original materials retained.");
					return;
				}
				string text = "<unknown>";
				try
				{
					text = mission?.Scene?.GetName() ?? text;
				}
				catch
				{
				}
				Log("Mission=" + text + " shaderQuality=" + NativeOptions.GetConfig(NativeOptions.NativeOptionsType.ShaderQuality) + " SSS=" + NativeOptions.GetConfig(NativeOptions.NativeOptionsType.SSSSS) + " tessellation=" + NativeOptions.GetConfig(NativeOptions.NativeOptionsType.Tesselation) + " terrain=" + NativeOptions.GetConfig(NativeOptions.NativeOptionsType.TerrainQuality) + " foliage=" + NativeOptions.GetConfig(NativeOptions.NativeOptionsType.FoliageQuality));
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				string[] names = Names;
				foreach (string text2 in names)
				{
					try
					{
						Material fromResource = Material.GetFromResource(text2);
						if (fromResource == null || !string.Equals(fromResource.Name, text2, StringComparison.OrdinalIgnoreCase))
						{
							num3++;
							Log(text2 + " missing or unexpected name");
							continue;
						}
						MaterialFlags flags = fromResource.Flags;
						if ((flags & MaterialFlags.RequiresForwardRendering) != 0 && (flags & MaterialFlags.MultiPassAlpha) == 0)
						{
							num2++;
							continue;
						}
						if ((flags & MaterialFlags.MultiPassAlpha) == 0)
						{
							num3++;
							Log(text2 + " unexpected flags " + flags.ToString() + "; not changed");
							continue;
						}
						Material.MBAlphaBlendMode alphaBlendMode = fromResource.GetAlphaBlendMode();
						ulong shaderFlags = fromResource.GetShaderFlags();
						MaterialFlags materialFlags = (fromResource.Flags = (flags & ~MaterialFlags.MultiPassAlpha) | MaterialFlags.RequiresForwardRendering);
						if (fromResource.Flags != materialFlags || fromResource.GetAlphaBlendMode() != alphaBlendMode || fromResource.GetShaderFlags() != shaderFlags)
						{
							fromResource.Flags = flags;
							num3++;
							Log(text2 + " verification failed; original flags restored");
							continue;
						}
						num++;
						Log(text2 + " " + flags.ToString() + " -> " + fromResource.Flags.ToString() + " blend=" + alphaBlendMode);
					}
					catch (Exception ex)
					{
						num3++;
						Log(text2 + " failed: " + ex);
					}
				}
				string text3 = "Forward-pass audit scene=" + text + " changed=" + num + " already=" + num2 + " skipped=" + num3 + "; invisible holder material not modified.";
				Log(text3);
				try
				{
					Debug.Print("[SC Shader] " + text3);
				}
				catch
				{
				}
			}
			catch (Exception ex2)
			{
				Log("Guard failed: " + ex2);
			}
		}
	}
}
