using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Source.Missions;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.GunshipTest;

public sealed class CommandDefenseMission : MissionLogic, IBattlePowerCalculationLogic, IMissionBehavior
{
	private class Flyby
	{
		public GameEntity Entity;

		public float Phase;

		public int Side;

		public float CrashAt;

		public bool Wreck;

		public GameEntity Bolt;

		public Vec3 Position;

		public Vec3 ShotStart;

		public Vec3 ShotEnd;

		public float ShotAt = -10f;
	}

	public const string Name = "SCCommandDefense";

	public const string SceneName = "Alderaan_battlemap_06";

	private const int Troopers = 45;

	private const int Jedi = 5;

	private const float HoverHeight = 2f;

	private readonly Action reward;

	private readonly Action finished;

	private readonly List<Agent> enemies = new List<Agent>();

	private readonly List<Agent> defenders = new List<Agent>();

	private readonly List<Vec3> posts = new List<Vec3>();

	private readonly List<Flyby> flybys = new List<Flyby>();

	private Team republic;

	private Team cis;

	private Agent player;

	private Agent carrier;

	private Agent cockpit;

	private Agent command;

	private Agent boss;

	private Agent bossMount;

	private GameEntity ship;

	private MatrixFrame shipFrame;

	private Vec2 commandXY;

	private Vec2 enemyXY;

	private Vec2 axis;

	private Vec2 side;

	private Vec2 hoverXY;

	private float elapsed;

	private float nextOrder;

	private float waveReady;

	private float endingAt;

	private int wave;

	private int spawnedDroids;

	private int startupStage;

	private int startupIndex;

	private int pendingDroids;

	private float nextStartup;

	private float nextDroid;

	private float nextAmmo;

	private readonly float defenderPower;

	private readonly float attackerPower;

	private static bool inputHookInstalled;

	private bool started;

	private bool terminal;

	private bool success;

	private bool rewarded;

	private CommandDefenseMission(Action reward, Action finished, float defenderPower, float attackerPower)
	{
		this.reward = reward;
		this.finished = finished;
		this.defenderPower = defenderPower;
		this.attackerPower = attackerPower;
	}

	public float GetTotalTeamPower(Team team)
	{
		if (team.Side != BattleSideEnum.Defender)
		{
			if (team.Side != BattleSideEnum.Attacker)
			{
				return 0f;
			}
			return attackerPower;
		}
		return defenderPower;
	}

	private static void InstallInputHook()
	{
		if (!inputHookInstalled)
		{
			MethodInfo methodInfo = AccessTools.Method(typeof(MissionMainAgentController), "ControlTick");
			if (methodInfo == null)
			{
				throw new InvalidOperationException("Passenger control hook unavailable.");
			}
			new Harmony("SeparatistCrisis.CommandDefense.Passenger").Patch(methodInfo, null, new HarmonyMethod(typeof(CommandDefenseMission), "AfterPassengerInput"));
			inputHookInstalled = true;
		}
	}

	public static void AfterPassengerInput()
	{
		(Mission.Current?.GetMissionBehavior<CommandDefenseMission>())?.LockPassengerInput();
	}

	private void LockPassengerInput()
	{
		if (player != null && player.IsActive() && carrier != null && player.MountAgent == carrier)
		{
			player.MovementInputVector = Vec2.Zero;
			player.MovementFlags &= ~Agent.MovementControlFlag.MoveMask;
			player.EventControlFlags &= ~(Agent.EventControlFlag.DoubleTapToDirectionMask | Agent.EventControlFlag.Dismount | Agent.EventControlFlag.Mount | Agent.EventControlFlag.Rear | Agent.EventControlFlag.Jump);
		}
	}

