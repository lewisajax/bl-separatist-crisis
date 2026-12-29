using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;

namespace SWTC.Sound;

internal static class SwtcLog
{
	private const int FlushMs = 500;

	private const int MaxBuffered = 1048576;

	private static readonly object Lock = new object();

	private static readonly Dictionary<string, StringBuilder> Buffers = new Dictionary<string, StringBuilder>(StringComparer.OrdinalIgnoreCase);

	private static readonly object WriteLock = new object();

	private static Timer _timer;

	private static bool _exitHooked;

	private static int _dropped;

	public static void Append(string path, string text)
	{
		if (string.IsNullOrEmpty(path) || text == null)
		{
			return;
		}
		lock (Lock)
		{
			if (!Buffers.TryGetValue(path, out var value))
			{
				value = new StringBuilder(256);
				Buffers[path] = value;
			}
			if (value.Length + text.Length > 1048576)
			{
				_dropped++;
				return;
			}
			value.Append(text);
			if (_timer == null)
			{
				try
				{
					_timer = new Timer(Tick, null, 500, 500);
				}
				catch (Exception)
				{
					_timer = null;
				}
			}
			if (!_exitHooked)
			{
				_exitHooked = true;
				try
				{
					AppDomain.CurrentDomain.ProcessExit += delegate
					{
						FlushNow();
					};
				}
				catch (Exception)
				{
				}
				try
				{
					AppDomain.CurrentDomain.DomainUnload += delegate
					{
						FlushNow();
					};
				}
				catch (Exception)
				{
				}
			}
		}
		if (_timer == null)
		{
			FlushNow();
		}
	}

	private static void Tick(object state)
	{
		try
		{
			FlushNow();
		}
		catch (Exception)
		{
		}
	}

	public static void FlushNow()
	{
		List<KeyValuePair<string, string>> list = null;
		int num = 0;
		lock (Lock)
		{
			foreach (KeyValuePair<string, StringBuilder> buffer in Buffers)
			{
				if (buffer.Value.Length != 0)
				{
					if (list == null)
					{
						list = new List<KeyValuePair<string, string>>();
					}
					list.Add(new KeyValuePair<string, string>(buffer.Key, buffer.Value.ToString()));
					buffer.Value.Length = 0;
				}
			}
			num = _dropped;
			_dropped = 0;
		}
		if (list == null)
		{
			return;
		}
		lock (WriteLock)
		{
			for (int i = 0; i < list.Count; i++)
			{
				try
				{
					string directoryName = Path.GetDirectoryName(list[i].Key);
					if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
					{
						Directory.CreateDirectory(directoryName);
					}
					string text = list[i].Value;
					if (num > 0 && i == 0)
					{
						text = text + "(" + num + " log line(s) dropped: more than 1 MB buffered between two writes)\r\n";
					}
					File.AppendAllText(list[i].Key, text);
				}
				catch (Exception)
				{
				}
			}
		}
	}
}
