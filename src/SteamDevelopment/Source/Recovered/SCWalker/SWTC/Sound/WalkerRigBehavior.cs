using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.ScreenSystem;

namespace SWTC.Sound;

public class WalkerRigBehavior : MissionBehavior
{
	private class Rig
	{
		public float PrevPhase;

		public float Jolt = 99f;

		public float SwayCur;

		public float SwayWant;

		public float CabPitch;

		public float CabRoll;

		public float AccelS;

		public float PrevSpeed;

		public float CapNow;

		public float CapSet = -1f;

		public float TopSpeed;

		public float WinT;

		public float AliveT;

		public float CorpseT;

		public float CorpseCheckT;

		public float HideT;

		public int Steps;

		public int WinSteps;

		public int CorpseSeen;

		public int ArmHits;

		public bool HealthChecked;

		public Agent AimAgent;

		public float AimNoteT = -99f;

		public float HeadWaitStart = -1f;

		public int AimKind;

		public float WinDist;

		public float LimitRead = -2f;

		public int WinFrames;

		public int WinOverwrites;

		public int HeadWaits;

		public int OffAxis;

		public int GunDrawN;

		public SoundEvent ESnd;

		public SoundEvent EOld;

		public SoundEvent TSnd;

		public float EOldT;

		public float EBandAge;

		public float ERiderless;

		public float EPrevYaw;

		public int EBand = -1;

		public int EErr;

		public bool ENear;

		public bool EHeld;

		public bool EStarted;

		public bool EHasYaw;

		public bool EDropped;

		public float BobT;

		public float BobPh;

		public float Bank;

		public float HPitch;

		public float SideYaw;

		public float SidePitch;

		public float HvWinT;

		public float HvWinDist;

		public float HvLiftZ;

		public float StandT;

		public object GCopy;

		public object GVis;

		public Agent GOf;

		public Vec3 GPelvis;

		public bool GCal;

		public bool HvLogged;

		public float GCalT;

		public bool Scripted;

		public Agent StandRider;

		public int StandState = -1;

		public int TurnLogs;

		public int HvTurns;

		public int HvSide;

		public float HvYawMin;

		public float HvYawMax;

		public WalkerDef D;

		public Agent Mount;

		public Agent Rider;

		public GameEntity Root;

		public GameEntity[] P;

		public St State;

		public float StateT;

		public float[] Pose;

		public float[] Tmp;

		public float[] Snap;

		public float BlendT;

		public float BlendLen;

		public string Mode = "idle";

		public float Phase;

		public float IdleT;

		public float Yaw;

		public float Pitch;

		public float Roll;

		public float AimYaw;

		public float AimPitch;

		public float Speed;

		public float YawRate;

		public Vec3 LastPos;

		public bool HasPos;

		public object Copy;

		public object CopyVis;

		public Agent CopyOf;

		public Vec3 CopyPelvis;

		public bool CopyCal;

		public float CopyCalT;

		public bool MountHidden;

		public bool RiderHidden;

		public float HideCheckT;

		public int Skip;

		public MatrixFrame RootFrame;

		public bool HasFrame;

		public bool SpeedCapped;
	}

	private enum St
	{
		Alive,
		Dead,
		Gone
	}

	private static readonly Dictionary<string, float> _origAdder = new Dictionary<string, float>();

	private readonly HashSet<string> _adderSet = new HashSet<string>();

	private FieldInfo _camField;

	private FieldInfo _shakeField;

	private bool _camLooked;

	private bool _shakeLooked;

	private bool _camSet;

	private bool _camLogged;

	private int _gaitLog = 60;

	private int _armLog = 40;

	private int _sFootfalls;

	private int _sRehidden;

	private int _sArmHits;

	private int _sCrewMoved;

	private int _sShakes;

	private float _gaitSummaryT = 15f;

	private int _statLog = 400;

	private bool _engOn = true;

	private bool _engRead;

	private int _engMax = 8;

	private int _engLog = 60;

	private float _engCapT;

	private float _engSumNext = 30f;

	private float _engStartBudget = 2f;

	private float _engBudgetT;

	private int _eStarts;

	private int _eStops;

	private int _eSwitches;

	private int _eHeld;

	private int _eRestarts;

	private int _eStartSnd;

	private int _eStopSnd;

	private int _eTurret;

	private int _eErrors;

	private int _eDistLogged;

	private int _hvLog = 300;

	private int _sHvBuilt;

	private int _sGunners;

	private int _sGunnerFail;

	private int _sSide;

	private int _sAuto;

	private int _sStandBack;

	private int _sStandHold;

	private int _sStandFree;

	private int _sStandFail;

	private float _hvSummaryT = 30f;

	private bool _standBroken;

	private readonly MBList<Agent> _hvNear = new MBList<Agent>();

	private static WalkerRigBehavior _current;

	private readonly Feature _f;

	private readonly Settings _s;

	private readonly List<WalkerDef> _defs = new List<WalkerDef>();

	private readonly List<Rig> _rigs = new List<Rig>();

	private readonly Dictionary<Agent, Rig> _byMount = new Dictionary<Agent, Rig>();

	private readonly HashSet<Agent> _notWalker = new HashSet<Agent>();

	private bool _loaded;

	private bool _enabled = true;

	private bool _hierarchy = true;

	private bool _debug;

	private float _time;

	private float _scanT;

	private float _lodNear = 40f;

	private float _lodMid = 100f;

	private float _lodCull = 300f;

	private float _nextSummary = 30f;

	private int _logLeft = 400;

	private int _sBuilt;

	private int _sCopies;

	private int _sCopyFail;

	private int _sDeaths;

	private int _sCal;

	private int _sRiderKilled;

	private int _sDismounted;

	private readonly List<string> _missing = new List<string>();

	public override MissionBehaviorType BehaviorType => MissionBehaviorType.Other;

	private static string F1(float v)
	{
		return v.ToString("0.0", CultureInfo.InvariantCulture);
	}

	private static string[] List(string s)
	{
		List<string> list = new List<string>();
		if (s != null)
		{
			string[] array = s.Split(new char[1] { ',' });
			foreach (string text in array)
			{
				if (text.Trim().Length > 0)
				{
					list.Add(text.Trim());
				}
			}
		}
		return list.ToArray();
	}

	private static int Snd(string name)
	{
		if (string.IsNullOrEmpty(name) || name == "-")
		{
			return -1;
		}
		try
		{
			return SoundEvent.GetEventIdFromString(name);
		}
		catch (Exception)
		{
			return -1;
		}
	}

	private void GaitLoad(Settings s, string k, WalkerDef d)
	{
		AtstHooks.Size = SizeOfMount;
		AtstHooks.Armour = ArmourOf;
		AtstHooks.Target = NoteTargetOf;
		AtstHooks.Head = HeadOnOf;
		d.AimTarget = s.Str(k + "aim_follow", "look").Trim().ToLowerInvariant() == "target";
		d.AimSettle = Math.Max(0.5f, s.F(k + "aim_settle", 8f)) * 3.14159274f / 180f;
		d.AimWaitMax = Math.Max(0f, s.F(k + "aim_wait_max", d.AimWaitMax));
		d.HoldCap = s.B(k + "hold_cap", def: false);
		List<int> list = new List<int>();
		string[] array = List(s.Str(k + "yaw_offset_parts", ""));
		foreach (string text in array)
		{
			int num = d.Anim.Part(text);
			if (num >= 0)
			{
				list.Add(num);
				continue;
			}
			_f.Log("WARN walker '" + d.Id + "': yaw_offset_parts names '" + text + "', not a part of the table");
		}
		d.OffsetParts = list.ToArray();
		d.OffsetAll = d.OffsetParts.Length == 0;
		d.CabinPart = d.Anim.Part(s.Str(k + "cabin_part", "head"));
		d.GunPart = d.Anim.Part(s.Str(k + "gun_part", "aim_mouthpivot"));
		d.Size = WkMath.Clamp(s.F(k + "size", 1f), 0.3f, 4f);
		d.ProbeFront *= d.Size;
		d.ProbeSide *= d.Size;
		d.StepDip = s.F(k + "step_dip", 0f);
		d.StepNod = s.F(k + "cabin_nod", 0f);
		d.BodySway = s.F(k + "body_sway", 0f);
		d.CabinLag = s.F(k + "cabin_lag", 0f);
		d.Accel = s.F(k + "accel", 0f);
		d.StartSpeed = Math.Max(0.2f, s.F(k + "start_speed", d.StartSpeed));
		d.StepShake = s.F(k + "step_shake", 0f);
		d.ShakeRange = s.F(k + "shake_range", d.ShakeRange) * d.Size;
		d.StepSound = Snd(s.Str(k + "step_sound", "-"));
		d.LiftSound = Snd(s.Str(k + "lift_sound", "-"));
		d.FallSound = Snd(s.Str(k + "fall_sound", "-"));
		d.CamBack = s.F(k + "camera_back", 0f);
		d.CamUp = s.F(k + "camera_up", 0f);
		d.CamBaseHeight = s.F(k + "camera_base_height", d.CamBaseHeight);
		d.Health = s.F(k + "health", 0f);
		d.ArmSmall = WkMath.Clamp(s.F(k + "armour_small", 1f), 0f, 1f);
		d.ArmHeavy = WkMath.Clamp(s.F(k + "armour_heavy", 1f), 0f, 1f);
		d.ArmRocket = WkMath.Clamp(s.F(k + "armour_rocket", 1f), 0f, 1f);
		d.HeavyIds = List(s.Str(k + "heavy_ids", ""));
		d.RocketIds = List(s.Str(k + "rocket_ids", ""));
		d.Armour = d.ArmSmall < 1f || d.ArmHeavy < 1f || d.ArmRocket < 1f;
		d.CrewProtect = s.B(k + "crew_protect", def: false);
		d.CorpseHide = s.B(k + "corpse_hide", def: false);
		d.KeepHidden = s.B(k + "keep_mount_hidden", def: false);
		List<int> list2 = new List<int>();
		List<float[]> list3 = new List<float[]>();
		List<float[]> list4 = new List<float[]>();
		WkClip wkClip = d.Anim.Clips["walk"];
		int num2 = d.Anim.Parts.Length;
		array = List(s.Str(k + "feet", ""));
		foreach (string text2 in array)
		{
			int num3 = d.Anim.Part(text2);
			if (num3 < 0 || wkClip.Count < 4)
			{
				_f.Log("WARN walker '" + d.Id + "': foot part '" + text2 + "' not in the table - no footfalls for it");
				continue;
			}
			int num4 = wkClip.Count - 1;
			float num5 = float.MaxValue;
			float num6 = float.MinValue;
			for (int j = 0; j < num4; j++)
			{
				float val = wkClip.Data[(j * num2 + num3) * 7 + 6];
				num5 = Math.Min(num5, val);
				num6 = Math.Max(num6, val);
			}
			float num7 = num5 + 0.05f * (num6 - num5) + 0.01f;
			List<float> list5 = new List<float>();
			List<float> list6 = new List<float>();
			for (int l = 0; l < num4; l++)
			{
				float num8 = wkClip.Data[((l + num4 - 1) % num4 * num2 + num3) * 7 + 6];
				float num9 = wkClip.Data[(l * num2 + num3) * 7 + 6];
				if (num8 > num7 && num9 <= num7)
				{
					list5.Add((float)l / (float)num4);
				}
				else if (num8 <= num7 && num9 > num7)
				{
					list6.Add((float)l / (float)num4);
				}
			}
			list2.Add(num3);
			list3.Add(list5.ToArray());
			list4.Add(list6.ToArray());
		}
		d.Feet = list2.ToArray();
		d.Land = list3.ToArray();
		d.Lift = list4.ToArray();
		d.Gait = d.Feet.Length != 0 && (d.StepDip != 0f || d.StepNod != 0f || d.BodySway != 0f || d.StepSound >= 0 || d.LiftSound >= 0 || d.StepShake > 0f);
		d.Cabin = d.Anim.Group("aim_yaw");
		d.CabinPivot = d.Anim.Part(s.Str(k + "cabin_pivot", "neck"));
		GunDrawLoad(s, k, d);
		BoltLoad(s, k, d);
		if (!d.GunDraw && d.OffsetAll && !d.AimTarget && !d.HoldCap && d.Size == 1f && !d.Gait && d.CabinLag == 0f && !(d.Accel > 0f) && !d.Armour && !(d.Health > 0f) && d.CamBack == 0f && d.CamUp == 0f && !d.CorpseHide && !d.KeepHidden && !d.CrewProtect)
		{
			return;
		}
		string text3 = "";
		for (int m = 0; m < d.Feet.Length; m++)
		{
			text3 = text3 + ((m > 0) ? ", " : "") + d.Anim.Parts[d.Feet[m]] + " lands";
			float[] array2 = d.Land[m];
			foreach (float num10 in array2)
			{
				text3 = text3 + " " + num10.ToString("0.00", CultureInfo.InvariantCulture);
			}
			text3 += " lifts";
			array2 = d.Lift[m];
			foreach (float num11 in array2)
			{
				text3 = text3 + " " + num11.ToString("0.00", CultureInfo.InvariantCulture);
			}
		}
		_f.Log("atst_v3 walker '" + d.Id + "': size " + F2(d.Size) + " (stride " + F2(d.Anim.V("stride", 3f) * d.Size) + " m, probes " + F2(d.ProbeFront) + "/" + F2(d.ProbeSide) + ") | gait " + (d.Gait ? ("on: " + text3 + " | dip " + F2(d.StepDip) + " nod " + F2(d.StepNod) + " sway " + F2(d.BodySway)) : "off") + " lag " + F2(d.CabinLag) + " | accel " + F2(d.Accel) + " from " + F2(d.StartSpeed) + " to " + F2(d.MaxSpeed) + " m/s, turn " + F2(d.TurnRate) + " rad/s | sounds step " + d.StepSound + " lift " + d.LiftSound + " fall " + d.FallSound + " | shake " + F2(d.StepShake) + " in " + F1(d.ShakeRange) + " m | health " + ((d.Health > 0f) ? F1(d.Health) : "engine") + ", armour small x" + F2(d.ArmSmall) + " heavy x" + F2(d.ArmHeavy) + " rocket x" + F2(d.ArmRocket) + (d.CrewProtect ? ", crew protected" : "") + " | camera back +" + F2(d.CamBack * d.Size) + " m up +" + F2(d.CamBaseHeight * (d.Size - 1f) + d.CamUp * d.Size) + " m | corpse hide " + (d.CorpseHide ? "on" : "off") + ", keep mount hidden " + (d.KeepHidden ? "on" : "off") + " | fix1: AI head follows " + (d.AimTarget ? ("the gun's target (settle " + F1(d.AimSettle * 180f / 3.14159274f) + " deg, wait max " + F1(d.AimWaitMax) + " s)") : "the pilot's look (old)") + ", hold cap " + (d.HoldCap ? "every frame for AI pilots" : "off") + " | fix2: aim_yaw_offset " + F1(d.Anim.V("aim_yaw_offset", 0f) * 180f / 3.14159274f) + " deg on " + (d.OffsetAll ? "the whole aim_yaw group (old)" : (d.OffsetParts.Length + " part(s) only: " + PartNames(d, d.OffsetParts))));
	}

	private float SizeOfMount(Agent mount)
	{
		if (mount != null && _byMount.TryGetValue(mount, out var value))
		{
			return value.D.Size;
		}
		return 1f;
	}

	private void GaitBuild(Rig r)
	{
		WalkerDef d = r.D;
		Agent mount = r.Mount;
		r.PrevPhase = r.Phase;
		if (d.Health > 0f)
		{
			try
			{
				mount.BaseHealthLimit = d.Health;
				mount.HealthLimit = d.Health;
				mount.Health = d.Health;
			}
			catch (Exception ex)
			{
				Log("health not set: " + ex.Message);
			}
		}
		if (d.Accel > 0f && d.MaxSpeed > 0f)
		{
			r.CapNow = Math.Min(d.MaxSpeed, d.StartSpeed);
			SetCap(r);
		}
		if (d.CamUp != 0f || d.CamBack != 0f)
		{
			CameraHeight(r);
		}
	}

	private void SetCap(Rig r)
	{
		if (Math.Abs(r.CapNow - r.CapSet) < 0.05f)
		{
			return;
		}
		try
		{
			r.Mount.SetMaximumSpeedLimit(r.CapNow, isMultiplier: false);
			r.CapSet = r.CapNow;
			r.SpeedCapped = true;
		}
		catch (Exception)
		{
			r.CapSet = r.CapNow;
		}
	}