	public static void Open(Action reward, Action finished)
	{
		MissionInitializerRecord missionInitializerRecord = new MissionInitializerRecord("Alderaan_battlemap_06");
		missionInitializerRecord.PlayingInCampaignMode = false;
		missionInitializerRecord.DamageToFriendsMultiplier = 0f;
		missionInitializerRecord.DamageFromPlayerToFriendsMultiplier = 0f;
		MissionInitializerRecord rec = missionInitializerRecord;
		CharacterObject hero = CharacterObject.PlayerCharacter;
		CharacterObject clone = Troop("republic_clone_trooper");
		CharacterObject jedi = Troop("sc_jedi_consular");
		CharacterObject droid = Troop("separatist_b1_battle_droid");
		CustomBattleCombatant friendly = new CustomBattleCombatant(new TextObject("Republic Command"), clone.Culture, Hero.MainHero.Clan.Banner)
		{
			Side = BattleSideEnum.Defender
		};
		CustomBattleCombatant hostile = new CustomBattleCombatant(new TextObject("Droid Army"), droid.Culture, new Banner())
		{
			Side = BattleSideEnum.Attacker
		};
		CharacterObject pilot = Troop("swsc_clone_laat_cockpit");
		friendly.AddCharacter(hero, 1);
		friendly.AddCharacter(clone, 45);
		friendly.AddCharacter(jedi, 5);
		friendly.AddCharacter(pilot, 1);
		hostile.AddCharacter(droid, 201);
		friendly.SetGeneral(hero);
		hostile.SetGeneral(droid);
		MissionState.OpenNew("SCCommandDefense", rec, (Mission mission) => new MissionBehavior[11]
		{
			new MissionCombatantsLogic(new IBattleCombatant[2] { friendly, hostile }, friendly, friendly, hostile, Mission.MissionTeamAITypeEnum.NoTeamAI, isPlayerSergeant: false),
			new CasualtyHandler(),
			new MissionOptionsComponent(),
			new AgentHumanAILogic(),
			new CustomBattleAgentLogic(),
			new CommandDefenseMission(reward, finished, hero.GetPower() + clone.GetPower() * 45f + jedi.GetPower() * 5f + pilot.GetPower(), droid.GetPower() * 201f),
			ViewCreator.CreateMissionSingleplayerEscapeMenu(isIronmanMode: false),
			ViewCreator.CreateOptionsUIHandler(),
			ViewCreator.CreateMissionAgentStatusUIHandler(mission),
			ViewCreator.CreateMissionMainAgentEquipmentController(mission),
			ViewCreator.CreateSingleplayerMissionKillNotificationUIHandler()
		});
	}

	private static CharacterObject Troop(string id)
	{
		return MBObjectManager.Instance.GetObject<CharacterObject>(id) ?? throw new InvalidOperationException("Missing troop: " + id);
	}

	private static ItemObject Item(string id)
	{
		return MBObjectManager.Instance.GetObject<ItemObject>(id) ?? throw new InvalidOperationException("Missing item: " + id);
	}

	private void Say(string text)
	{
		InformationManager.DisplayMessage(new InformationMessage(text));
	}

	private Vec3 Ground(Vec2 xy)
	{
		return new Vec3(xy.x, xy.y, Mission.Scene.GetTerrainHeight(xy) + 0.12f);
	}

	private bool Valid(Vec2 xy)
	{
		if (!Mission.IsPositionInsideBoundaries(xy))
		{
			return false;
		}
		Vec3 position = Ground(xy);
		if (!float.IsNaN(position.z) && !float.IsInfinity(position.z))
		{
			return Mission.Scene.GetNavigationMeshForPosition(in position) != UIntPtr.Zero;
		}
		return false;
	}

	private Vec2 FindGround(Vec2 center, int seed, float radius = 45f)
	{
		if (Valid(center))
		{
			return center;
		}
		for (float num = 2f; num <= radius; num += 2f)
		{
			for (int i = 0; i < 16; i++)
			{
				float num2 = (float)(seed + i) * (3.14159274f / 8f);
				Vec2 vec = center + new Vec2((float)Math.Cos(num2), (float)Math.Sin(num2)) * num;
				if (Valid(vec))
				{
					return vec;
				}
			}
		}
		Vec2 vec2 = center;
		throw new InvalidOperationException("No navigable ground near " + vec2.ToString());
	}

	private Agent Spawn(CharacterObject troop, Team team, Equipment gear, Vec3 where, Vec2 direction, bool humanPlayer = false, bool assignFormation = true)
	{
		AgentBuildData agentBuildData = new AgentBuildData(new BasicBattleAgentOrigin(troop)).Team(team).Controller((!humanPlayer) ? AgentControllerType.AI : AgentControllerType.Player).Equipment(gear)
			.FixedEquipment(fixedEquipment: true)
			.InitialPosition(in where)
			.InitialDirection(in direction);
		if (!humanPlayer & assignFormation)
		{
			Formation formation = team.GetFormation((gear[EquipmentIndex.ArmorItemEndSlot].Item != null) ? FormationClass.Cavalry : FormationClass.Infantry);
			if (formation != null)
			{
				agentBuildData.Formation(formation);
			}
		}
		Agent agent = Mission.SpawnAgent(agentBuildData) ?? throw new InvalidOperationException("Could not spawn " + troop.StringId);
		agent.WieldInitialWeapons();
		return agent;
	}

