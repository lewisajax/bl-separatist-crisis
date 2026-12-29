using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.ObjectSystem;
using TaleWorlds.ScreenSystem;

namespace SeparatistCrisis.GunshipTest;

public sealed class GunshipLogic : MissionLogic
{
	private sealed class Ship
	{
		public bool Radio;

		public AgentFlag[] RadioCrewFlags = new AgentFlag[8];

		public Agent Pilot;

		public Agent Mount;

		public Agent Cockpit;

		public Agent LastAttacker;

		public float Speed;

		public float HoverClock;

		public float CockpitDriftSince;

		public float HullHealth = 1500f;

		public bool CockpitScripted;

		public bool PendingLoss;

		public float FlightPitch;

		public float FlightBank;

		public float YawRate;

		public Vec2 TravelDirection;

		public Vec2 OrbitCenter;

		public int OrbitLane;

		public int OrbitSide;

		public float OrbitNext;

		public float OrbitReverseAt;

		public bool OrbitActive;

		public bool OrbitValid;

		public Agent OrbitTarget;

		public EngineAudio Engine = new EngineAudio();

		public Agent[] Crew = new Agent[8];

		public GunnerInput[] Inputs = new GunnerInput[8];

		public float[] Phase = new float[8];

		public float[] NextTrigger = new float[8];

		public float[] EmptySince = new float[8];

		public float[] NextPoseReset = new float[8];

		public int[] Shots = new int[8];

		public Agent[] Targets = new Agent[8];

		public int[] Recoveries = new int[8];

		public GameEntity Deck;

		public GameEntity Platform;

		public GameEntity Hull;

		public GameEntity Visual;

		public GameEntity[] Bubbles = new GameEntity[2];

		public float[] BubbleYaw = new float[2];

		public float[] BubblePitch = new float[2];

		public float BubbleClock;

		public float[] NextLos = new float[8];

		public Agent[] LosTarget = new Agent[8];

		public bool[] CachedLos = new bool[8];

		public List<SoundEvent> BubbleSounds = new List<SoundEvent>();

		public LaatCrewMachine Machine;

		public LaatGunnerStation[] Stations = new LaatGunnerStation[8];

		public bool Released;

		public Vec3 Home;

		public float FlightOffset;

		public float LastMotionTime;

		public int DriftCount;

		public float[] NextRecovery = new float[8];

		public float[] DriftSince = new float[8];

		public bool[] ScriptedCarry = new bool[8];

		public float[] AnchorError = new float[8];

		public MatrixFrame Frame;

		public float SpawnAt;

		public float NextTick;

		public float NextLog;

		public bool Ready;

		public bool Failed;

		public bool FlightStarted;

		public OrderType LastOrder;

		public bool[] ClearShot = new bool[8];

		public bool[] WasBlocked = new bool[8];

		public float[] AimDot = new float[8];

		public int[] Blocked = new int[8];
	}

	private readonly List<Agent> queued = new List<Agent>();

	private readonly List<Ship> ships = new List<Ship>();

	private readonly HashSet<int> seen = new HashSet<int>();

	private static readonly FieldInfo OrderField = AccessTools.Field(typeof(Formation), "_movementOrder");

	private bool disabled;

	private bool ending;

	private float time;

	private readonly RadioSortie radio = new RadioSortie();

	private static RadioSettings radioSettings;

	private static bool radioSettingsLoaded;

	private Agent radioPilot;

	private Vec2 radioGoal;

	private Vec2 radioExit;

	private Vec2 radioHeading;

	private float radioDeadline;

	private float radioApproachDistance;

	private float radioExitDistance;

	private float radioCruiseHeight = 12.192f;

	private static readonly CrewLayout.Point[] TransportSeats = RadioSeats();

	private GameEntity radioMarker;

	private GameEntity radioInvalidMarker;

	private float radioMarkerNext;

	private float radioReadyAt;

	private float radioDepartHeight;

	private bool radioMarkerFailed;

	private RadioHudVM radioHud;

	private GauntletLayer radioHudLayer;

	private GauntletMovieIdentifier radioHudMovie;

	private ScreenBase radioHudScreen;

	private bool radioHudFailed;

	private bool radioHudLoaded;

	private float radioHudNext;

	private readonly RadioLandingTiming radioLandingTiming = new RadioLandingTiming();

	private bool crewWarning;

	private Ship driven;

	private Ship selectedShip;

	private bool freeSpectator;

	private static bool installedCamera;

