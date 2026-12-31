using System;
using System.IO;
using System.Reflection;

namespace SeparatistCrisis.Flight
{
	internal static class Swtc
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
						_module = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Modules", "SeparatistCrisis.Core"));
					}
				}
				return _module;
			}
		}

		public static bool InEditor()
		{
			try
			{
				return Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location).EndsWith("wEditor", StringComparison.OrdinalIgnoreCase);
			}
			catch (Exception)
			{
				return false;
			}
		}

		public static string DataPath(string file)
		{
			return Path.Combine(Path.Combine(ModuleDir, "ModuleData"), file);
		}

		public static Settings ReadSettings(string file)
		{
			string path = DataPath(file);
			if (!File.Exists(path))
			{
				return null;
			}
			Settings settings = new Settings();
			settings.Path = path;
			string[] array = File.ReadAllLines(path);
			foreach (string text in array)
			{
				int num = text.IndexOf('#');
				string text2 = ((num >= 0) ? text.Substring(0, num) : text).Trim();
				if (text2.Length == 0)
				{
					continue;
				}
				int num2 = text2.IndexOf('=');
				if (num2 <= 0)
				{
					settings.Bad.Add(text2);
					continue;
				}
				string text3 = text2.Substring(0, num2).Trim();
				string value = text2.Substring(num2 + 1).Trim();
				if (!settings.Values.ContainsKey(text3))
				{
					settings.Order.Add(text3);
				}
				settings.Values[text3] = value;
			}
			return settings;
		}

		public static bool OtherAssemblyLoaded(string name)
		{
			try
			{
				Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
				for (int i = 0; i < assemblies.Length; i++)
				{
					if (string.Equals(assemblies[i].GetName().Name, name, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
			}
			catch (Exception)
			{
			}
			return false;
		}
	}
}