	private static Equipment Gear(CharacterObject troop)
	{
		return new Equipment(troop.FirstBattleEquipment);
	}

	private GameEntity Visual(string mesh)
	{
		MetaMesh copy = MetaMesh.GetCopy(mesh, showErrors: true, mayReturnNull: true);
		if (copy == null)
		{
			throw new InvalidOperationException("Missing mission mesh " + mesh);
		}
		GameEntity gameEntity = GameEntity.CreateEmpty(Mission.Scene, isModifiableFromEditor: false, createPhysics: false, callScriptCallbacks: false);
		gameEntity.SetMobility(GameEntity.Mobility.Dynamic);
		gameEntity.AddMultiMesh(copy);
		return gameEntity;
	}

	private static MatrixFrame Frame(Vec3 pos, Vec2 heading)
	{
		MatrixFrame identity = MatrixFrame.Identity;
		identity.origin = pos;
		Vec2 vec = new Vec2(VehicleFacing.LocalForward(heading.x), VehicleFacing.LocalForward(heading.y));
		vec.Normalize();
		identity.rotation.f = new Vec3(vec.x, vec.y);
		identity.rotation.s = new Vec3(vec.y, 0f - vec.x);
		identity.rotation.u = new Vec3(0f, 0f, 1f);
		return identity;
	}

	public override void AfterStart()
	{
		nextStartup = 0.5f;
		Debug.Print("[SC Operation] Native battle startup complete; waiting for first mission ticks.");
	}