	public static void LoadRadioSettings()
	{
		if (radioSettingsLoaded)
		{
			return;
		}
		radioSettingsLoaded = true;
		try
		{
			radioSettings = RadioSettings.Load(System.IO.Path.Combine(System.IO.Path.GetFullPath(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(typeof(GunshipLogic).Assembly.Location), "..", "..")), "ModuleData", "Abilities"));
			Debug.Print("[Radio] loaded XML ability " + radioSettings.Name);
		}
		catch (Exception ex)
		{
			Debug.Print("[Radio] disabled: " + ex.Message);
		}
	}

	private bool RadioCapacity()
	{
		if (radioSettings != null)
		{
			return radioSettings.HasCapacity(Mission.AllAgents.Count, DefaultBattleMissionAgentSpawnLogic.MaxNumberOfAgentsForMission);
		}
		return false;
	}

	private static CrewLayout.Point[] RadioSeats()
	{
		CrewLayout.Point[] array = new CrewLayout.Point[RadioFlight.PassengerCount];
		for (int i = 0; i < array.Length; i++)
		{
			ref CrewLayout.Point reference = ref array[i];
			reference = new CrewLayout.Point(0.976f * RadioFlight.Side(i), RadioFlight.Row(i), 1.704f);
		}
		return array;
	}

	private static CrewLayout.Point[] Seats(Ship s)
	{
		if (!s.Radio)
		{
			return VehicleProfile.Slots(s.Pilot.Character.StringId);
		}
		return TransportSeats;
	}

	private static int CrewCount(Ship s)
	{
		return Seats(s).Length;
	}

	private void RadioSay(string msg)
	{
		Say("Radio: " + msg);
	}

	private bool RadioGround(Vec2 xy, out Vec3 point)
	{
		point = new Vec3(xy.x, xy.y);
		if (!Mission.IsPositionInsideBoundaries(xy))
		{
			return false;
		}
		float terrainHeight = Mission.Scene.GetTerrainHeight(xy);
		if (float.IsNaN(terrainHeight) || float.IsInfinity(terrainHeight))
		{
			return false;
		}
		point.z = terrainHeight + 0.08f;
		Vec3 position = point;
		if (Mission.Scene.GetNavigationMeshForPosition(in position) == UIntPtr.Zero)
		{
			return false;
		}
		return true;
	}

	private bool RadioPads(Vec2 center, Vec2 heading, out Vec3[] pads, Ship ignore)
	{
		pads = new Vec3[RadioFlight.PassengerCount];
		Vec2 vec = new Vec2(heading.y, 0f - heading.x);
		if (!RadioGround(center, out var point))
		{
			return false;
		}
		for (int i = 0; i < pads.Length; i++)
		{
			Vec2 xy = center + vec * (RadioFlight.Side(i) * 4.6f) + heading * (RadioFlight.Row(i) * 1.65f);
			if (!RadioGround(xy, out pads[i]) || Math.Abs(pads[i].z - point.z) > 1.1f)
			{
				return false;
			}
			foreach (Agent agent in Mission.Agents)
			{
				if (agent != null && agent.IsActive() && (ignore == null || (agent != ignore.Pilot && agent != ignore.Mount && agent != ignore.Cockpit && Array.IndexOf(ignore.Crew, agent) < 0)) && (agent.Position - pads[i]).LengthSquared < 2.25f)
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool RadioAim(Agent player, out Vec3 hit)
	{
		hit = Vec3.Zero;
		ScreenBase topScreen = ScreenManager.TopScreen;
		MissionScreen missionScreen = (MissionScreen)((topScreen is MissionScreen) ? topScreen : null);
		Vec3 groundNormal = default;
		if (missionScreen != null && missionScreen.GetProjectedMousePositionOnGround(out hit, out groundNormal, BodyFlags.None, checkOccludedSurface: true))
		{
			Vec3 vec = hit - player.Position;
			float length = vec.Length;
			if (length > radioSettings.MaxDistance && length > 0.01f)
			{
				Vec2 asVec = vec.AsVec2;
				if (asVec.LengthSquared < 0.01f)
				{
					return false;
				}
				asVec.Normalize();
				Vec2 xy = player.Position.AsVec2 + asVec * radioSettings.MaxDistance;
				return RadioGround(xy, out hit);
			}
			return true;
		}
		Vec3 eyeGlobalPosition = player.GetEyeGlobalPosition();
		Vec3 lookDirection = player.LookDirection;
		if (lookDirection.LengthSquared < 0.01f)
		{
			return false;
		}
		lookDirection.Normalize();
		float collisionDistance;
		WeakGameEntity collidedEntity;
		return Mission.Scene.RayCastForClosestEntityOrTerrain(eyeGlobalPosition, eyeGlobalPosition + lookDirection * radioSettings.MaxDistance, out collisionDistance, out hit, out collidedEntity, 0f, BodyFlags.None);
	}

	private void HideRadioMarker()
	{
		if (radioMarker != null)
		{
			radioMarker.SetVisibilityExcludeParents(visible: false);
		}
		if (radioInvalidMarker != null)
		{
			radioInvalidMarker.SetVisibilityExcludeParents(visible: false);
		}
	}

	private void UpdateRadioMarker()
	{
		if (radio.Phase != RadioPhase.Targeting)
		{
			HideRadioMarker();
		}
		else
		{
			if (radioMarkerFailed || time < radioMarkerNext)
			{
				return;
			}
			radioMarkerNext = time + 0.05f;
			try
			{
				Agent mainAgent = Mission.MainAgent;
				if (mainAgent == null || !mainAgent.IsActive() || !RadioAim(mainAgent, out var hit))
				{
					HideRadioMarker();
					return;
				}
				bool flag = RadioGround(hit.AsVec2, out var point) && Math.Abs(hit.z - point.z) < 2f && SpawnClear(hit.AsVec2) && (hit - mainAgent.Position).Length >= radioSettings.MinDistance;
				if (radioMarker == null)
				{
					MetaMesh copy = MetaMesh.GetCopy("order_flag_a", showErrors: true, mayReturnNull: true);
					MetaMesh copy2 = MetaMesh.GetCopy("order_unavailable", showErrors: true, mayReturnNull: true);
					if (copy == null || copy2 == null)
					{
						throw new InvalidOperationException("Native marker assets missing");
					}
					radioMarker = GameEntity.CreateEmpty(Mission.Scene, isModifiableFromEditor: false, createPhysics: true, callScriptCallbacks: false);
					radioMarker.SetMobility(GameEntity.Mobility.Dynamic);
					radioMarker.AddMultiMesh(copy);
					radioInvalidMarker = GameEntity.CreateEmpty(Mission.Scene, isModifiableFromEditor: false, createPhysics: true, callScriptCallbacks: false);
					radioInvalidMarker.SetMobility(GameEntity.Mobility.Dynamic);
					radioInvalidMarker.AddMultiMesh(copy2);
				}
				MatrixFrame frame = MatrixFrame.Identity;
				frame.origin = (flag ? point : hit);
				frame.origin.z += 0.1f;
				frame.Scale(new Vec3(1.5f, 1.5f, 1.5f));
				(flag ? radioMarker : radioInvalidMarker).SetGlobalFrame(in frame);
				radioMarker.SetVisibilityExcludeParents(flag);
				radioInvalidMarker.SetVisibilityExcludeParents(!flag);
			}
			catch (Exception ex)
			{
				radioMarkerFailed = true;
				HideRadioMarker();
				Log("radio marker unavailable " + ex.Message);
			}
		}
	}

	private void CloseRadioHud()
	{
		if (radioHud != null)
		{
			radioHud.IsVisible = false;
		}
		if (radioHudLayer != null && radioHudScreen != null)
		{
			CleanupStep("radio HUD remove", () =>
			{
				radioHudScreen.RemoveLayer(radioHudLayer);
			});
		}
		if (radioHudLoaded && radioHudLayer != null)
		{
			CleanupStep("radio HUD movie", () =>
			{
				radioHudLayer.ReleaseMovie(radioHudMovie);
			});
		}
		if (radioHud != null)
		{
			CleanupStep("radio HUD VM", () =>
			{
				radioHud.OnFinalize();
			});
		}
		radioHudLayer = null;
		radioHudScreen = null;
		radioHud = null;
		radioHudLoaded = false;
	}

	private void UpdateRadioHud()
	{
		if (radioHudFailed || time < radioHudNext)
		{
			return;
		}
		radioHudNext = time + 0.15f;
		try
		{
			if (radioSettings == null || Game.Current == null || Game.Current.GameType == null || Game.Current.GameType is Campaign || Mission.MainAgent == null || !Mission.MainAgent.IsActive())
			{
				if (radioHud != null)
				{
					radioHud.IsVisible = false;
				}
				return;
			}
			if (radioHudLayer == null)
			{
				ScreenBase topScreen = ScreenManager.TopScreen;
				MissionScreen missionScreen = (MissionScreen)((topScreen is MissionScreen) ? topScreen : null);
				if (missionScreen == null)
				{
					return;
				}
				radioHudScreen = missionScreen;
				radioHud = new RadioHudVM();
				radioHudLayer = new GauntletLayer("SWSC Radio HUD", 20);
				radioHudMovie = radioHudLayer.LoadMovie("SWSC_RadioHUD", radioHud);
				radioHudLoaded = true;
				((ScreenBase)missionScreen).AddLayer(radioHudLayer);
				Log("radio HUD loaded");
			}
			radioHud.IsVisible = true;
			radioHud.IsCooling = radio.Phase == RadioPhase.Spent;
			radioHud.CooldownText = (radioHud.IsCooling ? Math.Max(0, (int)Math.Ceiling(radioReadyAt - time)).ToString() : "");
			switch (radio.Phase)
			{
			case RadioPhase.Available:
				radioHud.Status = "READY";
				radioHud.Detail = "F9  |  Request 6 clone troopers";
				break;
			case RadioPhase.Targeting:
				radioHud.Status = "SELECT LANDING ZONE";
				radioHud.Detail = "F9 Confirm   /   F10 Cancel";
				break;
			case RadioPhase.Inbound:
				radioHud.Status = "LAAT INBOUND";
				radioHud.Detail = "Stand clear of landing zone";
				break;
			case RadioPhase.Outbound:
				radioHud.Status = "LAAT DEPARTING";
				radioHud.Detail = "Reinforcement sortie ending";
				break;
			default:
				radioHud.Status = "RECHARGING  " + Math.Max(0, (int)Math.Ceiling(radioReadyAt - time)) + "s";
				radioHud.Detail = "Radio available after cooldown";
				break;
			}
		}
		catch (Exception ex)
		{
			radioHudFailed = true;
			Log("radio HUD unavailable: " + ex.Message);
			CloseRadioHud();
		}
	}

	private void RadioInput()
	{
		if (radio.Phase == RadioPhase.Spent && time >= radioReadyAt)
		{
			radio.Reset();
		}
		if (Input.IsKeyPressed(InputKey.F10) && radio.Phase == RadioPhase.Targeting)
		{
			radio.Cancel();
			RadioSay("Call cancelled.");
		}
		else
		{
			if (!Input.IsKeyPressed(InputKey.F9))
			{
				return;
			}
			if (radioSettings == null)
			{
				RadioSay("Ability XML unavailable.");
				return;
			}
			if (Game.Current == null || Game.Current.GameType == null || Game.Current.GameType is Campaign)
			{
				RadioSay("Prototype is restricted to custom battles.");
				return;
			}
			Agent mainAgent = Mission.MainAgent;
			if (mainAgent == null || !mainAgent.IsActive() || mainAgent.Team == null || mainAgent.Origin == null || mainAgent.Origin.BattleCombatant == null)
			{
				return;
			}
			if (radio.Select())
			{
				RadioSay(radioSettings.Name + ": aim at clear ground and press F9 again. F10 cancels.");
				return;
			}
			if (radio.Phase != RadioPhase.Targeting)
			{
				RadioSay("Transport busy or radio cooling down.");
				return;
			}
			if (!RadioCapacity())
			{
				RadioSay("Insufficient safe agent capacity for six reinforcements.");
				return;
			}
			if (!RadioAim(mainAgent, out var hit))
			{
				RadioSay("No ground target. Aim down at clear ground.");
				return;
			}
			Vec2 asVec = hit.AsVec2;
			if ((hit - mainAgent.Position).Length < radioSettings.MinDistance || !RadioGround(asVec, out var point) || Math.Abs(hit.z - point.z) > 1.2f || !SpawnClear(asVec))
			{
				RadioSay("Invalid landing zone; choose open ground clear of the transport.");
				return;
			}
			Vec2 vec = asVec - mainAgent.Position.AsVec2;
			if (vec.LengthSquared < 0.1f)
			{
				return;
			}
			vec.Normalize();
			Vec3 pos = Vec3.Zero;
			bool flag = false;
			float num = -1f;
			for (int i = 0; i < 16; i++)
			{
				float num2 = (float)(Math.PI * 2.0 * (double)i / 16.0);
				Vec2 vec2 = new Vec2((float)Math.Cos(num2), (float)Math.Sin(num2));
				float num3 = 0f;
				for (float num4 = 12f; num4 <= 300f && Mission.IsPositionInsideBoundaries(asVec + vec2 * num4); num4 += 12f)
				{
					num3 = num4;
				}
				for (float num5 = num3 - 8f; num5 >= 12f; num5 -= 12f)
				{
					Vec2 vec3 = asVec + vec2 * num5;
					float num6 = RadioEntry.Score(num5, (vec3 - mainAgent.Position.AsVec2).Length);
					if (!(num6 <= num) && SpawnClear(vec3) && RadioGround(vec3, out var point2))
					{
						Vec2 vec4 = asVec - vec3;
						vec4.Normalize();
						if (RadioPads(asVec, vec4, out var _, null))
						{
							num = num6;
							pos = point2;
							vec = vec4;
							flag = true;
							break;
						}
					}
				}
			}
			if (!flag)
			{
				RadioSay("No safe approach and landing pads; select a different landing zone.");
				return;
			}
			radioCruiseHeight = RadioEntry.Height((pos.AsVec2 - asVec).Length, (pos.AsVec2 - mainAgent.Position.AsVec2).Length);
			string[] array = new string[6]
			{
				"radio entry distance to zone=",
				(pos.AsVec2 - asVec).Length.ToString(),
				" to player=",
				null,
				null,
				null
			};
			Vec2 asVec2 = pos.AsVec2;
			Vec3 point3 = mainAgent.Position;
			array[3] = (asVec2 - point3.AsVec2).Length.ToString();
			array[4] = " cruise height=";
			array[5] = radioCruiseHeight.ToString();
			Log(string.Concat(array));
			Vec2 vec5 = pos.AsVec2;
			for (float num7 = 12f; num7 <= 2000f; num7 += 4f)
			{
				Vec2 vec6 = asVec + vec * num7;
				if (!Mission.IsPositionInsideBoundaries(vec6))
				{
					break;
				}
				Vec2 vec7 = vec6 - vec * 8f;
				if (num7 >= 24f && SpawnClear(vec7) && RadioGround(vec7, out point3))
				{
					vec5 = vec7;
				}
			}
			BasicCharacterObject basicCharacterObject = MBObjectManager.Instance.GetObject<BasicCharacterObject>(radioSettings.TransportTroop);
			if (basicCharacterObject == null || !VehicleProfile.IsPilot(basicCharacterObject.StringId) || MBObjectManager.Instance.GetObject<BasicCharacterObject>(radioSettings.PassengerTroop) == null || !VehicleProfile.IsGunner(radioSettings.PassengerTroop))
			{
				RadioSay("Missing or unsupported transport troop definition.");
			}
			else if (radio.Confirm(valid: true))
			{
				HideRadioMarker();
				radioLandingTiming.Reset();
				radioDepartHeight = 0f;
				radioReadyAt = time + ((radioSettings == null) ? 30f : radioSettings.Cooldown);
				radioGoal = asVec;
				radioExit = vec5;
				radioHeading = vec;
				radioApproachDistance = (pos.AsVec2 - asVec).Length;
				radioDeadline = time + Math.Max(45f, (pos.AsVec2 - asVec).Length / 5f + 30f);
				try
				{
					radioPilot = SpawnOne(basicCharacterObject, new Equipment(basicCharacterObject.FirstBattleEquipment), mainAgent.Team, new RadioCombatant(mainAgent.Origin.BattleCombatant), pos, vec, "radio transport", radioOrigin: true);
					RadioSay("LAAT inbound. Stand clear of the landing zone.");
				}
				catch (Exception ex)
				{
					radio.Finish();
					RadioSay("Deployment failed: " + ex.Message);
				}
			}
		}
	}

	private void RadioDeparture(Ship s)
	{
		s.Released = true;
		radio.Finish();
		radioReadyAt = time + ((radioSettings == null) ? 30f : radioSettings.Cooldown);
		int i;
		for (i = 0; i < CrewCount(s); i++)
		{
			Agent a = s.Crew[i];
			if (a == null || !a.IsActive())
			{
				continue;
			}
			if (s.Stations[i] != null)
			{
				CleanupStep("radio seat", () =>
				{
					s.Stations[i].ForgetOccupant();
				});
			}
			DetachForEnd(a);
			CleanupStep("radio passenger", () =>
			{
				a.FadeOut(hideInstantly: true, hideMount: false);
			});
			s.Crew[i] = null;
		}
		CleanupStep("radio audio", () =>
		{
			s.Engine.Stop();
		});
		DetachForEnd(s.Cockpit);
		DetachForEnd(s.Pilot);
		DetachForEnd(s.Mount);
		if (s.Deck != null)
		{
			CleanupStep("radio deck", () =>
			{
				s.Deck.SetPhysicsState(isEnabled: false, setChildren: false);
			});
		}
		if (s.Hull != null)
		{
			CleanupStep("radio hull", () =>
			{
				s.Hull.SetPhysicsState(isEnabled: false, setChildren: false);
			});
		}
		if (s.Platform != null)
		{
			CleanupStep("radio platform", () =>
			{
				s.Platform.SetPhysicsState(isEnabled: false, setChildren: true);
			});
		}
		if (s.Visual != null)
		{
			CleanupStep("radio visual", () =>
			{
				s.Visual.SetVisibilityExcludeParents(visible: false);
			});
		}
		if (s.Cockpit != null && s.Cockpit.IsActive())
		{
			CleanupStep("radio cockpit", () =>
			{
				s.Cockpit.FadeOut(hideInstantly: true, hideMount: false);
			});
		}
		if (s.Pilot != null && s.Pilot.IsActive())
		{
			CleanupStep("radio pilot", () =>
			{
				s.Pilot.FadeOut(hideInstantly: true, hideMount: true);
			});
		}
		RadioSay("Transport departed.");
	}

	private void RadioProgress(Ship s)
	{
		if (!s.Radio || s.Released || s.Pilot != radioPilot)
		{
			return;
		}
		if (!s.Ready)
		{
			if (time > radioDeadline)
			{
				RadioDeparture(s);
			}
			return;
		}
		float length = (s.Frame.origin.AsVec2 - ((radio.Phase == RadioPhase.Outbound) ? radioExit : radioGoal)).Length;
		if (radio.Phase == RadioPhase.Outbound)
		{
			if ((length < 3f && s.Speed < 1f) || time > radioDeadline)
			{
				RadioDeparture(s);
			}
		}
		else
		{
			if (radio.Phase != RadioPhase.Inbound)
			{
				return;
			}
			if (time > radioDeadline)
			{
				RadioSay("Landing aborted; transport is returning with its passengers.");
				radioDepartHeight = RadioEntry.PathHeight((s.Frame.origin.AsVec2 - radioGoal).Length, radioApproachDistance, 0f, outbound: false, radioCruiseHeight);
				radio.Arrive(stopped: true, safe: true);
				radioExitDistance = (radioExit - s.Frame.origin.AsVec2).Length;
				radioDeadline = time + Math.Max(40f, (radioExit - s.Frame.origin.AsVec2).Length / 5f + 25f);
				return;
			}
			if (length > 2.05f || s.Speed > 0.15f || RadioEntry.PathHeight(length, radioApproachDistance, 0f, outbound: false, radioCruiseHeight) > 0.15f)
			{
				radioLandingTiming.Observe(safe: false, time);
				return;
			}
			Vec2 heading = NoseBasis(s.Frame.rotation.f.AsVec2);
			if (!RadioPads(s.Frame.origin.AsVec2, heading, out var pads, s))
			{
				radioLandingTiming.Observe(safe: false, time);
			}
			else
			{
				if (!radioLandingTiming.Observe(safe: true, time) || !radio.Arrive(stopped: true, safe: true))
				{
					return;
				}
				int num = 0;
				for (int i = 0; i < CrewCount(s); i++)
				{
					Agent agent = s.Crew[i];
					if (agent != null && agent.IsActive())
					{
						GunnerInput gunnerInput = s.Inputs[i];
						if (gunnerInput != null)
						{
							gunnerInput.Restrained = false;
							gunnerInput.AttackHeld = false;
							gunnerInput.Target = null;
						}
						if (s.Stations[i] != null)
						{
							s.Stations[i].ForgetOccupant();
						}
						agent.SetHasOnAiInputSetCallback(value: false);
						agent.SetForceAttachedEntity(WeakGameEntity.Invalid);
						agent.ClearTargetFrame();
						agent.SetExcludedFromGravity(exclude: false, applyAverageGlobalVelocity: false);
						agent.SetIsPhysicsForceClosed(isPhysicsForceClosed: false);
						agent.SetMaximumSpeedLimit(-1f, isMultiplier: false);
						agent.SetAgentFlags(s.RadioCrewFlags[i]);
						agent.TeleportToPosition(pads[i]);
						agent.Formation = agent.Team.GetFormation(FormationClass.Ranged);
						agent.SetIsAIPaused(isPaused: false);
						agent.SetAutomaticTargetSelection(enable: true);
						agent.ResetEnemyCaches();
						agent.ForceAiBehaviorSelection();
						agent.SetFiringOrder(FiringOrder.RangedWeaponUsageOrderEnum.FireAtWill);
						s.Crew[i] = null;
						s.Inputs[i] = null;
						s.ScriptedCarry[i] = false;
						num++;
					}
				}
				s.Speed = 0f;
				radioLandingTiming.Deploy(time);
				radioDepartHeight = 0f;
				radioExitDistance = (radioExit - s.Frame.origin.AsVec2).Length;
				radioDeadline = time + Math.Max(40f, (radioExit - s.Frame.origin.AsVec2).Length / 5f + 25f);
				RadioSay(num + " clones deployed. Holding briefly before departure.");
			}
		}
	}

	private Vec2 FormationOffset(Ship s)
	{
		Vec2 zero = Vec2.Zero;
		int num = 0;
		foreach (Ship ship in ships)
		{
			if (!ship.Released && ship.Pilot != null && ship.Pilot.Formation == s.Pilot.Formation)
			{
				zero += ship.Home.AsVec2;
				num++;
			}
		}
		if (num <= 0)
		{
			return Vec2.Zero;
		}
		return s.Home.AsVec2 - zero * (1f / (float)num);
	}

	private bool SafeShipStep(Ship s, Vec2 next)
	{
		foreach (Ship ship in ships)
		{
			if (ship != s && !ship.Released && !ship.Failed)
			{
				Vec2 asVec = ship.Frame.origin.AsVec2;
				if (!FlightSpacing.SafeStep((s.Frame.origin.AsVec2 - asVec).LengthSquared, (next - asVec).LengthSquared))
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool SpawnClear(Vec2 p, bool requireGround = false)
	{
		if (!Mission.IsPositionInsideBoundaries(p))
		{
			return false;
		}
		if (requireGround && !RadioGround(p, out var _))
		{
			return false;
		}
		foreach (Ship ship in ships)
		{
			if (!ship.Released && (ship.Frame.origin.AsVec2 - p).LengthSquared < 484f)
			{
				return false;
			}
		}
		return true;
	}

	private void CleanupStep(string label, Action step)
	{
		try
		{
			step();
		}
		catch (Exception ex)
		{
			Log("shutdown " + label + ": " + ex.Message);
		}
	}

	internal Agent GetReportPilot(Agent crew)
	{
		foreach (Ship ship in ships)
		{
			if (!ship.Radio && (ship.Cockpit == crew || Array.IndexOf(ship.Crew, crew) >= 0))
			{
				return ship.Pilot;
			}
		}
		return null;
	}

	private void DetachForEnd(Agent a)
	{
		if (a != null && a.IsActive())
		{
			GunnerInput component = a.GetComponent<GunnerInput>();
			if (component != null)
			{
				component.AttackHeld = false;
				component.Target = null;
				component.Restrained = false;
			}
			CleanupStep("agent callback", () =>
			{
				a.SetHasOnAiInputSetCallback(value: false);
			});
			CleanupStep("agent attach", () =>
			{
				a.SetForceAttachedEntity(WeakGameEntity.Invalid);
			});
			CleanupStep("agent target", () =>
			{
				a.ClearTargetFrame();
			});
			CleanupStep("agent gravity", () =>
			{
				a.SetExcludedFromGravity(exclude: true, applyAverageGlobalVelocity: false);
			});
			CleanupStep("agent physics", () =>
			{
				a.SetIsPhysicsForceClosed(isPhysicsForceClosed: true);
				a.SetMaximumSpeedLimit(0f, isMultiplier: false);
			});
		}
	}

	public void PrepareShutdown()
	{
		if (ending)
		{
			return;
		}
		ending = true;
		disabled = true;
		queued.Clear();
		CloseRadioHud();
		CleanupStep("radio marker", HideRadioMarker);
		Log("shutdown begin " + ships.Count);
		foreach (Ship s in ships)
		{
			s.Released = true;
			Action step = () =>
			{
				s.Engine.Stop();
			};
			CleanupStep("audio", step);
			HideBubbles(s);
			for (int num = 0; num < CrewCount(s); num++)
			{
				int slot = num;
				if (s.Stations[slot] != null)
				{
					CleanupStep("station", () =>
					{
						s.Stations[slot].ForgetOccupant();
					});
				}
				DetachForEnd(s.Crew[slot]);
			}
			DetachForEnd(s.Cockpit);
			DetachForEnd(s.Pilot);
			DetachForEnd(s.Mount);
			if (s.Deck != null)
			{
				CleanupStep("deck", () =>
				{
					s.Deck.SetPhysicsState(isEnabled: false, setChildren: false);
				});
			}
			if (s.Hull != null)
			{
				CleanupStep("hull", () =>
				{
					s.Hull.SetPhysicsState(isEnabled: false, setChildren: false);
				});
			}
		}
		Log("shutdown complete");
	}

	private void Log(string s)
	{
		if (!s.StartsWith("anchor=") && !s.Contains(" native shot gunner ") && !s.Contains(" lower="))
		{
			Debug.Print("[Gunships V11.7 Radio] " + s);
		}
	}

	private void Say(string s)
	{
		Log(s);
		InformationManager.DisplayMessage(new InformationMessage("[Gunship] " + s));
	}

	public override void OnAgentBuild(Agent agent, Banner banner)
	{
		base.OnAgentBuild(agent, banner);
		if (agent != null && agent.IsHuman && agent.Character != null && VehicleProfile.IsPilot(agent.Character.StringId) && !seen.Contains(agent.Index))
		{
			seen.Add(agent.Index);
			queued.Add(agent);
		}
	}

	private Agent SpawnOne(BasicCharacterObject c, Equipment e, Team team, IBattleCombatant combatant, Vec3 pos, Vec2 dir, string role, bool radioOrigin = false)
	{
		Vec3 vec = pos;
		Log("spawn " + role + " at " + vec.ToString());
		object obj = (radioOrigin ? ((BasicBattleAgentOrigin)new RadioOrigin(c, combatant)) : ((BasicBattleAgentOrigin)new TestOrigin(c, combatant)));
		AgentBuildData agentBuildData = new AgentBuildData((IAgentOriginBase)obj).Team(team).Controller(AgentControllerType.AI).Equipment(e)
			.FixedEquipment(fixedEquipment: true)
			.InitialPosition(in pos)
			.InitialDirection(in dir);
		if (radioOrigin)
		{
			agentBuildData.IsReinforcement(isReinforcement: true);
		}
		Agent agent = Mission.SpawnAgent(agentBuildData) ?? throw new InvalidOperationException("SpawnAgent returned null: " + role);
		agent.WieldInitialWeapons();
		return agent;
	}

	private static Vec2 NoseBasis(Vec2 direction)
	{
		Vec2 result = new Vec2(VehicleFacing.LocalForward(direction.x), VehicleFacing.LocalForward(direction.y));
		if (result.LengthSquared > 1E-05f)
		{
			result.Normalize();
		}
		return result;
	}

	private static void SetVehicleHeading(ref MatrixFrame frame, Vec2 travelHeading)
	{
		Vec2 vec = NoseBasis(travelHeading);
		frame.rotation.s = new Vec3(vec.y, 0f - vec.x);
		frame.rotation.f = new Vec3(vec.x, vec.y);
		frame.rotation.u = new Vec3(0f, 0f, 1f);
	}

	private Vec3 Point(Ship s, float x, float y, float z)
	{
		Vec3 v = new Vec3(x, y, z);
		return s.Frame.TransformToParent(in v);
	}

	private GameEntity Body(PhysicsShape shape, MatrixFrame frame, string label)
	{
		PhysicsMaterial fromName = PhysicsMaterial.GetFromName("stone");
		if (!fromName.IsValid)
		{
			throw new InvalidOperationException("stone physics material invalid");
		}
		GameEntity gameEntity = GameEntity.CreateEmpty(Mission.Scene, isModifiableFromEditor: false, createPhysics: true, callScriptCallbacks: false);
		if (gameEntity == null)
		{
			throw new InvalidOperationException("CreateEmpty returned null");
		}
		gameEntity.SetMobility(GameEntity.Mobility.Stationary);
		gameEntity.SetGlobalFrame(in frame);
		gameEntity.AddPhysics(0f, Vec3.Zero, shape, Vec3.Zero, Vec3.Zero, fromName, isStatic: true, 0);
		gameEntity.AddBodyFlags(BodyFlags.NotDestructible | BodyFlags.TwoSided, applyToChildren: false);
		gameEntity.SetPhysicsState(isEnabled: true, setChildren: false);
		Log(label + " resource=" + shape.GetName() + " triangles=" + shape.TriangleMeshCount() + " flags=" + gameEntity.BodyFlag);
		return gameEntity;
	}

	private void Attach(Agent pilot)
	{
		if (pilot == null || !pilot.IsActive() || pilot.MountAgent == null)
		{
			return;
		}
		Agent mountAgent = pilot.MountAgent;
		string stringId = pilot.Character.StringId;
		PhysicsShape fromResource = PhysicsShape.GetFromResource(VehicleProfile.Deck(stringId), mayReturnNull: true);
		PhysicsShape fromResource2 = PhysicsShape.GetFromResource(VehicleProfile.Hull(stringId), mayReturnNull: true);
		if (fromResource == null || fromResource2 == null)
		{
			Log("Missing compiled collision resource; no crew attached.");
			return;
		}
		if (fromResource.TriangleMeshCount() == 0 || fromResource2.TriangleMeshCount() == 0)
		{
			Log("Collision resources have no triangle geometry.");
			return;
		}
		Vec2 vec = mountAgent.GetMovementDirection();
		if (vec.LengthSquared < 0.001f)
		{
			vec = new Vec2(0f, 1f);
		}
		else
		{
			vec.Normalize();
		}
		MatrixFrame frame = MatrixFrame.Identity;
		frame.origin = mountAgent.Position;
		SetVehicleHeading(ref frame, vec);
		frame.rotation.u = new Vec3(0f, 0f, 1f);
		Vec3 origin = frame.origin;
		Vec2 vec2 = new Vec2(vec.y, 0f - vec.x);
		if (!SpawnClear(origin.AsVec2, pilot != radioPilot))
		{
			bool flag = false;
			for (int i = 1; i <= 24; i++)
			{
				if (flag)
				{
					break;
				}
				Vec2 vec3 = origin.AsVec2 + vec2 * FlightSpacing.Lane(i);
				if (SpawnClear(vec3, pilot != radioPilot))
				{
					frame.origin = new Vec3(vec3.x, vec3.y, (pilot == radioPilot) ? (origin.z + Mission.Scene.GetTerrainHeight(vec3) - Mission.Scene.GetTerrainHeight(origin.AsVec2)) : Mission.Scene.GetTerrainHeight(vec3));
					flag = true;
				}
			}
			if (!flag && pilot != radioPilot)
			{
				for (int j = 1; j <= 6; j++)
				{
					if (flag)
					{
						break;
					}
					for (int k = -3; k <= 3; k++)
					{
						if (flag)
						{
							break;
						}
						for (int l = -1; l <= 1; l += 2)
						{
							if (flag)
							{
								break;
							}
							Vec2 vec4 = origin.AsVec2 + vec * ((float)(l * j) * 12f) + vec2 * ((float)k * 12f);
							if (SpawnClear(vec4, requireGround: true))
							{
								frame.origin = new Vec3(vec4.x, vec4.y, Mission.Scene.GetTerrainHeight(vec4));
								flag = true;
							}
						}
					}
				}
			}
			if (!flag)
			{
				Log("No safe LAAT spawn space");
				return;
			}
		}
		frame.origin.z += 0.76f;
		if (pilot == radioPilot)
		{
			frame.origin.z += radioCruiseHeight;
		}
		int num = 0;
		foreach (Ship ship2 in ships)
		{
			if (ship2.Pilot != null && ship2.Pilot.Team == pilot.Team)
			{
				num++;
			}
		}
		Ship ship = new Ship
		{
			Radio = (pilot == radioPilot),
			OrbitLane = num,
			Pilot = pilot,
			Mount = mountAgent,
			Frame = frame,
			Home = frame.origin,
			SpawnAt = time + 1f,
			LastMotionTime = time,
			HoverClock = (float)pilot.Index * 0.37f
		};
		MetaMesh copy = MetaMesh.GetCopy((!ship.Radio && !VehicleProfile.IsSith(stringId)) ? "sc_laat_v4_airframe" : VehicleProfile.Visual(stringId), showErrors: true, mayReturnNull: true);
		if (copy == null)
		{
			Log("Missing independent gunship visual.");
			return;
		}
		ship.Visual = GameEntity.CreateEmpty(Mission.Scene, isModifiableFromEditor: false, createPhysics: true, callScriptCallbacks: false);
		ship.Visual.SetMobility(GameEntity.Mobility.Dynamic);
		ship.Visual.AddMultiMesh(copy);
		ship.Visual.SetGlobalFrame(in frame);
		ships.Add(ship);
		if (!ship.Radio && !VehicleProfile.IsSith(stringId))
		{
			CreateBubbles(ship);
		}
		if ((mountAgent.Position - frame.origin).LengthSquared > 0.04f)
		{
			mountAgent.TeleportToPosition(frame.origin);
		}
		string text = pilot.Index.ToString();
		Vec3 origin2 = frame.origin;
		Log("vehicle " + text + " spawn=" + origin2.ToString());
		pilot.SetIsAIPaused(isPaused: true);
		mountAgent.SetMaximumSpeedLimit(0f, isMultiplier: false);
		mountAgent.SetIsPhysicsForceClosed(isPhysicsForceClosed: true);
		mountAgent.SetExcludedFromGravity(exclude: true, applyAverageGlobalVelocity: false);
		pilot.SetIsPhysicsForceClosed(isPhysicsForceClosed: true);
		pilot.SetExcludedFromGravity(exclude: true, applyAverageGlobalVelocity: false);
		pilot.SetMortalityState(Agent.MortalityState.Invulnerable);
		mountAgent.SetMortalityState(Agent.MortalityState.Invulnerable);
		mountAgent.BaseHealthLimit = ship.HullHealth;
		mountAgent.HealthLimit = ship.HullHealth;
		mountAgent.Health = ship.HullHealth;
		ship.TravelDirection = vec;
		pilot.SetRidingOrder(RidingOrder.RidingOrderEnum.Mount);
		pilot.AgentVisuals.GetEntity().SetVisibilityExcludeParents(visible: false);
		mountAgent.AgentVisuals.GetEntity().SetVisibilityExcludeParents(visible: false);
		ship.Deck = Body(fromResource, frame, "deck");
		ship.Hull = Body(fromResource2, frame, "hull");
		ship.Platform = GameEntity.Instantiate(Mission.Scene, ship.Radio ? "swsc_laat_radio_platform" : VehicleProfile.Platform(stringId), frame);
		if (ship.Platform == null)
		{
			throw new InvalidOperationException("LAAT platform prefab missing");
		}
		ship.Machine = ship.Platform.GetFirstScriptOfType<LaatCrewMachine>();
		if (ship.Machine == null || ship.Machine.StandingPoints.Count != CrewCount(ship))
		{
			throw new InvalidOperationException("Vehicle platform seat count mismatch");
		}
		Log("platform physics separate from standing points; deck flags=" + ship.Deck.BodyFlag);
		HashSet<StandingPoint> hashSet = new HashSet<StandingPoint>();
		for (int m = 0; m < CrewCount(ship); m++)
		{
			Vec3 vec5 = Point(ship, Seats(ship)[m].X, Seats(ship)[m].Y, 1.704f);
			LaatGunnerStation laatGunnerStation = null;
			float num2 = 100f;
			foreach (StandingPoint standingPoint in ship.Machine.StandingPoints)
			{
				if (standingPoint is LaatGunnerStation laatGunnerStation2 && !hashSet.Contains(laatGunnerStation2))
				{
					float lengthSquared = (laatGunnerStation2.GameEntity.GlobalPosition - vec5).LengthSquared;
					if (lengthSquared < num2)
					{
						num2 = lengthSquared;
						laatGunnerStation = laatGunnerStation2;
					}
				}
			}
			if (laatGunnerStation == null || num2 > 0.04f)
			{
				throw new InvalidOperationException("Seat coordinates mismatch " + m + " distance=" + num2);
			}
			hashSet.Add(laatGunnerStation);
			ship.Stations[m] = laatGunnerStation;
		}
		Log("Native standing-point platform instantiated; " + CrewCount(ship) + " seats located.");
	}

	private void SpawnCrew(Ship s)
	{
		bool flag = true;
		CrewLayout.Point[] array = Seats(s);
		for (int i = 0; i < array.Length; i++)
		{
			CrewLayout.Point point = array[i];
			Vec3 vec = Point(s, point.X, point.Y, 1.704f);
			Vec3 vec2 = vec + new Vec3(0f, 0f, 0.55f);
			Vec3 targetPoint = vec - new Vec3(0f, 0f, 0.65f);
			bool flag2 = Mission.Scene.RayCastForClosestEntityOrTerrain(vec2, targetPoint, out float collisionDistance, out WeakGameEntity _, 0f, BodyFlags.None);
			float groundHeightAtPosition = Mission.Scene.GetGroundHeightAtPosition(vec2, BodyFlags.CommonCollisionExcludeFlagsForAgent);
			Log("deck check: expected=" + vec.z + " ray=" + flag2 + " distance=" + collisionDistance + " agentGround=" + groundHeightAtPosition);
			if (!flag2 || Math.Abs(collisionDistance - 0.566f) > 0.22f || Math.Abs(groundHeightAtPosition - vec.z) > 0.22f)
			{
				flag = false;
			}
		}
		if (!flag)
		{
			s.Failed = true;
			Log("Deck failed native collision checks. Gunners deliberately not spawned.");
			return;
		}
		if (!s.Radio && Mission.AllAgents.Count + CrewCount(s) + 1 >= DefaultBattleMissionAgentSpawnLogic.MaxNumberOfAgentsForMission)
		{
			s.Failed = true;
			Log("Insufficient agent capacity for gunship crew.");
			return;
		}
		CrewRestraints.Install();
		VehicleDamage.Install();
		if (s.Radio && !RadioCapacity())
		{
			s.Failed = true;
			RadioSay("Agent capacity changed before boarding; sortie aborted.");
			return;
		}
		BasicCharacterObject basicCharacterObject = MBObjectManager.Instance.GetObject<BasicCharacterObject>(s.Radio ? radioSettings.PassengerTroop : VehicleProfile.Gunner(s.Pilot.Character.StringId));
		if (basicCharacterObject == null || s.Pilot.Origin == null || s.Pilot.Origin.BattleCombatant == null)
		{
			s.Failed = true;
			Log("No valid gunner or battle combatant.");
			return;
		}
		for (int j = 0; j < CrewCount(s); j++)
		{
			CrewLayout.Point point2 = Seats(s)[j];
			Vec3 vec3 = Point(s, point2.X, point2.Y, point2.Z + 0.1f);
			Vec2 dir = s.Frame.rotation.s.AsVec2 * ((point2.X > 0f) ? 1f : (-1f));
			Agent agent = SpawnOne(basicCharacterObject, new Equipment(basicCharacterObject.FirstBattleEquipment), s.Pilot.Team, s.Pilot.Origin.BattleCombatant, vec3, dir, "gunner " + j, s.Radio);
			s.Crew[j] = agent;
			s.RadioCrewFlags[j] = agent.GetAgentFlags();
			agent.SetMaximumSpeedLimit(0f, isMultiplier: false);
			agent.SetAgentFlags(agent.GetAgentFlags() & ~(AgentFlag.CanGetScared | AgentFlag.CanRide | AgentFlag.CanWander | AgentFlag.CanRetreat));
			agent.SetFiringOrder(FiringOrder.RangedWeaponUsageOrderEnum.FireAtWill);
			agent.TryToWieldWeaponInSlot(EquipmentIndex.WeaponItemBeginSlot, Agent.WeaponWieldActionType.Instant, isWieldedOnSpawn: true);
			agent.SetAutomaticTargetSelection(enable: true);
			agent.ResetEnemyCaches();
			agent.ForceAiBehaviorSelection();
			GunnerInput gunnerInput = new GunnerInput(agent);
			agent.AddComponent(gunnerInput);
			agent.SetHasOnAiInputSetCallback(value: true);
			s.Inputs[j] = gunnerInput;
			s.Phase[j] = time + (float)j * 0.13f;
			gunnerInput.Restrained = true;
			gunnerInput.Bubble = !s.Radio && !VehicleProfile.IsSith(s.Pilot.Character.StringId) && (j == 0 || j == 2);
			if (gunnerInput.Bubble)
			{
				agent.AgentVisuals.GetEntity().SetVisibilityExcludeParents(visible: false);
			}
			s.Stations[j].OnUse(agent, -1);
			agent.ClearTargetFrame();
			agent.TeleportToPosition(Point(s, point2.X, point2.Y, 1.704f));
			bool flag3 = !s.Radio && !VehicleProfile.IsSith(s.Pilot.Character.StringId) && !gunnerInput.Bubble;
			agent.SetForceAttachedEntity(flag3 ? s.Deck.WeakEntity : WeakGameEntity.Invalid);
			agent.SetExcludedFromGravity(exclude: true, applyAverageGlobalVelocity: false);
			s.ScriptedCarry[j] = !flag3;
			Log("carrier " + j + " parent=" + agent.IsAgentParentEntitySameAs(s.Deck));
			Log("seat " + j + " scriptedOccupant=" + (s.Stations[j].ScriptedOccupant == agent));
			Log(string.Concat("gunner ", j, " actual=", agent.Position, " target=", vec3, " weapon=", agent.GetPrimaryWieldedItemIndex()));
		}
		SpawnCockpit(s);
		s.FlightOffset = s.Home.z - Mission.Scene.GetTerrainHeight(s.Home.AsVec2);
		if (s.Radio)
		{
			s.FlightOffset -= radioCruiseHeight;
			radioApproachDistance = (s.Home.AsVec2 - radioGoal).Length;
		}
		s.LastMotionTime = time;
		s.Ready = true;
		Log(s.Radio ? "Radio transport loaded with six passengers." : ("Gunship deployed with " + CrewCount(s) + " gunners. Command its formation normally."));
	}

	private void SpawnCockpit(Ship s)
	{
		try
		{
			BasicCharacterObject basicCharacterObject = MBObjectManager.Instance.GetObject<BasicCharacterObject>(VehicleProfile.Cockpit(s.Pilot.Character.StringId));
			if (basicCharacterObject == null)
			{
				Log("cockpit pilot definition missing");
				return;
			}
			CrewLayout.Point point = VehicleProfile.CockpitSeat(s.Pilot.Character.StringId);
			Vec3 vec = Point(s, point.X, point.Y, point.Z);
			Vec2 dir = NoseBasis(s.Frame.rotation.f.AsVec2);
			Agent agent = (s.Cockpit = SpawnOne(basicCharacterObject, new Equipment(basicCharacterObject.FirstBattleEquipment), s.Pilot.Team, s.Pilot.Origin.BattleCombatant, vec, dir, "cockpit pilot", s.Radio));
			agent.SetDetachableFromFormation(value: true);
			if (agent.Formation != null)
			{
				agent.Formation = null;
			}
			agent.SetMaximumSpeedLimit(0f, isMultiplier: false);
			agent.SetIsAIPaused(isPaused: true);
			agent.SetAgentFlags(agent.GetAgentFlags() & ~(AgentFlag.CanGetScared | AgentFlag.CanRide | AgentFlag.CanWander | AgentFlag.CanRetreat));
			GunnerInput gunnerInput = new GunnerInput(agent);
			gunnerInput.Restrained = true;
			agent.AddComponent(gunnerInput);
			agent.SetHasOnAiInputSetCallback(value: true);
			agent.SetMortalityState(Agent.MortalityState.Mortal);
			agent.ClearTargetFrame();
			agent.SetExcludedFromGravity(exclude: true, applyAverageGlobalVelocity: false);
			agent.TeleportToPosition(vec);
			if (!s.Radio && !VehicleProfile.IsSith(s.Pilot.Character.StringId))
			{
				agent.SetForceAttachedEntity(WeakGameEntity.Invalid);
				s.CockpitScripted = true;
			}
			else
			{
				agent.SetForceAttachedEntity(s.Deck.WeakEntity);
			}
			Log("cockpit seated action accepted=" + agent.SetActionChannel(0, ActionIndexCache.Create("act_sit_1"), ignorePriority: true, (AnimFlags)0uL));
			Log(string.Concat("cockpit pilot spawned ", agent.Index, " at ", agent.Position, " intended=", vec));
		}
		catch (Exception ex)
		{
			Log("cockpit spawn failed: " + ex);
		}
	}

	public override void OnPreDisplayMissionTick(float dt)
	{
		base.OnPreDisplayMissionTick(dt);
		if (disabled || Mission == null || Mission.Mode != MissionMode.Battle)
		{
			return;
		}
		foreach (Ship ship in ships)
		{
			try
			{
				if (!IsCombatLaat(ship))
				{
					continue;
				}
				Agent cockpit = ship.Cockpit;
				if (cockpit == null || !cockpit.IsActive() || !(cockpit.AgentVisuals != null))
				{
					continue;
				}
				Skeleton skeleton = cockpit.AgentVisuals.GetSkeleton();
				sbyte pelvisBoneIndex = cockpit.Monster.PelvisBoneIndex;
				if (skeleton != null && pelvisBoneIndex >= 0 && pelvisBoneIndex < skeleton.GetBoneCount())
				{
					MatrixFrame globalFrame = cockpit.AgentVisuals.GetGlobalFrame();
					Vec3 v = Point(ship, 0f, -4.48f, 4.49f);
					MatrixFrame m = skeleton.GetBoneEntitialFrameWithIndex(pelvisBoneIndex);
					if ((v - globalFrame.TransformToParent(in m.origin)).LengthSquared < 6.25f)
					{
						m.origin = globalFrame.TransformToLocal(in v);
						sbyte parentBoneIndex = skeleton.GetParentBoneIndex(pelvisBoneIndex);
						MatrixFrame localFrame = ((parentBoneIndex < 0) ? m : skeleton.GetBoneEntitialFrameWithIndex(parentBoneIndex).TransformToLocal(in m));
						skeleton.SetBoneLocalFrame(pelvisBoneIndex, localFrame);
						skeleton.UpdateEntitialFramesFromLocalFrames();
					}
				}
			}
			catch (Exception ex)
			{
				if (!crewWarning)
				{
					crewWarning = true;
					Log("Crew alignment: " + ex.Message);
				}
			}
		}
	}

	private void CarryCockpit(Ship s)
	{
		Agent cockpit = s.Cockpit;
		if (cockpit == null || !cockpit.IsActive())
		{
			return;
		}
		CrewLayout.Point point = VehicleProfile.CockpitSeat(s.Pilot.Character.StringId);
		Vec3 vec = Point(s, point.X, point.Y, point.Z);
		Vec2 direction = NoseBasis(s.Frame.rotation.f.AsVec2);
		if (!s.CockpitScripted && (cockpit.Position - vec).LengthSquared > 0.16f)
		{
			if (s.CockpitDriftSince <= 0f)
			{
				s.CockpitDriftSince = time;
			}
			else if (time - s.CockpitDriftSince > 0.3f)
			{
				cockpit.SetForceAttachedEntity(WeakGameEntity.Invalid);
				cockpit.ClearTargetFrame();
				s.CockpitScripted = true;
				Log("cockpit scripted carrier fallback");
			}
		}
		else if (!s.CockpitScripted)
		{
			s.CockpitDriftSince = 0f;
		}
		if (s.CockpitScripted && (cockpit.Position - vec).LengthSquared > 0.0004f)
		{
			cockpit.TeleportToPosition(vec);
		}
		cockpit.SetMovementDirection(in direction);
		if (cockpit != Mission.MainAgent)
		{
			cockpit.LookDirection = new Vec3(direction.x, direction.y);
		}
	}

	public void DamageHull(Agent attacker, GameEntity hit, float rawDamage)
	{
		foreach (Ship ship in ships)
		{
			if (!ship.Ready || ship.Released || ship.PendingLoss || ship.Hull == null || ship.Pilot == null || ship.Pilot.Team == null || attacker.Team == null || !ship.Pilot.Team.IsEnemyOf(attacker.Team) || (hit.WeakEntity != ship.Hull.WeakEntity && (ship.Deck == null || hit.WeakEntity != ship.Deck.WeakEntity)))
			{
				continue;
			}
			if (!float.IsNaN(rawDamage) && !float.IsInfinity(rawDamage))
			{
				float num = ((rawDamage <= 0f) ? 20f : Math.Max(1f, Math.Min(250f, rawDamage)));
				ship.HullHealth = Math.Max(0f, ship.HullHealth - num);
				ship.LastAttacker = attacker;
				if (ship.Mount != null && ship.Mount.IsActive())
				{
					ship.Mount.Health = Math.Max(1f, ship.HullHealth);
				}
				Log("hostile hull impact " + num + " remaining=" + ship.HullHealth);
				if (ship.HullHealth <= 0f)
				{
					ship.PendingLoss = true;
				}
			}
			break;
		}
	}

	private void KillProxy(Agent a, Agent attacker)
	{
		if (a != null && a.IsActive())
		{
			a.SetMortalityState(Agent.MortalityState.Mortal);
			Blow b = new Blow(attacker?.Index ?? (-1));
			b.InflictedDamage = 10000;
			b.GlobalPosition = a.Position;
			a.Die(b);
		}
	}

	public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
	{
		base.OnAgentRemoved(affectedAgent, affectorAgent, agentState, blow);
		foreach (Ship ship in ships)
		{
			if (!ship.Released && ship.Cockpit == affectedAgent && (agentState == AgentState.Killed || agentState == AgentState.Unconscious))
			{
				ship.PendingLoss = true;
				ship.LastAttacker = affectorAgent;
				Log("cockpit pilot lost");
			}
		}
	}

	private bool HasClearShot(Agent a, Agent target, bool muzzleCheck)
	{
		if (a == null || target == null || !target.IsActive())
		{
			return false;
		}
		Vec3 chestGlobalPosition = target.GetChestGlobalPosition();
		GunnerInput component = a.GetComponent<GunnerInput>();
		Vec3 vec = ((component != null && component.Bubble) ? component.BubbleMuzzle : a.GetEyeGlobalPosition());
		Vec3 vec2 = chestGlobalPosition - vec;
		if (vec2.LengthSquared < 0.25f)
		{
			return false;
		}
		Vec3 vec3 = vec + vec2.NormalizedCopy() * 0.08f;
		BodyFlags excludeBodyFlags = BodyFlags.CommonCollisionExcludeFlagsForMissile;
		if (Mission.Scene.RayCastForClosestEntityOrTerrain(vec3, chestGlobalPosition, out float collisionDistance, out WeakGameEntity collidedEntity, 0.015f, excludeBodyFlags) && collisionDistance < (chestGlobalPosition - vec3).Length - 0.08f)
		{
			return false;
		}
		if (muzzleCheck)
		{
			WeakGameEntity weaponEntityFromEquipmentSlot = a.GetWeaponEntityFromEquipmentSlot(EquipmentIndex.WeaponItemBeginSlot);
			if (!weaponEntityFromEquipmentSlot.IsValid)
			{
				return false;
			}
			MatrixFrame globalFrame = weaponEntityFromEquipmentSlot.GetGlobalFrame();
			Vec3 vec4 = globalFrame.TransformToParent(new Vec3(0.006924f, 0.03558f, 0.861425f));
			Vec3 vec5 = vec4 - globalFrame.origin;
			if (vec5.LengthSquared < 0.01f || vec5.LengthSquared > 4f)
			{
				return false;
			}
			if (Mission.Scene.RayCastForClosestEntityOrTerrain(globalFrame.origin, vec4, out collisionDistance, out collidedEntity, 0.015f, excludeBodyFlags) && collisionDistance < vec5.Length - 0.025f)
			{
				return false;
			}
			vec3 = vec4;
			if (Mission.Scene.RayCastForClosestEntityOrTerrain(vec3, chestGlobalPosition, out collisionDistance, out collidedEntity, 0.015f, excludeBodyFlags) && collisionDistance < (chestGlobalPosition - vec3).Length - 0.08f)
			{
				return false;
			}
		}
		Agent agent = Mission.RayCastForClosestAgent(vec3, chestGlobalPosition, a.Index, 0.04f, out var _);
		if (agent != null && agent != target)
		{
			if (agent.Team != null && a.Team != null)
			{
				return a.Team.IsEnemyOf(agent.Team);
			}
			return false;
		}
		return true;
	}

	private Agent NearestEnemy(Ship s)
	{
		Agent result = null;
		float num = 1000000f;
		foreach (Agent agent in Mission.Agents)
		{
			if (agent != null && agent.IsActive() && agent.IsHuman && agent.Team != null && s.Pilot.Team != null && s.Pilot.Team.IsEnemyOf(agent.Team))
			{
				float lengthSquared = (agent.Position - s.Frame.origin).AsVec2.LengthSquared;
				if (lengthSquared < num)
				{
					num = lengthSquared;
					result = agent;
				}
			}
		}
		return result;
	}

	private bool SkirmishGoal(Ship s, out Vec2 goal, out Vec2 facing)
	{
		goal = s.Frame.origin.AsVec2;
		facing = NoseBasis(s.Frame.rotation.f.AsVec2);
		if (!s.OrbitActive)
		{
			s.OrbitActive = true;
			s.OrbitSide = 1;
			s.OrbitNext = 0f;
			s.OrbitReverseAt = 0f;
			s.OrbitTarget = null;
			s.OrbitValid = false;
			Log("vehicle skirmish lane=" + s.OrbitLane + " radius=" + VehicleSkirmish.Radius(s.OrbitLane));
		}
		if (time >= s.OrbitNext)
		{
			s.OrbitNext = time + 0.5f;
			if (s.OrbitTarget == null || !s.OrbitTarget.IsActive())
			{
				s.OrbitTarget = NearestEnemy(s);
			}
			Agent orbitTarget = s.OrbitTarget;
			if (orbitTarget == null)
			{
				s.OrbitValid = false;
				return false;
			}
			Vec2 asVec = orbitTarget.Position.AsVec2;
			Formation formation = orbitTarget.Formation;
			if (formation != null && formation.CountOfUnits > 0)
			{
				asVec = formation.CachedMedianPosition.AsVec2;
			}
			if (!s.OrbitValid)
			{
				s.OrbitCenter = asVec;
				s.OrbitValid = true;
			}
			else
			{
				s.OrbitCenter += (asVec - s.OrbitCenter) * 0.25f;
			}
		}
		if (!s.OrbitValid)
		{
			return false;
		}
		Vec2 vec = goal - s.OrbitCenter;
		VehicleSkirmish.Heading(vec.x, vec.y, VehicleSkirmish.Radius(s.OrbitLane), s.OrbitSide, out var dx, out var dy);
		Vec2 vec2 = new Vec2(dx, dy);
		Vec2 vec3 = goal + vec2 * 16f;
		if (!Mission.IsPositionInsideBoundaries(vec3))
		{
			if (time >= s.OrbitReverseAt)
			{
				VehicleSkirmish.Heading(vec.x, vec.y, VehicleSkirmish.Radius(s.OrbitLane), -s.OrbitSide, out dx, out dy);
				Vec2 vec4 = new Vec2(dx, dy);
				if (Mission.IsPositionInsideBoundaries(goal + vec4 * 16f))
				{
					s.OrbitSide = -s.OrbitSide;
					s.OrbitReverseAt = time + 8f;
					vec2 = vec4;
					vec3 = goal + vec2 * 16f;
				}
			}
			if (!Mission.IsPositionInsideBoundaries(vec3))
			{
				vec2 = s.OrbitCenter - goal;
				if (vec2.LengthSquared < 0.01f)
				{
					return false;
				}
				vec2.Normalize();
				vec3 = goal + vec2 * 8f;
				if (!Mission.IsPositionInsideBoundaries(vec3))
				{
					return false;
				}
			}
		}
		goal = vec3;
		facing = vec2;
		s.FlightStarted = true;
		return true;
	}

	private bool FlightGoal(Ship s, out Vec2 goal, out Vec2 facing)
	{
		goal = s.Frame.origin.AsVec2;
		facing = NoseBasis(s.Frame.rotation.f.AsVec2);
		if (s.Radio)
		{
			if (radio.Phase == RadioPhase.Outbound && radioLandingTiming.HoldDeparture(time))
			{
				return false;
			}
			goal = ((radio.Phase == RadioPhase.Outbound) ? radioExit : radioGoal);
			Vec2 vec = goal - s.Frame.origin.AsVec2;
			if (vec.LengthSquared > 4f)
			{
				vec.Normalize();
				facing = vec;
			}
			else
			{
				facing = radioHeading;
			}
			return true;
		}
		Formation formation = s.Pilot.Formation;
		if (formation == null || OrderField == null)
		{
			return false;
		}
		OrderType orderType = ((MovementOrder)OrderField.GetValue(formation)).OrderType;
		if (orderType != s.LastOrder)
		{
			Log("formation order " + orderType);
			s.LastOrder = orderType;
		}
		if (orderType != OrderType.Charge && orderType != OrderType.ChargeWithTarget && orderType != OrderType.Advance)
		{
			s.OrbitActive = false;
		}
		switch (orderType)
		{
		case OrderType.None:
		case OrderType.StandYourGround:
			return false;
		case OrderType.Charge:
		case OrderType.ChargeWithTarget:
		case OrderType.Advance:
			return SkirmishGoal(s, out goal, out facing);
		case OrderType.FollowMe:
		{
			Agent mainAgent = Mission.MainAgent;
			if (mainAgent == null || !mainAgent.IsActive())
			{
				return false;
			}
			Vec2 vec3 = mainAgent.GetMovementDirection();
			if (vec3.LengthSquared < 0.001f)
			{
				vec3 = facing;
			}
			else
			{
				vec3.Normalize();
			}
			goal = mainAgent.Position.AsVec2 - vec3 * 12f + FormationOffset(s);
			facing = vec3;
			break;
		}
		default:
		{
			if (!formation.OrderPositionIsValid)
			{
				return false;
			}
			goal = formation.OrderPosition + FormationOffset(s);
			Vec2 vec2 = goal - s.Frame.origin.AsVec2;
			if (vec2.LengthSquared > 4f)
			{
				vec2.Normalize();
				facing = vec2;
			}
			else if (formation.Direction.LengthSquared > 0.01f)
			{
				facing = formation.Direction;
			}
			break;
		}
		}
		if (!Mission.IsPositionInsideBoundaries(goal))
		{
			return false;
		}
		if ((goal - s.Frame.origin.AsVec2).LengthSquared > 4f || orderType == OrderType.Charge || orderType == OrderType.ChargeWithTarget || orderType == OrderType.FollowMe)
		{
			s.FlightStarted = true;
		}
		return s.FlightStarted;
	}

	public static void InstallSeatCamera()
	{
		if (!installedCamera)
		{
			MethodInfo methodInfo = AccessTools.Method(typeof(MissionScreen), "GetSpectatingData", new Type[2]
			{
				typeof(Vec3),
				typeof(bool)
			});
			if (!(methodInfo == null) && !(methodInfo.ReturnType != typeof(Mission.SpectatorData)))
			{
				new Harmony("SeparatistCrisis.LaatSpectator").Patch(methodInfo, null, new HarmonyMethod(typeof(GunshipLogic), "SeatCamera"));
				installedCamera = true;
			}
		}
	}

	public static void SeatCamera(ref Mission.SpectatorData __result)
	{
		try
		{
			Mission current = Mission.Current;
			if (current != null && !GameNetwork.IsMultiplayer && current.Mode == MissionMode.Battle && !current.MissionEnded && !current.IsMissionEnding && (current.MainAgent == null || !current.MainAgent.IsActive()))
			{
				GunshipLogic missionBehavior = current.GetMissionBehavior<GunshipLogic>();
				Ship ship = missionBehavior?.selectedShip;
				if (ship != null && !missionBehavior.disabled && missionBehavior.IsCombatLaat(ship) && ship.Pilot.Team == current.PlayerTeam && ship.Cockpit != null && ship.Cockpit.IsActive())
				{
					__result = new Mission.SpectatorData(ship.Cockpit, null, SpectatorCameraTypes.LockToAnyAgent);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private bool IsCombatLaat(Ship s)
	{
		if (!s.Radio && s.Ready && !s.Released && !s.Failed && !s.PendingLoss && s.Pilot != null && s.Pilot.IsActive() && !VehicleProfile.IsSith(s.Pilot.Character.StringId) && s.Mount != null && s.Mount.IsActive())
		{
			return s.Pilot.MountAgent == s.Mount;
		}
		return false;
	}

	private void SelectDriver()
	{
		driven = null;
		if (GameNetwork.IsMultiplayer || Mission.IsOrderMenuOpen || Mission.MissionEnded || Mission.IsMissionEnding || !(ScreenManager.TopScreen is MissionScreen missionScreen))
		{
			return;
		}
		Agent mainAgent = Mission.MainAgent;
		bool flag = mainAgent == null || !mainAgent.IsActive();
		if (!flag)
		{
			selectedShip = null;
			freeSpectator = false;
		}
		if (flag && Input.IsKeyPressed(InputKey.F7))
		{
			selectedShip = null;
			freeSpectator = true;
			return;
		}
		if (flag && Input.IsKeyPressed(InputKey.F8))
		{
			freeSpectator = false;
		}
		if (flag && freeSpectator)
		{
			return;
		}
		if (selectedShip != null && (!IsCombatLaat(selectedShip) || selectedShip.Pilot.Team != Mission.PlayerTeam || selectedShip.Cockpit == null || !selectedShip.Cockpit.IsActive()))
		{
			selectedShip = null;
		}
		Agent agent = (flag ? missionScreen.LastFollowedAgent : mainAgent);
		foreach (Ship ship in ships)
		{
			if (IsCombatLaat(ship) && Mission.PlayerTeam != null && ship.Pilot.Team == Mission.PlayerTeam && agent != null && agent.IsActive() && (agent == ship.Cockpit || agent == ship.Pilot || agent == ship.Mount || Array.IndexOf(ship.Crew, agent) >= 0))
			{
				driven = ship;
				break;
			}
		}
		if (selectedShip != null)
		{
			driven = selectedShip;
		}
		if (!flag || !Input.IsKeyPressed(InputKey.F8))
		{
			return;
		}
		List<Ship> list = ships.FindAll((Ship s) => IsCombatLaat(s) && Mission.PlayerTeam != null && s.Pilot.Team == Mission.PlayerTeam && s.Cockpit != null && s.Cockpit.IsActive());
		if (list.Count != 0)
		{
			driven = list[(list.IndexOf(driven) + 1) % list.Count];
			selectedShip = driven;
			if (!installedCamera)
			{
				missionScreen.SetAgentToFollow(driven.Cockpit);
			}
			Say("LAAT: W forward, S reverse, A/D steer. F8 cycles gunships, F7 releases the camera.");
		}
	}

	private void MoveShip(Ship s, float elapsed)
	{
		if (s.Released || s.PendingLoss || s.Failed || !s.Ready || s.Mount == null || !s.Mount.IsActive() || s.Pilot == null || !s.Pilot.IsActive() || s.Pilot.MountAgent != s.Mount)
		{
			return;
		}
		float num = Math.Min(0.05f, Math.Max(0f, elapsed));
		bool flag = driven == s;
		Vec2 goal = s.Frame.origin.AsVec2;
		Vec2 facing = NoseBasis(s.Frame.rotation.f.AsVec2);
		bool flag2;
		if (flag)
		{
			int num2 = (Input.IsKeyDown(InputKey.A) ? 1 : 0) - (Input.IsKeyDown(InputKey.D) ? 1 : 0);
			flag2 = num2 != 0;
			if (flag2)
			{
				facing = new Vec2((float)(-num2) * facing.y, (float)num2 * facing.x);
			}
			s.FlightStarted = true;
		}
		else
		{
			flag2 = FlightGoal(s, out goal, out facing);
		}
		Vec3 origin = s.Frame.origin;
		Vec2 vec = goal - origin.AsVec2;
		float length = vec.Length;
		float num3 = 0f;
		Vec2 travelDirection = NoseBasis(s.Frame.rotation.f.AsVec2);
		if (flag2 && length > 2f)
		{
			vec.Normalize();
			float alignment = travelDirection.x * vec.x + travelDirection.y * vec.y;
			num3 = Math.Min(25f, (float)Math.Sqrt(24f * (length - 2f))) * FlightSpacing.TurnSpeed(alignment);
			if (s.Radio && radio.Phase == RadioPhase.Inbound)
			{
				num3 = Math.Min(num3, RadioLandingTiming.ApproachSpeed(length, radioApproachDistance));
			}
		}
		if (flag)
		{
			int num4 = (Input.IsKeyDown(InputKey.W) ? 1 : 0) - (Input.IsKeyDown(InputKey.S) ? 1 : 0);
			bool flag3 = s.TravelDirection.x * travelDirection.x + s.TravelDirection.y * travelDirection.y < 0f;
			if (s.Speed < 0.2f)
			{
				flag3 = num4 < 0;
			}
			if (flag3)
			{
				travelDirection *= -1f;
			}
			if (num4 == 0 || num4 < 0 != flag3)
			{
				num3 = 0f;
			}
			else
			{
				num3 = (flag3 ? 9f : 25f);
			}
		}
		s.TravelDirection = travelDirection;
		float speed = s.Speed;
		s.Speed = FlightPolish.Speed(s.Speed, num3, num);
		float num5 = s.Speed * num;
		if (flag2 && !flag)
		{
			num5 = Math.Min(num5, Math.Max(0f, length - 2f));
		}
		Vec2 vec2 = origin.AsVec2 + s.TravelDirection * num5;
		if (Mission.IsPositionInsideBoundaries(vec2) && SafeShipStep(s, vec2))
		{
			origin.x = vec2.x;
			origin.y = vec2.y;
		}
		else
		{
			s.Speed = 0f;
			num3 = 0f;
		}
		s.HoverClock += num;
		s.Engine.Tick(Mission.Scene, origin + new Vec3(0f, 0f, 3f), new Vec3(s.TravelDirection.x * s.Speed, s.TravelDirection.y * s.Speed), s.Speed, num3, s.HoverClock);
		float terrainHeight = Mission.Scene.GetTerrainHeight(origin.AsVec2);
		if (!float.IsNaN(terrainHeight) && !float.IsInfinity(terrainHeight))
		{
			float z = terrainHeight + s.FlightOffset + FlightPolish.Bob(s.HoverClock, s.Speed) + FlightAltitude.Extra(time - s.LastMotionTime, s.Radio);
			if (s.Radio)
			{
				bool flag4 = radio.Phase == RadioPhase.Outbound;
				float num6 = RadioEntry.PathHeight((origin.AsVec2 - (flag4 ? radioExit : radioGoal)).Length, flag4 ? radioExitDistance : radioApproachDistance, radioDepartHeight, flag4, radioCruiseHeight);
				z = terrainHeight + s.FlightOffset + num6 + FlightPolish.Bob(s.HoverClock, s.Speed) * 0.15f * (num6 / radioCruiseHeight);
			}
			origin.z = z;
			Vec2 vec3 = NoseBasis(s.Frame.rotation.f.AsVec2);
			bool flag5 = flag2 && facing.LengthSquared > 0.01f;
			float error = 0f;
			if (flag5)
			{
				facing.Normalize();
				error = (float)Math.Atan2(vec3.x * facing.y - vec3.y * facing.x, vec3.x * facing.x + vec3.y * facing.y);
			}
			float num7 = FlightSteering.Step(ref s.YawRate, error, s.Speed, num, flag5);
			float turnRate = ((num > 1E-05f) ? (num7 / num) : 0f);
			if (Math.Abs(num7) > 1E-06f)
			{
				float num8 = (float)Math.Cos(num7);
				float num9 = (float)Math.Sin(num7);
				vec3 = new Vec2(vec3.x * num8 - vec3.y * num9, vec3.x * num9 + vec3.y * num8);
				Vec2 direction = vec3;
				s.Mount.SetMovementDirection(in direction);
				s.Pilot.SetMovementDirection(in direction);
			}
			SetVehicleHeading(ref s.Frame, vec3);
			float acceleration = ((num > 1E-05f) ? ((s.Speed - speed) / num) : 0f);
			s.FlightPitch = FlightPolish.Smooth(s.FlightPitch, FlightPolish.Pitch(s.HoverClock, s.Speed, acceleration), num);
			s.FlightBank = FlightPolish.Smooth(s.FlightBank, FlightPolish.Bank(s.HoverClock, s.Speed, turnRate), num);
			s.Frame.rotation.RotateAboutSide(s.FlightPitch);
			s.Frame.rotation.RotateAboutForward(s.FlightBank);
			s.Frame.origin = origin;
			MatrixFrame frame = s.Frame;
			s.Visual.SetGlobalFrame(in frame, isTeleportation: false);
			s.Deck.SetGlobalFrame(in frame, isTeleportation: false);
			s.Hull.SetGlobalFrame(in frame, isTeleportation: false);
			s.Platform.SetGlobalFrame(in frame, isTeleportation: false);
		}
		if ((s.Mount.Position.AsVec2 - s.Frame.origin.AsVec2).LengthSquared > 0.16f)
		{
			s.Mount.TeleportToPosition(s.Frame.origin);
			s.DriftCount++;
		}
		CarryCockpit(s);
		for (int i = 0; i < CrewCount(s); i++)
		{
			Agent agent = s.Crew[i];
			if (agent != null && agent.IsActive() && s.ScriptedCarry[i])
			{
				CrewLayout.Point point = Seats(s)[i];
				Vec3 vec4 = Point(s, point.X, point.Y, 1.704f);
				if ((agent.Position - vec4).LengthSquared > 0.0004f)
				{
					agent.TeleportToPosition(vec4);
				}
			}
		}
	}

	public override void OnPreMissionTick(float dt)
	{
		base.OnPreMissionTick(dt);
		if (disabled || Mission.Mode != MissionMode.Battle)
		{
			return;
		}
		try
		{
			try
			{
				SelectDriver();
			}
			catch (Exception ex)
			{
				driven = null;
				Log("LAAT input: " + ex.Message);
			}
			foreach (Ship ship in ships)
			{
				MoveShip(ship, dt);
			}
		}
		catch (Exception ex2)
		{
			disabled = true;
			Log("Transport stopped: " + ex2.Message);
			Log(ex2.ToString());
		}
	}

	private static float ClampBubble(float x, float lo, float hi)
	{
		return Math.Max(lo, Math.Min(hi, x));
	}

	private void CreateBubbles(Ship s)
	{
		for (int i = 0; i < 2; i++)
		{
			string text = ((i == 0) ? "sc_laat_v4_port" : "sc_laat_v4_starboard");
			MetaMesh copy = MetaMesh.GetCopy(text, showErrors: true, mayReturnNull: true);
			if (copy == null)
			{
				throw new InvalidOperationException("Missing bubble visual " + text);
			}
			GameEntity gameEntity = GameEntity.CreateEmpty(Mission.Scene, isModifiableFromEditor: false, createPhysics: true, callScriptCallbacks: false);
			gameEntity.SetMobility(GameEntity.Mobility.Dynamic);
			gameEntity.AddMultiMesh(copy);
			s.Bubbles[i] = gameEntity;
		}
		UpdateBubbles(s);
	}

	private void HideBubbles(Ship s)
	{
		GameEntity[] bubbles = s.Bubbles;
		foreach (GameEntity b in bubbles)
		{
			if (b != null)
			{
				CleanupStep("bubble visual", () =>
				{
					b.SetVisibilityExcludeParents(visible: false);
				});
			}
		}
		foreach (SoundEvent bubbleSound in s.BubbleSounds)
		{
			try
			{
				if (bubbleSound.IsValid)
				{
					bubbleSound.Stop();
					bubbleSound.Release();
				}
			}
			catch
			{
			}
		}
		s.BubbleSounds.Clear();
	}

	private void PlayBubbleSound(Ship s, Vec3 p)
	{
		try
		{
			int eventIdFromString = SoundEvent.GetEventIdFromString("swsc/laat/bubble_fire");
			if (eventIdFromString < 0)
			{
				return;
			}
			SoundEvent soundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Scene);
			if (soundEvent != null && soundEvent.IsValid)
			{
				if (soundEvent.PlayInPosition(p))
				{
					s.BubbleSounds.Add(soundEvent);
				}
				else
				{
					soundEvent.Release();
				}
			}
		}
		catch (Exception ex)
		{
			Log("bubble audio: " + ex.Message);
		}
	}

	private bool BubbleInArc(Ship s, int i, Agent target)
	{
		float num = ((i == 0) ? 1f : (-1f));
		Vec3 v = target.GetChestGlobalPosition() - Point(s, num * 3.058523f, -3.4621632f, 2.418676f);
		float num2 = Vec3.DotProduct(v, s.Frame.rotation.s);
		float num3 = Vec3.DotProduct(v, s.Frame.rotation.f);
		float num4 = Vec3.DotProduct(v, s.Frame.rotation.u);
		double num5;
		for (num5 = Math.Atan2(num3, num2) - Math.Atan2(0.0001244, num * 1.42774f); num5 > Math.PI; num5 -= Math.PI * 2.0)
		{
		}
		for (; num5 < -Math.PI; num5 += Math.PI * 2.0)
		{
		}
		double num6 = Math.Atan2(num4, Math.Sqrt(num2 * num2 + num3 * num3)) * 180.0 / Math.PI;
		if (Math.Abs(num5) <= Math.PI / 6.0 && num6 >= -42.0)
		{
			return num6 <= 15.0;
		}
		return false;
	}

	private void UpdateBubbles(Ship s)
	{
		if (s.Bubbles[0] == null)
		{
			return;
		}
		float num = ClampBubble(time - s.BubbleClock, 0f, 0.1f);
		s.BubbleClock = time;
		for (int num2 = s.BubbleSounds.Count - 1; num2 >= 0; num2--)
		{
			SoundEvent soundEvent = s.BubbleSounds[num2];
			if (soundEvent == null || !soundEvent.IsValid || !soundEvent.IsPlaying())
			{
				if (soundEvent != null && soundEvent.IsValid)
				{
					soundEvent.Release();
				}
				s.BubbleSounds.RemoveAt(num2);
			}
		}
		for (int i = 0; i < 2; i++)
		{
			int num3 = ((i != 0) ? 2 : 0);
			float num4 = ((i == 0) ? 1f : (-1f));
			GameEntity gameEntity = s.Bubbles[i];
			if (gameEntity == null)
			{
				continue;
			}
			GunnerInput gunnerInput = s.Inputs[num3];
			Agent agent = s.Crew[num3];
			Agent agent2 = s.Targets[num3];
			Vec3 vec = Point(s, num4 * 3.058523f, -3.4621632f, 2.418676f);
			Vec3 vec2 = new Vec3(num4 * 1.42774f, 0.0001244f, -0.000829f);
			float num5 = (float)Math.Atan2(vec2.y, vec2.x);
			float num6 = (float)Math.Atan2(vec2.z, Math.Sqrt(vec2.x * vec2.x + vec2.y * vec2.y));
			float num7 = 0f;
			float num8 = 0f;
			bool flag = false;
			if (agent2 != null && agent2.IsActive())
			{
				Vec3 v = agent2.GetChestGlobalPosition() - vec;
				float num9 = Vec3.DotProduct(v, s.Frame.rotation.s);
				float num10 = Vec3.DotProduct(v, s.Frame.rotation.f);
				float num11 = Vec3.DotProduct(v, s.Frame.rotation.u);
				float num12 = (float)Math.Atan2(num10, num9) - num5;
				while ((double)num12 > Math.PI)
				{
					num12 -= 3.14159274f * 2f;
				}
				for (; (double)num12 < -Math.PI; num12 += 3.14159274f * 2f)
				{
				}
				float num13 = (float)Math.Atan2(num11, Math.Sqrt(num9 * num9 + num10 * num10));
				num7 = ClampBubble(num12, -3.14159274f / 6f, 3.14159274f / 6f);
				num8 = ClampBubble(num13, 3.14159274f * -7f / 30f, 3.14159274f / 12f) - num6;
				flag = Math.Abs(num12 - num7) < 0.04f && Math.Abs(num13 - (num8 + num6)) < 0.04f;
			}
			float num14 = num7;
			float num15 = num8;
			float num16 = 1f - (float)Math.Exp(-5f * num);
			s.BubbleYaw[i] += ClampBubble((num14 - s.BubbleYaw[i]) * num16, -0.87266463f * num, 0.87266463f * num);
			s.BubblePitch[i] += ClampBubble((num15 - s.BubblePitch[i]) * num16, 3.14159274f * -2f / 9f * num, 3.14159274f * 2f / 9f * num);
			num7 = s.BubbleYaw[i];
			num8 = s.BubblePitch[i];
			flag = flag && Math.Abs(num7 - num14) < 0.025f && Math.Abs(num8 - num15) < 0.025f;
			MatrixFrame frame = s.Frame;
			frame.origin = vec;
			Vec3 v2 = s.Frame.rotation.u;
			frame.rotation.RotateAboutAnArbitraryVector(in v2, num7);
			float num17 = num5 + num7;
			v2 = Vec3.CrossProduct(s.Frame.rotation.s * (float)Math.Cos(num17) + s.Frame.rotation.f * (float)Math.Sin(num17), s.Frame.rotation.u).NormalizedCopy();
			frame.rotation.RotateAboutAnArbitraryVector(in v2, num8);
			gameEntity.SetGlobalFrame(in frame, isTeleportation: false);
			if (gunnerInput != null && gunnerInput.Bubble)
			{
				Vec3 v3 = vec2;
				Vec3 vec3 = frame.TransformToParent(in v3);
				gunnerInput.BubbleMuzzle = vec3 + (gunnerInput.BubbleForward = (vec3 - vec).NormalizedCopy()) * 0.055f;
				gunnerInput.BubbleReady = flag && agent != null && agent.IsActive();
				if (agent != null && agent.IsActive())
				{
					agent.AgentVisuals.GetEntity().SetVisibilityExcludeParents(visible: false);
				}
				else
				{
					gameEntity.SetVisibilityExcludeParents(visible: false);
				}
			}
		}
	}

	private void UpdateShip(Ship s)
	{
		if (s.Released)
		{
			return;
		}
		UpdateBubbles(s);
		if (s.PendingLoss || s.Failed || s.Mount == null || !s.Mount.IsActive() || s.Pilot == null || !s.Pilot.IsActive() || s.Pilot.MountAgent != s.Mount)
		{
			if (s.Radio)
			{
				RadioDeparture(s);
				return;
			}
			s.Released = true;
			s.Engine.Stop();
			HideBubbles(s);
			for (int i = 0; i < CrewCount(s); i++)
			{
				Agent agent = s.Crew[i];
				GunnerInput gunnerInput = s.Inputs[i];
				if (gunnerInput == null || !gunnerInput.Restrained)
				{
					continue;
				}
				gunnerInput.Restrained = false;
				gunnerInput.AttackHeld = false;
				gunnerInput.Target = null;
				if (s.Stations[i] != null)
				{
					s.Stations[i].Release();
				}
				if (agent != null && agent.IsActive())
				{
					agent.SetMaximumSpeedLimit(-1f, isMultiplier: false);
					if (gunnerInput.Bubble)
					{
						agent.AgentVisuals.GetEntity().SetVisibilityExcludeParents(visible: true);
					}
				}
			}
			if (s.Visual != null)
			{
				s.Visual.SetVisibilityExcludeParents(visible: false);
			}
			if (s.Deck != null)
			{
				s.Deck.SetPhysicsState(isEnabled: false, setChildren: false);
			}
			if (s.Hull != null)
			{
				s.Hull.SetPhysicsState(isEnabled: false, setChildren: false);
			}
			if (!s.PendingLoss)
			{
				return;
			}
			Say("LAAT destroyed.");
			try
			{
				KillProxy(s.Cockpit, s.LastAttacker);
				KillProxy(s.Pilot, s.LastAttacker);
				KillProxy(s.Mount, s.LastAttacker);
				return;
			}
			catch (Exception ex)
			{
				Log("loss cleanup: " + ex);
				return;
			}
		}
		if (s.Pilot.AgentVisuals.GetEntity().GetVisibilityExcludeParents())
		{
			s.Pilot.AgentVisuals.GetEntity().SetVisibilityExcludeParents(visible: false);
		}
		if (s.Mount.AgentVisuals.GetEntity().GetVisibilityExcludeParents())
		{
			s.Mount.AgentVisuals.GetEntity().SetVisibilityExcludeParents(visible: false);
		}
		if (!s.Ready)
		{
			if (time >= s.SpawnAt)
			{
				SpawnCrew(s);
			}
			return;
		}
		if (s.Radio && time >= s.NextLog)
		{
			s.NextLog = time + 2f;
			Log("radio altitude=" + (s.Frame.origin.z - Mission.Scene.GetTerrainHeight(s.Frame.origin.AsVec2)) + " speed=" + s.Speed);
		}
		if (!s.Radio && time >= s.NextLog && time >= s.NextTick)
		{
			Log(string.Concat("anchor=", s.Frame.origin, " mount=", s.Mount.Position, " driftCorrections=", s.DriftCount, " flight=", s.FlightStarted));
		}
		for (int j = 0; j < CrewCount(s); j++)
		{
			Agent agent2 = s.Crew[j];
			if (agent2 == null || !agent2.IsActive())
			{
				if (s.Inputs[j] != null)
				{
					s.Inputs[j].AttackHeld = false;
				}
				continue;
			}
			CrewLayout.Point point = Seats(s)[j];
			Vec3 vec = Point(s, point.X, point.Y, 1.704f);
			Vec3 vec2 = agent2.Position - vec;
			s.AnchorError[j] = vec2.Length;
			if (!s.ScriptedCarry[j])
			{
				if (s.AnchorError[j] > 0.35f)
				{
					if (s.DriftSince[j] <= 0f)
					{
						s.DriftSince[j] = time;
					}
					else if (time - s.DriftSince[j] > 0.3f)
					{
						agent2.SetForceAttachedEntity(WeakGameEntity.Invalid);
						agent2.ClearTargetFrame();
						agent2.TeleportToPosition(vec);
						agent2.SetExcludedFromGravity(exclude: true, applyAverageGlobalVelocity: false);
						s.ScriptedCarry[j] = true;
						s.Recoveries[j]++;
						Log("carrier fallback " + j + " error=" + s.AnchorError[j]);
					}
				}
				else
				{
					s.DriftSince[j] = 0f;
				}
			}
			Agent agent3 = s.Targets[j];
			GunnerInput gunnerInput2 = s.Inputs[j];
			if (gunnerInput2 == null)
			{
				continue;
			}
			Agent.ActionCodeType currentActionType = agent2.GetCurrentActionType(0);
			if ((currentActionType == Agent.ActionCodeType.Fall || currentActionType == Agent.ActionCodeType.Jump || currentActionType == Agent.ActionCodeType.JumpStart || currentActionType == Agent.ActionCodeType.JumpEnd || currentActionType == Agent.ActionCodeType.JumpEndHard) && time >= s.NextPoseReset[j])
			{
				agent2.SetExcludedFromGravity(exclude: true, applyAverageGlobalVelocity: false);
				agent2.SetActionChannel(0, ActionIndexCache.Create("act_idle_unarmed_1"), ignorePriority: true, (AnimFlags)0uL);
				s.NextPoseReset[j] = time + 0.35f;
				Log("ship " + s.Pilot.Index + " gunner " + j + " corrected lower-body " + currentActionType);
			}
			bool num = s.Radio || (s.Pilot.Formation != null && s.Pilot.Formation.FiringOrder.OrderType == OrderType.HoldFire);
			if (agent3 != s.LosTarget[j] || time >= s.NextLos[j])
			{
				s.LosTarget[j] = agent3;
				s.NextLos[j] = time + 0.1f + (float)j * 0.009f;
				s.CachedLos[j] = agent3 != null && agent3.IsActive() && HasClearShot(agent2, agent3, muzzleCheck: false);
			}
			bool flag = !num && agent3 != null && agent3.IsActive() && s.CachedLos[j] && (!gunnerInput2.Bubble || gunnerInput2.BubbleReady);
			s.ClearShot[j] = flag;
			gunnerInput2.Target = (flag ? agent3 : null);
			MissionWeapon wieldedWeapon = agent2.WieldedWeapon;
			if (wieldedWeapon.IsEmpty)
			{
				gunnerInput2.AttackHeld = false;
				continue;
			}
			if (wieldedWeapon.Ammo <= 0)
			{
				gunnerInput2.Target = null;
				MissionWeapon missionWeapon = agent2.Equipment[EquipmentIndex.Weapon1];
				int num2 = ((!missionWeapon.IsEmpty) ? missionWeapon.Amount : 0);
				if (s.EmptySince[j] <= 0f)
				{
					s.EmptySince[j] = time;
				}
				gunnerInput2.AttackHeld = num2 > 0;
				if (num2 > 0 && time - s.EmptySince[j] > 4f)
				{
					int num3 = Math.Min(num2, wieldedWeapon.MaxAmmo);
					if (num3 > 0)
					{
						agent2.SetReloadAmmoInSlot(EquipmentIndex.WeaponItemBeginSlot, EquipmentIndex.Weapon1, (short)num3);
						int ammo = agent2.WieldedWeapon.Ammo;
						if (ammo > 0)
						{
							short amount = agent2.Equipment[EquipmentIndex.Weapon1].Amount;
							int num4 = Math.Max(0, num2 - ammo);
							if (amount > num4)
							{
								agent2.SetWeaponAmountInSlot(EquipmentIndex.Weapon1, (short)num4, enforcePrimaryItem: true);
							}
							agent2.SetActionChannel(1, ActionIndexCache.Create("act_swsc_paladin_test_lower"), ignorePriority: true, (AnimFlags)0uL);
							gunnerInput2.AttackHeld = false;
							s.NextTrigger[j] = time + 0.65f;
							Log("ship " + s.Pilot.Index + " gunner " + j + " recovered stalled reload, loaded=" + ammo + " reserve=" + agent2.Equipment[EquipmentIndex.Weapon1].Amount);
						}
					}
					s.EmptySince[j] = time;
				}
				s.Phase[j] = time;
				continue;
			}
			if (s.EmptySince[j] > 0f)
			{
				s.EmptySince[j] = 0f;
				gunnerInput2.AttackHeld = false;
				s.NextTrigger[j] = time + 0.25f;
			}
			if (!flag)
			{
				agent2.ResetLookAgent();
				if (gunnerInput2.AttackHeld && agent2.GetCurrentActionType(1) == Agent.ActionCodeType.ReadyRanged)
				{
					agent2.SetActionChannel(1, ActionIndexCache.Create("act_swsc_paladin_test_lower"), ignorePriority: true, (AnimFlags)0uL);
					s.Blocked[j]++;
				}
				gunnerInput2.AttackHeld = false;
				s.Phase[j] = time;
				continue;
			}
			Vec3 lookDirection = (agent3.GetChestGlobalPosition() - agent2.GetEyeGlobalPosition()).NormalizedCopy();
			Vec2 direction = lookDirection.AsVec2;
			if (direction.LengthSquared > 0.001f)
			{
				direction.Normalize();
				agent2.SetMovementDirection(in direction);
			}
			agent2.SetLookAgent(agent3);
			agent2.LookDirection = lookDirection;
			if (time >= s.NextTrigger[j])
			{
				if (!gunnerInput2.AttackHeld)
				{
					gunnerInput2.AttackHeld = true;
					s.Phase[j] = time;
				}
				else if (GunnerCycle.Release(flag, agent2.GetCurrentActionType(1) == Agent.ActionCodeType.ReadyRanged, time - s.Phase[j]))
				{
					gunnerInput2.AttackHeld = false;
					s.NextTrigger[j] = time + 0.65f;
				}
				else if (time - s.Phase[j] > 3.5f && agent2.GetCurrentActionType(1) != Agent.ActionCodeType.Reload)
				{
					agent2.SetActionChannel(1, ActionIndexCache.Create("act_swsc_paladin_test_lower"), ignorePriority: true, (AnimFlags)0uL);
					gunnerInput2.AttackHeld = false;
					s.NextTrigger[j] = time + 0.3f;
					s.Blocked[j]++;
				}
			}
		}
		if (s.Radio || time < s.NextTick)
		{
			return;
		}
		s.NextTick = time + 0.45f;
		bool flag2 = false;
		for (int k = 0; k < CrewCount(s); k++)
		{
			Agent agent4 = s.Crew[k];
			if (agent4 == null || !agent4.IsActive())
			{
				continue;
			}
			Agent agent5 = null;
			float num5 = 62500f;
			int num6 = 0;
			Vec3 vec3 = s.Frame.rotation.s * ((Seats(s)[k].X > 0f) ? 1f : (-1f));
			foreach (Agent agent6 in Mission.Agents)
			{
				if (agent6 == null || !agent6.IsActive() || !agent6.IsHuman || agent6.Team == null || agent4.Team == null || !agent4.Team.IsEnemyOf(agent6.Team))
				{
					continue;
				}
				num6++;
				Vec3 vec4 = agent6.Position - agent4.Position;
				float lengthSquared = vec4.LengthSquared;
				if (!(vec4.x * vec3.x + vec4.y * vec3.y <= 0f))
				{
					float num7 = lengthSquared;
					if (num7 < num5 && (!s.Inputs[k].Bubble || BubbleInArc(s, k, agent6)) && HasClearShot(agent4, agent6, muzzleCheck: false))
					{
						num5 = num7;
						agent5 = agent6;
					}
				}
			}
			if (agent5 != s.Targets[k])
			{
				s.Targets[k] = agent5;
				if (agent5 != null)
				{
					agent4.SetTargetAgent(agent5);
					agent4.ResetAiWaitBeforeShootFactor();
				}
			}
			if (agent4.GetPrimaryWieldedItemIndex() != EquipmentIndex.WeaponItemBeginSlot)
			{
				agent4.TryToWieldWeaponInSlot(EquipmentIndex.WeaponItemBeginSlot, Agent.WeaponWieldActionType.Instant, isWieldedOnSpawn: false);
			}
			if (flag2)
			{
				Log(string.Concat("ship ", s.Pilot.Index, " gunner ", k, " lower=", agent4.GetCurrentActionType(0), " reserve=", agent4.Equipment[EquipmentIndex.Weapon1].Amount, " pos=", agent4.Position, " target=", (agent5 == null) ? "none" : agent5.Index.ToString(), " enemies=", num6, " action=", agent4.GetCurrentActionType(1), " ammo=", agent4.WieldedWeapon.Ammo, " reload=", agent4.WieldedWeapon.ReloadPhase, " trigger=", s.Inputs[k].AttackHeld, " shots=", s.Shots[k], " recoveries=", s.Recoveries[k], " anchorError=", s.AnchorError[k], " parent=", agent4.IsAgentParentEntitySameAs(s.Deck), " scriptedCarry=", s.ScriptedCarry[k], " clearLOS=", s.ClearShot[k], " aimDot=", s.AimDot[k], " blocked=", s.Blocked[k]));
			}
		}
		if (flag2)
		{
			s.NextLog = time + 2f;
		}
	}

	private void ImproveTracer(Agent agent)
	{
		if (agent == null)
		{
			return;
		}
		try
		{
			MBReadOnlyList<Mission.Missile> missilesList = Mission.MissilesList;
			for (int num = missilesList.Count - 1; num >= 0; num--)
			{
				Mission.Missile missile = missilesList[num];
				if (missile.ShooterAgent == agent)
				{
					MissionWeapon weapon = missile.Weapon;
					MissionWeapon ammoWeapon = weapon.AmmoWeapon;
					if ((!ammoWeapon.IsEmpty && ammoWeapon.Item != null && ammoWeapon.Item.StringId == "swsc_test_red_bolts") || (!weapon.IsEmpty && weapon.Item != null && weapon.Item.StringId == "swsc_test_red_bolts"))
					{
						GameEntity entity = missile.Entity;
						if (!(entity == null))
						{
							entity.SetEnforcedMaximumLodLevel(0);
							entity.SetDoNotCheckVisibility(value: true);
						}
					}
					break;
				}
			}
		}
		catch (Exception ex)
		{
			Log("tracer visibility: " + ex.Message);
		}
	}

	public override void OnAgentShootMissile(Agent agent, EquipmentIndex weaponIndex, Vec3 position, Vec3 velocity, Mat3 orientation, bool hasRigidBody, int forcedMissileIndex)
	{
		base.OnAgentShootMissile(agent, weaponIndex, position, velocity, orientation, hasRigidBody, forcedMissileIndex);
		ImproveTracer(agent);
		foreach (Ship ship in ships)
		{
			for (int i = 0; i < CrewCount(ship); i++)
			{
				if (ship.Crew[i] == agent)
				{
					ship.Shots[i]++;
					ship.NextTrigger[i] = time + 0.65f;
					ship.Inputs[i].AttackHeld = false;
					if (ship.Inputs[i].Bubble)
					{
						PlayBubbleSound(ship, position);
					}
					Log(string.Concat("ship ", ship.Pilot.Index, " native shot gunner ", i, " count=", ship.Shots[i], " velocity=", velocity, " target=", (ship.Targets[i] == null) ? "none" : ship.Targets[i].Position.ToString(), " aimDot=", ship.AimDot[i]));
				}
			}
		}
	}

	public override void OnMissionResultReady(MissionResult result)
	{
		PrepareShutdown();
		base.OnMissionResultReady(result);
	}

	protected override void OnEndMission()
	{
		PrepareShutdown();
		base.OnEndMission();
	}

	public override void OnMissionTick(float dt)
	{
		base.OnMissionTick(dt);
		time += dt;
		if (disabled || Mission.Mode != MissionMode.Battle || Mission.MissionEnded || Mission.IsMissionEnding)
		{
			return;
		}
		try
		{
			try
			{
				RadioInput();
				UpdateRadioMarker();
				UpdateRadioHud();
			}
			catch (Exception ex)
			{
				radio.Finish();
				radioReadyAt = time + ((radioSettings == null) ? 30f : radioSettings.Cooldown);
				HideRadioMarker();
				RadioSay("Request failed: " + ex.Message);
				Log(ex.ToString());
			}
			if (queued.Count > 0)
			{
				Agent[] array = queued.ToArray();
				queued.Clear();
				Agent[] array2 = array;
				foreach (Agent agent in array2)
				{
					if (agent != null && agent.IsActive() && agent.MountAgent != null)
					{
						Attach(agent);
					}
					else if (agent != null && agent.IsActive())
					{
						queued.Add(agent);
					}
				}
			}
			foreach (Ship ship in ships)
			{
				UpdateShip(ship);
				RadioProgress(ship);
			}
		}
		catch (Exception ex2)
		{
			disabled = true;
			Log("Stopped: " + ex2.Message);
			Log(ex2.ToString());
		}
	}
}
