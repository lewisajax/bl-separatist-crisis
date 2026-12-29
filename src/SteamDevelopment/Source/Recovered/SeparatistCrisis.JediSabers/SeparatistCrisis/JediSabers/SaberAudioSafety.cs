using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.JediSabers;

internal static class SaberAudioSafety
{
	private sealed class State
	{
		public bool Closed;

		public readonly Dictionary<Agent, Action> Handlers = new Dictionary<Agent, Action>();
	}

	private static FieldInfo idleField;

	private static FieldInfo soundField;

	private static FieldInfo humField;

	private static MethodInfo delayedReset;

	private static MethodInfo wielding;

	private static Type saberType;

	private static readonly ConditionalWeakTable<object, State> states = new ConditionalWeakTable<object, State>();

	internal static bool Installed { get; private set; }

	internal static void Log(string s)
	{
		Debug.Print("[SC Saber Audio] " + s);
	}

	internal static void Install(Assembly core)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		if (Installed)
		{
			return;
		}
		Harmony val = new Harmony("separatistcrisis.saber.audio-lifetime");
		try
		{
			saberType = core.GetType("SeparatistCrisis.Behaviors.LightsaberBehavior", throwOnError: true);
			idleField = AccessTools.Field(saberType, "idleSaberSoundsAgents");
			soundField = AccessTools.Field(saberType, "ls");
			humField = ((soundField == null) ? null : AccessTools.Field(soundField.FieldType, "saberHum"));
			delayedReset = AccessTools.Method(saberType, "DelayedStop2", (Type[])null, (Type[])null);
			wielding = AccessTools.Method(saberType, "IsWieldingLightsaber", (Type[])null, (Type[])null);
			if (idleField == null || humField == null || delayedReset == null || wielding == null)
			{
				throw new InvalidOperationException("Saber audio fields changed");
			}
			Patch(val, "DelayedStop", "NoDelayedNativeStop");
			Patch(val, "PlaySound", "OneShot");
			Patch(val, "PlaySoundWithDelay", "OneShotWithDelay");
			Patch(val, "SaberIdleHumHandler", "HumTick");
			Patch(val, "OnAgentBuild", "BuildBefore", "BuildAfter");
			Installed = true;
			Log("V15 mission-scoped audio cleanup installed");
		}
		catch (Exception ex)
		{
			val.UnpatchAll(val.Id);
			Log("Patch failed: " + ex);
		}
	}

	private static void Patch(Harmony h, string original, string pre, string post = null)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		MethodInfo methodInfo = AccessTools.Method(saberType, original, (Type[])null, (Type[])null);
		MethodInfo methodInfo2 = AccessTools.Method(typeof(SaberAudioSafety), pre, (Type[])null, (Type[])null);
		MethodInfo methodInfo3 = ((post == null) ? null : AccessTools.Method(typeof(SaberAudioSafety), post, (Type[])null, (Type[])null));
		if (methodInfo == null || methodInfo2 == null || (post != null && methodInfo3 == null))
		{
			throw new MissingMethodException(original);
		}
		h.Patch((MethodBase)methodInfo, new HarmonyMethod(methodInfo2), (methodInfo3 == null) ? ((HarmonyMethod)null) : new HarmonyMethod(methodInfo3), (HarmonyMethod)null, (HarmonyMethod)null);
	}

	private static Dictionary<Agent, SoundEvent> Sounds(object instance)
	{
		return (Dictionary<Agent, SoundEvent>)idleField.GetValue(instance);
	}

	private static void StopHum(SoundEvent ev)
	{
		if (ev == null)
		{
			return;
		}
		try
		{
			if (ev.IsValid)
			{
				if (ev.IsPlaying() || ev.IsPaused())
				{
					ev.Stop();
				}
				else
				{
					ev.Release();
				}
			}
		}
		catch (Exception ex)
		{
			Log("Hum cleanup: " + ex.Message);
		}
	}

	public static bool BuildBefore(object __instance, Agent agent, out Action __state)
	{
		__state = agent?.OnAgentWieldedItemChange;
		if (agent != null)
		{
			return !states.GetOrCreateValue(__instance).Closed;
		}
		return false;
	}

	public static void BuildAfter(object __instance, Agent agent, Action __state)
	{
		if (agent == null)
		{
			return;
		}
		State orCreateValue = states.GetOrCreateValue(__instance);
		if (orCreateValue.Closed)
		{
			return;
		}
		List<Delegate> list = new List<Delegate>(__state?.GetInvocationList() ?? Array.Empty<Delegate>());
		Action action = null;
		Delegate[] array = agent.OnAgentWieldedItemChange?.GetInvocationList() ?? Array.Empty<Delegate>();
		foreach (Delegate obj in array)
		{
			int num = list.IndexOf(obj);
			if (num >= 0)
			{
				list.RemoveAt(num);
			}
			else
			{
				action = (Action)Delegate.Combine(action, (Action)obj);
			}
		}
		if (action != null)
		{
			orCreateValue.Handlers.TryGetValue(agent, out var value);
			orCreateValue.Handlers[agent] = (Action)Delegate.Combine(value, action);
		}
	}

	private static void Remove(object instance, Agent agent)
	{
		if (agent == null)
		{
			return;
		}
		State orCreateValue = states.GetOrCreateValue(instance);
		if (orCreateValue.Handlers.TryGetValue(agent, out var value))
		{
			orCreateValue.Handlers.Remove(agent);
			try
			{
				agent.OnAgentWieldedItemChange = (Action)Delegate.Remove(agent.OnAgentWieldedItemChange, value);
			}
			catch (Exception ex)
			{
				Log("Wield callback cleanup: " + ex.Message);
			}
		}
		Dictionary<Agent, SoundEvent> dictionary = Sounds(instance);
		if (dictionary != null && dictionary.TryGetValue(agent, out var value2))
		{
			dictionary.Remove(agent);
			StopHum(value2);
		}
	}

	private static List<MissionBehavior> Behaviors(Mission mission)
	{
		List<MissionBehavior> list = new List<MissionBehavior>();
		if (mission?.MissionBehaviors != null && saberType != null)
		{
			foreach (MissionBehavior missionBehavior in mission.MissionBehaviors)
			{
				if (missionBehavior != null && saberType.IsInstanceOfType(missionBehavior))
				{
					list.Add(missionBehavior);
				}
			}
		}
		return list;
	}

	internal static void RemoveAgent(Mission mission, Agent agent)
	{
		foreach (MissionBehavior item in Behaviors(mission))
		{
			Remove(item, agent);
		}
	}

	internal static void End(Mission mission)
	{
		foreach (MissionBehavior item in Behaviors(mission))
		{
			State orCreateValue = states.GetOrCreateValue(item);
			if (orCreateValue.Closed)
			{
				continue;
			}
			orCreateValue.Closed = true;
			foreach (Agent item2 in new List<Agent>(orCreateValue.Handlers.Keys))
			{
				Remove(item, item2);
			}
			Dictionary<Agent, SoundEvent> dictionary = Sounds(item);
			if (dictionary != null)
			{
				foreach (SoundEvent item3 in new List<SoundEvent>(dictionary.Values))
				{
					StopHum(item3);
				}
				dictionary.Clear();
			}
			Log("V15 mission saber hum stopped");
		}
	}

	public static bool NoDelayedNativeStop()
	{
		return false;
	}

	private static void Emit(string soundID, Mission m, Agent a)
	{
		if (m != null && m == Mission.Current && a != null && a.IsActive())
		{
			int eventIdFromString = SoundEvent.GetEventIdFromString(soundID);
			if (eventIdFromString >= 0)
			{
				m.MakeSound(eventIdFromString, a.Position, soundCanBePredicted: false, isReliable: false, -1, -1);
			}
		}
	}

	public static bool OneShot(object __instance, string soundID, Mission m, Agent targetAgent)
	{
		if (!states.GetOrCreateValue(__instance).Closed)
		{
			Emit(soundID, m, targetAgent);
		}
		return false;
	}

	public static bool OneShotWithDelay(object __instance, string soundID, Mission m, Agent targetAgent, int delaySeconds, bool saberState)
	{
		if (!states.GetOrCreateValue(__instance).Closed)
		{
			Emit(soundID, m, targetAgent);
			delayedReset.Invoke(__instance, new object[2] { delaySeconds, saberState });
		}
		return false;
	}

	public static bool HumTick(object __instance)
	{
		if (states.GetOrCreateValue(__instance).Closed)
		{
			return false;
		}
		Mission mission = ((MissionBehavior)__instance).Mission;
		if (mission == null || mission != Mission.Current)
		{
			return false;
		}
		Dictionary<Agent, SoundEvent> dictionary = Sounds(__instance);
		if (dictionary == null || dictionary.Count == 0)
		{
			return false;
		}
		string name = (string)humField.GetValue(soundField.GetValue(__instance));
		foreach (Agent item in new List<Agent>(dictionary.Keys))
		{
			SoundEvent soundEvent = dictionary[item];
			if (item == null || !item.IsActive() || !(bool)wielding.Invoke(__instance, new object[1] { item }))
			{
				dictionary.Remove(item);
				StopHum(soundEvent);
				continue;
			}
			if (soundEvent == null || !soundEvent.IsValid)
			{
				int eventIdFromString = SoundEvent.GetEventIdFromString(name);
				if (eventIdFromString < 0)
				{
					dictionary.Remove(item);
					continue;
				}
				SoundEvent soundEvent2 = (dictionary[item] = SoundEvent.CreateEvent(eventIdFromString, mission.Scene));
				soundEvent = soundEvent2;
			}
			if (soundEvent != null && soundEvent.IsValid)
			{
				soundEvent.SetPosition(item.Position);
				if (soundEvent.IsPaused())
				{
					soundEvent.Resume();
				}
				else if (!soundEvent.IsPlaying())
				{
					soundEvent.Play();
				}
			}
		}
		return false;
	}
}