	private void AdvanceStartup()
	{
		nextStartup = elapsed + 0.15f;
		if (startupStage == 0)
		{
			InstallInputHook();
			republic = Mission.DefenderTeam;
			cis = Mission.AttackerTeam;
			if (republic == null || cis == null || Mission.PlayerTeam != republic)
			{
				throw new InvalidOperationException("Native mission teams not initialized.");
			}
			commandXY = FindGround(new Vec2(616.604f, 894.85f), 0);
			enemyXY = FindGround(new Vec2(795.774f, 884.745f), 2);
			axis = enemyXY - commandXY;
			axis.Normalize();
			side = new Vec2(0f - axis.y, axis.x);
			hoverXY = FindGround(commandXY - axis * 14f, 3);
			CharacterObject playerCharacter = CharacterObject.PlayerCharacter;
			Equipment equipment = Gear(playerCharacter);
			for (int i = 0; i < 4; i++)
			{
				equipment[(EquipmentIndex)i] = EquipmentElement.Invalid;
			}
			equipment[EquipmentIndex.ArmorItemEndSlot] = new EquipmentElement(Item("swsc_command_passenger_mount"));
			equipment[EquipmentIndex.HorseHarness] = EquipmentElement.Invalid;
			equipment[EquipmentIndex.WeaponItemBeginSlot] = new EquipmentElement(Item("swsc_gingy_z_6_cannon_sc_command"));
			equipment[EquipmentIndex.Weapon1] = new EquipmentElement(Item("sc_command_defense_bolts"));
			Vec2 xy = FindGround(hoverXY - axis * 3f, 4);
			player = Spawn(playerCharacter, republic, equipment, Ground(xy), axis, humanPlayer: true);
			if (Mission.MainAgent != player)
			{
				Mission.MainAgent = player;
			}
			player.SetMortalityState(Agent.MortalityState.Invulnerable);
			carrier = player.MountAgent;
			if (carrier == null)
			{
				throw new InvalidOperationException("Passenger carrier failed to spawn.");
			}
			carrier.SetMortalityState(Agent.MortalityState.Invulnerable);
			carrier.SetMaximumSpeedLimit(0f, isMultiplier: false);
			carrier.SetIsPhysicsForceClosed(isPhysicsForceClosed: true);
			carrier.SetExcludedFromGravity(exclude: true, applyAverageGlobalVelocity: false);
			carrier.AgentVisuals.GetEntity().SetVisibilityExcludeParents(visible: false);
			player.SetExcludedFromGravity(exclude: true, applyAverageGlobalVelocity: false);
			player.SetIsPhysicsForceClosed(isPhysicsForceClosed: true);
			LockPassengerInput();
			Debug.Print("[SC Operation] Player spawned on navigable ground.");
			startupStage++;
			nextStartup = elapsed + 0.5f;
		}
		else if (startupStage == 1)
		{
			Vec3 pos = Ground(hoverXY);
			pos.z += 2f;
			ship = Visual("sc_laat_v4_airframe");
			shipFrame = Frame(pos, axis);
			ship.SetGlobalFrame(in shipFrame);
			PlacePassenger();
			CharacterObject troop = Troop("swsc_clone_laat_cockpit");
			cockpit = Spawn(troop, republic, Gear(troop), Ground(hoverXY), axis, humanPlayer: false, assignFormation: false);
			cockpit.SetIsAIPaused(isPaused: true);
			cockpit.SetMaximumSpeedLimit(0f, isMultiplier: false);
			cockpit.SetIsPhysicsForceClosed(isPhysicsForceClosed: true);
			cockpit.SetExcludedFromGravity(exclude: true, applyAverageGlobalVelocity: false);
			cockpit.SetMortalityState(Agent.MortalityState.Invulnerable);
			MoveCockpit();
			cockpit.SetActionChannel(0, ActionIndexCache.Create("act_sit_1"), ignorePriority: true, (AnimFlags)0uL);
			Debug.Print("[SC Operation] Player boarded LAAT at low altitude.");
			startupStage++;
		}
		else if (startupStage == 2)
		{
			int num = Math.Min(startupIndex + 5, 50);
			while (startupIndex < num)
			{
				int num2 = startupIndex;
				Vec2 xy2 = FindGround(commandXY + side * (((float)(num2 % 10) - 4.5f) * 2.1f) - axis * ((float)(num2 / 10) * 2.4f), num2, 12f);
				CharacterObject troop2 = Troop((num2 < 45) ? "republic_clone_trooper" : "sc_jedi_consular");
				Agent agent = Spawn(troop2, republic, Gear(troop2), Ground(xy2), axis);
				defenders.Add(agent);
				posts.Add(Ground(xy2));
				Hold(agent, Ground(xy2), noAttack: false);
				if (num2 == 49)
				{
					command = agent;
				}
				startupIndex++;
			}
			if (startupIndex == 50)
			{
				Debug.Print("[SC Operation] All 50 defenders spawned.");
				startupIndex = 0;
				startupStage++;
			}
		}
		else if (startupStage == 3)
		{
			int num3 = startupIndex++;
			Flyby flyby = new Flyby
			{
				Entity = Visual((num3 < 3) ? "sc_laat_v4_airframe" : "swsc_sith_vehicle_visual"),
				Phase = (float)num3 * 1.0472f,
				Side = ((num3 < 3) ? 1 : (-1)),
				CrashAt = num3 switch
				{
					5 => 90f, 
					4 => 62f, 
					1 => 38f, 
					_ => float.MaxValue, 
				}
			};
			Vec2 xy3 = (commandXY + enemyXY) * 0.5f + axis * (float)Math.Cos(flyby.Phase) * 106f + side * (float)Math.Sin(flyby.Phase) * 78f;
			Vec3 vec = Ground(xy3);
			vec.z += 55f;
			MatrixFrame frame = Frame(vec, axis);
			flyby.Entity.SetGlobalFrame(in frame);
			flyby.Position = vec;
			flyby.Bolt = Visual((num3 < 3) ? "blaster_bolt_medium_blue" : "blaster_bolt_medium_red");
			flyby.Bolt.SetVisibilityExcludeParents(visible: false);
			flybys.Add(flyby);
			if (startupIndex == 6)
			{
				Debug.Print("[SC Operation] Flyby visuals initialized.");
				startupStage++;
			}
		}
		else
		{
			started = true;
			NextWave();
			Debug.Print("[SC Operation] Combat phase started.");
			Say("DEFEND REPUBLIC COMMAND | 45 clone troopers and 5 Jedi hold the line. Destroy the droid advance. Use V for full-auto if needed.");
		}
	}

	private Vec3 Seat(MatrixFrame f)
	{
		CrewLayout.Point point = CrewLayout.Slots[1];
		return f.origin + f.rotation.s * point.X + f.rotation.f * point.Y + f.rotation.u * point.Z;
	}

