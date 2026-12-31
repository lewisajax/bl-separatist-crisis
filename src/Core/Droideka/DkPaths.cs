using System;
using System.IO;
using System.Reflection;

namespace SeparatistCrisis.Droideka
{
	internal static class DkPaths
	{
		private static string _module;

		public static string ModuleDir
		{
			get
			{
				if (_module == null)
				{
					try
					{
						_module = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "..", ".."));
					}
					catch (Exception)
					{
						_module = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Modules", "SWDroideka"));
					}
				}
				return _module;
			}
		}

		public static string DataPath(string file)
		{
			return Path.Combine(Path.Combine(ModuleDir, "ModuleData"), file);
		}

		public static DkSettings ReadSettings(string file)
		{
			string path = DataPath(file);
			if (!File.Exists(path))
			{
				return null;
			}
			DkSettings dkSettings = new DkSettings();
			dkSettings.Path = path;
			string[] array = File.ReadAllLines(path);
			foreach (string text in array)
			{
				int num = text.IndexOf('#');
				string text2 = ((num >= 0) ? text.Substring(0, num) : text).Trim();
				if (text2.Length != 0)
				{
					int num2 = text2.IndexOf('=');
					if (num2 <= 0)
					{
						dkSettings.Bad.Add(text2);
					}
					else
					{
						dkSettings.Values[text2.Substring(0, num2).Trim()] = text2.Substring(num2 + 1).Trim();
					}
				}
			}
			return dkSettings;
		}
	}
}
