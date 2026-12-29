using System;
using System.IO;

namespace SeparatistCrisis.BountyHunting;

public static class BountyLogger
{
	private static readonly string LogFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Mount and Blade II Bannerlord", "Configs", "ModLogs", "BountyHunting.log");

	private static readonly object LockObj = new object();

	public static void Log(string message)
	{
		try
		{
			lock (LockObj)
			{
				string directoryName = Path.GetDirectoryName(LogFilePath);
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				string text = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {message}";
				File.AppendAllText(LogFilePath, text + Environment.NewLine);
			}
		}
		catch
		{
		}
	}
}