	private void PlacePassenger()
	{
		if (carrier == null || !carrier.IsActive() || player.MountAgent != carrier)
		{
			throw new InvalidOperationException("Passenger no longer mounted.");
		}
		Vec3 vec = Seat(shipFrame);
		if ((carrier.Position - vec).LengthSquared > 0.0004f)
		{
			carrier.TeleportToPosition(vec);
		}
		Vec2 direction = shipFrame.rotation.s.AsVec2;
		carrier.SetMovementDirection(in direction);
		LockPassengerInput();
	}

	private void MoveCockpit()
	{
		if (cockpit != null && cockpit.IsActive())
		{
			CrewLayout.Point point = VehicleProfile.CockpitSeat("swsc_clone_gunship_pilot");
			Vec3 vec = shipFrame.origin + shipFrame.rotation.s * point.X + shipFrame.rotation.f * point.Y + shipFrame.rotation.u * point.Z;
			if ((cockpit.Position - vec).LengthSquared > 0.0004f)
			{
				cockpit.TeleportToPosition(vec);
			}
			Vec2 direction = -shipFrame.rotation.f.AsVec2;
			cockpit.SetMovementDirection(in direction);
			cockpit.LookDirection = new Vec3(direction.x, direction.y);
		}
	}

	private void NextWave()
	{
		wave++;
		if (wave <= 4)
		{
			pendingDroids = 50;
			nextDroid = elapsed + 0.15f;
			Say("Droid wave " + wave + "/4 approaching.");
			return;
		}
		CharacterObject troop = Troop("sc_atst_pilot");
		CharacterObject troop2 = Troop("separatist_b1_battle_droid");
		Equipment equipment = Gear(troop2);
		Equipment equipment2 = Gear(troop);
		for (int i = 0; i < 4; i++)
		{
			equipment[(EquipmentIndex)i] = equipment2[(EquipmentIndex)i];
		}
		equipment[EquipmentIndex.ArmorItemEndSlot] = equipment2[EquipmentIndex.ArmorItemEndSlot];
		equipment[EquipmentIndex.HorseHarness] = equipment2[EquipmentIndex.HorseHarness];
		Vec2 xy = FindGround(enemyXY + axis * 8f, 5);
		boss = Spawn(troop2, cis, equipment, Ground(xy), -axis);
		bossMount = boss.MountAgent;
		if (bossMount == null)
		{
			throw new InvalidOperationException("AT-ST mount did not spawn.");
		}
		bossMount.BaseHealthLimit = 2200f;
		bossMount.HealthLimit = 2200f;
		bossMount.Health = 2200f;
		boss.BaseHealthLimit = 500f;
		boss.HealthLimit = 500f;
		boss.Health = 500f;
		enemies.Add(boss);
		Say("FINAL WAVE | AT-ST approaching! Gunship descending to the command line.");
	}

	private void SpawnDroidBatch()
	{
		if (pendingDroids <= 0 || elapsed < nextDroid)
		{
			return;
		}
		nextDroid = elapsed + 0.15f;
		CharacterObject troop = Troop("separatist_b1_battle_droid");
		for (int i = 0; i < 5; i++)
		{
			if (pendingDroids <= 0)
			{
				break;
			}
			int num = 50 - pendingDroids;
			Vec2 xy = FindGround(enemyXY + side * (((float)(num % 10) - 4.5f) * 2f) + axis * ((float)(num / 10) * 2.5f), num, 12f);
			Agent item = Spawn(troop, cis, Gear(troop), Ground(xy), -axis);
			enemies.Add(item);
			spawnedDroids++;
			pendingDroids--;
		}
		if (pendingDroids == 0)
		{
			Debug.Print("[SC Operation] Droid wave fully deployed: " + spawnedDroids);
			Say(spawnedDroids + "/200 droids deployed.");
		}
	}

	private void Hold(Agent a, Vec3 p, bool noAttack)
	{
		if (a != null && a.IsActive())
		{
			WorldPosition position = new WorldPosition(Mission.Scene, p);
			a.SetScriptedPosition(ref position, addHumanLikeDelay: false, noAttack ? (Agent.AIScriptedFrameFlags.NoAttack | Agent.AIScriptedFrameFlags.DoNotRun) : Agent.AIScriptedFrameFlags.None);
		}
	}

