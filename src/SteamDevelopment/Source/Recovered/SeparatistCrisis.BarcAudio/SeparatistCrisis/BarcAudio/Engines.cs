using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.BarcAudio;

public sealed class Engines : MissionLogic
{
	private readonly List<Agent> tracked = new List<Agent>();

	private readonly Agent[] near = new Agent[8];

	private readonly float[] distance = new float[8];

	private readonly Agent[] owners = new Agent[8];

	private readonly SoundEvent[] sounds = new SoundEvent[8];

	private readonly int[] bands = new int[8];

	private readonly int[] ids = new int[4];

	private readonly float[] retry = new float[8];

	private readonly float[] changed = new float[8];

	private static readonly float[] borders = new float[3] { 0.5f, 4f, 8f };

	private float time;

	private float acc;

	private bool initialized;

	private bool failed;

	public override void OnAgentBuild(Agent a, Banner banner)
	{
		if (a != null && a.IsMount && a.Monster != null && a.Monster.StringId == "swsc_barc_speeder_monster" && !tracked.Contains(a))
		{
			tracked.Add(a);
		}
	}

	private void Forget(Agent a)
	{
		if (tracked.Count == 0 || !tracked.Remove(a))
		{
			return;
		}
		for (int i = 0; i < 8; i++)
		{
			if (owners[i] == a)
			{
				Release(i);
			}
			if (near[i] == a)
			{
				near[i] = null;
			}
		}
	}

	public override void OnAgentRemoved(Agent a, Agent killer, AgentState state, KillingBlow blow)
	{
		Forget(a);
	}

	public override void OnAgentDeleted(Agent a)
	{
		Forget(a);
	}

	private void Release(int i)
	{
		SoundEvent soundEvent = sounds[i];
		sounds[i] = null;
		owners[i] = null;
		try
		{
			if (soundEvent != null && soundEvent.IsValid)
			{
				soundEvent.Release();
			}
		}
		catch (Exception)
		{
		}
	}

	private void Clear()
	{
		for (int i = 0; i < 8; i++)
		{
			Release(i);
			near[i] = null;
		}
	}

	public override void OnClearScene()
	{
		Clear();
		tracked.Clear();
		base.OnClearScene();
	}

	public override void OnRemoveBehavior()
	{
		Clear();
		tracked.Clear();
		base.OnRemoveBehavior();
	}

	protected override void OnEndMission()
	{
		Clear();
		tracked.Clear();
		base.OnEndMission();
	}

	public static int Band(float speed, int old)
	{
		int i = ((old >= 0) ? old : 0);
		float num;
		for (num = ((old < 0) ? 0f : 0.5f); i < 3 && speed > borders[i] + num; i++)
		{
		}
		while (i > 0 && speed < borders[i - 1] - num)
		{
			i--;
		}
		return i;
	}

	public override void OnMissionTick(float dt)
	{
		if (failed || tracked.Count == 0 || dt <= 0f)
		{
			return;
		}
		time += dt;
		acc += dt;
		if (acc < 0.2f)
		{
			return;
		}
		acc = 0f;
		try
		{
			UpdateSounds();
		}
		catch (Exception ex)
		{
			failed = true;
			Clear();
			Debug.Print("[SC BARC] " + ex.Message);
		}
	}

	private void UpdateSounds()
	{
		Agent mainAgent = Mission.MainAgent;
		if (mainAgent == null || !mainAgent.IsActive())
		{
			Clear();
			return;
		}
		if (!initialized)
		{
			for (int i = 0; i < 4; i++)
			{
				ids[i] = SoundEvent.GetEventIdFromString("swsc/barc/recorded_hum_" + i);
			}
			initialized = true;
		}
		Vec3 position = mainAgent.Position;
		int num = 0;
		Array.Clear(near, 0, 8);
		foreach (Agent item in tracked)
		{
			if (!item.IsActive())
			{
				continue;
			}
			Agent riderAgent = item.RiderAgent;
			if (riderAgent == null || !riderAgent.IsActive())
			{
				continue;
			}
			float num2 = ((riderAgent == mainAgent) ? (-1f) : (item.Position - position).LengthSquared);
			if (num2 >= 3600f)
			{
				continue;
			}
			int num3 = num;
			while (num3 > 0 && num2 < distance[num3 - 1])
			{
				if (num3 < 8)
				{
					near[num3] = near[num3 - 1];
					distance[num3] = distance[num3 - 1];
				}
				num3--;
			}
			if (num3 < 8)
			{
				near[num3] = item;
				distance[num3] = num2;
				if (num < 8)
				{
					num++;
				}
			}
		}
		for (int i = 0; i < 8; i++)
		{
			if (owners[i] != null && Array.IndexOf(near, owners[i]) < 0)
			{
				Release(i);
			}
		}
		for (int j = 0; j < num; j++)
		{
			Agent current = near[j];
			int i = Array.IndexOf(owners, current);
			bool flag = i < 0;
			if (flag)
			{
				i = Array.IndexOf(owners, null);
			}
			int num4 = Band(current.GetCurrentVelocity().Length, flag ? (-1) : bands[i]);
			if (!flag && time - changed[i] < 0.35f)
			{
				num4 = bands[i];
			}
			if (flag || num4 != bands[i])
			{
				Release(i);
				owners[i] = current;
				bands[i] = num4;
				changed[i] = (retry[i] = time);
			}
			Vec3 position2 = current.Position;
			position2.z++;
			SoundEvent soundEvent = sounds[i];
			if (soundEvent != null && (!soundEvent.IsValid || !soundEvent.IsPlaying()))
			{
				Release(i);
				owners[i] = current;
				soundEvent = null;
			}
			if (soundEvent != null)
			{
				soundEvent.SetPosition(position2);
			}
			else
			{
				if (time < retry[i] || ids[num4] < 0)
				{
					continue;
				}
				retry[i] = time + 0.6f;
				soundEvent = (sounds[i] = SoundEvent.CreateEvent(ids[num4], Mission.Scene));
				if (soundEvent != null && soundEvent.IsValid)
				{
					soundEvent.SetPosition(position2);
					if (!soundEvent.Play())
					{
						Release(i);
						owners[i] = current;
					}
				}
			}
		}
	}
}
