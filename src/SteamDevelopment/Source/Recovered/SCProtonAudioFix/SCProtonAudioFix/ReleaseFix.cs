using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SCProtonAudioFix;

internal static class ReleaseFix
{
	private sealed class AudioTag
	{
		public string Name;
	}

	private static readonly Harmony H = new Harmony("sc.pr31.releasefix.v7");

	private static readonly HashSet<MethodBase> Patched = new HashSet<MethodBase>();

	private static readonly HashSet<string> Logged = new HashSet<string>();

	private static readonly string Root = System.IO.Path.GetFullPath(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(typeof(Entry).Assembly.Location), "..", ".."));

	private static readonly Dictionary<int, string> EventNames = new Dictionary<int, string>();

	private static readonly ConditionalWeakTable<SoundEvent, AudioTag> Tags = new ConditionalWeakTable<SoundEvent, AudioTag>();

	internal static void Log(string s)
	{
		try
		{
			Debug.Print("[SC PR3.1 Hotfix] " + s);
		}
		catch
		{
		}
		try
		{
			File.AppendAllText(System.IO.Path.Combine(Root, "sc_release_hotfix.log"), DateTime.UtcNow.ToString("O") + " " + s + Environment.NewLine);
		}
		catch
		{
		}
	}

	internal static void Once(string key, string s)
	{
		lock (Logged)
		{
			if (Logged.Add(key))
			{
				Log(s);
			}
		}
	}

	private static void Patch(MethodBase t, string prefix = null, string postfix = null, string finalizer = null)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (t == null)
		{
			Once("missing:" + prefix + postfix + finalizer, "MISSING " + prefix + postfix + finalizer);
		}
		else if (!Patched.Contains(t))
		{
			try
			{
				H.Patch(t, (prefix == null) ? ((HarmonyMethod)null) : new HarmonyMethod(typeof(ReleaseFix), prefix, (Type[])null), (postfix == null) ? ((HarmonyMethod)null) : new HarmonyMethod(typeof(ReleaseFix), postfix, (Type[])null), (HarmonyMethod)null, (finalizer == null) ? ((HarmonyMethod)null) : new HarmonyMethod(typeof(ReleaseFix), finalizer, (Type[])null));
				Patched.Add(t);
				Log("Installed " + t.DeclaringType.FullName + "." + t.Name);
			}
			catch (Exception ex)
			{
				Once("patchfail:" + t, "FAILED " + t?.ToString() + ": " + ex);
			}
		}
	}

	internal static void Install()
	{
		Patch(AccessTools.Method(typeof(DefaultEquipmentSelectionModel), "GetEquipmentForDeliveredOffspring", new Type[1] { typeof(Hero) }, (Type[])null), null, "ChildEquipment");
		Patch(AccessTools.Method(typeof(EquipmentHelper), "AssignHeroEquipmentFromEquipment", new Type[2]
		{
			typeof(Hero),
			typeof(Equipment)
		}, (Type[])null), "EnsureChildEquipment");
		Patch(AccessTools.Method(typeof(Mission), "Tick", new Type[1] { typeof(float) }, (Type[])null), null, null, "MissionFailure");
		Patch(AccessTools.Method(typeof(Mission), "GetFormationSpawnFrame", (Type[])null, (Type[])null), null, "FormationFrame");
		Patch(AccessTools.Method(typeof(Mission), "GetTroopSpawnFrameWithIndex", (Type[])null, (Type[])null), null, "TroopFrame");
		Patch(AccessTools.Method(typeof(Mission), "SpawnAgent", new Type[4]
		{
			typeof(AgentBuildData),
			typeof(bool),
			typeof(Equipment),
			typeof(ItemObject)
		}, (Type[])null), "ExplicitFrame");
	}

	internal static void AddCampaign(IGameStarter starter)
	{
	}

	private static bool IsChild(Hero h)
	{
		if (h != null && Campaign.Current != null)
		{
			return h.Age < (float)Campaign.Current.Models.AgeModel.HeroComesOfAge;
		}
		return false;
	}

	private static Equipment FallbackChild(Hero hero)
	{
		EquipmentCategories equipmentCategories = EquipmentCategories.IsLordTemplate | EquipmentCategories.IsChildEquipmentTemplate;
		if (hero.IsFemale)
		{
			equipmentCategories |= EquipmentCategories.IsFemaleTemplate;
		}
		Equipment equipment = null;
		foreach (MBEquipmentRoster item in MBEquipmentRosterExtensions.All)
		{
			if (item == null || item.EquipmentCategories != equipmentCategories || item.AllEquipments == null)
			{
				continue;
			}
			foreach (Equipment allEquipment in item.AllEquipments)
			{
				if (allEquipment != null && allEquipment.ItemEquipmentType == Equipment.EquipmentType.Civilian)
				{
					if (item.EquipmentCulture == hero.Culture)
					{
						return allEquipment.Clone();
					}
					if (equipment == null)
					{
						equipment = allEquipment;
					}
				}
			}
		}
		if (equipment != null)
		{
			Once("child-roster:" + hero.Culture?.StringId, "Missing culture child roster for " + hero.Culture?.StringId + "; using existing same-sex child roster");
			return equipment.Clone();
		}
		Once("child-empty", "No valid child equipment rosters; using an empty civilian equipment object instead of null");
		return new Equipment(Equipment.EquipmentType.Civilian);
	}

	public static void ChildEquipment(Hero hero, ref Equipment __result)
	{
		if (__result == null && IsChild(hero))
		{
			try
			{
				__result = FallbackChild(hero);
			}
			catch (Exception ex)
			{
				Log("Child fallback failed: " + ex);
				__result = new Equipment(Equipment.EquipmentType.Civilian);
			}
		}
	}

	public static void EnsureChildEquipment(Hero hero, ref Equipment equipment)
	{
		if (!IsChild(hero))
		{
			return;
		}
		if (equipment == null)
		{
			ChildEquipment(hero, ref equipment);
			Log("Replaced null equipment at hero assignment for " + hero.StringId);
		}
		if (equipment != null)
		{
			string text;
			if (equipment.IsStealth)
			{
				text = "_stealthEquipment";
			}
			else
			{
				text = (equipment.IsCivilian ? "_civilianEquipment" : "_battleEquipment");
			}
			FieldInfo fieldInfo = AccessTools.Field(typeof(Hero), text);
			if (fieldInfo != null && fieldInfo.GetValue(hero) == null)
			{
				fieldInfo.SetValue(hero, new Equipment(equipment.ItemEquipmentType));
				Log("Allocated private " + text + " for child " + hero.StringId);
			}
		}
	}

	public static Exception MissionFailure(Mission __instance, Exception __exception)
	{
		if (__exception != null)
		{
			Log("MISSION EXCEPTION scene=" + __instance?.SceneName + " " + __exception);
		}
		return __exception;
	}

	private static bool Stronghold(Mission m)
	{
		if (m != null && (m.SceneName == "sc_battle_desert_stronghold_01" || m.SceneName == "sc_battle_forest_stronghold_01" || m.SceneName == "sc_battle_frozen_stronghold_01"))
		{
			return m.Scene != null;
		}
		return false;
	}

	private static bool BadXY(float x, float y)
	{
		if (!float.IsNaN(x) && !float.IsNaN(y) && !float.IsInfinity(x) && !float.IsInfinity(y))
		{
			if (Math.Abs(x) < 0.01f)
			{
				return Math.Abs(y) < 0.01f;
			}
			return false;
		}
		return true;
	}

	private static bool TryFrame(Mission m, Team team, FormationClass formation, bool reinforcement, int index, out WorldPosition position, out Vec2 direction)
	{
		position = WorldPosition.Invalid;
		direction = Vec2.Invalid;
		if (!Stronghold(m) || team == null)
		{
			return false;
		}
		if (team.Side != BattleSideEnum.Attacker && team.Side != BattleSideEnum.Defender)
		{
			return false;
		}
		string text = ((team.Side == BattleSideEnum.Attacker) ? "attacker" : "defender");
		string text2 = formation.ToString().ToLowerInvariant();
		if (text2.Contains("horsearcher"))
		{
			text2 = "horsearcher";
		}
		else if (text2.Contains("cavalry"))
		{
			text2 = "cavalry";
		}
		else
		{
			text2 = ((!text2.Contains("archer") && !text2.Contains("ranged")) ? "infantry" : "archer");
		}
		string text3 = (reinforcement ? "_reinforcement" : "");
		foreach (string item in new string[4]
		{
			text + "_" + text2 + text3,
			text + "_infantry" + text3,
			text + "_" + text2,
			text + "_infantry"
		}.Distinct())
		{
			GameEntity gameEntity = m.Scene.FindEntityWithTag(item);
			if (gameEntity == null)
			{
				continue;
			}
			MatrixFrame globalFrame = gameEntity.GetGlobalFrame();
			Vec3 origin = globalFrame.origin;
			if (BadXY(origin.x, origin.y) || !origin.IsValid)
			{
				continue;
			}
			Vec2 vec = globalFrame.rotation.f.AsVec2.Normalized();
			if (!vec.IsValid || vec.LengthSquared < 0.1f)
			{
				continue;
			}
			for (int i = 0; i < 2; i++)
			{
				Vec3 vec2 = origin;
				if (i == 0 && index >= 0)
				{
					vec2.x += (float)(index % 7 - 3) * 0.85f;
					vec2.y += (float)(index / 7 % 7 - 3) * 0.85f;
				}
				WorldPosition worldPosition = new WorldPosition(m.Scene, UIntPtr.Zero, vec2, hasValidZ: false);
				if (worldPosition.IsValid && !(worldPosition.GetNavMesh() == UIntPtr.Zero))
				{
					position = worldPosition;
					direction = vec;
					string key = "spawn:" + item;
					Vec3 vec3 = vec2;
					Once(key, "Stronghold invalid spawn recovered using walkable marker " + item + " at " + vec3.ToString());
					return true;
				}
			}
		}
		Once("spawn-no:" + text, "Stronghold invalid spawn: no walkable same-side marker; original preserved");
		return false;
	}

	public static void FormationFrame(Mission __instance, Team __0, FormationClass __1, bool __2, ref WorldPosition __3, ref Vec2 __4)
	{
		if (!Stronghold(__instance) || (__3.IsValid && !BadXY(__3.X, __3.Y)))
		{
			return;
		}
		try
		{
			if (TryFrame(__instance, __0, __1, __2, -1, out var position, out var direction))
			{
				__3 = position;
				__4 = direction;
			}
		}
		catch (Exception ex)
		{
			Once("formation-repair-failed", "Spawn repair failed: " + ex);
		}
	}

	public static void TroopFrame(Mission __instance, AgentBuildData __0, int __1, ref Vec3 __3, ref Vec2 __4)
	{
		if (!Stronghold(__instance) || __0 == null || (__3.IsValid && !BadXY(__3.x, __3.y)))
		{
			return;
		}
		try
		{
			if (TryFrame(__instance, __0.AgentTeam, __0.AgentFormation?.FormationIndex ?? FormationClass.Infantry, __0.AgentIsReinforcement, __1, out var position, out var direction))
			{
				__3 = position.GetGroundVec3();
				__4 = direction;
			}
		}
		catch (Exception ex)
		{
			Once("troop-repair-failed", "Troop spawn repair failed: " + ex);
		}
	}

	public static void ExplicitFrame(Mission __instance, AgentBuildData __0)
	{
		if (!Stronghold(__instance) || __0 == null || !__0.AgentInitialPosition.HasValue)
		{
			return;
		}
		Vec3 value = __0.AgentInitialPosition.Value;
		if (value.IsValid && !BadXY(value.x, value.y))
		{
			return;
		}
		try
		{
			if (TryFrame(__instance, __0.AgentTeam, __0.AgentFormation?.FormationIndex ?? FormationClass.Infantry, __0.AgentIsReinforcement, __0.AgentFormationTroopSpawnIndex, out var position, out var direction))
			{
				__0.InitialPosition(position.GetGroundVec3()).InitialDirection(in direction);
			}
		}
		catch (Exception ex)
		{
			Once("explicit-repair-failed", "Explicit spawn repair failed: " + ex);
		}
	}

	internal static void InstallAudioTrace()
	{
		Patch(AccessTools.Method(typeof(SoundEvent), "GetEventIdFromString", new Type[1] { typeof(string) }, (Type[])null), null, "EventId");
		Patch(AccessTools.Method(typeof(SoundEvent), "CreateEvent", new Type[2]
		{
			typeof(int),
			typeof(Scene)
		}, (Type[])null), null, "Created");
		Patch(AccessTools.Method(typeof(SoundEvent), "Play", Type.EmptyTypes, (Type[])null), null, "Played");
		MethodInfo[] methods = typeof(SoundEvent).GetMethods(BindingFlags.Instance | BindingFlags.Public);
		foreach (MethodInfo methodInfo in methods)
		{
			if (methodInfo.Name == "PlayInPosition" && methodInfo.ReturnType == typeof(bool))
			{
				Patch(methodInfo, null, "Played");
			}
		}
	}

	public static void EventId(string __0, int __result)
	{
		if (__0 == null || (!__0.StartsWith("swsc/barc/") && !__0.StartsWith("swsc/laat/") && !__0.StartsWith("swtc/walker/") && !__0.StartsWith("swsc/hemp/")))
		{
			return;
		}
		if (__result >= 0)
		{
			lock (EventNames)
			{
				EventNames[__result] = __0;
			}
		}
		Once("event:" + __0, "AUD event " + __0 + " id=" + __result);
	}

	public static void Created(int __0, SoundEvent __result)
	{
		string value;
		lock (EventNames)
		{
			if (!EventNames.TryGetValue(__0, out value))
			{
				return;
			}
		}
		Once("create:" + value, "AUD create " + value + " valid=" + (__result?.IsValid ?? false));
		if (__result != null)
		{
			Tags.GetValue(__result, (SoundEvent _) => new AudioTag()).Name = value;
		}
	}

	public static void Played(SoundEvent __instance, bool __result)
	{
		if (__instance != null && Tags.TryGetValue(__instance, out var value))
		{
			Once("play:" + value.Name + ":" + __result, "AUD play " + value.Name + " result=" + __result);
		}
	}

	static ReleaseFix()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
	}
}