	private void CameraHeight(Rig r)
	{
		Monster monster = null;
		try
		{
			monster = r.Mount.Monster;
		}
		catch (Exception)
		{
		}
		if (monster == null || _adderSet.Contains(monster.StringId))
		{
			return;
		}
		PropertyInfo property = typeof(Monster).GetProperty("RiderCameraHeightAdder", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		MethodInfo methodInfo = ((property != null) ? property.GetSetMethod(nonPublic: true) : null);
		if (methodInfo == null)
		{
			_f.Log("WARN camera height: Monster.RiderCameraHeightAdder has no setter - height unchanged");
			_adderSet.Add(monster.StringId);
			return;
		}
		if (!_origAdder.TryGetValue(monster.StringId, out var value))
		{
			value = monster.RiderCameraHeightAdder;
			_origAdder[monster.StringId] = value;
		}
		float num = 1f;
		try
		{
			num = Math.Max(0.1f, r.Mount.AgentScale);
		}
		catch (Exception)
		{
		}
		float num2 = r.D.CamBaseHeight * (r.D.Size - 1f) + r.D.CamUp * r.D.Size;
		methodInfo.Invoke(monster, new object[1] { value + num2 / num });
		_adderSet.Add(monster.StringId);
		float v = (monster.RiderCameraHeightAdder + monster.BodyCapsulePoint1.z + monster.BodyCapsuleRadius) * num + 1.1f;
		_f.Log("camera height for '" + r.D.Id + "' (Monster " + monster.StringId + "): rider_camera_height_adder " + F2(value) + " -> " + F2(monster.RiderCameraHeightAdder) + " (+" + F2(num2) + " m) | third-person target about " + F2(v) + " m above the feet (stock " + F2((value + monster.BodyCapsulePoint1.z + monster.BodyCapsuleRadius) * num + 1.1f) + ")");
	}

	private void GaitRoot(Rig r, float dt, bool alive, ref Mat3 rootM, ref Vec3 pos)
	{
		WalkerDef d = r.D;
		if (r.State == St.Dead)
		{
			CorpseWatch(r, dt);
		}
		else
		{
			if (!alive)
			{
				return;
			}
			r.AliveT += dt;
			if (d.Health > 0f && !r.HealthChecked && r.AliveT > 0.5f)
			{
				r.HealthChecked = true;
				try
				{
					if (Math.Abs(r.Mount.HealthLimit - d.Health) > 0.5f && r.Mount.Health >= r.Mount.HealthLimit - 0.5f)
					{
						r.Mount.BaseHealthLimit = d.Health;
						r.Mount.HealthLimit = d.Health;
						r.Mount.Health = d.Health;
						Log("health of walker agent " + r.Mount.Index + " set again to " + F1(d.Health) + " (the engine had changed it)");
					}
				}
				catch (Exception)
				{
				}
				if (_armLog > 0)
				{
					_armLog--;
					try
					{
						_f.Log("armour: walker '" + d.Id + "' agent " + r.Mount.Index + " health " + F1(r.Mount.Health) + " / " + F1(r.Mount.HealthLimit));
					}
					catch (Exception)
					{
					}
				}
			}
			if (d.KeepHidden && d.HideMount && r.MountHidden)
			{
				r.HideT -= dt;
				if (r.HideT <= 0f)
				{
					r.HideT = 0.5f;
					if (VisibleNow(r.Mount))
					{
						WkRefl.SetVisible(r.Mount, v: false);
						_sRehidden++;
						if (_gaitLog > 0)
						{
							_gaitLog--;
							_f.Log("walker '" + d.Id + "' agent " + r.Mount.Index + ": living mount was visible again - hidden");
						}
					}
				}
			}
			bool flag = IsPlayers(r);
			if (d.Accel > 0f && d.MaxSpeed > 0f)
			{
				if (r.Speed >= r.CapNow - 0.35f)
				{
					r.CapNow = Math.Min(d.MaxSpeed, r.CapNow + d.Accel * dt);
				}
				else if (r.Speed < r.CapNow - 1f)
				{
					r.CapNow = Math.Max(Math.Min(d.MaxSpeed, d.StartSpeed), r.Speed + 0.6f);
				}
				if (!d.HoldCap | flag)
				{
					SetCap(r);
				}
			}
			if (d.HoldCap && !flag && d.MaxSpeed > 0f)
			{
				float num = ((d.Accel > 0f) ? r.CapNow : d.MaxSpeed);
				try
				{
					float num2 = (r.LimitRead = r.Mount.GetMaximumSpeedLimit());
					if (r.CapSet > 0f && Math.Abs(num2 - r.CapSet) > 0.05f)
					{
						r.WinOverwrites++;
					}
					r.Mount.SetMaximumSpeedLimit(num, isMultiplier: false);
					r.CapSet = num;
					r.SpeedCapped = true;
				}
				catch (Exception)
				{
				}
			}
			r.WinFrames++;
			r.WinDist += r.Speed * dt;
			float num3 = (r.Speed - r.PrevSpeed) / Math.Max(0.001f, dt);
			r.PrevSpeed = r.Speed;
			r.AccelS += (num3 - r.AccelS) * Math.Min(1f, dt * 4f);
			float num4 = ((d.CabinLag != 0f) ? WkMath.Clamp((0f - d.CabinLag) * r.AccelS, -0.08f, 0.08f) : 0f);
			if (d.Gait && r.Mode == "walk")
			{
				for (int i = 0; i < d.Feet.Length; i++)
				{
					for (int j = 0; j < d.Land[i].Length; j++)
					{
						if (Crossed(r.PrevPhase, r.Phase, d.Land[i][j]))
						{
							Footfall(r, i, land: true);
						}
					}
					for (int k = 0; k < d.Lift[i].Length; k++)
					{
						if (Crossed(r.PrevPhase, r.Phase, d.Lift[i][k]))
						{
							Footfall(r, i, land: false);
						}
					}
				}
			}
			r.PrevPhase = r.Phase;
			r.Jolt += dt;
			float num5 = ((r.Jolt < 0.06f) ? (r.Jolt / 0.06f) : ((float)Math.Exp((0f - (r.Jolt - 0.06f)) / 0.18f)));
			if (r.Jolt > 1.5f)
			{
				num5 = 0f;
			}
			float num6 = Math.Min(1f, r.Speed / Math.Max(0.5f, (d.MaxSpeed > 0f) ? d.MaxSpeed : 3f));
			r.SwayCur += (r.SwayWant * num6 - r.SwayCur) * Math.Min(1f, dt * 3f);
			r.CabPitch = num4 + d.StepNod * num5 * num6;
			r.CabRoll = r.SwayCur * 0.5f;
			if (d.StepDip != 0f)
			{
				pos.z -= d.StepDip * d.Size * num5 * num6;
			}
			if (d.BodySway != 0f)
			{
				rootM = WkMath.Mul(rootM, WkMath.Axis(WkMath.Y, r.SwayCur));
			}
			r.TopSpeed = Math.Max(r.TopSpeed, r.Speed);
			r.WinT += dt;
			if (!(r.WinT >= 10f))
			{
				return;
			}
			if (_statLog > 0 && (d.Gait || d.Accel > 0f || d.AimTarget || d.HoldCap))
			{
				_statLog--;
				string text;
				if (r.AimKind != 0)
				{
					if (r.AimKind != 1)
					{
						text = ((r.AimKind == 2) ? ("gun target " + ((r.AimAgent != null) ? (r.AimAgent.Name + "#" + r.AimAgent.Index) : "?")) : "forward (no target)");
					}
					else
					{
						text = "pilot look (aim_follow = look)";
					}
				}
				else
				{
					text = "player look";
				}
				_f.Log("stat '" + d.Id + "' agent " + r.Mount.Index + (flag ? " (player)" : " (AI)") + " last 10 s: speed avg " + F2(r.WinDist / Math.Max(0.1f, r.WinT)) + " top " + F2(r.TopSpeed) + " m/s | cap " + F2((r.CapNow > 0f) ? r.CapNow : d.MaxSpeed) + " (max " + F2(d.MaxSpeed) + ")" + ((d.HoldCap && !flag) ? (", mount limit read back " + F2(r.LimitRead) + ", overwritten by the AI in " + r.WinOverwrites + " of " + r.WinFrames + " frames") : "") + " | footfalls " + r.WinSteps + " | head yaw " + F1(r.AimYaw * 180f / 3.14159274f) + " deg vs body (max " + F1(d.AimYawMax * 180f / 3.14159274f) + "), aim source " + text + " | AI gun waited for the head " + r.HeadWaits + "x, fired off-axis " + r.OffAxis + "x | " + DrawnAngles(r));
			}
			r.WinT = 0f;
			r.TopSpeed = 0f;
			r.WinSteps = 0;
			r.WinDist = 0f;
			r.WinFrames = 0;
			r.WinOverwrites = 0;
			r.HeadWaits = 0;
			r.OffAxis = 0;
		}
	}

	private static bool Crossed(float a, float b, float u)
	{
		if (a == b)
		{
			return false;
		}
		return Math.Floor(a - u) != Math.Floor(b - u);
	}

	private bool IsPlayers(Rig r)
	{
		try
		{
			Agent mainAgent = Mission.MainAgent;
			return mainAgent != null && mainAgent.MountAgent == r.Mount;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private void Footfall(Rig r, int foot, bool land)
	{
		WalkerDef d = r.D;
		int num = d.Feet[foot];
		Vec3 local = PartFrame(r, num).origin * d.Size;
		Vec3 vec = (r.HasFrame ? WkMath.ToWorld(r.RootFrame, local) : r.Mount.Position);
		if (land)
		{
			r.Jolt = 0f;
			r.Steps++;
			r.WinSteps++;
			_sFootfalls++;
			r.SwayWant = ((local.x >= 0f) ? 1f : (-1f)) * d.BodySway;
			if (d.StepSound >= 0)
			{
				try
				{
					Mission.MakeSound(d.StepSound, vec, soundCanBePredicted: false, isReliable: true, -1, -1);
				}
				catch (Exception)
				{
				}
			}
			if (d.StepShake > 0.25f)
			{
				StepShake(r, vec);
			}
			if (_gaitLog > 0 && r.Steps <= 2)
			{
				_gaitLog--;
				_f.Log("FOOTFALL '" + d.Id + "' agent " + r.Mount.Index + (IsPlayers(r) ? " (player)" : "") + " " + d.Anim.Parts[num] + " at " + V(vec) + " phase " + F2(r.Phase) + " speed " + F2(r.Speed) + " m/s | sound " + d.StepSound + " | shake " + ((d.StepShake > 0.25f) ? "asked" : "off"));
			}
		}
		else if (d.LiftSound >= 0)
		{
			try
			{
				Mission.MakeSound(d.LiftSound, vec, soundCanBePredicted: false, isReliable: true, -1, -1);
			}
			catch (Exception)
			{
			}
		}
	}

	private void StepShake(Rig r, Vec3 foot)
	{
		Vec3 lastFinalRenderCameraPosition;
		try
		{
			lastFinalRenderCameraPosition = Mission.Scene.LastFinalRenderCameraPosition;
		}
		catch (Exception)
		{
			return;
		}
		WalkerDef d = r.D;
		float val = d.StepShake;
		if (!IsPlayers(r))
		{
			float num = lastFinalRenderCameraPosition.Distance(foot);
			if (num >= d.ShakeRange)
			{
				return;
			}
			val = 0.25f + (d.StepShake - 0.25f) * (1f - num / d.ShakeRange);
		}
		val = Math.Min(1f, val);
		if (val <= 0.26f)
		{
			return;
		}
		Vec3 vec = lastFinalRenderCameraPosition + new Vec3(0f, 0f, 10f * (1.25f - val));
		try
		{
			if (!_shakeLooked)
			{
				_shakeLooked = true;
				_shakeField = typeof(Mission).GetField("OnCameraShakeTriggered", BindingFlags.Instance | BindingFlags.NonPublic);
				if (_shakeField == null)
				{
					_f.Log("step shake: Mission.OnCameraShakeTriggered not found - no shake");
				}
			}
			if (!(_shakeField == null) && _shakeField.GetValue(Mission) is Delegate obj)
			{
				obj.DynamicInvoke(vec, 10f);
				_sShakes++;
			}
		}
		catch (Exception ex2)
		{
			_shakeField = null;
			_f.Log("step shake failed, switched off: " + ex2.Message);
		}
	}

	private MatrixFrame GaitPart(Rig r, int p, MatrixFrame f, float[] q)
	{
		if (r.State != St.Alive || (r.CabPitch == 0f && r.CabRoll == 0f) || r.D.CabinPivot < 0 || Array.IndexOf(r.D.Cabin, p) < 0)
		{
			return f;
		}
		int num = r.D.CabinPivot * 7;
		Vec3 pivot = new Vec3(q[num + 4], q[num + 5], q[num + 6]);
		Mat3 r2 = WkMath.Mul(WkMath.Axis(WkMath.X, 0f - r.CabPitch), WkMath.Axis(WkMath.Y, r.CabRoll));
		return WkMath.RotAbout(f, r2, pivot);
	}

	private static MatrixFrame GaitScaled(MatrixFrame root, float s)
	{
		Mat3 rotation = root.rotation;
		rotation.s *= s;
		rotation.f *= s;
		rotation.u *= s;
		return WkMath.MF(rotation, root.origin);
	}

	private bool VisibleNow(Agent a)
	{
		try
		{
			object obj = WkRefl.Get(a, "AgentVisuals");
			if (obj == null)
			{
				return false;
			}
			object obj2 = WkRefl.I(obj, "GetVisible");
			return obj2 is bool && (bool)obj2;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private void GaitDeath(Rig r)
	{
		WalkerDef d = r.D;
		r.CorpseT = 0f;
		r.CorpseCheckT = 0f;
		if (d.FallSound >= 0)
		{
			try
			{
				Mission.MakeSound(d.FallSound, r.LastPos, soundCanBePredicted: false, isReliable: true, -1, -1);
			}
			catch (Exception)
			{
			}
		}
		if (d.CorpseHide)
		{
			bool flag = VisibleNow(r.Mount);
			object obj = null;
			try
			{
				obj = WkRefl.Get(r.Mount, "AgentVisuals");
			}
			catch (Exception)
			{
			}
			if (flag)
			{
				WkRefl.SetVisible(r.Mount, v: false);
				r.CorpseSeen++;
				_sRehidden++;
			}
			_f.Log("walker '" + d.Id + "' agent " + r.Mount.Index + " died: engine mount " + ((obj == null) ? "has NO AgentVisuals any more (nothing to hide)" : (flag ? "was VISIBLE at death - hidden" : "hidden at death")) + "; watching the corpse");
		}
	}

	private void CorpseWatch(Rig r, float dt)
	{
		WalkerDef d = r.D;
		if (!d.CorpseHide)
		{
			return;
		}
		r.CorpseT += dt;
		r.CorpseCheckT -= dt;
		if (r.CorpseT > 5f && r.CorpseCheckT > 0f)
		{
			return;
		}
		r.CorpseCheckT = 0.5f;
		if (VisibleNow(r.Mount))
		{
			WkRefl.SetVisible(r.Mount, v: false);
			r.CorpseSeen++;
			_sRehidden++;
			if (r.CorpseSeen <= 3 && _gaitLog > 0)
			{
				_gaitLog--;
				_f.Log("walker '" + d.Id + "' agent " + r.Mount.Index + ": the dead engine mount was visible again " + F2(r.CorpseT) + " s after death - hidden (" + r.CorpseSeen + ")");
			}
		}
	}

	private void GunDrawLoad(Settings s, string k, WalkerDef d)
	{
		string text = s.Str(k + "gun_draw_offset", "") ?? "";
		Vec3 def = new Vec3(-9999f);
		Vec3 vec = V3(text, def);
		if (vec.x == -9999f)
		{
			if (text.Trim().Length > 0)
			{
				_f.Log("WARN walker '" + d.Id + "': gun_draw_offset '" + text + "' is not three numbers x, y, z - no offset");
			}
			vec = Vec3.Zero;
		}
		d.GunDrawOffset = vec;
		List<int> list = new List<int>();
		string[] array = List(s.Str(k + "gun_draw_parts", "aim_mouthpivot"));
		foreach (string text2 in array)
		{
			int num = d.Anim.Part(text2);
			if (num >= 0)
			{
				list.Add(num);
				continue;
			}
			_f.Log("WARN walker '" + d.Id + "': gun_draw_parts names '" + text2 + "', not a part of the table");
		}
		d.GunDrawParts = list.ToArray();
		d.GunDraw = d.GunDrawParts.Length != 0 && vec.LengthSquared > 1E-08f;
		if (text.Trim().Length != 0 || d.GunDraw)
		{
			string text3 = "";
			if (d.Anim.PointPart.TryGetValue("muzzle", out var value) && d.Anim.Points.TryGetValue("muzzle", out var value2))
			{
				float num2 = (((value >= 0) ? d.Anim.PivotRest[value * 7 + 6] : 0f) + value2.z) * d.Size;
				text3 = " | at rest: bolts leave the muzzle point " + F2(num2) + " m above the feet" + ((value >= 0 && Array.IndexOf(d.GunDrawParts, value) >= 0) ? (", drawn barrel tip " + F2(num2) + " -> " + F2(num2 + (d.GunDraw ? vec.z : 0f)) + " m") : ", the muzzle part is not in gun_draw_parts");
			}
			_f.Log("fix3 walker '" + d.Id + "': chin-gun DRAW offset " + V(vec) + " m (cabin frame: x right, y forward, z up) on " + ((list.Count > 0) ? PartNames(d, d.GunDrawParts) : "no part") + (d.GunDraw ? "" : " -> off, drawn gun as before") + " | the drawing alone moves no muzzle / bolts / aim / hull (see the fix4 line) | drawn barrel tip vs table muzzle point " + F2(d.GunDraw ? vec.Length : 0f) + " m (+ " + F2(0.015f * d.Size) + " m baked: the table's muzzle point sits just past one barrel tip)" + text3);
		}
	}

	private MatrixFrame GunDrawShift(Rig r, int p, MatrixFrame f)
	{
		WalkerDef d = r.D;
		if (Array.IndexOf(d.GunDrawParts, p) < 0)
		{
			return f;
		}
		Mat3 mat = ((d.CabinPart >= 0) ? PartFrame(r, d.CabinPart).rotation : Mat3.Identity);
		Vec3 vec = d.GunDrawOffset * (1f / d.Size);
		f.origin = f.origin + mat.s * vec.x + mat.f * vec.y + mat.u * vec.z;
		return f;
	}

	private void GunDrawCheck(Rig r)
	{
		if (r.GunDrawN < 0 || r.State != St.Alive || !r.HasFrame || ++r.GunDrawN < 60)
		{
			return;
		}
		r.GunDrawN = -1;
		try
		{
			WalkerDef d = r.D;
			WkAnim anim = d.Anim;
			if (anim.PointPart.TryGetValue("muzzle", out var value) && anim.Points.TryGetValue("muzzle", out var value2) && value >= 0 && r.P != null && (object)r.P[value] != null)
			{
				Vec3 vec = WkMath.ToWorld(r.RootFrame, ((d.BoltsFollow || d.TwinCentre) ? BoltBase(r, value, value2) : WkMath.ToWorld(PartFrame(r, value), value2)) * d.Size);
				Vec3 vec2 = WkMath.ToWorld(r.P[value].GetGlobalFrame(), d.TwinCentre ? new Vec3(value2.x, 0f, value2.z) : value2);
				Vec3 v = vec2 - vec;
				Mat3 mat = WkMath.Mul(r.RootFrame.rotation, (d.CabinPart >= 0) ? PartFrame(r, d.CabinPart).rotation : Mat3.Identity);
				Vec3 v2 = new Vec3(Vec3.DotProduct(v, mat.s), Vec3.DotProduct(v, mat.f), Vec3.DotProduct(v, mat.u));
				float z = r.RootFrame.origin.z;
				_f.Log("fix3 check '" + d.Id + "' agent " + r.Mount.Index + (IsPlayers(r) ? " (player)" : " (AI)") + ": bolt muzzle point " + F2(vec.z - z) + " m above the walker root, drawn barrel tip " + F2(vec2.z - z) + " m | tip - muzzle " + V(v2) + " m (cabin x right, y forward, z up), distance " + F2(v.Length) + " m | setting " + V(d.GunDrawOffset) + " | fix4 bolts follow " + (d.BoltsFollow ? "on" : "off") + ", twin centre " + (d.TwinCentre ? "on (tip = drawn centre line)" : "off") + " (expected: tip - muzzle = " + (d.BoltsFollow ? "0,0,0" : "the setting") + "; a few cm more while walking = one frame of motion)");
			}
		}
		catch (Exception ex)
		{
			r.GunDrawN = -1;
			_f.Log("fix3 check failed: " + ex.Message);
		}
	}

	private void BoltLoad(Settings s, string k, WalkerDef d)
	{
		d.BoltsFollow = s.B(k + "bolts_follow_gun", def: false);
		d.TwinCentre = s.B(k + "twin_centre", def: false);
		if (s.Str(k + "bolts_follow_gun", "").Trim().Length <= 0 && s.Str(k + "twin_centre", "").Trim().Length <= 0 && !d.GunDraw)
		{
			return;
		}
		string text = " | at rest: no muzzle point on a part in the table";
		try
		{
			if (d.Anim.PointPart.TryGetValue("muzzle", out var value) && d.Anim.Points.TryGetValue("muzzle", out var value2) && value >= 0)
			{
				MatrixFrame f = RestPartFrame(d, value);
				Mat3 mat = ((d.CabinPart >= 0) ? RestPartFrame(d, d.CabinPart).rotation : Mat3.Identity);
				bool flag = d.GunDraw && Array.IndexOf(d.GunDrawParts, value) >= 0;
				Vec3 vec = (flag ? (mat.s * d.GunDrawOffset.x + mat.f * d.GunDrawOffset.y + mat.u * d.GunDrawOffset.z) : Vec3.Zero);
				Vec3 vec2 = new Vec3(value2.x, 0f, value2.z);
				Vec3 vec3 = WkMath.ToWorld(f, value2) * d.Size;
				Vec3 vec4 = WkMath.ToWorld(f, vec2) * d.Size + vec;
				Vec3 vec5 = WkMath.ToWorld(f, d.TwinCentre ? vec2 : value2) * d.Size + (d.BoltsFollow ? vec : Vec3.Zero);
				Vec3 va = mat.f;
				va.z = 0f;
				if (va.LengthSquared < 1E-06f)
				{
					va = new Vec3(0f, 1f);
				}
				va.Normalize();
				Vec3 v = Vec3.CrossProduct(va, Vec3.Up);
				v.Normalize();
				float num = -1f;
				try
				{
					Settings settings = Swtc.ReadSettings("sw_atrt_gun.txt");
					if (settings != null)
					{
						num = settings.F(k + "twin", 0f);
					}
				}
				catch (Exception)
				{
				}
				float num2 = ((num > 0f) ? (0.5f * num * d.Size) : 0f);
				float num3 = Vec3.DotProduct(vec5 - vec4, v);
				float num4 = Vec3.DotProduct(vec3 - vec4, v);
				text = " | at rest, shooting straight ahead: bolts leave " + F2(vec5.z) + " m above the feet (before fix4 " + F2(vec3.z) + " m; drawn barrels " + F2(vec3.z + vec.z) + " m), twin bolts " + Sg(num3 + num2) + " / " + Sg(num3 - num2) + " m from the drawn gun's centre line (+ = right; before fix4 " + Sg(num4 + num2) + " / " + Sg(num4 - num2) + " m) | twin " + ((num < 0f) ? "n/a (sw_atrt_gun.txt not read)" : (F2(num) + " x size " + F2(d.Size) + " = " + F2(2f * num2) + " m (sw_atrt_gun.txt " + k + "twin)")) + ", muzzle_forward adds distance along the shot only" + ((d.BoltsFollow && !flag) ? " | NOTE bolts_follow_gun is on but no draw offset on the muzzle part: nothing to follow" : "");
			}
		}
		catch (Exception ex2)
		{
			text = " | rest numbers failed: " + ex2.Message;
		}
		_f.Log("fix4 walker '" + d.Id + "': bolts follow gun " + (d.BoltsFollow ? "ON" : "off") + ", twin centre " + (d.TwinCentre ? "ON" : "off") + " | bolt start point used for spawn, flash, sound, AI lead / arc / line of fire (TryMuzzle); aim still at the target" + text);
	}

	private static string Sg(float v)
	{
		return ((v >= 0f) ? "+" : "") + F2(v);
	}

	private Vec3 BoltBase(Rig r, int pp, Vec3 local)
	{
		WalkerDef d = r.D;
		if (pp < 0)
		{
			return local;
		}
		if (d.TwinCentre)
		{
			local = new Vec3(local.x, 0f, local.z);
		}
		MatrixFrame f = PartFrame(r, pp);
		if (d.BoltsFollow && d.GunDraw)
		{
			f = GunDrawShift(r, pp, f);
		}
		return WkMath.ToWorld(f, local);
	}

	private static MatrixFrame RestPartFrame(WalkerDef d, int p)
	{
		WkAnim anim = d.Anim;
		float[] pivotRest = anim.PivotRest;
		int num = p * 7;
		MatrixFrame matrixFrame = WkMath.MF(WkMath.QM(pivotRest[num], pivotRest[num + 1], pivotRest[num + 2], pivotRest[num + 3]), new Vec3(pivotRest[num + 4], pivotRest[num + 5], pivotRest[num + 6]));
		int[] array = anim.Group("aim_yaw");
		int[] array2 = anim.Group("aim_pitch");
		bool flag = Array.IndexOf(array, p) >= 0;
		bool flag2 = Array.IndexOf(array2, p) >= 0;
		float num2 = ((d.OffsetAll || Array.IndexOf(d.OffsetParts, p) >= 0) ? anim.V("aim_yaw_offset", 0f) : 0f);
		if ((flag | flag2) && array.Length != 0 && Math.Abs(num2) > 0.0001f)
		{
			int num3 = array[0] * 7;
			matrixFrame = WkMath.RotAbout(pivot: new Vec3(pivotRest[num3 + 4], pivotRest[num3 + 5], pivotRest[num3 + 6]), f: matrixFrame, r: WkMath.Axis(WkMath.Z, num2));
		}
		return matrixFrame;
	}

	private static string PartNames(WalkerDef d, int[] ps)
	{
		string text = "";
		for (int i = 0; i < ps.Length; i++)
		{
			text = text + ((i > 0) ? ", " : "") + d.Anim.Parts[ps[i]];
		}
		return text;
	}

	private static float Bearing(Vec3 v)
	{
		return (float)Math.Atan2(0f - v.x, v.y);
	}

	private static string Deg(float a)
	{
		return F1(WkMath.Wrap(a) * 180f / 3.14159274f);
	}

	private string DrawnAngles(Rig r)
	{
		try
		{
			if (!r.HasFrame)
			{
				return "drawn angles: no frame yet";
			}
			float num = Bearing(r.Mount.Frame.rotation.f);
			Mat3 rotation = r.RootFrame.rotation;
			string text = "drawn vs mount forward:";
			if (r.D.CabinPart >= 0)
			{
				text = text + " cabin " + Deg(Bearing(WkMath.Mul(rotation, PartFrame(r, r.D.CabinPart).rotation.f)) - num);
			}
			if (r.D.GunPart >= 0)
			{
				text = text + ", chin guns " + Deg(Bearing(WkMath.Mul(rotation, WkMath.Mul(PartFrame(r, r.D.GunPart).rotation, new Vec3(-1f)))) - num);
			}
			return text + ", body " + Deg(r.Yaw - num) + " deg (+ = left)";
		}
		catch (Exception)
		{
			return "drawn angles n/a";
		}
	}

	private void NoteTargetOf(Agent mount, Agent target)
	{
		if (mount != null && _byMount.TryGetValue(mount, out var value))
		{
			value.AimAgent = target;
			value.AimNoteT = _time;
		}
	}

	private Vec3 HeadPivotWorld(Rig r)
	{
		int[] array = r.D.Anim.Group("aim_yaw");
		if (array.Length == 0 || !r.HasFrame)
		{
			return r.Mount.Position + new Vec3(0f, 0f, 4f * r.D.Size);
		}
		int num = array[0] * 7;
		Vec3 local = new Vec3(r.Pose[num + 4], r.Pose[num + 5], r.Pose[num + 6]) * r.D.Size;
		return WkMath.ToWorld(r.RootFrame, local);
	}

	private Vec3 AimLook(Rig r, Agent rider, Mat3 rootM)
	{
		bool flag = rider.IsMainAgent || rider.Controller == AgentControllerType.Player;
		if (flag || !r.D.AimTarget)
		{
			r.AimKind = ((!flag) ? 1 : 0);
			return rider.LookDirection;
		}
		Agent aimAgent = r.AimAgent;
		if (aimAgent != null && aimAgent.IsActive() && _time - r.AimNoteT < 6f)
		{
			Vec3 result = aimAgent.Position + new Vec3(0f, 0f, 1.2f) - HeadPivotWorld(r);
			if (result.LengthSquared > 0.01f)
			{
				result.Normalize();
				r.AimKind = 2;
				return result;
			}
		}
		r.AimKind = 3;
		return rootM.f;
	}

	private bool HeadOnOf(Agent mount, Vec3 aimPoint)
	{
		if (mount == null || !_byMount.TryGetValue(mount, out var value) || !value.D.AimTarget || value.State != St.Alive || !value.HasFrame)
		{
			return true;
		}
		Vec3 v = aimPoint - HeadPivotWorld(value);
		Mat3 rotation = value.RootFrame.rotation;
		float num = Vec3.DotProduct(v, rotation.s);
		float num2 = Vec3.DotProduct(v, rotation.f);
		if (Math.Abs(WkMath.Wrap(WkMath.Clamp((float)Math.Atan2(0f - num, num2), 0f - value.D.AimYawMax, value.D.AimYawMax) - value.AimYaw)) <= value.D.AimSettle)
		{
			value.HeadWaitStart = -1f;
			return true;
		}
		if (value.HeadWaitStart < 0f)
		{
			value.HeadWaitStart = _time;
			value.HeadWaits++;
		}
		if (_time - value.HeadWaitStart >= value.D.AimWaitMax)
		{
			value.HeadWaitStart = -1f;
			value.OffAxis++;
			return true;
		}
		return false;
	}

	private float Class(WalkerDef d, ItemObject ammo, Agent shooter, out string name)
	{
		string a = ((ammo != null) ? ammo.StringId : "");
		string w = "";
		try
		{
			if (shooter != null && shooter.IsActive())
			{
				EquipmentIndex primaryWieldedItemIndex = shooter.GetPrimaryWieldedItemIndex();
				if (primaryWieldedItemIndex != EquipmentIndex.None)
				{
					MissionWeapon missionWeapon = shooter.Equipment[primaryWieldedItemIndex];
					if (!missionWeapon.IsEmpty && missionWeapon.Item != null)
					{
						w = missionWeapon.Item.StringId;
					}
				}
			}
		}
		catch (Exception)
		{
		}
		if (Has(d.RocketIds, a, w))
		{
			name = "rocket";
			return d.ArmRocket;
		}
		if (Has(d.HeavyIds, a, w))
		{
			name = "heavy";
			return d.ArmHeavy;
		}
		name = "small";
		return d.ArmSmall;
	}

	private static bool Has(string[] ids, string a, string w)
	{
		for (int i = 0; i < ids.Length; i++)
		{
			if (a.IndexOf(ids[i], StringComparison.OrdinalIgnoreCase) >= 0 || (w.Length > 0 && w.IndexOf(ids[i], StringComparison.OrdinalIgnoreCase) >= 0))
			{
				return true;
			}
		}
		return false;
	}

	private float ArmourOf(Agent mount, ItemObject ammo, Agent shooter)
	{
		if (mount == null || !_byMount.TryGetValue(mount, out var value) || !value.D.Armour)
		{
			return 1f;
		}
		float num = Class(value.D, ammo, shooter, out var name);
		AtstHooks.LastNote = " (class " + name + " x" + F2(num) + ")";
		_sArmHits++;
		return num;
	}

	public override void OnMissileHit(Agent attacker, Agent victim, bool isCanceled, AttackCollisionData collisionData)
	{
		if (((_f.Off || victim == null) | isCanceled) || _rigs.Count == 0)
		{
			return;
		}
		try
		{
			Rig value = null;
			bool flag = false;
			if (!_byMount.TryGetValue(victim, out value))
			{
				Agent agent = null;
				try
				{
					agent = victim.MountAgent;
				}
				catch (Exception)
				{
				}
				if (agent == null || !_byMount.TryGetValue(agent, out value) || !value.D.CrewProtect)
				{
					return;
				}
				flag = true;
			}
			if (value.State != St.Alive || !(value.D.Armour | flag))
			{
				return;
			}
			int inflictedDamage = collisionData.InflictedDamage;
			if (inflictedDamage <= 0 || inflictedDamage > 100000)
			{
				return;
			}
			ItemObject itemObject = null;
			int affectorWeaponSlotOrMissileIndex = collisionData.AffectorWeaponSlotOrMissileIndex;
			MBReadOnlyList<Mission.Missile> missilesList = Mission.MissilesList;
			if (missilesList != null)
			{
				for (int i = 0; i < missilesList.Count; i++)
				{
					if (missilesList[i] != null && missilesList[i].Index == affectorWeaponSlotOrMissileIndex)
					{
						if (!missilesList[i].Weapon.IsEmpty)
						{
							itemObject = missilesList[i].Weapon.Item;
						}
						break;
					}
				}
			}
			string name = "none";
			float num = 1f;
			if (value.D.Armour)
			{
				num = Class(value.D, itemObject, attacker, out name);
			}
			Agent mount = value.Mount;
			float health = mount.Health;
			if (flag)
			{
				if (victim.IsActive() && mount.IsActive())
				{
					victim.Health = Math.Min(victim.HealthLimit, victim.Health + (float)inflictedDamage);
					int num2 = Math.Max(0, (int)Math.Round((float)inflictedDamage * num));
					if (num2 > 0)
					{
						Transfer(mount, attacker, num2, collisionData.CollisionGlobalPosition);
					}
					_sCrewMoved++;
					if (_armLog > 0)
					{
						_armLog--;
						_f.Log("ARMOUR crew hit moved: pilot " + victim.Name + "#" + victim.Index + " of walker '" + value.D.Id + "' agent " + mount.Index + " hit by " + ((attacker != null) ? (attacker.Name + "#" + attacker.Index) : "?") + " (" + ((itemObject != null) ? itemObject.StringId : "?") + ") class " + name + " x" + F2(num) + ": engine damage " + inflictedDamage + " -> walker " + num2 + " | walker health " + F1(health) + " -> " + F1(mount.Health));
					}
				}
			}
			else if (mount.IsActive() && !(num >= 1f))
			{
				float num3 = (float)inflictedDamage * (1f - num);
				mount.Health = Math.Min(mount.HealthLimit, mount.Health + num3);
				_sArmHits++;
				value.ArmHits++;
				if (_armLog > 0)
				{
					_armLog--;
					_f.Log("ARMOUR hit on walker '" + value.D.Id + "' agent " + mount.Index + " by " + ((attacker != null) ? (attacker.Name + "#" + attacker.Index) : "?") + " (" + ((itemObject != null) ? itemObject.StringId : "?") + ") class " + name + " x" + F2(num) + ": engine damage " + inflictedDamage + " -> " + (int)Math.Round((float)inflictedDamage * num) + " | health " + F1(health + (float)inflictedDamage) + " -> " + F1(mount.Health));
				}
			}
		}
		catch (Exception e)
		{
			Fail("OnMissileHit", e);
		}
	}

	private void Transfer(Agent mount, Agent shooter, int damage, Vec3 at)
	{
		Vec3 vec = mount.Position - at;
		vec.z = 0f;
		if (vec.LengthSquared < 0.0001f)
		{
			vec = new Vec3(0f, 1f);
		}
		vec.Normalize();
		Blow blow = new Blow(shooter?.Index ?? (-1));
		blow.DamageCalculated = true;
		blow.BaseMagnitude = damage;
		blow.InflictedDamage = damage;
		blow.DamageType = DamageTypes.Pierce;
		blow.BoneIndex = 0;
		blow.VictimBodyPart = BoneBodyPartType.Chest;
		blow.BlowFlag = BlowFlags.None;
		blow.Direction = vec;
		blow.SwingDirection = vec;
		blow.GlobalPosition = at;
		blow.WeaponRecord.FillAsMeleeBlow(null, null, -1, 0);
		AttackCollisionData collisionData = AttackCollisionData.GetAttackCollisionDataForDebugPurpose(_attackBlockedWithShield: false, _correctSideShieldBlock: false, _isAlternativeAttack: false, _isColliderAgent: true, _collidedWithShieldOnBack: false, _isMissile: false, _isMissileBlockedWithWeapon: false, _missileHasPhysics: false, _entityExists: false, _thrustTipHit: false, _missileGoneUnderWater: false, _missileGoneOutOfBorder: false, CombatCollisionResult.StrikeAgent, -1, 0, 1, blow.BoneIndex, BoneBodyPartType.Chest, -1, Agent.UsageDirection.AttackLeft, -1, CombatHitResultFlags.NormalHit, 0.5f, 0.6f, 0f, 0f, 0f, 0f, 0f, 0f, Vec3.Up, blow.Direction, blow.GlobalPosition, Vec3.Zero, Vec3.Zero, mount.Velocity, Vec3.Up);
		mount.RegisterBlow(blow, in collisionData);
	}

	private void GaitFrame(float dt)
	{
		Rig rig = null;
		try
		{
			Agent mainAgent = Mission.MainAgent;
			if (mainAgent != null && mainAgent.IsActive())
			{
				Agent mountAgent = mainAgent.MountAgent;
				if (mountAgent != null && _byMount.TryGetValue(mountAgent, out var value) && value.State == St.Alive && value.D.CamBack != 0f)
				{
					rig = value;
				}
			}
		}
		catch (Exception)
		{
			rig = null;
		}
		if (rig != null || _camSet)
		{
			CamDistance((rig != null) ? (rig.D.CamBack * rig.D.Size) : 0f, rig);
		}
		_gaitSummaryT -= dt;
		if (_gaitSummaryT <= 0f)
		{
			_gaitSummaryT = 30f;
			if (_sFootfalls + _sArmHits + _sRehidden + _sCrewMoved > 0)
			{
				_f.Log("atst_v3 summary: footfalls " + _sFootfalls + ", step shakes " + _sShakes + ", armour hits " + _sArmHits + ", crew hits moved " + _sCrewMoved + ", engine mounts hidden again " + _sRehidden + ", camera offset " + (_camSet ? "on" : "off"));
			}
		}
	}

	private void CamDistance(float want, Rig r)
	{
		try
		{
			ScreenBase topScreen = ScreenManager.TopScreen;
			MissionScreen val = (MissionScreen)(object)((topScreen is MissionScreen) ? topScreen : null);
			if (val == null)
			{
				return;
			}
			if (!_camLooked)
			{
				_camLooked = true;
				_camField = typeof(MissionScreen).GetField("_cameraSpecialTargetDistanceToAdd", BindingFlags.Instance | BindingFlags.NonPublic);
				if (_camField == null || _camField.FieldType != typeof(float))
				{
					_camField = null;
					_f.Log("WARN camera distance: MissionScreen._cameraSpecialTargetDistanceToAdd not found - distance unchanged");
				}
			}
			if (_camField == null)
			{
				_camSet = false;
				return;
			}
			object value = _camField.GetValue(val);
			if (!(value is float) || Math.Abs((float)value - want) > 0.001f)
			{
				_camField.SetValue(val, want);
			}
			_camSet = want != 0f;
			if (r != null && !_camLogged)
			{
				_camLogged = true;
				_f.Log("camera: player rides walker '" + r.D.Id + "' agent " + r.Mount.Index + ": third-person distance +" + F2(want) + " m (camera_back " + F2(r.D.CamBack) + " x size " + F2(r.D.Size) + "); first person unchanged");
			}
		}
		catch (Exception ex)
		{
			_camField = null;
			_camSet = false;
			_f.Log("camera distance failed, switched off: " + ex.Message);
		}
	}

	private void GaitRestore()
	{
		try
		{
			if (_camSet)
			{
				CamDistance(0f, null);
			}
		}
		catch (Exception)
		{
		}
		try
		{
			for (int i = 0; i < _rigs.Count; i++)
			{
				Monster monster = null;
				try
				{
					monster = _rigs[i].Mount.Monster;
				}
				catch (Exception)
				{
				}
				if (monster != null && _adderSet.Contains(monster.StringId) && _origAdder.TryGetValue(monster.StringId, out var value))
				{
					PropertyInfo property = typeof(Monster).GetProperty("RiderCameraHeightAdder", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					MethodInfo methodInfo = ((property != null) ? property.GetSetMethod(nonPublic: true) : null);
					if (methodInfo != null)
					{
						methodInfo.Invoke(monster, new object[1] { value });
					}
					_adderSet.Remove(monster.StringId);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void ELog(string t)
	{
		if (_engLog > 0)
		{
			_engLog--;
			_f.Log(t);
		}
	}

	private static int EvId(string name)
	{
		if (string.IsNullOrEmpty(name) || name.Trim() == "-")
		{
			return -1;
		}
		try
		{
			return SoundEvent.GetEventIdFromString(name.Trim());
		}
		catch (Exception)
		{
			return -1;
		}
	}

	private static float[] EFloats(string s, float[] def)
	{
		if (string.IsNullOrEmpty(s))
		{
			return def;
		}
		List<float> list = new List<float>();
		string[] array = s.Split(new char[2] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			if (float.TryParse(array[i], NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
			{
				list.Add(result);
				continue;
			}
			return def;
		}
		return list.ToArray();
	}

	private void EngineLoad(Settings s, string k, WalkerDef d)
	{
		if (!_engRead)
		{
			_engRead = true;
			_engOn = s.B("hover_engine", def: true);
			_engMax = (int)WkMath.Clamp(s.F("hover_engine_max", 8f), 0f, 32f);
			_engLog = (int)WkMath.Clamp(s.F("hover_engine_log", 60f), 0f, 1000f);
			_f.Log("hover_tank_sounds_v1: " + (_engOn ? ("engine sounds ON, at most " + _engMax + " loops (nearest to the camera)") : "hover_engine = 0: no tank engine, turret or start/stop sound"));
		}
		d.EngLoaded = true;
		d.EngOn = _engOn && s.B(k + "engine", def: true);
		string def = "swtc/tank/" + d.Id + "_engine_0, swtc/tank/" + d.Id + "_engine_1, swtc/tank/" + d.Id + "_engine_2, swtc/tank/" + d.Id + "_engine_3";
		List<string> list = new List<string>();
		string[] array = s.Str(k + "engine_events", def).Split(new char[1] { ',' });
		foreach (string text in array)
		{
			if (text.Trim().Length > 0)
			{
				list.Add(text.Trim());
			}
		}
		d.EngNames = list.ToArray();
		d.EngIds = new int[d.EngNames.Length];
		List<string> list2 = new List<string>();
		for (int j = 0; j < d.EngNames.Length; j++)
		{
			d.EngIds[j] = EvId(d.EngNames[j]);
			if (d.EngIds[j] < 0)
			{
				list2.Add(d.EngNames[j]);
			}
		}
		d.EngSpeeds = EFloats(s.Str(k + "engine_band_speeds", "0.5, 3, 5.5"), new float[3] { 0.5f, 3f, 5.5f });
		d.EngHyst = WkMath.Clamp(s.F(k + "engine_hysteresis", d.EngHyst), 0f, 5f);
		d.EngMinBand = WkMath.Clamp(s.F(k + "engine_min_band_seconds", d.EngMinBand), 0f, 10f);
		d.EngOverlap = WkMath.Clamp(s.F(k + "engine_overlap", d.EngOverlap), 0f, 1f);
		d.EngHeight = s.F(k + "engine_height", d.EngHeight);
		d.EngMinDist = Math.Max(0f, s.F(k + "engine_min_distance", 0f));
		d.EngMaxDist = Math.Max(0f, s.F(k + "engine_max_distance", 0f));
		d.EngCull = Math.Max(0f, s.F(k + "engine_cull_distance", d.EngCull));
		d.EngRiderless = s.F(k + "engine_riderless_stop_after", d.EngRiderless);
		d.EngPitchParam = s.Str(k + "engine_fmod_pitch_param", "");
		d.EngVolParam = s.Str(k + "engine_fmod_volume_param", "");
		d.EngPitchMin = s.F(k + "engine_pitch_min", d.EngPitchMin);
		d.EngPitchMax = s.F(k + "engine_pitch_max", d.EngPitchMax);
		d.EngVolIdle = s.F(k + "engine_volume_idle", d.EngVolIdle);
		d.EngVolFull = s.F(k + "engine_volume_full", d.EngVolFull);
		d.EngParamFull = Math.Max(0.1f, s.F(k + "engine_param_full_speed", (d.MaxSpeed > 0f) ? d.MaxSpeed : d.EngParamFull));
		d.StartName = s.Str(k + "start_event", "swtc/tank/start");
		d.StopName = s.Str(k + "stop_event", "swtc/tank/stop");
		d.TurretName = s.Str(k + "turret_event", "swtc/tank/turret");
		d.StartId = EvId(d.StartName);
		d.StopId = EvId(d.StopName);
		d.TurretId = EvId(d.TurretName);
		d.StartStopDist = Math.Max(0f, s.F(k + "startstop_max_distance", d.StartStopDist));
		d.StopOnDeath = s.B(k + "stop_on_death", def: false);
		d.TurretMinRate = Math.Max(0f, s.F(k + "turret_min_rate", 15f)) * 3.14159274f / 180f;
		d.TurretDist = Math.Max(0f, s.F(k + "turret_max_distance", d.TurretDist));
		string text2 = "";
		if (d.EngOn && d.EngNames.Length == 0)
		{
			d.EngOn = false;
			text2 += " | WARN engine_events empty: engine loop off";
		}
		if (d.EngOn && d.EngSpeeds.Length != d.EngNames.Length - 1)
		{
			d.EngOn = false;
			text2 = text2 + " | WARN engine_band_speeds needs " + (d.EngNames.Length - 1) + " values, got " + d.EngSpeeds.Length + ": engine loop off";
		}
		if (list2.Count > 0)
		{
			text2 = text2 + " | WARN module sound(s) not found (module_sounds.xml / ModuleSounds file missing): " + string.Join(", ", list2.ToArray()) + ((list2.Count == d.EngNames.Length) ? " -> engine loop off" : " -> those bands are silent");
			if (list2.Count == d.EngNames.Length)
			{
				d.EngOn = false;
			}
		}
		_f.Log("ENGINE '" + d.Id + "': loop " + (d.EngOn ? ("on, " + d.EngNames.Length + " bands [" + string.Join(", ", d.EngNames) + "] ids [" + JoinIds(d.EngIds) + "] borders " + JoinF(d.EngSpeeds) + " m/s, min band " + F2(d.EngMinBand) + " s") : "OFF") + " | distance " + ((d.EngMinDist > 0f && d.EngMaxDist > 0f) ? (F1(d.EngMinDist) + ".." + F1(d.EngMaxDist) + " m") : "category default") + ", cull " + ((d.EngCull > 0f) ? (F1(d.EngCull) + " m") : "none") + " | start " + d.StartName + " (" + d.StartId + "), stop " + d.StopName + " (" + d.StopId + ")" + (d.StopOnDeath ? " also on death" : "") + " within " + F1(d.StartStopDist) + " m | turret " + d.TurretName + " (" + d.TurretId + ") over " + F1(d.TurretMinRate * 180f / 3.14159274f) + " deg/s within " + F1(d.TurretDist) + " m | fmod params " + ((d.EngPitchParam.Length + d.EngVolParam.Length > 0) ? ("'" + d.EngPitchParam + "' '" + d.EngVolParam + "'") : "none") + text2);
	}

	private static string JoinIds(int[] a)
	{
		string[] array = new string[a.Length];
		for (int i = 0; i < a.Length; i++)
		{
			array[i] = a[i].ToString(CultureInfo.InvariantCulture);
		}
		return string.Join(", ", array);
	}

	private static string JoinF(float[] a)
	{
		string[] array = new string[a.Length];
		for (int i = 0; i < a.Length; i++)
		{
			array[i] = F1(a[i]);
		}
		return string.Join(", ", array);
	}

	private void EngineTick(Rig r, float dt, bool alive)
	{
		WalkerDef d = r.D;
		if (!d.EngLoaded || r.EDropped)
		{
			return;
		}
		try
		{
			if (_engCapT <= _time)
			{
				_engCapT = _time + 0.5f;
				EngineCap();
			}
			if (_engBudgetT != _time)
			{
				_engStartBudget = Math.Min(2f, _engStartBudget + (_time - _engBudgetT) * 2f);
				_engBudgetT = _time;
			}
			if (!alive)
			{
				if (r.ESnd != null || r.EOld != null)
				{
					EngineStop(r, (r.State == St.Dead) ? "destroyed" : "inactive", d.StopOnDeath && r.State == St.Dead);
				}
				TurretStop(r);
				return;
			}
			Agent mount = r.Mount;
			Vec3 pos = mount.Position + new Vec3(0f, 0f, d.EngHeight);
			float speed = r.Speed;
			if (mount.RiderAgent == null && speed < 0.5f)
			{
				r.ERiderless += dt;
			}
			else
			{
				r.ERiderless = 0f;
			}
			bool flag = d.EngRiderless > 0f && r.ERiderless >= d.EngRiderless;
			if ((!d.EngOn || !r.ENear) | flag)
			{
				if (r.ESnd != null || r.EOld != null)
				{
					EngineStop(r, flag ? ("no driver, standing still " + F1(r.ERiderless) + " s") : ("not among the nearest " + _engMax + " to the camera / out of range"), flag);
				}
				if (flag)
				{
					r.EStarted = false;
				}
			}
			else
			{
				EngineLoop(r, d, pos, speed, mount.Velocity, dt);
			}
			TurretTick(r, d, dt);
		}
		catch (Exception ex)
		{
			_eErrors++;
			r.EErr++;
			if (_engLog > 0)
			{
				ELog("ENGINE WARN '" + d.Id + "' agent " + SafeIdx(r.Mount) + ": " + ex.GetType().Name + " " + ex.Message + ((r.EErr >= 3) ? " - 3 errors: engine sound off for this tank" : ""));
			}
			if (r.EErr >= 3)
			{
				r.EDropped = true;
				try
				{
					EngineStop(r, "errors", stopSound: false);
					TurretStop(r);
				}
				catch (Exception)
				{
				}
			}
		}
		if (!(_time >= _engSumNext))
		{
			return;
		}
		_engSumNext = _time + 30f;
		int num = 0;
		for (int i = 0; i < _rigs.Count; i++)
		{
			if (_rigs[i].ESnd != null)
			{
				num++;
			}
		}
		_f.Log("engine summary: loops playing now " + num + " (max " + _engMax + "), started " + _eStarts + ", stopped " + _eStops + ", band switches " + _eSwitches + " (held " + _eHeld + "), restarts " + _eRestarts + ", start sounds " + _eStartSnd + ", stop sounds " + _eStopSnd + ", turret traverse sounds " + _eTurret + ", errors " + _eErrors);
	}

	private void EngineLoop(Rig r, WalkerDef d, Vec3 pos, float speed, Vec3 vel, float dt)
	{
		r.EBandAge += dt;
		int i = ((r.EBand >= 0) ? r.EBand : 0);
		if (r.EBand < 0)
		{
			for (; i < d.EngSpeeds.Length && speed > d.EngSpeeds[i]; i++)
			{
			}
		}
		for (; i < d.EngSpeeds.Length && speed > d.EngSpeeds[i] + d.EngHyst; i++)
		{
		}
		while (i > 0 && speed < d.EngSpeeds[i - 1] - d.EngHyst)
		{
			i--;
		}
		if (i != r.EBand && r.ESnd != null && r.EBand >= 0 && r.EBandAge < d.EngMinBand)
		{
			if (!r.EHeld)
			{
				r.EHeld = true;
				_eHeld++;
			}
			i = r.EBand;
		}
		else if (i == r.EBand)
		{
			r.EHeld = false;
		}
		if (i != r.EBand || r.ESnd == null)
		{
			bool flag = r.ESnd == null;
			if (r.ESnd != null)
			{
				if (r.EOld != null)
				{
					r.EOld.Stop();
				}
				r.EOld = r.ESnd;
				r.EOldT = d.EngOverlap;
				_eSwitches++;
			}
			r.EBand = i;
			r.EBandAge = 0f;
			r.EHeld = false;
			r.ESnd = EStart(d, d.EngIds[i], pos);
			if (flag && r.ESnd != null)
			{
				_eStarts++;
				float num = CamDist(pos);
				ELog("ENGINE start '" + d.Id + "' agent " + r.Mount.Index + (IsPlayers(r) ? " (player)" : " (AI)") + ": band " + i + " " + d.EngNames[i] + " (id " + d.EngIds[i] + "), speed " + F2(speed) + " m/s, " + F1(num) + " m from the camera");
				if (!r.EStarted)
				{
					r.EStarted = true;
					if (d.StartId >= 0 && num <= d.StartStopDist && _engStartBudget >= 1f)
					{
						_engStartBudget--;
						OneShot(d.StartId, pos);
						_eStartSnd++;
					}
				}
			}
			else if (flag && r.ESnd == null && d.EngIds[i] < 0)
			{
				r.EBand = -1;
			}
		}
		else if (!r.ESnd.IsPlaying())
		{
			r.ESnd.Stop();
			r.ESnd = EStart(d, d.EngIds[i], pos);
			_eRestarts++;
		}
		if (r.EOld != null)
		{
			r.EOldT -= dt;
			if (r.EOldT <= 0f)
			{
				r.EOld.Stop();
				r.EOld = null;
			}
			else
			{
				r.EOld.SetPosition(pos);
			}
		}
		if (r.ESnd == null)
		{
			return;
		}
		r.ESnd.SetPosition(pos);
		r.ESnd.SetVelocity(vel);
		if (d.EngPitchParam.Length > 0 || d.EngVolParam.Length > 0)
		{
			float num2 = Math.Min(1f, speed / d.EngParamFull);
			if (d.EngPitchParam.Length > 0)
			{
				r.ESnd.SetParameter(d.EngPitchParam, d.EngPitchMin + (d.EngPitchMax - d.EngPitchMin) * num2);
			}
			if (d.EngVolParam.Length > 0)
			{
				r.ESnd.SetParameter(d.EngVolParam, d.EngVolIdle + (d.EngVolFull - d.EngVolIdle) * num2);
			}
		}
	}

	private SoundEvent EStart(WalkerDef d, int id, Vec3 pos)
	{
		if (id < 0)
		{
			return null;
		}
		SoundEvent soundEvent = SoundEvent.CreateEvent(id, Mission.Scene);
		if (soundEvent == null)
		{
			return null;
		}
		if (_eDistLogged < 1)
		{
			_eDistLogged++;
			try
			{
				Vec3 eventMinMaxDistance = soundEvent.GetEventMinMaxDistance();
				_f.Log("ENGINE sound min/max distance of the category (engine's own, before any change): " + F1(eventMinMaxDistance.x) + " / " + F1(eventMinMaxDistance.y) + " / " + F1(eventMinMaxDistance.z));
			}
			catch (Exception)
			{
			}
		}
		if (d.EngMinDist > 0f && d.EngMaxDist > d.EngMinDist)
		{
			soundEvent.SetEventMinMaxDistance(new Vec3(d.EngMinDist, d.EngMaxDist));
		}
		soundEvent.SetPosition(pos);
		soundEvent.Play();
		return soundEvent;
	}

	private void OneShot(int id, Vec3 pos)
	{
		try
		{
			Mission.MakeSound(id, pos, soundCanBePredicted: false, isReliable: true, -1, -1);
		}
		catch (Exception)
		{
		}
	}

	private void EngineStop(Rig r, string why, bool stopSound)
	{
		bool flag = r.ESnd != null || r.EOld != null;
		Vec3 vec = Vec3.Zero;
		bool flag2 = false;
		try
		{
			if (r.Mount != null)
			{
				vec = ((r.State == St.Alive) ? r.Mount.Position : r.LastPos) + new Vec3(0f, 0f, r.D.EngHeight);
				flag2 = true;
			}
		}
		catch (Exception)
		{
		}
		if (r.ESnd != null)
		{
			try
			{
				r.ESnd.Stop();
			}
			catch (Exception)
			{
			}
			r.ESnd = null;
		}
		if (r.EOld != null)
		{
			try
			{
				r.EOld.Stop();
			}
			catch (Exception)
			{
			}
			r.EOld = null;
		}
		r.EBand = -1;
		r.EHeld = false;
		if (flag)
		{
			_eStops++;
			bool flag3 = ((stopSound && r.D.StopId >= 0) & flag2) && CamDist(vec) <= r.D.StartStopDist;
			if (flag3)
			{
				OneShot(r.D.StopId, vec);
				_eStopSnd++;
			}
			ELog("ENGINE stop '" + r.D.Id + "' agent " + SafeIdx(r.Mount) + ": " + why + (flag3 ? " (stop sound)" : ""));
		}
	}

	private void TurretTick(Rig r, WalkerDef d, float dt)
	{
		float num = 0f;
		if (r.EHasYaw)
		{
			num = Math.Abs(WkMath.Wrap(r.AimYaw - r.EPrevYaw)) / Math.Max(0.0001f, dt);
		}
		r.EPrevYaw = r.AimYaw;
		r.EHasYaw = true;
		if (!r.HasFrame)
		{
			TurretStop(r);
			return;
		}
		Vec3 vec = r.RootFrame.origin + new Vec3(0f, 0f, 1.6f);
		if (d.TurretId >= 0 && r.ENear && num > d.TurretMinRate && CamDist(vec) <= d.TurretDist)
		{
			if (r.TSnd == null)
			{
				r.TSnd = SoundEvent.CreateEvent(d.TurretId, Mission.Scene);
				if (r.TSnd == null)
				{
					r.TSnd = null;
					return;
				}
				r.TSnd.SetPosition(vec);
				r.TSnd.Play();
				_eTurret++;
			}
			else if (!r.TSnd.IsPlaying())
			{
				r.TSnd.Stop();
				r.TSnd = SoundEvent.CreateEvent(d.TurretId, Mission.Scene);
				if (r.TSnd != null)
				{
					r.TSnd.SetPosition(vec);
					r.TSnd.Play();
				}
				else
				{
					r.TSnd = null;
				}
			}
			if (r.TSnd != null)
			{
				r.TSnd.SetPosition(vec);
			}
		}
		else
		{
			TurretStop(r);
		}
	}

	private void TurretStop(Rig r)
	{
		if (r.TSnd != null)
		{
			try
			{
				r.TSnd.Stop();
			}
			catch (Exception)
			{
			}
			r.TSnd = null;
		}
	}

	private void EngineCap()
	{
		List<KeyValuePair<float, Rig>> list = new List<KeyValuePair<float, Rig>>();
		for (int i = 0; i < _rigs.Count; i++)
		{
			Rig rig = _rigs[i];
			if (!rig.D.Hover || !rig.D.EngLoaded)
			{
				continue;
			}
			bool flag = false;
			try
			{
				flag = rig.State == St.Alive && rig.Mount.IsActive();
			}
			catch (Exception)
			{
			}
			if (!flag || !rig.D.EngOn)
			{
				rig.ENear = false;
				continue;
			}
			float num = CamDist(rig.Mount.Position);
			if (rig.D.EngCull > 0f && num > rig.D.EngCull)
			{
				rig.ENear = false;
			}
			else
			{
				list.Add(new KeyValuePair<float, Rig>(num, rig));
			}
		}
		list.Sort((KeyValuePair<float, Rig> x, KeyValuePair<float, Rig> y) => x.Key.CompareTo(y.Key));
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			list[num2].Value.ENear = num2 < _engMax;
		}
	}

	private float CamDist(Vec3 p)
	{
		try
		{
			return Mission.Scene.LastFinalRenderCameraPosition.Distance(p);
		}
		catch (Exception)
		{
			try
			{
				if (Mission.MainAgent != null)
				{
					return Mission.MainAgent.Position.Distance(p);
				}
			}
			catch (Exception)
			{
			}
		}
		return 0f;
	}

	private static string SafeIdx(Agent a)
	{
		try
		{
			return (a != null) ? a.Index.ToString(CultureInfo.InvariantCulture) : "?";
		}
		catch (Exception)
		{
			return "?";
		}
	}

	private void EngineRelease(Rig r)
	{
		try
		{
			EngineStop(r, (r.State == St.Gone) ? "removed (left the battle / despawned)" : "rig hidden (mission end or walker rig off)", stopSound: false);
		}
		catch (Exception)
		{
		}
		try
		{
			TurretStop(r);
		}
		catch (Exception)
		{
		}
	}

	private void HvLog(string t)
	{
		if (_hvLog > 0)
		{
			_hvLog--;
			_f.Log(t);
		}
	}

	private static float Rad(Settings s, string key, float defDeg)
	{
		return s.F(key, defDeg) * 3.14159274f / 180f;
	}

	private static string Dg(float rad)
	{
		return (rad * 180f / 3.14159274f).ToString("0.0", CultureInfo.InvariantCulture);
	}

	private void HoverLoad(Settings s, string k, WalkerDef d)
	{
		HoverHooks.Auto = AutoOf;
		HoverHooks.Side = SideOf;
		HoverHooks.Arc = ArcOf;
		d.Hover = s.B(k + "hover", def: false);
		if (d.Hover)
		{
			d.HoverH = Math.Max(0f, s.F(k + "hover_height", d.HoverH));
			d.BobAmp = Math.Max(0f, s.F(k + "bob_height", d.BobAmp));
			d.BobPeriod = Math.Max(0.3f, s.F(k + "bob_period", d.BobPeriod));
			d.BankK = s.F(k + "bank_per_turn", d.BankK);
			d.BankMax = Math.Max(0f, s.F(k + "bank_max", d.BankMax));
			d.PitchK = s.F(k + "pitch_per_accel", d.PitchK);
			d.PitchMax = Math.Max(0f, s.F(k + "pitch_max", d.PitchMax));
			d.Turret360 = s.B(k + "turret_360", def: true);
			d.TurretRate = Math.Max(0.05f, Rad(s, k + "turret_rate", 60f));
			d.GunUp = Rad(s, k + "gun_up", 25f);
			d.GunDown = Rad(s, k + "gun_down", 10f);
			d.GunRate = Math.Max(0.05f, Rad(s, k + "gun_rate", 40f));
			d.Side = d.Anim.Group(s.Str(k + "side_group", "side"));
			d.SideArc = Rad(s, k + "side_arc", 15f);
			d.SideUp = Rad(s, k + "side_up", 10f);
			d.SideDown = Rad(s, k + "side_down", 10f);
			d.SideRate = Math.Max(0.05f, Rad(s, k + "side_rate", 60f));
			string text = s.Str(k + "crew_mode", "1").Trim().ToLowerInvariant();
			d.Crew2a = text == "2a" || text == "2";
			d.Gunner = d.Crew2a && s.B(k + "gunner_drawn", def: true);
			d.AutoTurret = d.Crew2a && s.B(k + "turret_auto", def: true);
			d.SideFire = d.Crew2a && s.B(k + "side_guns_fire", def: true);
			d.GunnerAction = s.Str(k + "gunner_action", d.GunnerAction);
			d.GunnerPoint = s.Str(k + "gunner_point", d.GunnerPoint);
			d.GunnerOffset = V3(s.Str(k + "gunner_offset", null), d.GunnerOffset);
			d.GunnerPelvisZ = s.F(k + "gunner_pelvis_z", d.GunnerPelvisZ);
			d.Standoff = s.Str(k + "ai", "stock").Trim().ToLowerInvariant() == "standoff";
			d.StandMin = s.F(k + "standoff_min", d.StandMin);
			d.StandMax = Math.Max(d.StandMin + 5f, s.F(k + "standoff_max", d.StandMax));
			d.StandBack = WkMath.Clamp(s.F(k + "standoff_back", d.StandBack), d.StandMin, d.StandMax);
			d.StandThink = Math.Max(0.25f, s.F(k + "standoff_think", d.StandThink));
			d.StandStep = Math.Max(5f, s.F(k + "standoff_step", d.StandStep));
			d.StandPlayerSide = s.B(k + "standoff_player_side", def: true);
			EngineLoad(s, k, d);
			string text2 = "";
			if (!d.Anim.Clips.ContainsKey("walk"))
			{
				text2 += " | WARN no walk clip";
			}
			if (d.Anim.Group("aim_yaw").Length == 0)
			{
				text2 += " | WARN no aim_yaw group (turret does not turn)";
			}
			if (d.Anim.Group("aim_pitch").Length == 0)
			{
				text2 += " | WARN no aim_pitch group (gun does not elevate)";
			}
			if (d.Side.Length == 0)
			{
				text2 += " | no side-gun group";
			}
			if (!d.Anim.Points.ContainsKey("muzzle"))
			{
				text2 += " | WARN no muzzle point";
			}
			if (d.SideFire && (!d.Anim.Points.ContainsKey("side_muzzle_l") || !d.Anim.Points.ContainsKey("side_muzzle_r")))
			{
				d.SideFire = false;
				text2 += " | WARN side_muzzle_l / _r missing: side guns do not fire";
			}
			if (d.Gunner && !d.Anim.Points.ContainsKey(d.GunnerPoint))
			{
				text2 = text2 + " | WARN gunner point '" + d.GunnerPoint + "' not in the table (gunner on the hull origin)";
			}
			if (d.HideMount && !d.KeepHidden)
			{
				text2 += " | NOTE keep_mount_hidden = 0";
			}
			_f.Log("hover_tank_v1 walker '" + d.Id + "': hover " + F2(d.HoverH) + " m, bob " + F2(d.BobAmp) + " m / " + F1(d.BobPeriod) + " s, bank " + F2(d.BankK) + " up to " + Dg(d.BankMax) + " deg, pitch " + F2(d.PitchK) + " up to " + Dg(d.PitchMax) + " deg | turret " + (d.Turret360 ? "360 (short way)" : ("+/-" + Dg(d.AimYawMax))) + " at " + Dg(d.TurretRate) + " deg/s, gun -" + Dg(d.GunDown) + "..+" + Dg(d.GunUp) + " deg at " + Dg(d.GunRate) + " deg/s | side guns " + d.Side.Length + " part(s), arc +/-" + Dg(d.SideArc) + " up " + Dg(d.SideUp) + " down " + Dg(d.SideDown) + " | crew mode " + (d.Crew2a ? ("2a: gunner " + (d.Gunner ? ("drawn (" + d.GunnerAction + " at '" + d.GunnerPoint + "')") : "not drawn") + ", turret " + (d.AutoTurret ? "picks its own targets" : "follows the driver") + ", driver's trigger " + (d.SideFire ? "fires the side guns" : "fires the main gun")) : "1: the driver aims the turret and fires the main gun; side guns follow his aim") + " | passengers: none | AI " + (d.Standoff ? ("standoff " + F1(d.StandMin) + "-" + F1(d.StandMax) + " m (back to " + F1(d.StandBack) + " m" + (d.StandPlayerSide ? ", also your side" : ", enemy side only") + ")") : "stock") + " | size " + F2(d.Size) + ", health " + ((d.Health > 0f) ? F1(d.Health) : "engine") + ", armour small x" + F2(d.ArmSmall) + text2);
		}
	}

	private void HoverRoot(Rig r, float dt, bool alive, ref Mat3 rootM, ref Vec3 pos)
	{
		WalkerDef d = r.D;
		if (!d.Hover)
		{
			return;
		}
		float num = d.HoverH;
		if ((r.State == St.Alive) & alive)
		{
			if (r.BobT == 0f)
			{
				r.BobPh = MBRandom.RandomFloat * 6.2832f;
			}
			r.BobT += dt;
			num += d.BobAmp * (float)Math.Sin(6.2832f * r.BobT / d.BobPeriod + r.BobPh);
			float num2 = WkMath.Clamp((0f - r.YawRate) * r.Speed * d.BankK, 0f - d.BankMax, d.BankMax);
			float num3 = WkMath.Clamp(r.AccelS * d.PitchK, 0f - d.PitchMax, d.PitchMax);
			float num4 = Math.Min(1f, dt * 3f);
			r.Bank += (num2 - r.Bank) * num4;
			r.HPitch += (num3 - r.HPitch) * num4;
			rootM = WkMath.Mul(rootM, WkMath.Mul(WkMath.Axis(WkMath.Y, r.Bank), WkMath.Axis(WkMath.X, r.HPitch)));
			r.HvWinT += dt;
			r.HvWinDist += r.Speed * dt;
		}
		pos.z += num;
		r.HvLiftZ = num;
	}

	private bool HoverAim(Rig r, Mat3 rootM, float dt)
	{
		WalkerDef d = r.D;
		if (!d.Hover)
		{
			return false;
		}
		Agent riderAgent = r.Mount.RiderAgent;
		int num;
		int num2;
		if (riderAgent != null)
		{
			num = (riderAgent.IsActive() ? 1 : 0);
			if (num != 0)
			{
				num2 = ((riderAgent.IsMainAgent || riderAgent.Controller == AgentControllerType.Player) ? 1 : 0);
				goto IL_0049;
			}
		}
		else
		{
			num = 0;
		}
		num2 = 0;
		goto IL_0049;
		IL_0049:
		bool flag = (byte)num2 != 0;
		Vec3 vec = rootM.f;
		Vec3 look = rootM.f;
		if (num != 0)
		{
			if (flag && d.AutoTurret)
			{
				vec = TargetLook(r, rootM);
				look = riderAgent.LookDirection;
			}
			else if (flag)
			{
				r.AimKind = 0;
				vec = riderAgent.LookDirection;
				look = vec;
			}
			else
			{
				vec = AimLook(r, riderAgent, rootM);
				look = vec;
			}
		}
		Local(rootM, vec, out var yaw, out var pitch);
		if (!d.Turret360)
		{
			yaw = WkMath.Clamp(yaw, 0f - d.AimYawMax, d.AimYawMax);
		}
		pitch = WkMath.Clamp(pitch, 0f - d.GunDown, d.GunUp);
		float num3 = WkMath.Wrap(yaw - r.AimYaw);
		if (Math.Abs(num3) > 1.6f && r.TurnLogs < 3 && _hvLog > 0)
		{
			r.TurnLogs++;
			HvLog("TURRET short way '" + d.Id + "' agent " + r.Mount.Index + (flag ? " (player)" : " (AI)") + ": turret " + Dg(WkMath.Wrap(r.AimYaw)) + " deg -> wanted " + Dg(yaw) + " deg, turns " + Dg(num3) + " deg (" + ((num3 > 0f) ? "left" : "right") + ", the long way would be " + Dg((num3 > 0f) ? (num3 - 6.2832f) : (num3 + 6.2832f)) + ") at " + Dg(d.TurretRate) + " deg/s");
		}
		float num4 = WkMath.Clamp(num3, (0f - d.TurretRate) * dt, d.TurretRate * dt);
		float aimYaw = r.AimYaw;
		r.AimYaw = WkMath.Wrap(r.AimYaw + num4);
		if (Math.Abs(aimYaw) > 2.6f && Math.Abs(r.AimYaw) > 2.6f && Math.Sign(aimYaw) != Math.Sign(r.AimYaw))
		{
			r.HvTurns++;
		}
		r.HvYawMin = Math.Min(r.HvYawMin, r.AimYaw);
		r.HvYawMax = Math.Max(r.HvYawMax, r.AimYaw);
		r.AimPitch += WkMath.Clamp(pitch - r.AimPitch, (0f - d.GunRate) * dt, d.GunRate * dt);
		if (d.Side.Length != 0)
		{
			Local(rootM, look, out var yaw2, out var pitch2);
			yaw2 = WkMath.Clamp(yaw2, 0f - d.SideArc, d.SideArc);
			pitch2 = WkMath.Clamp(pitch2, 0f - d.SideDown, d.SideUp);
			r.SideYaw += WkMath.Clamp(yaw2 - r.SideYaw, (0f - d.SideRate) * dt, d.SideRate * dt);
			r.SidePitch += WkMath.Clamp(pitch2 - r.SidePitch, (0f - d.SideRate) * dt, d.SideRate * dt);
		}
		return true;
	}

	private static void Local(Mat3 rootM, Vec3 look, out float yaw, out float pitch)
	{
		Vec3 vec = new Vec3(Vec3.DotProduct(look, rootM.s), Vec3.DotProduct(look, rootM.f), Vec3.DotProduct(look, rootM.u));
		float length = vec.Length;
		if (length < 1E-05f)
		{
			yaw = 0f;
			pitch = 0f;
		}
		else
		{
			yaw = (float)Math.Atan2(0f - vec.x, vec.y);
			pitch = (float)Math.Asin(WkMath.Clamp(vec.z / length, -1f, 1f));
		}
	}

	private Vec3 TargetLook(Rig r, Mat3 rootM)
	{
		Agent aimAgent = r.AimAgent;
		if (aimAgent != null && aimAgent.IsActive() && _time - r.AimNoteT < 6f)
		{
			Vec3 result = aimAgent.Position + new Vec3(0f, 0f, 1.2f) - HeadPivotWorld(r);
			if (result.LengthSquared > 0.01f)
			{
				result.Normalize();
				r.AimKind = 2;
				return result;
			}
		}
		r.AimKind = 3;
		return rootM.f;
	}

	private MatrixFrame HoverPart(Rig r, int p, MatrixFrame f, float[] q)
	{
		WalkerDef d = r.D;
		if (!d.Hover || d.Side.Length == 0 || Array.IndexOf(d.Side, p) < 0)
		{
			return f;
		}
		if (Math.Abs(r.SideYaw) < 0.0001f && Math.Abs(r.SidePitch) < 0.0001f)
		{
			return f;
		}
		int num = p * 7;
		Vec3 pivot = new Vec3(q[num + 4], q[num + 5], q[num + 6]);
		f = WkMath.RotAbout(f, WkMath.Axis(WkMath.X, r.SidePitch), pivot);
		return WkMath.RotAbout(f, WkMath.Axis(WkMath.Z, r.SideYaw), pivot);
	}

	private void HoverTick(Rig r, MatrixFrame root, float dt)
	{
		WalkerDef d = r.D;
		if (d.Hover)
		{
			bool flag = r.State == St.Alive && r.Mount.IsActive();
			EngineTick(r, dt, flag);
			if ((!r.HvLogged & flag) && r.HasFrame)
			{
				r.HvLogged = true;
				_sHvBuilt++;
				HvLog("HOVER built '" + d.Id + "' agent " + r.Mount.Index + ": drawn root " + F2(r.RootFrame.origin.z - r.Mount.Position.z) + " m above the engine mount (hover " + F2(d.HoverH) + " + bob), driver " + ((r.Mount.RiderAgent != null) ? (r.Mount.RiderAgent.Name + "#" + r.Mount.RiderAgent.Index + (IsPlayers(r) ? " (player)" : " (AI)")) : "none") + ", crew mode " + (d.Crew2a ? "2a" : "1"));
			}
			GunnerTick(r, root, dt, flag);
			if (d.Standoff)
			{
				StandoffTick(r, dt, flag);
			}
			if (flag && r.HvWinT >= 10f)
			{
				HvLog("hover stat '" + d.Id + "' agent " + r.Mount.Index + (IsPlayers(r) ? " (player)" : " (AI)") + " last 10 s: speed avg " + F2(r.HvWinDist / Math.Max(0.1f, r.HvWinT)) + " m/s | lift " + F2(r.HvLiftZ) + " m, bank " + Dg(r.Bank) + " deg, nose " + Dg(r.HPitch) + " deg | turret " + Dg(r.AimYaw) + " deg (range " + Dg(r.HvYawMin) + ".." + Dg(r.HvYawMax) + ", passed straight behind " + r.HvTurns + "x), gun " + Dg(r.AimPitch) + " deg, aim " + ((r.AimKind == 0) ? "player look" : ((r.AimKind == 1) ? "pilot look" : ((r.AimKind == 2) ? ("own target " + ((r.AimAgent != null) ? (r.AimAgent.Name + "#" + r.AimAgent.Index) : "?")) : "forward (no target)"))) + " | side guns " + Dg(r.SideYaw) + " / " + Dg(r.SidePitch) + " deg, side shots " + r.HvSide + " | gunner " + ((r.GCopy != null) ? "drawn" : "none") + " | standoff " + StandName(r.StandState) + " | health " + F1(r.Mount.Health) + " / " + F1(r.Mount.HealthLimit));
				r.HvWinT = 0f;
				r.HvWinDist = 0f;
				r.HvYawMin = r.AimYaw;
				r.HvYawMax = r.AimYaw;
				r.HvTurns = 0;
			}
			_hvSummaryT -= dt;
			if (_hvSummaryT <= 0f)
			{
				_hvSummaryT = 30f;
				HvLog("hover summary: tanks drawn " + _sHvBuilt + ", gunner copies " + _sGunners + " (failed " + _sGunnerFail + "), side-gun shots " + _sSide + ", turret shots for the player " + _sAuto + ", standoff: backed off " + _sStandBack + "x, held " + _sStandHold + "x, released " + _sStandFree + "x" + (_standBroken ? (", OFF after an error (" + _sStandFail + ")") : ""));
			}
		}
	}

	private static string StandName(int s)
	{
		return s switch
		{
			2 => "backing off", 
			1 => "holding", 
			0 => "free", 
			_ => "-", 
		};
	}

	private void GunnerTick(Rig r, MatrixFrame root, float dt, bool alive)
	{
		WalkerDef d = r.D;
		Agent agent = ((alive && d.Gunner) ? r.Mount.RiderAgent : null);
		if (agent != null && (!agent.IsActive() || !agent.IsHuman))
		{
			agent = null;
		}
		if (agent != r.GOf)
		{
			DropGunner(r);
			if (agent != null)
			{
				MakeGunner(r, agent, root);
			}
		}
		if (r.GCopy == null)
		{
			return;
		}
		bool flag = !r.GCal;
		if (r.GCalT < 1.6f)
		{
			float gCalT = r.GCalT;
			r.GCalT += dt;
			if ((int)(gCalT * 2f) != (int)(r.GCalT * 2f))
			{
				flag = true;
			}
		}
		if (flag)
		{
			r.GCal = true;
			if (WkRefl.PelvisOf(r.GVis, out var p) && p.z > 0.4f && p.z < 2.2f && Math.Abs(p.x) < 0.5f && Math.Abs(p.y) < 0.8f)
			{
				r.GPelvis = p;
			}
		}
		WkAnim anim = d.Anim;
		Vec3 vec = (anim.Points.ContainsKey(d.GunnerPoint) ? anim.Points[d.GunnerPoint] : Vec3.Zero);
		if (!anim.PointPart.TryGetValue(d.GunnerPoint, out var value))
		{
			value = -1;
		}
		Mat3 m = root.rotation;
		if (value >= 0)
		{
			MatrixFrame f = PartFrame(r, value);
			vec = WkMath.ToWorld(f, vec);
			m = WkMath.Mul(root.rotation, f.rotation);
		}
		Vec3 vec2 = WkMath.ToWorld(root, (vec + d.GunnerOffset) * d.Size);
		MatrixFrame f2 = WkMath.MF(m, vec2 - WkMath.Mul(m, r.GPelvis));
		WkRefl.SetVisualsFrame(r.GVis, f2);
	}

	private void MakeGunner(Rig r, Agent drv, MatrixFrame root)
	{
		object obj = WkRefl.MakeRiderCopy(Mission, drv, r.D.GunnerAction, r.HasFrame ? r.RootFrame : root, weapons: false, out var vis);
		r.GOf = drv;
		if (obj == null || vis == null)
		{
			_sGunnerFail++;
			HvLog("GUNNER copy FAILED for '" + r.D.Id + "' agent " + r.Mount.Index + " (" + WkRefl.LastError + "): no drawn gunner on this tank");
			return;
		}
		r.GCopy = obj;
		r.GVis = vis;
		r.GCal = false;
		r.GCalT = 0f;
		r.GPelvis = new Vec3(0f, 0f, r.D.GunnerPelvisZ);
		_sGunners++;
		if (_sGunners <= 3)
		{
			HvLog("GUNNER copy made on '" + r.D.Id + "' agent " + r.Mount.Index + ": outfit of " + drv.Name + "#" + drv.Index + " (no weapons), pose " + r.D.GunnerAction + ", in '" + r.D.GunnerPoint + "' turning with the turret");
		}
	}

	private void DropGunner(Rig r)
	{
		if (r.GCopy != null)
		{
			WkRefl.DropCopy(r.GVis);
			r.GCopy = null;
			r.GVis = null;
		}
		r.GOf = null;
	}

	private void StandoffTick(Rig r, float dt, bool alive)
	{
		if (_standBroken)
		{
			return;
		}
		WalkerDef d = r.D;
		r.StandT -= dt;
		if (r.StandT > 0f)
		{
			return;
		}
		r.StandT = d.StandThink;
		Agent agent = (alive ? r.Mount.RiderAgent : null);
		try
		{
			bool flag = agent != null && agent.IsActive() && !agent.IsMainAgent && agent.Controller != AgentControllerType.Player;
			if (flag && !d.StandPlayerSide && Mission.PlayerTeam != null && agent.Team == Mission.PlayerTeam)
			{
				flag = false;
			}
			if (flag)
			{
				try
				{
					if (agent.IsRetreating())
					{
						flag = false;
					}
				}
				catch (Exception)
				{
				}
			}
			if (!flag)
			{
				StandRelease(r, agent);
				return;
			}
			Vec3 position = r.Mount.Position;
			Agent agent2 = null;
			float num = float.MaxValue;
			_hvNear.Clear();
			Mission.GetNearbyEnemyAgents(position.AsVec2, d.StandMax, agent.Team, _hvNear);
			for (int i = 0; i < _hvNear.Count; i++)
			{
				Agent agent3 = _hvNear[i];
				if (agent3 != null && agent3.IsActive() && !agent3.IsMount)
				{
					float num2 = agent3.Position.AsVec2.Distance(position.AsVec2);
					if (num2 < num)
					{
						num = num2;
						agent2 = agent3;
					}
				}
			}
			if (agent2 == null || num > d.StandMax)
			{
				StandRelease(r, agent);
				return;
			}
			Vec3 vec2;
			int num3;
			if (num < d.StandMin)
			{
				Vec3 vec = position - agent2.Position;
				vec.z = 0f;
				if (vec.LengthSquared < 0.01f)
				{
					vec = -r.Mount.Frame.rotation.f;
				}
				vec.Normalize();
				vec2 = position + vec * Math.Min(d.StandStep, d.StandBack - num);
				num3 = 2;
				_sStandBack++;
			}
			else
			{
				vec2 = position;
				num3 = 1;
				_sStandHold++;
			}
			WorldPosition position2 = new WorldPosition(Mission.Scene, UIntPtr.Zero, vec2, hasValidZ: false);
			agent.SetScriptedPosition(ref position2, addHumanLikeDelay: false);
			r.Scripted = true;
			r.StandRider = agent;
			if (num3 != r.StandState)
			{
				HvLog("STANDOFF '" + d.Id + "' agent " + r.Mount.Index + " driver " + agent.Name + "#" + agent.Index + ": nearest enemy " + agent2.Name + "#" + agent2.Index + " at " + F1(num) + " m -> " + ((num3 == 2) ? ("backing off toward " + V(vec2) + " (keep " + F1(d.StandMin) + "-" + F1(d.StandMax) + " m)") : "holding and shelling"));
				r.StandState = num3;
			}
		}
		catch (Exception ex2)
		{
			_sStandFail++;
			_standBroken = true;
			try
			{
				StandRelease(r, agent);
			}
			catch (Exception)
			{
			}
			_f.Log("STANDOFF switched off for this battle after an error (" + ex2.GetType().Name + ": " + ex2.Message + ") - AI tanks drive with the stock AI");
		}
	}

	private void StandRelease(Rig r, Agent rider)
	{
		if (r.Scripted)
		{
			r.Scripted = false;
			Agent agent = rider ?? r.StandRider;
			r.StandRider = null;
			try
			{
				if (agent != null && agent.IsActive())
				{
					agent.DisableScriptedMovement();
				}
			}
			catch (Exception)
			{
			}
			_sStandFree++;
			if (r.StandState != 0)
			{
				HvLog("STANDOFF '" + r.D.Id + "' agent " + r.Mount.Index + ": released (no enemy within " + F1(r.D.StandMax) + " m, a player driver or retreating) - the formation AI drives");
			}
		}
		r.StandState = 0;
	}

	private void HoverRelease(Rig r)
	{
		if (!r.D.Hover)
		{
			return;
		}
		EngineRelease(r);
		DropGunner(r);
		if (!r.Scripted)
		{
			return;
		}
		r.Scripted = false;
		Agent agent = r.StandRider ?? r.Mount.RiderAgent;
		r.StandRider = null;
		try
		{
			if (agent != null && agent.IsActive())
			{
				agent.DisableScriptedMovement();
			}
		}
		catch (Exception)
		{
		}
	}

	private bool AutoOf(Agent mount)
	{
		if (mount == null || !_byMount.TryGetValue(mount, out var value) || !value.D.AutoTurret || value.State != St.Alive)
		{
			return false;
		}
		Agent riderAgent = mount.RiderAgent;
		if (riderAgent != null && (riderAgent.IsMainAgent || riderAgent.Controller == AgentControllerType.Player))
		{
			_sAuto++;
			if (_sAuto == 1)
			{
				HvLog("TURRET AUTO: the player's '" + value.D.Id + "' agent " + mount.Index + " - the drawn gunner's turret picks and fires at its own targets (crew mode 2a); your trigger fires the side guns");
			}
		}
		return true;
	}

	private bool SideOf(Agent mount, int shot, ref Vec3 pos, ref Vec3 nose)
	{
		if (mount == null || !_byMount.TryGetValue(mount, out var value) || !value.D.SideFire || value.State != St.Alive || !value.HasFrame)
		{
			return false;
		}
		string text = (((shot & 1) == 0) ? "side_muzzle_l" : "side_muzzle_r");
		WkAnim anim = value.D.Anim;
		if (!anim.PointPart.TryGetValue(text, out var value2) || !anim.Points.TryGetValue(text, out var value3))
		{
			return false;
		}
		Vec3 vec = ((value2 < 0) ? value3 : WkMath.ToWorld(PartFrame(value, value2), value3));
		pos = WkMath.ToWorld(value.RootFrame, vec * value.D.Size);
		nose = value.RootFrame.rotation.f;
		value.HvSide++;
		_sSide++;
		if (_sSide <= 2)
		{
			HvLog("SIDE GUN shot '" + value.D.Id + "' agent " + mount.Index + " from " + text + " at " + V(pos) + " (" + F2(pos.z - value.Mount.Position.z) + " m up), side guns at " + Dg(value.SideYaw) + " deg");
		}
		return true;
	}

	private bool ArcOf(Agent mount, ref float yaw, ref float up, ref float down)
	{
		if (mount == null || !_byMount.TryGetValue(mount, out var value) || !value.D.SideFire)
		{
			return false;
		}
		yaw = value.D.SideArc * 180f / 3.14159274f + 2f;
		up = value.D.SideUp * 180f / 3.14159274f + 2f;
		down = value.D.SideDown * 180f / 3.14159274f + 2f;
		return true;
	}

	internal WalkerRigBehavior(Feature f, Settings s)
	{
		_f = f;
		_s = s;
		_current = this;
	}

	private void Log(string t)
	{
		if (_debug && _logLeft > 0)
		{
			_logLeft--;
			_f.Log(t);
		}
	}

	private static string F2(float v)
	{
		return v.ToString("0.00", CultureInfo.InvariantCulture);
	}

	private static string V(Vec3 v)
	{
		return F2(v.x) + "," + F2(v.y) + "," + F2(v.z);
	}

	private static Vec3 V3(string s, Vec3 def)
	{
		if (string.IsNullOrEmpty(s))
		{
			return def;
		}
		string[] array = s.Split(new char[2] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length == 3 && float.TryParse(array[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && float.TryParse(array[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var result2) && float.TryParse(array[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var result3))
		{
			return new Vec3(result, result2, result3);
		}
		return def;
	}

	private void Load()
	{
		_loaded = true;
		Settings s = _s;
		_enabled = s.B("enabled", def: true);
		_debug = s.F("debug", 1f) >= 0.5f;
		_hierarchy = s.B("hierarchy", def: true);
		_lodNear = s.F("lod_near", _lodNear);
		_lodMid = s.F("lod_mid", _lodMid);
		_lodCull = s.F("lod_cull", _lodCull);
		if (!_enabled)
		{
			_f.Log("walker rig: enabled = 0 - nothing drawn, walkers are the horse-clip mounts of today");
			return;
		}
		string[] array = s.Str("walkers", "atrt").Split(new char[1] { ',' });
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (text.Length == 0)
			{
				continue;
			}
			WalkerDef walkerDef = new WalkerDef();
			walkerDef.Id = text;
			string text2 = text + ".";
			string text3 = s.Str(text2 + "anim_file", "sw_walker_" + text + "_anim.txt");
			string error = null;
			string text4 = Swtc.DataPath(text3);
			try
			{
				if (File.Exists(text4))
				{
					walkerDef.Anim = WkAnim.Load(text4, out error);
				}
				else
				{
					error = "file not found: " + text4;
				}
			}
			catch (Exception ex)
			{
				error = ex.Message;
				walkerDef.Anim = null;
			}
			if (walkerDef.Anim == null)
			{
				_f.Log("WARN walker '" + text + "': table " + text3 + " not read (" + error + ") - this walker type stays a horse-clip mount");
				continue;
			}
			walkerDef.Prefix = s.Str(text2 + "mesh_prefix", "sw_wr_" + text + "_");
			string[] array2 = s.Str(text2 + "items", "").Split(new char[1] { ',' });
			foreach (string text5 in array2)
			{
				if (text5.Trim().Length > 0)
				{
					walkerDef.Items.Add(text5.Trim());
				}
			}
			array2 = s.Str(text2 + "monsters", "").Split(new char[1] { ',' });
			foreach (string text6 in array2)
			{
				if (text6.Trim().Length > 0)
				{
					walkerDef.Monsters.Add(text6.Trim());
				}
			}
			walkerDef.Rider = s.B(text2 + "rider_on_seat", walkerDef.Rider);
			walkerDef.Aim = s.B(text2 + "aim", walkerDef.Aim);
			walkerDef.Ground = s.B(text2 + "ground_follow", walkerDef.Ground);
			walkerDef.HideMount = s.B(text2 + "hide_mount", walkerDef.HideMount);
			walkerDef.HideRider = s.B(text2 + "hide_rider", walkerDef.HideRider);
			walkerDef.CopyWeapons = s.B(text2 + "rider_copy_weapons", walkerDef.CopyWeapons);
			walkerDef.RiderAction = s.Str(text2 + "rider_action", walkerDef.RiderAction);
			walkerDef.RiderPelvisZ = s.F(text2 + "rider_pelvis_z", walkerDef.RiderPelvisZ);
			walkerDef.SeatOffset = V3(s.Str(text2 + "seat_offset", null), walkerDef.SeatOffset);
			walkerDef.TurnRate = s.F(text2 + "turn_rate", walkerDef.TurnRate);
			walkerDef.MinMove = s.F(text2 + "min_move_speed", walkerDef.MinMove);
			walkerDef.TurnClipYaw = s.F(text2 + "turn_clip_yaw", walkerDef.TurnClipYaw);
			walkerDef.TurnStartRate = s.F(text2 + "turn_start_rate", walkerDef.TurnStartRate);
			walkerDef.Blend = Math.Max(0.02f, s.F(text2 + "blend", walkerDef.Blend));
			walkerDef.AimYawMax = s.F(text2 + "aim_yaw_max", walkerDef.AimYawMax);
			walkerDef.AimPitchUp = s.F(text2 + "aim_pitch_up", walkerDef.AimPitchUp);
			walkerDef.AimPitchDown = s.F(text2 + "aim_pitch_down", walkerDef.AimPitchDown);
			walkerDef.AimRate = s.F(text2 + "aim_rate", walkerDef.AimRate);
			walkerDef.TiltMax = s.F(text2 + "tilt_max", walkerDef.TiltMax);
			walkerDef.ProbeFront = s.F(text2 + "probe_front", walkerDef.ProbeFront);
			walkerDef.ProbeSide = s.F(text2 + "probe_side", walkerDef.ProbeSide);
			walkerDef.MaxSpeed = s.F(text2 + "max_speed", walkerDef.MaxSpeed);
			walkerDef.DeathTime = Math.Max(0.1f, s.F(text2 + "death_time", walkerDef.DeathTime));
			walkerDef.DeathDrop = s.F(text2 + "death_drop", walkerDef.DeathDrop);
			walkerDef.DeathPitch = s.F(text2 + "death_pitch", walkerDef.DeathPitch);
			walkerDef.DeathRoll = s.F(text2 + "death_roll", walkerDef.DeathRoll);
			walkerDef.DeathSplay = s.F(text2 + "death_splay", walkerDef.DeathSplay);
			walkerDef.WreckSeconds = s.F(text2 + "wreck_seconds", walkerDef.WreckSeconds);
			GaitLoad(s, text2, walkerDef);
			HoverLoad(s, text2, walkerDef);
			_defs.Add(walkerDef);
			_f.Log("walker '" + text + "': " + walkerDef.Anim.Parts.Length + " parts, clips " + string.Join(",", new List<string>(walkerDef.Anim.Clips.Keys).ToArray()) + ", stride " + F2(walkerDef.Anim.V("stride", 0f)) + " m | items " + string.Join(",", walkerDef.Items.ToArray()) + " | rider on seat " + (walkerDef.Rider ? ("on (" + walkerDef.RiderAction + ")") : "off") + " | aim " + (walkerDef.Aim ? "on" : "off") + " | ground follow " + (walkerDef.Ground ? "on" : "off") + " | max speed " + ((walkerDef.MaxSpeed > 0f) ? F2(walkerDef.MaxSpeed) : "engine"));
		}
		_f.Log("walker rig battle start: " + _defs.Count + " walker type(s), hierarchy " + (int)(_hierarchy ? 1 : 0) + ((s.Bad.Count > 0) ? (" | UNREADABLE LINES: " + string.Join(" / ", s.Bad.ToArray())) : ""));
	}

	private WalkerDef Match(Agent a)
	{
		string text = null;
		string text2 = null;
		try
		{
			if (a.Monster != null)
			{
				text = a.Monster.StringId;
			}
		}
		catch (Exception)
		{
		}
		try
		{
			ItemObject itemObject = null;
			if (a.SpawnEquipment != null)
			{
				itemObject = a.SpawnEquipment[EquipmentIndex.ArmorItemEndSlot].Item;
			}
			if (itemObject == null && a.RiderAgent != null && a.RiderAgent.SpawnEquipment != null)
			{
				itemObject = a.RiderAgent.SpawnEquipment[EquipmentIndex.ArmorItemEndSlot].Item;
			}
			if (itemObject != null)
			{
				text2 = itemObject.StringId;
			}
		}
		catch (Exception)
		{
		}
		for (int i = 0; i < _defs.Count; i++)
		{
			WalkerDef walkerDef = _defs[i];
			if (text2 != null && walkerDef.Items.Contains(text2))
			{
				return walkerDef;
			}
			if (text != null && walkerDef.Monsters.Contains(text))
			{
				return walkerDef;
			}
		}
		return null;
	}

	public override void OnAgentBuild(Agent agent, Banner banner)
	{
		if (_f.Off)
		{
			return;
		}
		try
		{
			if (!_loaded)
			{
				Load();
			}
			if (_enabled && _defs.Count != 0 && agent != null && agent.IsMount && !_byMount.ContainsKey(agent))
			{
				WalkerDef walkerDef = Match(agent);
				if (walkerDef != null)
				{
					Build(agent, walkerDef);
				}
				else
				{
					_notWalker.Add(agent);
				}
			}
		}
		catch (Exception e)
		{
			Fail("OnAgentBuild", e);
		}
	}

	private void Scan()
	{
		foreach (Agent agent in Mission.Agents)
		{
			if (agent != null && agent.IsMount && agent.IsActive() && !_byMount.ContainsKey(agent) && !_notWalker.Contains(agent))
			{
				WalkerDef walkerDef = Match(agent);
				if (walkerDef != null)
				{
					Build(agent, walkerDef);
				}
				else
				{
					_notWalker.Add(agent);
				}
			}
		}
	}

	private GameEntity Part(Scene scene, string mesh, ref int missing)
	{
		GameEntity gameEntity = GameEntity.CreateEmpty(scene, isModifiableFromEditor: false, createPhysics: false, callScriptCallbacks: false);
		MetaMesh metaMesh = null;
		try
		{
			metaMesh = MetaMesh.GetCopy(mesh, showErrors: true, mayReturnNull: true);
		}
		catch (Exception)
		{
			metaMesh = null;
		}
		if (metaMesh != null)
		{
			gameEntity.AddMultiMesh(metaMesh);
		}
		else
		{
			missing++;
			if (!_missing.Contains(mesh))
			{
				_missing.Add(mesh);
			}
		}
		return gameEntity;
	}

	private void Build(Agent mount, WalkerDef d)
	{
		Scene scene = Mission.Scene;
		int parts = d.Parts;
		int missing = 0;
		Rig rig = new Rig();
		rig.D = d;
		rig.Mount = mount;
		rig.Root = GameEntity.CreateEmpty(scene, isModifiableFromEditor: false, createPhysics: false, callScriptCallbacks: false);
		rig.P = new GameEntity[parts];
		for (int i = 0; i < parts; i++)
		{
			rig.P[i] = Part(scene, d.Prefix + d.Anim.Parts[i], ref missing);
			if (_hierarchy && !WkRefl.Call(rig.Root, "AddChild", rig.P[i], false))
			{
				_hierarchy = false;
			}
		}
		if (missing == parts)
		{
			for (int j = 0; j < parts; j++)
			{
				rig.P[j].SetVisibilityExcludeParents(visible: false);
			}
			_notWalker.Add(mount);
			_f.Log("WARN walker '" + d.Id + "' agent " + mount.Index + ": none of the " + parts + " part meshes " + d.Prefix + "* exists (Kit import missing?) - left as the horse-clip mount");
			return;
		}
		rig.Pose = new float[parts * 7];
		rig.Tmp = new float[parts * 7];
		rig.Snap = new float[parts * 7];
		rig.IdleT = MBRandom.RandomFloat * 2f;
		d.Anim.Clips["idle"].SamplePhase(0f, parts, rig.Pose);
		Vec3 f = mount.Frame.rotation.f;
		rig.Yaw = (float)Math.Atan2(0f - f.x, f.y);
		_rigs.Add(rig);
		_byMount[mount] = rig;
		_sBuilt++;
		if (d.HideMount)
		{
			HideMount(rig);
		}
		if (d.MaxSpeed > 0f)
		{
			try
			{
				mount.SetMaximumSpeedLimit(d.MaxSpeed, isMultiplier: false);
				rig.SpeedCapped = true;
			}
			catch (Exception ex)
			{
				Log("max_speed not applied: " + ex.Message);
			}
		}
		GaitBuild(rig);
		if (_sBuilt <= 3 || missing > 0)
		{
			_f.Log("walker '" + d.Id + "' drawn for mount agent " + mount.Index + ((missing > 0) ? (" - WARN " + missing + " of " + parts + " part meshes missing: " + string.Join(", ", _missing.ToArray()) + " (not imported in the Kit?)") : "") + ((_sBuilt == 3) ? "; further walkers only counted" : ""));
		}
	}

	private void HideMount(Rig r)
	{
		if (WkRefl.SetVisible(r.Mount, v: false))
		{
			r.MountHidden = true;
		}
		else
		{
			Log("mount hide failed: " + WkRefl.LastError);
		}
	}

	private void RiderTick(Rig r, MatrixFrame root, float dt)
	{
		Agent agent = ((r.State == St.Alive && r.Mount.IsActive()) ? r.Mount.RiderAgent : null);
		if (agent != null && (!agent.IsActive() || !agent.IsHuman))
		{
			agent = null;
		}
		if (agent != r.Rider)
		{
			if (r.Rider != null && agent == null && r.State == St.Alive && r.Rider.IsActive())
			{
				_sDismounted++;
			}
			ReleaseRider(r);
			r.Rider = agent;
			if (agent != null && r.D.Rider)
			{
				MakeCopy(r, agent);
			}
			else if (agent != null && r.D.HideRider)
			{
				r.CopyOf = agent;
				r.HideCheckT = 0f;
			}
		}
		if (agent != null && r.Copy == null && r.D.HideRider && !r.D.Rider)
		{
			r.HideCheckT -= dt;
			if (r.HideCheckT <= 0f)
			{
				r.HideCheckT = 0.5f;
				if (WkRefl.SetVisible(agent, v: false))
				{
					r.RiderHidden = true;
				}
			}
		}
		else
		{
			if (r.Copy == null || agent == null)
			{
				return;
			}
			r.HideCheckT -= dt;
			if (r.HideCheckT <= 0f)
			{
				r.HideCheckT = 0.5f;
				if (WkRefl.SetVisible(agent, v: false))
				{
					r.RiderHidden = true;
				}
				if (r.D.HideMount && r.MountHidden)
				{
					WkRefl.SetVisible(r.Mount, v: false);
				}
			}
			bool flag = !r.CopyCal;
			if (r.CopyCalT < 1.6f)
			{
				float copyCalT = r.CopyCalT;
				r.CopyCalT += dt;
				if ((int)(copyCalT * 2f) != (int)(r.CopyCalT * 2f))
				{
					flag = true;
				}
			}
			if (flag)
			{
				r.CopyCal = true;
				if (WkRefl.PelvisOf(r.CopyVis, out var p) && p.z > 0.4f && p.z < 2.2f && Math.Abs(p.x) < 0.5f && Math.Abs(p.y) < 0.8f)
				{
					r.CopyPelvis = p;
					_sCal++;
				}
			}
			WkAnim anim = r.D.Anim;
			int value = -1;
			Vec3 vec = (anim.Points.ContainsKey("seat") ? anim.Points["seat"] : new Vec3(0f, 0f, 1.6f));
			if (!anim.PointPart.TryGetValue("seat", out value))
			{
				value = -1;
			}
			Mat3 m = root.rotation;
			if (value >= 0)
			{
				MatrixFrame f = PartFrame(r, value);
				vec = WkMath.ToWorld(f, vec);
				m = WkMath.Mul(root.rotation, f.rotation);
			}
			vec = (vec + r.D.SeatOffset) * r.D.Size;
			Vec3 vec2 = WkMath.ToWorld(root, vec);
			Vec3 copyPelvis = r.CopyPelvis;
			MatrixFrame f2 = WkMath.MF(m, vec2 - WkMath.Mul(m, copyPelvis));
			WkRefl.SetVisualsFrame(r.CopyVis, f2);
		}
	}

	private void MakeCopy(Rig r, Agent rider)
	{
		object obj = WkRefl.MakeRiderCopy(Mission, rider, r.D.RiderAction, r.HasFrame ? r.RootFrame : rider.Frame, r.D.CopyWeapons, out var vis);
		if (obj == null || vis == null)
		{
			_sCopyFail++;
			Log("rider copy failed (" + WkRefl.LastError + "): the real rider stays visible on this walker");
			return;
		}
		r.Copy = obj;
		r.CopyVis = vis;
		r.CopyOf = rider;
		r.CopyCal = false;
		r.CopyCalT = 0f;
		r.HideCheckT = 0f;
		r.CopyPelvis = new Vec3(0f, 0f, r.D.RiderPelvisZ);
		_sCopies++;
		if (_sCopies <= 3)
		{
			Log("rider copy made for " + rider.Name + "#" + rider.Index + " on walker agent " + r.Mount.Index + " (action " + r.D.RiderAction + ")");
		}
	}

	private void ReleaseRider(Rig r)
	{
		if (r.Copy != null)
		{
			WkRefl.DropCopy(r.CopyVis);
			r.Copy = null;
			r.CopyVis = null;
		}
		if (r.CopyOf != null && r.RiderHidden && r.CopyOf.IsActive())
		{
			WkRefl.SetVisible(r.CopyOf, v: true);
		}
		r.CopyOf = null;
		r.RiderHidden = false;
	}

	public override void OnAgentRemoved(Agent affected, Agent affector, AgentState state, KillingBlow blow)
	{
		if (_f.Off || affected == null)
		{
			return;
		}
		try
		{
			if (_byMount.TryGetValue(affected, out var value))
			{
				if (value.State == St.Alive)
				{
					ReleaseRider(value);
					if (state == AgentState.Killed || state == AgentState.Unconscious)
					{
						Array.Copy(value.Pose, value.Snap, value.Pose.Length);
						value.State = St.Dead;
						value.StateT = 0f;
						_sDeaths++;
						Log("walker '" + value.D.Id + "' agent " + affected.Index + " destroyed: parts collapse" + (value.D.Anim.Clips.ContainsKey("death") ? " (death clip)" : " (procedural)"));
						GaitDeath(value);
					}
					else
					{
						value.State = St.Gone;
						HideRig(value);
					}
				}
				return;
			}
			for (int i = 0; i < _rigs.Count; i++)
			{
				if (_rigs[i].CopyOf == affected)
				{
					_sRiderKilled++;
					ReleaseRider(_rigs[i]);
					_rigs[i].Rider = null;
				}
			}
		}
		catch (Exception e)
		{
			Fail("OnAgentRemoved", e);
		}
	}

	public override void OnMissionTick(float dt)
	{
		if (_f.Off)
		{
			return;
		}
		try
		{
			if (!_loaded)
			{
				Load();
			}
			if (!_enabled || _defs.Count == 0 || dt <= 0f)
			{
				return;
			}
			_time += dt;
			_scanT -= dt;
			if (_scanT <= 0f)
			{
				_scanT = 1f;
				Scan();
			}
			if (_rigs.Count != 0)
			{
				Vec3 cam = Vec3.Zero;
				bool hasCam = false;
				try
				{
					cam = Mission.Scene.LastFinalRenderCameraPosition;
					hasCam = true;
				}
				catch (Exception)
				{
				}
				for (int i = 0; i < _rigs.Count; i++)
				{
					Tick(_rigs[i], dt, cam, hasCam);
				}
				GaitFrame(dt);
				if (_time >= _nextSummary)
				{
					_nextSummary = _time + 30f;
					Summary("t=" + _time.ToString("0", CultureInfo.InvariantCulture));
				}
			}
		}
		catch (Exception e)
		{
			Fail("OnMissionTick", e);
		}
	}

	private void StartBlend(Rig r, string mode)
	{
		if (!(r.Mode == mode))
		{
			Array.Copy(r.Pose, r.Snap, r.Pose.Length);
			r.BlendT = 0f;
			r.BlendLen = r.D.Blend;
			r.Mode = mode;
		}
	}

	private void Tick(Rig r, float dt, Vec3 cam, bool hasCam)
	{
		if (r.State == St.Gone)
		{
			return;
		}
		WalkerDef d = r.D;
		WkAnim anim = d.Anim;
		int parts = d.Parts;
		bool flag = r.State == St.Alive && r.Mount.IsActive();
		Vec3 pos = (flag ? r.Mount.Position : r.LastPos);
		Vec3 v = (r.HasPos ? (pos - r.LastPos) : Vec3.Zero);
		v.z = 0f;
		float num = v.Length;
		if (num > 3f)
		{
			num = 0f;
			v = Vec3.Zero;
		}
		r.Speed = r.Speed * 0.8f + num / dt * 0.2f;
		r.LastPos = pos;
		r.HasPos = true;
		r.StateT += dt;
		float yaw = r.Yaw;
		if (flag)
		{
			Vec3 f = r.Mount.Frame.rotation.f;
			if (f.AsVec2.LengthSquared > 0.0001f)
			{
				float num2 = WkMath.Wrap((float)Math.Atan2(0f - f.x, f.y) - r.Yaw);
				float num3 = d.TurnRate * dt;
				r.Yaw += ((num2 > num3) ? num3 : ((num2 < 0f - num3) ? (0f - num3) : num2));
			}
		}
		float num4 = WkMath.Wrap(r.Yaw - yaw) / dt;
		r.YawRate = r.YawRate * 0.8f + num4 * 0.2f;
		Mat3 a = WkMath.Axis(WkMath.Z, r.Yaw);
		float num5 = Vec3.DotProduct(v, a.f);
		if (r.State == St.Alive)
		{
			float num6 = Math.Max(0.2f, anim.V("stride", 3f) * d.Size);
			if (r.Speed > d.MinMove)
			{
				StartBlend(r, "walk");
				r.Phase += num5 / num6;
				anim.Clips["walk"].SamplePhase(r.Phase, parts, r.Tmp);
			}
			else if (Math.Abs(r.YawRate) > d.TurnStartRate && anim.Clips.ContainsKey((r.YawRate > 0f) ? "turn_l" : "turn_r"))
			{
				string text = ((r.YawRate > 0f) ? "turn_l" : "turn_r");
				StartBlend(r, text);
				r.Phase += Math.Abs(WkMath.Wrap(r.Yaw - yaw)) / Math.Max(0.1f, d.TurnClipYaw);
				anim.Clips[text].SamplePhase(r.Phase, parts, r.Tmp);
			}
			else
			{
				StartBlend(r, "idle");
				r.IdleT += dt;
				WkClip wkClip = anim.Clips["idle"];
				float num7 = Math.Max(0.05f, wkClip.Length(anim.Fps));
				wkClip.SamplePhase(r.IdleT / num7, parts, r.Tmp);
			}
		}
		else
		{
			Death(r, anim, parts);
		}
		if (r.BlendT < r.BlendLen)
		{
			r.BlendT += dt;
			WkMath.Blend(r.Snap, 0, r.Tmp, 0, Math.Min(1f, r.BlendT / r.BlendLen), parts, r.Pose);
		}
		else
		{
			Array.Copy(r.Tmp, r.Pose, r.Pose.Length);
		}
		if (d.Ground & flag)
		{
			float num8 = Ground(pos + a.f * d.ProbeFront, pos.z);
			float num9 = Ground(pos - a.f * d.ProbeFront, pos.z);
			float num10 = Ground(pos - a.s * d.ProbeSide, pos.z);
			float num11 = Ground(pos + a.s * d.ProbeSide, pos.z);
			float num12 = WkMath.Clamp((float)Math.Atan2(num8 - num9, 2f * d.ProbeFront), 0f - d.TiltMax, d.TiltMax);
			float num13 = WkMath.Clamp((float)Math.Atan2(num11 - num10, 2f * d.ProbeSide), 0f - d.TiltMax, d.TiltMax) * 0.5f;
			float num14 = Math.Min(1f, dt * 6f);
			r.Pitch += (num12 - r.Pitch) * num14;
			r.Roll += (num13 - r.Roll) * num14;
		}
		Mat3 rootM = WkMath.Mul(a, WkMath.Mul(WkMath.Axis(WkMath.X, r.Pitch), WkMath.Axis(WkMath.Y, 0f - r.Roll)));
		GaitRoot(r, dt, flag, ref rootM, ref pos);
		HoverRoot(r, dt, flag, ref rootM, ref pos);
		MatrixFrame matrixFrame = (r.RootFrame = WkMath.MF(rootM, pos));
		r.HasFrame = true;
		if (d.Aim & flag)
		{
			Aim(r, rootM, dt);
		}
		float num15 = (hasCam ? cam.Distance(pos) : 0f);
		bool flag2 = true;
		if (_hierarchy & hasCam)
		{
			if (num15 > _lodCull)
			{
				flag2 = r.Skip++ % 30 == 0;
			}
			else if (num15 > _lodMid)
			{
				flag2 = r.Skip++ % 4 == 0;
			}
			else if (num15 > _lodNear)
			{
				flag2 = r.Skip++ % 2 == 0;
			}
		}
		if ((object)r.Root != null)
		{
			MatrixFrame frame = ((r.D.Size != 1f) ? GaitScaled(matrixFrame, r.D.Size) : matrixFrame);
			r.Root.SetFrame(ref frame);
			if (flag2 || !_hierarchy)
			{
				ApplyPose(r, frame);
			}
		}
		RiderTick(r, matrixFrame, dt);
		HoverTick(r, matrixFrame, dt);
		if (r.State == St.Dead && d.WreckSeconds > 0f && r.StateT > d.WreckSeconds)
		{
			HideRig(r);
			r.State = St.Gone;
		}
	}

	private float Ground(Vec3 p, float fallback)
	{
		try
		{
			float groundHeightAtPosition = Mission.Scene.GetGroundHeightAtPosition(p + new Vec3(0f, 0f, 1.5f));
			if (Math.Abs(groundHeightAtPosition - fallback) < 3f)
			{
				return groundHeightAtPosition;
			}
		}
		catch (Exception)
		{
		}
		return fallback;
	}

	private void Aim(Rig r, Mat3 rootM, float dt)
	{
		WalkerDef d = r.D;
		float num = 0f;
		float num2 = 0f;
		if (!HoverAim(r, rootM, dt))
		{
			Agent riderAgent = r.Mount.RiderAgent;
			if (riderAgent != null && riderAgent.IsActive())
			{
				Vec3 v = AimLook(r, riderAgent, rootM);
				Vec3 vec = new Vec3(Vec3.DotProduct(v, rootM.s), Vec3.DotProduct(v, rootM.f), Vec3.DotProduct(v, rootM.u));
				num = WkMath.Clamp((float)Math.Atan2(0f - vec.x, vec.y), 0f - d.AimYawMax, d.AimYawMax);
				num2 = WkMath.Clamp((float)Math.Asin(WkMath.Clamp(vec.z, -1f, 1f)), 0f - d.AimPitchDown, d.AimPitchUp);
			}
			float num3 = Math.Min(1f, dt * d.AimRate);
			r.AimYaw += (num - r.AimYaw) * num3;
			r.AimPitch += (num2 - r.AimPitch) * num3;
		}
	}

	private MatrixFrame PartFrame(Rig r, int p)
	{
		float[] pose = r.Pose;
		int num = p * 7;
		MatrixFrame f = WkMath.MF(WkMath.QM(pose[num], pose[num + 1], pose[num + 2], pose[num + 3]), new Vec3(pose[num + 4], pose[num + 5], pose[num + 6]));
		WkAnim anim = r.D.Anim;
		int[] array = anim.Group("aim_yaw");
		int[] array2 = anim.Group("aim_pitch");
		bool flag = Array.IndexOf(array, p) >= 0;
		bool flag2 = Array.IndexOf(array2, p) >= 0;
		float num2 = r.AimYaw + ((r.D.OffsetAll || Array.IndexOf(r.D.OffsetParts, p) >= 0) ? anim.V("aim_yaw_offset", 0f) : 0f);
		if ((flag | flag2) && (Math.Abs(num2) > 0.0001f || Math.Abs(r.AimPitch) > 0.0001f))
		{
			if (flag2 && array2.Length != 0)
			{
				int num3 = array2[0] * 7;
				f = WkMath.RotAbout(pivot: new Vec3(pose[num3 + 4], pose[num3 + 5], pose[num3 + 6]), f: f, r: WkMath.Axis(WkMath.X, r.AimPitch));
			}
			if (array.Length != 0)
			{
				int num4 = array[0] * 7;
				f = WkMath.RotAbout(pivot: new Vec3(pose[num4 + 4], pose[num4 + 5], pose[num4 + 6]), f: f, r: WkMath.Axis(WkMath.Z, num2));
			}
		}
		f = HoverPart(r, p, f, pose);
		f = GaitPart(r, p, f, pose);
		if (r.State == St.Dead && !anim.Clips.ContainsKey("death"))
		{
			f = Collapse(r, p, f);
		}
		return f;
	}

	private MatrixFrame Collapse(Rig r, int p, MatrixFrame f)
	{
		WalkerDef d = r.D;
		float num = Math.Min(1f, r.StateT / d.DeathTime);
		float num2 = num * num * (3f - 2f * num);
		int num3 = -1;
		float num4 = 0f;
		foreach (KeyValuePair<string, int[]> chain in d.Anim.Chains)
		{
			if (chain.Value.Length != 0 && Array.IndexOf(chain.Value, p) >= 0)
			{
				num3 = chain.Value[0];
				break;
			}
		}
		if (num3 >= 0)
		{
			int num5 = num3 * 7;
			Vec3 pivot = new Vec3(r.Snap[num5 + 4], r.Snap[num5 + 5], r.Snap[num5 + 6]);
			num4 = ((pivot.x >= 0f) ? 1f : (-1f));
			f = WkMath.RotAbout(f, WkMath.Axis(WkMath.Y, num4 * d.DeathSplay * num2), pivot);
			f = WkMath.RotAbout(f, WkMath.Axis(WkMath.X, -0.5f * d.DeathSplay * num2), pivot);
		}
		Mat3 r2 = WkMath.Mul(WkMath.Axis(WkMath.X, (0f - d.DeathPitch) * num2), WkMath.Axis(WkMath.Y, d.DeathRoll * num2));
		f = WkMath.RotAbout(f, r2, new Vec3(0f, 0f, 0f, -1f));
		f.origin.z -= d.DeathDrop * num2;
		return f;
	}

	private void Death(Rig r, WkAnim an, int n)
	{
		if (an.Clips.TryGetValue("death", out var value))
		{
			float num = Math.Max(0.05f, value.Length(an.Fps));
			value.SamplePhase(Math.Min(1f, r.StateT / num), n, r.Tmp);
		}
		else
		{
			Array.Copy(r.Snap, r.Tmp, r.Tmp.Length);
		}
		r.BlendT = r.BlendLen;
	}

	private void ApplyPose(Rig r, MatrixFrame root)
	{
		for (int i = 0; i < r.P.Length; i++)
		{
			MatrixFrame frame = PartFrame(r, i);
			if (r.D.GunDraw)
			{
				frame = GunDrawShift(r, i, frame);
			}
			if (!_hierarchy)
			{
				frame = WkMath.Compose(root, frame);
			}
			r.P[i].SetFrame(ref frame);
		}
		if (r.D.GunDraw)
		{
			GunDrawCheck(r);
		}
	}

	internal static bool TryMuzzle(Agent mount, out Vec3 pos, out Vec3 nose)
	{
		pos = Vec3.Zero;
		nose = Vec3.Zero;
		WalkerRigBehavior current = _current;
		if (current == null || current._f.Off || mount == null || !current._byMount.TryGetValue(mount, out var value) || value.State != St.Alive || !value.HasFrame)
		{
			return false;
		}
		WkAnim anim = value.D.Anim;
		if (!anim.Points.ContainsKey("muzzle") || !anim.PointPart.TryGetValue("muzzle", out var value2))
		{
			return false;
		}
		Vec3 vec = anim.Points["muzzle"];
		pos = WkMath.ToWorld(local: ((!value.D.BoltsFollow && !value.D.TwinCentre) ? ((value2 < 0) ? vec : WkMath.ToWorld(current.PartFrame(value, value2), vec)) : current.BoltBase(value, value2, vec)) * value.D.Size, f: value.RootFrame);
		nose = value.RootFrame.rotation.f;
		return true;
	}

	private void HideRig(Rig r)
	{
		HoverRelease(r);
		try
		{
			if (r.P != null)
			{
				for (int i = 0; i < r.P.Length; i++)
				{
					if ((object)r.P[i] != null)
					{
						r.P[i].SetVisibilityExcludeParents(visible: false);
					}
				}
			}
		}
		catch (Exception)
		{
		}
		ReleaseRider(r);
	}

	private void RestoreAll()
	{
		GaitRestore();
		for (int i = 0; i < _rigs.Count; i++)
		{
			Rig rig = _rigs[i];
			HideRig(rig);
			if (rig.MountHidden && rig.Mount.IsActive())
			{
				WkRefl.SetVisible(rig.Mount, v: true);
			}
			if (!rig.SpeedCapped)
			{
				continue;
			}
			try
			{
				if (rig.Mount.IsActive())
				{
					rig.Mount.SetMaximumSpeedLimit(-1f, isMultiplier: false);
				}
			}
			catch (Exception)
			{
			}
		}
	}

	private void Fail(string where, Exception e)
	{
		try
		{
			RestoreAll();
		}
		catch (Exception)
		{
		}
		_f.Fail("WalkerRig." + where, e);
		_f.Log("walker rig off for this session: every hidden mount and rider shown again (horse-clip walkers)");
	}

	private void Summary(string when)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		for (int i = 0; i < _rigs.Count; i++)
		{
			if (_rigs[i].State == St.Alive)
			{
				num++;
			}
			else if (_rigs[i].State == St.Dead)
			{
				num2++;
			}
			if (_rigs[i].Copy != null)
			{
				num3++;
			}
		}
		_f.Log("walker rig summary " + when + ": walkers drawn " + _sBuilt + " (alive " + num + ", wrecks " + num2 + "), riders on seat now " + num3 + " (copies made " + _sCopies + ", failed " + _sCopyFail + ", pelvis calibrations " + _sCal + "), riders killed/removed " + _sRiderKilled + ", riders who left a living walker " + _sDismounted + ", walker deaths " + _sDeaths);
	}

	protected override void OnEndMission()
	{
		try
		{
			Summary("end");
			RestoreAll();
		}
		catch (Exception)
		{
		}
		if (_current == this)
		{
			_current = null;
		}
	}

	public override void OnRemoveBehavior()
	{
		base.OnRemoveBehavior();
		if (_current == this)
		{
			_current = null;
		}
	}
}
