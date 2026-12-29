using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace SeparatistCrisis.GunshipTest;

public sealed class EngineAudio
{
	private SoundEvent sound;

	private int mode = -1;

	private bool failed;

	private float retryAt;

	public void Stop()
	{
		if (sound != null)
		{
			try
			{
				if (sound.IsValid)
				{
					if (sound.IsPlaying())
					{
						sound.Stop();
					}
					else
					{
						sound.Release();
					}
				}
			}
			catch
			{
			}
			sound = null;
		}
		mode = -1;
	}

	public void Tick(Scene scene, Vec3 position, Vec3 velocity, float speed, float target, float clock)
	{
		if (failed)
		{
			return;
		}
		int num = ((!(speed < 0.05f) || !(target < 0.05f)) ? ((target > speed + 0.08f) ? 1 : ((target < speed - 0.08f) ? 3 : 2)) : 0);
		try
		{
			if (mode != num)
			{
				Stop();
				mode = num;
				retryAt = 0f;
			}
			if (sound == null || !sound.IsValid || (!sound.IsPlaying() && clock >= retryAt))
			{
				if (sound != null)
				{
					if (sound.IsValid)
					{
						sound.Release();
					}
					sound = null;
				}
				string text = num switch
				{
					2 => "cruise", 
					1 => "accel", 
					0 => "idle", 
					_ => "decel", 
				};
				int eventIdFromString = SoundEvent.GetEventIdFromString("swsc/laat/" + text);
				if (eventIdFromString < 0)
				{
					failed = true;
					return;
				}
				sound = SoundEvent.CreateEvent(eventIdFromString, scene);
				if (sound == null || !sound.IsValid)
				{
					failed = true;
					Debug.Print("[Gunships V11.7 Radio] engine event unavailable: " + text);
					Stop();
					return;
				}
				if (!sound.PlayInPosition(position))
				{
					failed = true;
					Stop();
					return;
				}
				retryAt = clock + 0.5f;
			}
			sound.SetPosition(position);
			sound.SetVelocity(velocity);
		}
		catch (Exception ex)
		{
			failed = true;
			Debug.Print("[Gunships V11.7 Radio] engine audio disabled: " + ex.Message);
			Stop();
		}
	}
}
