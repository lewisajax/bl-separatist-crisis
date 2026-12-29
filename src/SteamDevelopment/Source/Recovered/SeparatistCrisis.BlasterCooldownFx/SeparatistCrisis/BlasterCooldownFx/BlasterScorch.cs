using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.ModuleManager;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.BlasterCooldownFx;

internal static class BlasterScorch
{
	private sealed class State
	{
		internal readonly ScorchBudget Budget = new ScorchBudget();

		internal readonly HashSet<int> Surfaces = new HashSet<int>();

		internal Material Material;

		internal bool Initialized;

		internal bool Failed;

		internal bool Initialize(Scene scene)
		{
			if (Initialized)
			{
				return !Failed;
			}
			Initialized = true;
			if (scene == null || !scene.HasDecalRenderer())
			{
				Failed = true;
				return false;
			}
			Material = Material.GetFromResource("fire_damage");
			if (Material == null || Material.Pointer == UIntPtr.Zero)
			{
				Failed = true;
				return false;
			}
			string[] surfaceNames = SurfaceNames;
			for (int i = 0; i < surfaceNames.Length; i++)
			{
				PhysicsMaterial fromName = PhysicsMaterial.GetFromName(surfaceNames[i]);
				if (fromName.IsValid)
				{
					Surfaces.Add(fromName.Index);
				}
			}
			if (Surfaces.Count == 0)
			{
				Failed = true;
			}
			return !Failed;
		}
	}

	private struct Impact
	{
		internal State State;

		internal Vec3 Position;

		internal Vec3 Normal;

		internal int Index;
	}

	internal const string SetId = "sc_blaster_scorch_set";

	private const string MaterialId = "fire_damage";

	private const float RangeSquared = 4900f;

	private static readonly HashSet<string> Ammo = new HashSet<string>(StringComparer.Ordinal) { "blaster_bolt_long_red", "blaster_bolt_long_green", "blaster_bolt_long_blue", "blaster_bolt_medium_red", "blaster_bolt_medium_green", "blaster_bolt_medium_blue", "blaster_bolt_short_red", "blaster_bolt_short_green", "blaster_bolt_short_blue" };

	private static readonly string[] SurfaceNames = new string[8] { "default", "soil", "path", "sand", "grass", "stone", "metal", "wood" };

	private static readonly ConditionalWeakTable<Mission, State> States = new ConditionalWeakTable<Mission, State>();

	private static bool _patchAttempted;

	private static bool _installed;

	internal static void Attach(Mission mission)
	{
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Expected Obj, but got Unknown
		//IL_0180: Expected Obj, but got Unknown
		if (mission == null || GameNetwork.IsMultiplayer)
		{
			return;
		}
		if (!_patchAttempted)
		{
			_patchAttempted = true;
			try
			{
				if (!ConfigurationReady())
				{
					return;
				}
				MethodInfo methodInfo = AccessTools.DeclaredMethod(typeof(Mission), "MissileHitCallback", new Type[12]
				{
					typeof(int).MakeByRefType(),
					typeof(AttackCollisionData).MakeByRefType(),
					typeof(Vec3),
					typeof(Vec3),
					typeof(Vec3),
					typeof(Vec3),
					typeof(MatrixFrame),
					typeof(MatrixFrame),
					typeof(int),
					typeof(Agent),
					typeof(Agent),
					typeof(GameEntity)
				}, (Type[])null);
				FieldInfo fieldInfo = AccessTools.DeclaredField(typeof(Mission), "_missilesDictionary");
				if (methodInfo == null || methodInfo.ReturnType != typeof(bool) || fieldInfo == null || fieldInfo.FieldType != typeof(Dictionary<int, Mission.Missile>))
				{
					return;
				}
				new Harmony("separatistcrisis.blaster.scorch.v1").Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(BlasterScorch), "Prefix", (Type[])null), new HarmonyMethod(typeof(BlasterScorch), "Postfix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
				_installed = true;
			}
			catch (Exception)
			{
				_installed = false;
			}
		}
		if (!_installed)
		{
			return;
		}
		try
		{
			if (!States.TryGetValue(mission, out var _))
			{
				States.Add(mission, new State());
			}
		}
		catch (Exception)
		{
		}
	}

	private static bool ConfigurationReady()
	{
		string path = System.IO.Path.Combine(ModuleHelper.GetModuleFullPath("SeparatistCrisis"), "ModuleData");
		XElement root = XDocument.Load(System.IO.Path.Combine(path, "project.mbproj")).Root;
		if (root == null || root.Elements("file").Count((XElement f) => (string?)f.Attribute("type") == "decal_set" && (string?)f.Attribute("name") == "ModuleData/sc_blaster_decal_sets.xml") != 1)
		{
			return false;
		}
		XElement root2 = XDocument.Load(System.IO.Path.Combine(path, "sc_blaster_decal_sets.xml")).Root;
		if (root2 == null || (string?)root2.Attribute("type") != "decal_set")
		{
			return false;
		}
		XElement xElement = root2.Element("decal_sets");
		if (xElement == null)
		{
			return false;
		}
		XElement xElement2 = xElement.Elements("decal_set").SingleOrDefault((XElement x) => (string?)x.Attribute("name") == "sc_blaster_scorch_set");
		if (xElement2 != null && ((float?)xElement2.Attribute("visible_decal_life_base")).GetValueOrDefault() == 8f && ((float?)xElement2.Attribute("total_decal_life_base")).GetValueOrDefault() == 20f && (int?)xElement2.Attribute("maximum_decal_count_per_grid") == 2 && (bool?)xElement2.Attribute("adaptive_time_limit") == true)
		{
			return (bool?)xElement2.Attribute("fade_out_delete") == true;
		}
		return false;
	}