	public override void OnPreMissionTick(float dt)
	{
		if (!terminal)
		{
			LockPassengerInput();
		}
		if ((!started || terminal) && ship != null && carrier != null && carrier.IsActive() && player != null && player.IsActive() && player.MountAgent == carrier)
		{
			try
			{
				PlacePassenger();
				MoveCockpit();
			}
			catch (Exception ex)
			{
				Debug.Print("[SC Operation] carrier update: " + ex);
				Finish(won: false, "Passenger carrier failed.");
			}
		}
	}

	public override void OnMissionTick(float dt)
	{
		elapsed += dt;
		if (terminal)
		{
			if (elapsed >= endingAt)
			{
				Mission.EndMission();
			}
			return;
		}
		try
		{
			if (!started)
			{
				if (elapsed >= nextStartup)
				{
					AdvanceStartup();
				}
				return;
			}
			SpawnDroidBatch();
			FlyPlayer(dt);
			UpdateFlybys(dt);
			if (elapsed < nextOrder)
			{
				return;
			}
			nextOrder = elapsed + 0.5f;
			for (int i = 0; i < defenders.Count; i++)
			{
				Hold(defenders[i], posts[i], noAttack: false);
			}
			foreach (Agent enemy in enemies)
			{
				if (!enemy.IsActive())
				{
					continue;
				}
				Vec2 center = commandXY + side * (((float)(enemy.Index % 8) - 3.5f) * 2f) + axis * 4f;
				if ((enemy.Position.AsVec2 - commandXY).Length > 14f)
				{
					Hold(enemy, Ground(FindGround(center, enemy.Index, 14f)), wave <= 4);
					continue;
				}
				enemy.DisableScriptedMovement();
				if (command.IsActive())
				{
					enemy.SetTargetAgent(command);
				}
			}
			if (!command.IsActive())
			{
				Finish(won: false, "Command position lost.");
				return;
			}
			bool flag = enemies.Any((Agent a) => a.IsActive());
			if (wave == 5)
			{
				flag = (boss != null && boss.IsActive()) || (bossMount != null && bossMount.IsActive() && bossMount.Health > 1f);
			}
			if (flag || pendingDroids > 0)
			{
				waveReady = 0f;
				return;
			}
			if (waveReady == 0f)
			{
				waveReady = elapsed + 4f;
			}
			if (!(elapsed < waveReady))
			{
				if (wave == 5)
				{
					Finish(won: true, "Command secured. All droids and the AT-ST defeated.");
					return;
				}
				waveReady = 0f;
				NextWave();
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Operation] " + ex);
			Finish(won: false, "Operation aborted due to a mission error.");
		}
	}

	private void FlyPlayer(float dt)
	{
		if (player == null || !player.IsActive())
		{
			Finish(won: false, "Gunship crew lost.");
			return;
		}
		Vec2 xy;
		Vec2 heading;
		float num2;
		if (wave < 5)
		{
			float num = elapsed * 0.075f;
			xy = (commandXY + enemyXY) * 0.5f + axis * (float)Math.Cos(num) * 48f + side * (float)Math.Sin(num) * 49f;
			heading = axis * (0f - (float)Math.Sin(num)) + side * (float)Math.Cos(num);
			num2 = 38f;
		}
		else
		{
			xy = hoverXY;
			heading = -side;
			num2 = 2f;
		}
		Vec3 vec = Ground(xy);
		vec.z += num2;
		Vec3 vec2 = vec - shipFrame.origin;
		float num3 = ((wave == 5) ? 15f : 24f) * dt;
		Vec3 pos = ((vec2.Length <= num3) ? vec : (shipFrame.origin + vec2 * (num3 / vec2.Length)));
		shipFrame = Frame(pos, heading);
		ship.SetGlobalFrame(in shipFrame, isTeleportation: false);
		PlacePassenger();
		MoveCockpit();
		if (elapsed >= nextAmmo)
		{
			nextAmmo = elapsed + 0.25f;
			if (player.Equipment[EquipmentIndex.Weapon1].Amount < 350)
			{
				player.SetWeaponAmountInSlot(EquipmentIndex.Weapon1, 600, enforcePrimaryItem: true);
			}
		}
	}

