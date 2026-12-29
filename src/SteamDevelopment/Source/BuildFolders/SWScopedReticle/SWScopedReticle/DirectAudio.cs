using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SWScopedReticle;

public sealed class DirectAudio : MissionBehavior
{
	private static DirectAudio current;

	private DirectWave output;

	private float volume = 1f;

	private float checkTime;

	private bool reported;

	private int fireId = -1;

	private int logs;

	private string nativeRoot;

	private List<SoundEvent> localSounds;

	private List<SoundEvent> remoteSounds;

	private Dictionary<string, string[]> samples;

	private int sampleCursor;

	public override MissionBehaviorType BehaviorType => MissionBehaviorType.Other;

	public override void AfterStart()
	{
		base.AfterStart();
		try
		{
			localSounds = new List<SoundEvent>(8);
			remoteSounds = new List<SoundEvent>(40);
			samples = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
			nativeRoot = System.IO.Path.GetFullPath(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(typeof(DirectAudio).Assembly.Location), "..", "..", "ModuleSounds"));
			fireId = SoundEvent.GetEventIdFromString("swsc/hemp/droideka");
			current = this;
			Debug.Print("[SC native audio] Engine sound events active; Windows audio bypass retired.");
		}
		catch (Exception ex)
		{
			current = null;
			Debug.Print("[SC native audio] initialization failed: " + ex.Message);
		}
	}

	private static float ReadVolume()
	{
		try
		{
			string path = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Mount and Blade II Bannerlord", "Configs", "engine_config.txt");
			float num = 1f;
			float num2 = 1f;
			bool flag = false;
			string[] array = File.ReadAllLines(path);
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('=');
				if (array2.Length != 2)
				{
					continue;
				}
				string text = array2[0].Trim();
				if (float.TryParse(array2[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					switch (text)
					{
					case "master_volume":
						num = result;
						break;
					case "sound_volume":
						num2 = result;
						break;
					case "disable_sound":
						flag = result != 0f;
						break;
					}
				}
			}
			return flag ? 0f : Math.Max(0f, Math.Min(1f, num * num2));
		}
		catch
		{
			return 1f;
		}
	}

	public override void OnMissionTick(float dt)
	{
		if (!(dt <= 0f))
		{
			checkTime += dt;
			if (!(checkTime < 0.15f))
			{
				checkTime = 0f;
				Prune(localSounds);
				Prune(remoteSounds);
			}
		}
	}

	public static bool Route(Mission m, string family, Vec3 pos, bool local)
	{
		DirectAudio directAudio = current;
		if (GameNetwork.IsMultiplayer || directAudio == null || m == null || directAudio.Mission != m || m.Scene == null || directAudio.localSounds == null || directAudio.remoteSounds == null)
		{
			return false;
		}
		Agent mainAgent = m.MainAgent;
		if (!local && mainAgent != null && (pos - mainAgent.Position).LengthSquared > 10000f)
		{
			return true;
		}
		List<SoundEvent> list = (local ? directAudio.localSounds : directAudio.remoteSounds);
		int num = (local ? 8 : 40);
		if (list.Count >= num)
		{
			Prune(list);
			if (list.Count >= num)
			{
				if (!local)
				{
					return true;
				}
				ReleaseNative(list[0], stop: true);
				list.RemoveAt(0);
			}
		}
		string path = null;
		try
		{
			path = directAudio.Sample(family);
		}
		catch (Exception)
		{
		}
		SoundEvent soundEvent = External(m, path, pos);
		if (soundEvent == null)
		{
			soundEvent = Registered(m, family, pos);
		}
		if (soundEvent == null)
		{
			return false;
		}
		list.Add(soundEvent);
		return true;
	}

	public static bool DroidekaPrefix(int __0, Vec3 __1)
	{
		try
		{
			DirectAudio directAudio = current;
			if (directAudio == null || directAudio.fireId < 0 || __0 != directAudio.fireId)
			{
				return true;
			}
			Mission mission = Mission.Current;
			if (mission == null)
			{
				return true;
			}
			Agent mainAgent = mission.MainAgent;
			bool local = mainAgent != null && (mainAgent.Position - __1).Length < 4f;
			return !Route(mission, "droideka", __1, local);
		}
		catch (Exception)
		{
			return true;
		}
	}

	private void Close()
	{
		if (current == this)
		{
			current = null;
		}
		ClearNative(localSounds);
		ClearNative(remoteSounds);
		if (samples != null)
		{
			samples.Clear();
		}
	}

	protected override void OnEndMission()
	{
		Close();
		base.OnEndMission();
	}

	public override void OnRemoveBehavior()
	{
		Close();
		base.OnRemoveBehavior();
	}

	private static void ReleaseNative(SoundEvent sound, bool stop)
	{
		try
		{
			if (sound != null && sound.IsValid)
			{
				if (stop && sound.IsPlaying())
				{
					sound.Stop();
				}
				sound.Release();
			}
		}
		catch (Exception)
		{
		}
	}

	private static void Prune(List<SoundEvent> list)
	{
		if (list == null)
		{
			return;
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			SoundEvent soundEvent = list[num];
			bool flag = false;
			try
			{
				flag = soundEvent != null && soundEvent.IsValid && soundEvent.IsPlaying();
			}
			catch (Exception)
			{
			}
			if (!flag)
			{
				ReleaseNative(soundEvent, stop: false);
				list.RemoveAt(num);
			}
		}
	}

	private string Sample(string family)
	{
		if (string.IsNullOrEmpty(nativeRoot) || string.IsNullOrEmpty(family))
		{
			return null;
		}
		if (!samples.TryGetValue(family, out var value))
		{
			for (int i = 0; i < family.Length; i++)
			{
				if (!char.IsLetterOrDigit(family[i]) && family[i] != '_')
				{
					return null;
				}
			}
			if (family == "blaster_reload")
			{
				value = new string[1] { System.IO.Path.Combine(nativeRoot, "blastersounds", "swsc_blaster_cooldown_steam_hiss.wav") };
			}
			else
			{
				value = ((!(family == "droideka")) ? Directory.GetFiles(System.IO.Path.Combine(nativeRoot, "hemp_private", "blaster"), "sw_" + family + "_shot_*.wav") : Directory.GetFiles(System.IO.Path.Combine(nativeRoot, "hemp_private", "droideka"), "sw_dk_fire_*.wav"));
			}
			Array.Sort(value, StringComparer.Ordinal);
			samples[family] = value;
		}
		if (value.Length == 0)
		{
			return null;
		}
		sampleCursor = (sampleCursor + 1) & 0x7FFFFFFF;
		return value[sampleCursor % value.Length];
	}

	private static SoundEvent External(Mission m, string path, Vec3 pos)
	{
		return null;
	}

	private static SoundEvent Registered(Mission m, string family, Vec3 pos)
	{
		SoundEvent soundEvent = null;
		try
		{
			int eventIdFromString = SoundEvent.GetEventIdFromString("swsc/hemp/" + family);
			if (eventIdFromString < 0)
			{
				return null;
			}
			soundEvent = SoundEvent.CreateEvent(eventIdFromString, m.Scene);
			if (soundEvent != null && soundEvent.IsValid)
            {
                if (family == "bf2_dl44")
                {
                    soundEvent.SetPosition(pos);
                    if (soundEvent.Play()) return soundEvent;
                }
                else if (soundEvent.PlayInPosition(pos)) return soundEvent;
            }
		}
		catch (Exception)
		{
		}
		ReleaseNative(soundEvent, stop: true);
		return null;
	}

	private static void ClearNative(List<SoundEvent> list)
	{
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				ReleaseNative(list[i], stop: true);
			}
			list.Clear();
		}
	}
}