	internal static void Detach(Mission mission)
	{
		if (mission != null)
		{
			States.Remove(mission);
		}
	}

	private static void Prefix(Mission __instance, ref AttackCollisionData collisionData, Agent victim, GameEntity hitEntity, Dictionary<int, Mission.Missile> ____missilesDictionary, out Impact __state)
	{
		__state = default;
		if (victim != null || !collisionData.IsMissile || collisionData.IsColliderAgent || collisionData.AttackBlockedWithShield || collisionData.CollidedWithShieldOnBack || collisionData.MissileBlockedWithWeapon || collisionData.MissileGoneUnderWater || collisionData.MissileGoneOutOfBorder || GameNetwork.IsMultiplayer)
		{
			return;
		}
		State value = null;
		try
		{
			if (__instance == null || __instance.Mode != MissionMode.Battle || __instance.MissionEnded || !States.TryGetValue(__instance, out value) || value.Failed || ____missilesDictionary == null || !____missilesDictionary.TryGetValue(collisionData.AffectorWeaponSlotOrMissileIndex, out var value2) || value2 == null)
			{
				return;
			}
			MissionWeapon weapon = value2.Weapon;
			if (weapon.IsEmpty || weapon.Item == null || !Ammo.Contains(weapon.Item.StringId) || weapon.CurrentUsageItem == null || weapon.CurrentUsageItem.WeaponClass != WeaponClass.Bolt || weapon.CurrentUsageItem.PhysicsMaterial != "missile" || !value.Budget.CouldTake(__instance.CurrentTime))
			{
				return;
			}
			Agent mainAgent = __instance.MainAgent;
			if (mainAgent == null || !mainAgent.IsActive())
			{
				return;
			}
			Vec3 collisionGlobalPosition = collisionData.CollisionGlobalPosition;
			Vec3 collisionGlobalNormal = collisionData.CollisionGlobalNormal;
			if (!collisionGlobalPosition.IsValid || !collisionGlobalNormal.IsValid || collisionGlobalNormal.LengthSquared < 0.25f || collisionGlobalNormal.LengthSquared > 4f || (collisionGlobalPosition - mainAgent.Position).LengthSquared > 4900f || !value.Initialize(__instance.Scene) || !value.Surfaces.Contains(collisionData.PhysicsMaterialIndex))
			{
				return;
			}
			if (hitEntity != null)
			{
				WeakGameEntity weakGameEntity = hitEntity.WeakEntity;
				int num = 0;
				while (weakGameEntity.IsValid)
				{
					if (num == 6 || weakGameEntity.GetMobility() != GameEntity.Mobility.Stationary)
					{
						return;
					}
					weakGameEntity = weakGameEntity.Parent;
					num++;
				}
			}
			__state = new Impact
			{
				State = value,
				Position = collisionGlobalPosition,
				Normal = collisionGlobalNormal,
				Index = collisionData.AffectorWeaponSlotOrMissileIndex
			};
		}
		catch (Exception)
		{
			if (value != null)
			{
				value.Failed = true;
			}
		}
	}

	private static void Postfix(Mission __instance, bool __result, Impact __state)
	{
		State state = __state.State;
		if (!__result || state == null || state.Failed)
		{
			return;
		}
		try
		{
			if (__instance == null || __instance.MissionEnded || !state.Budget.TryTake(__instance.CurrentTime))
			{
				return;
			}
			Scene scene = __instance.Scene;
			if (!(scene == null))
			{
				Vec3 vec = __state.Normal.NormalizedCopy();
				Vec3 vec2 = Vec3.CrossProduct((Math.Abs(vec.z) < 0.92f) ? Vec3.Up : new Vec3(1f), vec).NormalizedCopy();
				Vec3 vec3 = Vec3.CrossProduct(vec, vec2).NormalizedCopy();
				uint num = (uint)(__state.Index * -1640531535);
				float num2 = 0.15f + (float)(num & 0xFF) * 0.0003137255f;
				MatrixFrame frame = new MatrixFrame(new Mat3(vec2 * num2, vec3 * num2, vec * 0.07f), __state.Position + vec * 0.01f);
				Decal decal = Decal.CreateDecal("sc_blaster_scorch");
				if (decal == null || !decal.IsValid)
				{
					state.Failed = true;
					return;
				}
				decal.SetMaterial(state.Material);
				decal.SetFrame(frame);
				decal.SetAlpha(1f);
				decal.SetIsVisible(value: true);
				scene.AddDecalInstance(decal, "sc_blaster_scorch_set", deletable: true);
			}
		}
		catch (Exception)
		{
			state.Failed = true;
		}
	}
}