	private void UpdateFlybys(float dt)
	{
		Vec2 vec = (commandXY + enemyXY) * 0.5f;
		foreach (Flyby s in flybys)
		{
			if (s.Wreck)
			{
				s.Bolt.SetVisibilityExcludeParents(visible: false);
				continue;
			}
			float num = elapsed * 0.14f * (float)s.Side + s.Phase;
			Vec2 xy = vec + axis * (float)Math.Cos(num) * 106f + side * (float)Math.Sin(num) * 78f;
			Vec2 heading = axis * ((0f - (float)Math.Sin(num)) * (float)s.Side) + side * ((float)Math.Cos(num) * (float)s.Side);
			float num2 = Math.Max(0f, elapsed - s.CrashAt);
			Vec3 p = Ground(xy);
			p.z += Math.Max(0.4f, 55f - num2 * 14f);
			MatrixFrame frame = Frame(p, heading);
			if (num2 > 0f)
			{
				frame.rotation.RotateAboutForward(Math.Min(1.48f, num2 * 0.4f));
			}
			s.Entity.SetGlobalFrame(in frame);
			s.Position = p;
			if (num2 >= 4f)
			{
				s.Wreck = true;
				Burst(s.Entity);
			}
			if (s.Wreck)
			{
				s.Bolt.SetVisibilityExcludeParents(visible: false);
				continue;
			}
			if (elapsed - s.ShotAt >= 1.4f + s.Phase * 0.1f)
			{
				Flyby flyby = (from other in flybys
					where other.Side != s.Side && !other.Wreck && other.Position.LengthSquared > 1f
					orderby (other.Position - p).LengthSquared
					select other).FirstOrDefault();
				if (flyby != null)
				{
					s.ShotAt = elapsed;
					s.ShotStart = p + new Vec3(0f, 0f, 1f);
					s.ShotEnd = flyby.Position + new Vec3(0f, 0f, 2f);
				}
			}
			float num3 = (elapsed - s.ShotAt) / 0.45f;
			if (num3 >= 0f && num3 < 1f)
			{
				Vec3 pos = s.ShotStart + (s.ShotEnd - s.ShotStart) * num3;
				Vec2 asVec = (s.ShotEnd - s.ShotStart).AsVec2;
				if (asVec.LengthSquared > 0.01f)
				{
					asVec.Normalize();
					MatrixFrame frame2 = Frame(pos, asVec);
					s.Bolt.SetGlobalFrame(in frame2);
					s.Bolt.SetVisibilityExcludeParents(visible: true);
				}
			}
			else
			{
				s.Bolt.SetVisibilityExcludeParents(visible: false);
			}
		}
	}

	private void Burst(GameEntity entity)
	{
		try
		{
			MatrixFrame boneLocalFrame = MatrixFrame.Identity;
			ParticleSystem.CreateParticleSystemAttachedToEntity("psys_game_sparkle_a", entity, ref boneLocalFrame);
			ParticleSystem.CreateParticleSystemAttachedToEntity("psys_smoke", entity, ref boneLocalFrame);
			ParticleSystem.CreateParticleSystemAttachedToEntity("psys_fire_vertical", entity, ref boneLocalFrame);
			int eventIdFromString = SoundEvent.GetEventIdFromString("event:/mission/combat/impact/burning_jar/default");
			if (eventIdFromString >= 0)
			{
				Mission.MakeSound(eventIdFromString, entity.GlobalPosition, soundCanBePredicted: false, isReliable: true, -1, -1);
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Operation] crash effect: " + ex.Message);
		}
	}

	private void Finish(bool won, string reason)
	{
		if (!terminal)
		{
			terminal = true;
			success = won;
			endingAt = elapsed + 4f;
			Say(reason);
		}
	}

	protected override void OnEndMission()
	{
		try
		{
			if (success && !rewarded)
			{
				rewarded = true;
				reward();
			}
		}
		finally
		{
			try
			{
				if (inputHookInstalled)
				{
					MethodInfo methodInfo = AccessTools.Method(typeof(MissionMainAgentController), "ControlTick");
					if (methodInfo != null)
					{
						new Harmony("SeparatistCrisis.CommandDefense.Passenger").Unpatch(methodInfo, HarmonyPatchType.Postfix, "SeparatistCrisis.CommandDefense.Passenger");
					}
					inputHookInstalled = false;
				}
			}
			finally
			{
				player = (carrier = (cockpit = null));
				ship = null;
				flybys.Clear();
				finished();
			}
		}
	}
}
