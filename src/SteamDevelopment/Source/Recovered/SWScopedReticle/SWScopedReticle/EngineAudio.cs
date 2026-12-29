using System;
using System.Collections.Generic;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SWScopedReticle;

public sealed class EngineAudio : MissionBehavior
{
	private sealed class Bike
	{
		public SoundEvent Loop;

		public int Band = -1;

		public float Retry;

		public float Changed;
	}

	private readonly Dictionary<Agent, Bike> bikes = new Dictionary<Agent, Bike>();

	private readonly List<Agent> near = new List<Agent>();

	private readonly List<Agent> remove = new List<Agent>();

	private readonly int[] ids = new int[4];

	private static readonly float[] borders = new float[3] { 0.5f, 4f, 8f };

	private float t;

	private float acc;

	private bool init;

	private bool failed;

	private int logs;

	public override MissionBehaviorType BehaviorType => MissionBehaviorType.Other;

	private static bool IsBike(Agent a)
	{
		if (a != null && a.IsActive() && a.IsMount && a.Monster != null && a.Monster.StringId == "swsc_barc_speeder_monster" && a.RiderAgent != null)
		{
			return a.RiderAgent.IsActive();
		}
		return false;
	}

	public static int BandFor(float speed, int old)
	{
		if (old < 0 || old > 3)
		{
			int i;
			for (i = 0; i < 3 && speed > borders[i]; i++)
			{
			}
			return i;
		}
		int j;
		for (j = old; j < 3 && speed > borders[j] + 0.5f; j++)
		{
		}
		while (j > 0 && speed < borders[j - 1] - 0.5f)
		{
			j--;
		}
		return j;
	}

	private void Start()
	{
		init = true;
		for (int i = 0; i < 4; i++)
		{
			ids[i] = SoundEvent.GetEventIdFromString("swsc/barc/recorded_hum_" + i);
		}
		Debug.Print("[BARC recorded audio] bands=" + string.Join(",", Array.ConvertAll(ids, (int x) => x.ToString())));
	}

	private void Stop(Bike b)
	{
		if (b.Loop == null)
		{
			return;
		}
		try
		{
			if (b.Loop.IsValid)
			{
				b.Loop.Release();
			}
		}
		catch
		{
		}
		b.Loop = null;
	}

	public override void OnMissionTick(float dt)
	{
		if (failed || dt <= 0f || Mission == null)
		{
			return;
		}
		t += dt;
		acc += dt;
		if (acc < 0.2f)
		{
			return;
		}
		acc = 0f;
		try
		{
			if (!init)
			{
				Start();
			}
			Agent player = Mission.MainAgent;
			if (player == null || !player.IsActive())
			{
				Clear();
				return;
			}
			near.Clear();
			foreach (Agent agent in Mission.Agents)
			{
				if (IsBike(agent) && (agent.RiderAgent == player || (agent.Position - player.Position).LengthSquared < 3600f))
				{
					near.Add(agent);
				}
			}
			near.Sort((Agent a, Agent b) =>
			{
				if (a.RiderAgent != player)
				{
					if (b.RiderAgent != player)
					{
						return (a.Position - player.Position).LengthSquared.CompareTo((b.Position - player.Position).LengthSquared);
					}
					return 1;
				}
				return (b.RiderAgent != player) ? (-1) : 0;
			});
			if (near.Count > 8)
			{
				near.RemoveRange(8, near.Count - 8);
			}
			remove.Clear();
			foreach (KeyValuePair<Agent, Bike> bike in bikes)
			{
				if (!near.Contains(bike.Key))
				{
					Stop(bike.Value);
					remove.Add(bike.Key);
				}
			}
			foreach (Agent item in remove)
			{
				bikes.Remove(item);
			}
			foreach (Agent item2 in near)
			{
				if (!bikes.TryGetValue(item2, out var value))
				{
					value = new Bike();
					bikes.Add(item2, value);
				}
				float length = item2.GetCurrentVelocity().Length;
				Vec3 position = item2.Position;
				position.z++;
				int num = BandFor(length, value.Band);
				if (value.Band >= 0 && num != value.Band && t - value.Changed < 0.35f)
				{
					num = value.Band;
				}
				if (value.Band != num)
				{
					Stop(value);
					value.Band = num;
					value.Changed = t;
					value.Retry = t;
				}
				if (value.Loop != null && (!value.Loop.IsValid || !value.Loop.IsPlaying()))
				{
					Stop(value);
				}
				if (value.Loop == null && t >= value.Retry && ids[num] >= 0)
				{
					value.Retry = t + 0.6f;
					SoundEvent soundEvent = SoundEvent.CreateEvent(ids[num], Mission.Scene);
					if (soundEvent != null && soundEvent.IsValid)
					{
						soundEvent.SetPosition(position);
						bool flag = soundEvent.Play();
						if (flag)
						{
							value.Loop = soundEvent;
						}
						else
						{
							soundEvent.Release();
						}
						if (logs++ < 24)
						{
							Debug.Print("[BARC recorded audio] bike=" + item2.Index + " band=" + num + " speed=" + length.ToString("F1") + " play=" + flag);
						}
					}
					else if (logs++ < 24)
					{
						Debug.Print("[BARC recorded audio] invalid event band=" + num);
					}
				}
				if (value.Loop != null)
				{
					value.Loop.SetPosition(position);
				}
			}
		}
		catch (Exception ex)
		{
			failed = true;
			Clear();
			Debug.Print("[BARC recorded audio] disabled: " + ex.Message);
		}
	}

	private void Clear()
	{
		foreach (Bike value in bikes.Values)
		{
			Stop(value);
		}
		bikes.Clear();
	}

	protected override void OnEndMission()
	{
		Clear();
		base.OnEndMission();
	}

	public override void OnRemoveBehavior()
	{
		Clear();
		base.OnRemoveBehavior();
	}
}
