using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;

namespace SWDroideka;

internal static class DkLog
{
	private const int FlushMs = 500;

	private const int MaxBuffered = 1048576;

	private static readonly object Lock = new object();

	private static readonly object WriteLock = new object();

	private static readonly Dictionary<string, StringBuilder> Buffers = new Dictionary<string, StringBuilder>(StringComparer.OrdinalIgnoreCase);

	private static Timer _timer;

	private static bool _exitHooked;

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
					File.AppendAllText(list[i].Key, list[i].Value);
				}
				catch (Exception)
				{
				}
			}
		}
	}
}
