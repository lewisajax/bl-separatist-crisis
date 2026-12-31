using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.RegionalClones
{
	public sealed class AtTeSiegeBehavior : MissionLogic
	{
		private sealed class Turret
		{
			public Agent Target;

			public float Yaw;

			public float Pitch;

			public float NextScan;

			public float NextShot;

			public int Barrel;
		}

		private sealed class Visual
		{
			public BatteringRam Ram;

			public GameEntity Root;

			public GameEntity Model;

			public GameEntity[] Parts = new GameEntity[13];

			public DestructableComponent Health;

			public BatteringRam.RamState Previous;

			public bool Failed;

			public bool HasPosition;

			public bool Moving;

			public bool Dead;

			public bool Flipped = true;

			public bool FacingMotionChecked;

			public Vec3 LastPosition;

			public Vec3 AttachPosition;

			public float Phase;

			public float Stride;

			public float DistanceSinceStep;

			public float NextServo;

			public float NextFrontScan;

			public float NextFrontShot;

			public Agent FrontTarget;

			public Turret[] Turrets = new Turret[3]
			{
				new Turret(),
				new Turret(),
				new Turret()
			};

			public List<KeyValuePair<Mesh, VisibilityMaskFlags>> Hidden = new List<KeyValuePair<Mesh, VisibilityMaskFlags>>();
		}

		private sealed class Tracer
		{
			public GameEntity Entity;

			public Vec3 Start;

			public Vec3 End;

			public float Age;

			public float Duration;
		}

		private const float Scale = 0.13f;

		private const float RearOffset = -3.45f;

		private const float TwoPi = (float)(System.Math.PI * 2.0);

		private static readonly string[] Parts = new string[13]
		{
			"body_front (4)", "body_back (4)", "body_motor (4)", "front_legs_left (4)", "front_legs_right (4)", "middle_legs_left (5)", "middle_legs_right (4)", "back_legs_left (4)", "back_legs_right (4)", "turret_back (4)",
			"turret_front_up (4)", "turret_front_down (4)", "detail / decals (4)"
		};

		private static readonly Vec3[] Hips = new Vec3[6]
		{
			new Vec3(-21f, -8.5f, 24.3f),
			new Vec3(-21f, 8.5f, 24.3f),
			new Vec3(7f, -13.6f, 29f),
			new Vec3(7f, 13.6f, 29f),
			new Vec3(26.4f, -12.1f, 21.7f),
			new Vec3(26.4f, 12.1f, 21.7f)
		};

		private static readonly Vec3[] Feet = new Vec3[6]
		{
			new Vec3(-22.65f, -14.24f, 0.06f),
			new Vec3(-22.65f, 14.24f, 0.06f),
			new Vec3(7.04f, -23.51f, 0.04f),
			new Vec3(7.04f, 23.51f, 0.04f),
			new Vec3(36.92f, -14.24f, 0.06f),
			new Vec3(36.92f, 14.24f, 0.06f)
		};

		private static readonly int[] Tripod = new int[6] { 0, 1, 1, 0, 0, 1 };

		private static readonly int[] TurretPart = new int[3] { 10, 11, 9 };

		private static readonly Vec3[] TurretPivot = new Vec3[3]
		{
			new Vec3(-25.4f, 0f, 26.6f),
			new Vec3(-26f, 0f, 19.3f),
			new Vec3(35.5f, 0f, 26.7f)
		};

		private static readonly Vec3[,] Tips = new Vec3[3, 2]
		{
			{
				new Vec3(-36.47f, 6.03f, 26.61f),
				new Vec3(-36.47f, -6.03f, 26.61f)
			},
			{
				new Vec3(-37.52f, 5.74f, 19.18f),
				new Vec3(-37.52f, -5.74f, 19.18f)
			},
			{
				new Vec3(46.4f, 3.62f, 26.7f),
				new Vec3(46.4f, -3.62f, 26.7f)
			}
		};

		private static readonly Vec3 Main = new Vec3(-47.27f, 0f, 36.58f);

		private readonly Dictionary<BatteringRam, Visual> _rams = new Dictionary<BatteringRam, Visual>();

		private readonly HashSet<BatteringRam> _missing = new HashSet<BatteringRam>();

		private readonly List<Tracer> _tracers = new List<Tracer>();

		private static bool _logged;

		private float _time;

		private float _nextScan;

		private ItemObject _bolt;

		private bool _visualOnly;

		private int _nativeShots;

		private int _fallbackShots;

		private int _visibleShots;

		private int _frontVolleys;

		private bool _tracerMissingLogged;

		private int _shot = -2;

		private int _step = -2;

		private int _servo = -2;

		private int _soundReports;

		public static string DevFile => System.IO.Path.Combine(System.IO.Path.GetDirectoryName(typeof(AtTeSiegeBehavior).Assembly.Location), "..", "..", "ModuleData", "sc_atte_dev.txt");

		public static bool DevEnabled
		{
			get
			{
				try
				{
					return File.Exists(DevFile);
				}
				catch
				{
					return false;
				}
			}
		}

		private void Log(string msg)
		{
			try
			{
				string text = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SeparatistCrisis");
				Directory.CreateDirectory(text);
				File.AppendAllText(System.IO.Path.Combine(text, "atte-dev.log"), DateTime.UtcNow.ToString("O") + " " + msg + Environment.NewLine);
			}
			catch
			{
			}
		}

		private MatrixFrame PartFrame(Visual v, float bob = 0f)
		{
			float num = (v.Flipped ? (-1f) : 1f);
			return new MatrixFrame(new Mat3(0f, -0.13f * num, 0f, 0.13f * num, 0f, 0f, 0f, 0f, 0.13f), new Vec3(0f, -3.45f * num, -0.003f + bob));
		}

		private Vec3 ModelFront(Visual v)
		{
			Vec3 result = -v.Model.GetGlobalFrame().rotation.s;
			result.z = 0f;
			result.Normalize();
			return result;
		}

		private void CheckFacing(Visual v, Vec3 expected, string reason)
		{
			expected.z = 0f;
			if (expected.LengthSquared < 0.04f)
			{
				return;
			}
			expected.Normalize();
			float num = Vec3.DotProduct(ModelFront(v), expected);
			if (num < -0.2f)
			{
				v.Flipped = !v.Flipped;
				MatrixFrame frame = PartFrame(v);
				v.Model.SetFrame(ref frame, isTeleportation: false);
				v.FrontTarget = null;
				v.NextFrontScan = 0f;
				Turret[] turrets = v.Turrets;
				foreach (Turret obj in turrets)
				{
					obj.Target = null;
					obj.Yaw = 0f;
					obj.Pitch = 0f;
					obj.NextScan = 0f;
				}
			}
			Log("Facing check " + reason + ": pre=" + num.ToString("F2") + " post=" + Vec3.DotProduct(ModelFront(v), expected).ToString("F2") + " reversed=" + v.Flipped);
		}

		private static float Clamp(float x, float a, float b)
		{
			return Math.Max(a, Math.Min(b, x));
		}

		private static float Approach(float a, float b, float d)
		{
			return a + Clamp(b - a, 0f - d, d);
		}

		private static float Wrap(float a)
		{
			while ((double)a > Math.PI)
			{
				a -= (float)(System.Math.PI * 2.0);
			}
			while ((double)a < -Math.PI)
			{
				a += (float)(System.Math.PI * 2.0);
			}
			return a;
		}

		private static MatrixFrame PivotFrame(Vec3 pivot, Mat3 rot)
		{
			return new MatrixFrame(in rot, pivot - rot.TransformToParent(in pivot));
		}

		private Vec3 Muzzle(Visual v, int group, int barrel)
		{
			Vec3 v2 = Tips[group, barrel];
			return v.Parts[TurretPart[group]].GetGlobalFrame().TransformToParent(in v2);
		}

		private static void Mask(Visual v, Mesh mesh)
		{
			if (!(mesh == null))
			{
				v.Hidden.Add(new KeyValuePair<Mesh, VisibilityMaskFlags>(mesh, mesh.VisibilityMask));
				mesh.SetVisibilityMask((VisibilityMaskFlags)0u);
			}
		}

		private void Restore(Visual v)
		{
			for (int num = v.Hidden.Count - 1; num >= 0; num--)
			{
				try
				{
					KeyValuePair<Mesh, VisibilityMaskFlags> keyValuePair = v.Hidden[num];
					keyValuePair.Key.SetVisibilityMask(keyValuePair.Value);
				}
				catch
				{
				}
			}
			v.Hidden.Clear();
			if (v.Model != null)
			{
				try
				{
					v.Model.Remove(0);
				}
				catch
				{
				}
			}
			v.Model = null;
		}

		private Visual Attach(BatteringRam ram)
		{
			GameEntity gameEntity = GameEntity.CreateFromWeakEntity(ram.GameEntity);
			if (gameEntity == null)
			{
				return null;
			}
			Visual visual = new Visual
			{
				Ram = ram,
				Root = gameEntity,
				Health = gameEntity.GetFirstScriptOfType<DestructableComponent>(),
				Previous = ram.State
			};
			try
			{
				List<MetaMesh> list = new List<MetaMesh>();
				string[] parts = Parts;
				foreach (string text in parts)
				{
					MetaMesh copy = MetaMesh.GetCopy(text, showErrors: false, mayReturnNull: true);
					if (copy == null || copy.MeshCount == 0)
					{
						Log("Missing mesh " + text);
						return null;
					}
					list.Add(copy);
				}
				List<GameEntity> children = new List<GameEntity> { gameEntity };
				gameEntity.GetChildrenRecursive(ref children);
				visual.Model = GameEntity.CreateEmpty(Mission.Scene, isModifiableFromEditor: false, createPhysics: false, callScriptCallbacks: false);
				visual.Model.Name = "sc_atte_siege_visual";
				visual.Model.SetMobility(GameEntity.Mobility.Dynamic);
				gameEntity.AddChild(visual.Model);
				MatrixFrame frame = PartFrame(visual);
				visual.Model.SetFrame(ref frame);
				visual.AttachPosition = gameEntity.GetGlobalFrame().origin;
				MissionObject targetCastlePosition = ram.TargetCastlePosition;
				if (targetCastlePosition != null && targetCastlePosition.GameEntity.IsValid)
				{
					CheckFacing(visual, targetCastlePosition.GameEntity.GetGlobalFrame().origin - visual.AttachPosition, "gate");
				}
				for (int j = 0; j < list.Count; j++)
				{
					GameEntity gameEntity2 = GameEntity.CreateEmpty(Mission.Scene, isModifiableFromEditor: false, createPhysics: false, callScriptCallbacks: false);
					gameEntity2.Name = "sc_atte_" + Parts[j];
					gameEntity2.SetMobility(GameEntity.Mobility.Dynamic);
					visual.Model.AddChild(gameEntity2);
					MatrixFrame frame2 = MatrixFrame.Identity;
					gameEntity2.SetFrame(ref frame2);
					gameEntity2.AddMultiMesh(list[j]);
					visual.Parts[j] = gameEntity2;
				}
				foreach (GameEntity item in children)
				{
					if (item == null || item == visual.Model)
					{
						continue;
					}
					for (int k = 0; k < item.MultiMeshComponentCount; k++)
					{
						MetaMesh metaMesh = item.GetMetaMesh(k);
						if (!(metaMesh == null))
						{
							for (int l = 0; l < metaMesh.MeshCount; l++)
							{
								Mask(visual, metaMesh.GetMeshAtIndex(l));
							}
						}
					}
					if (!(item.Skeleton != null))
					{
						continue;
					}
					foreach (Mesh allMesh in item.Skeleton.GetAllMeshes())
					{
						Mask(visual, allMesh);
					}
				}
				for (int m = 0; m < 3; m++)
				{
					visual.Turrets[m].NextShot = _time + 0.3f + (float)m * 0.13f;
				}
				visual.NextFrontShot = _time + 0.5f;
				Log("Attached 12.17m visual / six articulated hip pivots / three turret pairs; native ram physics retained.");
				return visual;
			}
			catch (Exception ex)
			{
				Log("Attach failed: " + ex.Message);
				Restore(visual);
				return null;
			}
		}

		public override void OnMissionTick(float dt)
		{
			base.OnMissionTick(dt);
			if (Mission.Mode != MissionMode.Battle || Mission.IsMissionEnding || !Mission.IsSiegeBattle || GameNetwork.IsMultiplayer || GameNetwork.IsClientOrReplay)
			{
				return;
			}
			if (!_logged)
			{
				_logged = true;
				Log("AT-TE development behavior active");
			}
			_time += dt;
			if (_time >= _nextScan)
			{
				_nextScan = _time + 0.75f;
				BatteringRam[] array = Mission.MissionObjects.OfType<BatteringRam>().ToArray();
				foreach (BatteringRam batteringRam in array)
				{
					if (!_rams.ContainsKey(batteringRam) && !_missing.Contains(batteringRam) && batteringRam.GameEntity.IsValid && batteringRam.GameEntity.IsVisibleIncludeParents())
					{
						Visual visual = Attach(batteringRam);
						if (visual != null)
						{
							_rams.Add(batteringRam, visual);
						}
						else
						{
							_missing.Add(batteringRam);
						}
					}
				}
			}
			foreach (Visual value in _rams.Values)
			{
				if (!value.Failed && !value.Dead)
				{
					try
					{
						TickRam(value, Math.Min(dt, 0.15f));
					}
					catch (Exception ex)
					{
						value.Failed = true;
						Log("Ram restored after error: " + ex);
						Restore(value);
					}
				}
			}
			for (int num = _tracers.Count - 1; num >= 0; num--)
			{
				Tracer tracer = _tracers[num];
				try
				{
					tracer.Age += dt;
					if (tracer.Age >= tracer.Duration)
					{
						tracer.Entity.Remove(0);
						_tracers.RemoveAt(num);
					}
					else
					{
						MatrixFrame frame = tracer.Entity.GetGlobalFrame();
						frame.origin = tracer.Start + (tracer.End - tracer.Start) * (tracer.Age / tracer.Duration);
						tracer.Entity.SetGlobalFrame(in frame, isTeleportation: false);
					}
				}
				catch
				{
					_tracers.RemoveAt(num);
				}
			}
		}

		private void Sound(ref int id, string name, Vec3 pos, int agent = -1)
		{
			try
			{
				if (id == -2)
				{
					id = SoundEvent.GetEventIdFromString(name);
					Log("Sound " + name + " resolved to " + id);
					if (id < 0)
					{
						string name2;
						if (name == "sc/atte/footfall")
						{
							name2 = "swtc/walker/atst_step";
						}
						else
						{
							name2 = ((name == "sc/atte/servo") ? "swtc/walker/atst_servo" : "swsc/hemp/dc15le");
						}
						id = SoundEvent.GetEventIdFromString(name2);
					}
				}
				if (id >= 0)
				{
					Mission.MakeSound(id, pos, soundCanBePredicted: false, isReliable: false, agent, -1);
				}
			}
			catch
			{
			}
		}

		private void Walk(Visual v, float dt)
		{
			Vec3 origin = v.Root.GetGlobalFrame().origin;
			float num = 0f;
			if (v.HasPosition)
			{
				num = (origin - v.LastPosition).AsVec2.Length;
				if (num > Math.Max(1.5f, dt * 8f))
				{
					num = 0f;
				}
			}
			v.HasPosition = true;
			v.LastPosition = origin;
			if (!v.FacingMotionChecked && (origin - v.AttachPosition).AsVec2.Length > 0.4f)
			{
				v.FacingMotionChecked = true;
				CheckFacing(v, origin - v.AttachPosition, "movement");
			}
			float num2 = ((dt > 0f) ? (num / dt) : 0f);
			bool flag = num2 > 0.075f;
			v.Stride = Approach(v.Stride, flag ? Clamp(num2 / 0.65f, 0.25f, 1f) : 0f, dt * 3f);
			if (flag)
			{
				v.Phase = (v.Phase + num * ((float)(System.Math.PI * 2.0)) / 2.4f) % ((float)(System.Math.PI * 2.0));
				v.DistanceSinceStep += num;
			}
			else if (v.Stride < 0.001f)
			{
				v.Phase = 0f;
			}
			float bob = (float)Math.Sin(v.Phase * 2f) * 0.035f * v.Stride;
			MatrixFrame frame = PartFrame(v, bob);
			v.Model.SetFrame(ref frame, isTeleportation: false);
			for (int i = 0; i < 6; i++)
			{
				float num3 = v.Phase + (float)Tripod[i] * ((float)System.Math.PI);
				float a = (float)Math.Cos(num3) * 0.19f * v.Stride;
				float num4 = Math.Max(0f, (float)Math.Sin(num3)) * v.Stride;
				Mat3 identity = Mat3.Identity;
				identity.RotateAboutForward(a);
				identity.RotateAboutSide(((i % 2 == 0) ? (-1f) : 1f) * 0.12f * num4);
				MatrixFrame frame2 = PivotFrame(Hips[i], identity);
				v.Parts[i + 3].SetFrame(ref frame2, isTeleportation: false);
			}
			if (flag && v.DistanceSinceStep >= 1.2f)
			{
				v.DistanceSinceStep %= 1.2f;
				int num5 = (((int)(v.Phase / ((float)System.Math.PI)) % 2 != 0) ? 1 : 0);
				Vec3 v2 = Feet[num5];
				Vec3 pos = v.Parts[num5 + 3].GetGlobalFrame().TransformToParent(in v2);
				Sound(ref _step, "sc/atte/footfall", pos);
			}
			if (flag && _time >= v.NextServo)
			{
				v.NextServo = _time + 1.2f;
				Sound(ref _servo, "sc/atte/servo", origin);
			}
			v.Moving = flag;
		}

		private static bool ValidCrew(Agent a)
		{
			if (a != null && a.IsActive() && a.IsHuman && a.Team != null && a.Team.Side == BattleSideEnum.Attacker && a.Origin != null && a.Origin.BattleCombatant != null)
			{
				return a.Character != null;
			}
			return false;
		}

		private static bool Enemy(Agent a, Agent shooter)
		{
			if (a != null && a.IsActive() && a.IsHuman && a.Team != null)
			{
				return shooter.Team.IsEnemyOf(a.Team);
			}
			return false;
		}

		private bool AimAngles(Visual v, int group, Vec3 target, out float yaw, out float pitch)
		{
			Vec3 vec = v.Model.GetGlobalFrame().TransformToLocalNonOrthogonal(in target) - TurretPivot[group];
			yaw = Wrap((float)Math.Atan2(vec.y, vec.x) - ((group == 2) ? 0f : ((float)System.Math.PI)));
			pitch = (float)Math.Atan2(vec.z, Math.Sqrt(vec.x * vec.x + vec.y * vec.y));
			if (Math.Abs(yaw) <= ((group < 2) ? 0.95f : 0.72f) && pitch >= -0.65f)
			{
				return pitch <= ((group < 2) ? 1.02f : 0.6f);
			}
			return false;
		}

		private bool Clear(Visual v, Agent shooter, Vec3 start, Vec3 dest)
		{
			Vec3 vec = dest - start;
			float length = vec.Length;
			if (length < 0.4f)
			{
				return false;
			}
			vec.Normalize();
			start += vec * 0.16f;
			length -= 0.16f;
			if (Mission.Scene.RayCastForClosestEntityOrTerrainIgnoreEntity(in start, in dest, v.Ram.GameEntity, out var collisionDistance, out var _, 0.035f) && collisionDistance < length - 0.4f)
			{
				return false;
			}
			Agent agent = Mission.RayCastForClosestAgent(start, dest, shooter.Index, 0.12f, out collisionDistance);
			if (agent != null && agent.Team != null)
			{
				return shooter.Team.IsEnemyOf(agent.Team);
			}
			return true;
		}

		private bool AnyBarrelClear(Visual v, int group, Agent shooter, Vec3 dest)
		{
			if (!Clear(v, shooter, Muzzle(v, group, 0), dest))
			{
				return Clear(v, shooter, Muzzle(v, group, 1), dest);
			}
			return true;
		}

		private Agent Acquire(Visual v, int group, Agent shooter)
		{
			Vec3 vec = Muzzle(v, group, 0);
			List<Tuple<Agent, float>> list = new List<Tuple<Agent, float>>();
			foreach (Agent agent in Mission.Agents)
			{
				if (Enemy(agent, shooter))
				{
					Vec3 chestGlobalPosition = agent.GetChestGlobalPosition();
					float lengthSquared = (chestGlobalPosition - vec).LengthSquared;
					if (!(lengthSquared < 9f) && !(lengthSquared > 8100f) && AimAngles(v, group, chestGlobalPosition, out var _, out var _))
					{
						list.Add(Tuple.Create(agent, lengthSquared));
					}
				}
			}
			foreach (Tuple<Agent, float> item in list.OrderBy((Tuple<Agent, float> a) => a.Item2).Take(12))
			{
				if (AnyBarrelClear(v, group, shooter, item.Item1.GetChestGlobalPosition()))
				{
					return item.Item1;
				}
			}
			return null;
		}

		private Vec3 FrontDestination(Visual v, int group, int barrel, Vec3 dest)
		{
			Vec3 f = v.Model.GetGlobalFrame().rotation.f;
			f.z = 0f;
			f.Normalize();
			return dest + f * ((barrel == 0) ? 0.22f : (-0.22f)) + new Vec3(0f, 0f, (group == 0) ? 0.18f : (-0.18f));
		}

		private int FrontClearCount(Visual v, Agent shooter, Vec3 dest)
		{
			int num = 0;
			for (int i = 0; i < 2; i++)
			{
				for (int j = 0; j < 2; j++)
				{
					if (Clear(v, shooter, Muzzle(v, i, j), FrontDestination(v, i, j, dest)))
					{
						num++;
					}
				}
			}
			return num;
		}

		private Agent AcquireFront(Visual v, Agent shooter)
		{
			Vec3 vec = (Muzzle(v, 0, 0) + Muzzle(v, 1, 1)) * 0.5f;
			List<Tuple<Agent, float>> list = new List<Tuple<Agent, float>>();
			foreach (Agent agent in Mission.Agents)
			{
				if (Enemy(agent, shooter))
				{
					Vec3 chestGlobalPosition = agent.GetChestGlobalPosition();
					float lengthSquared = (chestGlobalPosition - vec).LengthSquared;
					if (!(lengthSquared < 9f) && !(lengthSquared > 12000f) && AimAngles(v, 0, chestGlobalPosition, out var yaw, out var pitch) && AimAngles(v, 1, chestGlobalPosition, out pitch, out yaw))
					{
						list.Add(Tuple.Create(agent, lengthSquared));
					}
				}
			}
			Agent result = null;
			int num = 0;
			foreach (Tuple<Agent, float> item in list.OrderBy((Tuple<Agent, float> x) => x.Item2).Take(16))
			{
				int num2 = FrontClearCount(v, shooter, item.Item1.GetChestGlobalPosition());
				if (num2 > num)
				{
					result = item.Item1;
					num = num2;
				}
				if (num2 == 4)
				{
					break;
				}
			}
			if (num < 2)
			{
				return null;
			}
			return result;
		}

		private bool AimFrontPair(Visual v, int group, Vec3 dest, bool hasTarget, float dt)
		{
			Turret turret = v.Turrets[group];
			float yaw = 0f;
			float pitch = 0f;
			int num;
			if (hasTarget)
			{
				num = (AimAngles(v, group, dest, out yaw, out pitch) ? 1 : 0);
				if (num != 0)
				{
					goto IL_0038;
				}
			}
			else
			{
				num = 0;
			}
			yaw = 0f;
			pitch = 0f;
			goto IL_0038;
			IL_0038:
			turret.Yaw = Approach(turret.Yaw, yaw, dt * 1.65f);
			turret.Pitch = Approach(turret.Pitch, pitch, dt * 1.35f);
			Mat3 identity = Mat3.Identity;
			identity.RotateAboutUp(turret.Yaw);
			identity.RotateAboutForward(turret.Pitch);
			MatrixFrame frame = PivotFrame(TurretPivot[group], identity);
			v.Parts[TurretPart[group]].SetFrame(ref frame, isTeleportation: false);
			if (num != 0 && Math.Abs(turret.Yaw - yaw) < 0.1f)
			{
				return Math.Abs(turret.Pitch - pitch) < 0.1f;
			}
			return false;
		}

		private void FireSecondarySound(Vec3 pos)
		{
			try
			{
				if (_shot == -2)
				{
					_shot = SoundManager.GetEventGlobalIndex("event:/sc/atte/secondary_fire");
					Log("Native FMOD secondary event index=" + _shot);
				}
				bool flag = _shot >= 0 && SoundManager.StartOneShotEventWithIndex(_shot, in pos);
				if (!flag)
				{
					flag = SoundManager.StartOneShotEvent("event:/sc/atte/secondary_fire", in pos);
				}
				if (_soundReports++ < 6)
				{
					Log("Native FMOD secondary sound started=" + flag);
				}
			}
			catch (Exception ex)
			{
				if (_soundReports++ < 6)
				{
					Log("Native FMOD secondary sound error: " + ex.Message);
				}
			}
		}

		private void FrontVolley(Visual v, Agent shooter, float dt)
		{
			if (_time >= v.NextFrontScan)
			{
				v.NextFrontScan = _time + 0.55f;
				if (!Enemy(v.FrontTarget, shooter) || !AimAngles(v, 0, v.FrontTarget.GetChestGlobalPosition(), out var yaw, out var pitch) || !AimAngles(v, 1, v.FrontTarget.GetChestGlobalPosition(), out pitch, out yaw) || FrontClearCount(v, shooter, v.FrontTarget.GetChestGlobalPosition()) < 4)
				{
					v.FrontTarget = AcquireFront(v, shooter);
				}
			}
			bool flag = Enemy(v.FrontTarget, shooter);
			Vec3 dest = (flag ? v.FrontTarget.GetChestGlobalPosition() : Vec3.Zero);
			bool flag2 = AimFrontPair(v, 0, dest, flag, dt);
			bool flag3 = AimFrontPair(v, 1, dest, flag, dt);
			if (!flag2 || !flag3 || _time < v.NextFrontShot)
			{
				return;
			}
			int num = FrontClearCount(v, shooter, dest);
			if (num < 2)
			{
				v.NextFrontScan = _time;
				v.NextFrontShot = _time + 0.15f;
				return;
			}
			v.NextFrontShot = _time + 1.05f;
			int num2 = 0;
			Vec3 zero = Vec3.Zero;
			for (int i = 0; i < 2; i++)
			{
				for (int j = 0; j < 2; j++)
				{
					Vec3 vec = Muzzle(v, i, j);
					Vec3 vec2 = FrontDestination(v, i, j, dest);
					if (Clear(v, shooter, vec, vec2) && FireBolt(v, shooter, v.FrontTarget, vec, vec2, i, j))
					{
						zero += vec;
						num2++;
					}
				}
			}
			if (num2 > 0)
			{
				FireSecondarySound(zero / num2);
				if (++_frontVolleys <= 20)
				{
					Log("Front coordinated volley: " + num2 + "/4 barrels, clear=" + num + " target=" + v.FrontTarget.Index);
				}
			}
		}

		private void AimAndFire(Visual v, int group, Agent shooter, float dt)
		{
			Turret turret = v.Turrets[group];
			if (_time >= turret.NextScan)
			{
				turret.NextScan = _time + 0.45f;
				if (!Enemy(turret.Target, shooter) || !AimAngles(v, group, turret.Target.GetChestGlobalPosition(), out var _, out var _) || !AnyBarrelClear(v, group, shooter, turret.Target.GetChestGlobalPosition()))
				{
					turret.Target = Acquire(v, group, shooter);
				}
			}
			bool flag = Enemy(turret.Target, shooter);
			Vec3 vec = (flag ? turret.Target.GetChestGlobalPosition() : Vec3.Zero);
			float yaw2 = 0f;
			float pitch2 = 0f;
			int num;
			if (flag)
			{
				num = (AimAngles(v, group, vec, out yaw2, out pitch2) ? 1 : 0);
				if (num != 0)
				{
					goto IL_00c4;
				}
			}
			else
			{
				num = 0;
			}
			yaw2 = 0f;
			pitch2 = 0f;
			goto IL_00c4;
			IL_00c4:
			turret.Yaw = Approach(turret.Yaw, yaw2, dt * 1.65f);
			turret.Pitch = Approach(turret.Pitch, pitch2, dt * 1.3f);
			Mat3 identity = Mat3.Identity;
			identity.RotateAboutUp(turret.Yaw);
			identity.RotateAboutForward((group == 2) ? (0f - turret.Pitch) : turret.Pitch);
			MatrixFrame frame = PivotFrame(TurretPivot[group], identity);
			v.Parts[TurretPart[group]].SetFrame(ref frame, isTeleportation: false);
			if (num == 0 || _time < turret.NextShot || Math.Abs(turret.Yaw - yaw2) > 0.09f || Math.Abs(turret.Pitch - pitch2) > 0.09f)
			{
				return;
			}
			turret.NextShot = _time + ((group < 2) ? 1.05f : 0.85f);
			int num2 = ((group >= 2) ? turret.Barrel : 0);
			int num3 = ((group >= 2) ? 1 : 2);
			Vec3 pos = Vec3.Zero;
			int num4 = 0;
			if (group == 2)
			{
				turret.Barrel = 1 - turret.Barrel;
			}
			for (int i = 0; i < num3; i++)
			{
				int barrel = num2 + i;
				Vec3 vec2 = Muzzle(v, group, barrel);
				if (Clear(v, shooter, vec2, vec) && FireBolt(v, shooter, turret.Target, vec2, vec, group, barrel))
				{
					if (num4 == 0)
					{
						pos = vec2;
					}
					num4++;
				}
			}
			if (num4 > 0)
			{
				FireSecondarySound(pos);
			}
		}

		private void TickRam(Visual v, float dt)
		{
			BatteringRam ram = v.Ram;
			if (!ram.GameEntity.IsValid || !ram.GameEntity.IsVisibleIncludeParents())
			{
				return;
			}
			if (v.Health != null && v.Health.IsDestroyed)
			{
				v.Model.SetVisibilityExcludeParents(visible: false);
				v.Dead = true;
				return;
			}
			Walk(v, dt);
			if (ram.HasArrivedAtTarget && ram.State == BatteringRam.RamState.AfterHit && v.Previous != BatteringRam.RamState.AfterHit)
			{
				MainFire(v);
			}
			v.Previous = ram.State;
			if (ram.IsDeactivated)
			{
				return;
			}
			Agent agent = ram.PilotAgent;
			if (!ValidCrew(agent))
			{
				agent = ram.StandingPoints.Select((StandingPoint x) => x.UserAgent).FirstOrDefault(ValidCrew);
			}
			if (ValidCrew(agent))
			{
				FrontVolley(v, agent, dt);
				AimAndFire(v, 2, agent, dt);
			}
		}

		private bool FireBolt(Visual v, Agent shooter, Agent target, Vec3 start, Vec3 end, int group, int barrel)
		{
			Vec3 direction = end - start;
			if (direction.LengthSquared < 0.01f)
			{
				return false;
			}
			direction.Normalize();
			start += direction * 0.16f;
			if (_bolt == null)
			{
				_bolt = MBObjectManager.Instance.GetObject<ItemObject>("sw_atrt_light_bolt_blue");
			}
			bool flag = false;
			if (!_visualOnly && _bolt != null && ValidCrew(shooter) && target.Origin != null && target.Origin.BattleCombatant != null)
			{
				try
				{
					MissionWeapon missileWeapon = new MissionWeapon(_bolt, null, shooter.Origin.Banner, 1);
					Mat3 orientation = Mat3.CreateMat3WithForward(in direction);
					flag = Mission.AddCustomMissile(shooter, missileWeapon, start, direction, orientation, 150f, 150f, addRigidBody: false, v.Ram) != null;
				}
				catch (Exception ex)
				{
					_visualOnly = true;
					Log("Native secondary projectile disabled after error: " + ex.Message);
				}
			}
			if (flag)
			{
				if (++_nativeShots <= 12)
				{
					Log("Live secondary bolt: group=" + group + " barrel=" + barrel + " shooter=" + shooter.Index + " target=" + target.Index);
				}
			}
			else if (++_fallbackShots <= 4)
			{
				Log("Visual-only secondary bolt: group=" + group + " barrel=" + barrel);
			}
			bool flag2 = SpawnTracer(start, end, 1.2f, 140f, 0.12f);
			if (flag2 && ++_visibleShots <= 12)
			{
				Log("Visible secondary tracer: group=" + group + " barrel=" + barrel);
			}
			return flag | flag2;
		}

		private bool SpawnTracer(Vec3 start, Vec3 end, float scale, float speed, float minDuration)
		{
			GameEntity gameEntity = null;
			try
			{
				Vec3 direction = end - start;
				float length = direction.Length;
				if (length < 0.1f)
				{
					return false;
				}
				direction.Normalize();
				MetaMesh copy = MetaMesh.GetCopy("blaster_bolt_long_blue", showErrors: false, mayReturnNull: true);
				if (copy == null || copy.MeshCount == 0)
				{
					if (!_tracerMissingLogged)
					{
						_tracerMissingLogged = true;
						Log("Missing visible bolt mesh");
					}
					return false;
				}
				gameEntity = GameEntity.CreateEmpty(Mission.Scene, isModifiableFromEditor: false, createPhysics: false, callScriptCallbacks: false);
				gameEntity.Name = "sc_atte_visual_bolt";
				gameEntity.SetMobility(GameEntity.Mobility.Dynamic);
				gameEntity.AddMultiMesh(copy);
				Mat3 rot = Mat3.CreateMat3WithForward(in direction);
				rot.ApplyScaleLocal(scale);
				gameEntity.SetGlobalFrame(new MatrixFrame(in rot, in start));
				_tracers.Add(new Tracer
				{
					Entity = gameEntity,
					Start = start,
					End = end,
					Duration = Math.Max(minDuration, Math.Min(0.8f, length / speed))
				});
				return true;
			}
			catch (Exception ex)
			{
				if (gameEntity != null)
				{
					try
					{
						gameEntity.Remove(0);
					}
					catch
					{
					}
				}
				if (!_tracerMissingLogged)
				{
					_tracerMissingLogged = true;
					Log("Tracer error: " + ex.Message);
				}
				return false;
			}
		}

		private void MainFire(Visual v)
		{
			Vec3 vec = v.Model.GetGlobalFrame().TransformToParent(in Main);
			MissionObject targetCastlePosition = v.Ram.TargetCastlePosition;
			if (targetCastlePosition != null && targetCastlePosition.GameEntity.IsValid)
			{
				Vec3 vec2 = targetCastlePosition.GameEntity.GetGlobalFrame().origin + new Vec3(0f, 0f, 1.65f);
				Vec3 vec3 = ModelFront(v);
				Vec3 v2 = vec2 - vec;
				if (v2.Length < 1.6f || Vec3.DotProduct(v2, vec3) <= 0.4f)
				{
					vec2 = vec + vec3 * 2.4f;
				}
				Log("Main cannon gate discharge: visible=" + SpawnTracer(vec, vec2, 2.65f, 65f, 0.3f) + " distance=" + (vec2 - vec).Length.ToString("F2"));
			}
		}
	}
}
