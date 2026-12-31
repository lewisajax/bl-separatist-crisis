using System;
using System.Globalization;

namespace SeparatistCrisis.Droideka
{
	internal sealed class DkFeature
	{
		public readonly string Name;

		public readonly string LogPath;

		public bool Off;

		public string OffReason;

		private int _lines;

		private const int MaxLines = 3000;

		public DkFeature(string name, string logPath)
		{
			Name = name;
			LogPath = logPath;
		}

		public void Log(string text)
		{
			if (_lines >= 3000)
			{
				return;
			}
			_lines++;
			try
			{
				string text2 = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) + " " + text;
				if (_lines == 3000)
				{
					text2 += "  (log line limit reached)";
				}
				DkLog.Append(LogPath, text2 + "\r\n");
			}
			catch (Exception)
			{
			}
		}

		public void SwitchOff(string reason)
		{
			if (!Off)
			{
				Off = true;
				OffReason = reason;
				Log(Name + " OFF: " + reason);
			}
		}

		public void Fail(string where, Exception e)
		{
			if (!Off)
			{
				Log("ERROR in " + where + ": " + e);
				SwitchOff("exception in " + where + " (see the ERROR line above). Off until the game is restarted; the battle continues.");
				DkLog.FlushNow();
			}
		}
	}
}
