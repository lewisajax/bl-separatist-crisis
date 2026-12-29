using System.Collections.Generic;
using TaleWorlds.Library;

namespace SWTC.Sound;

internal sealed class WalkerDef
{
	public float Size = 1f;

	public int[] Feet = new int[0];

	public float[][] Land = new float[0][];

	public float[][] Lift = new float[0][];

	public float StepDip;

	public float StepNod;

	public float BodySway;

	public float CabinLag;

	public float Accel;

	public float StartSpeed = 0.8f;

	public float StepShake;

	public float ShakeRange = 30f;

	public int StepSound = -1;

	public int LiftSound = -1;

	public int FallSound = -1;

	public float CamBack;

	public float CamUp;

	public float CamBaseHeight = 4.15f;

	public float Health;

	public float ArmSmall = 1f;

	public float ArmHeavy = 1f;

	public float ArmRocket = 1f;

	public string[] HeavyIds = new string[0];

	public string[] RocketIds = new string[0];

	public bool Armour;

	public bool CrewProtect;

	public bool CorpseHide;

	public bool KeepHidden;

	public bool Gait;

	public int CabinPivot = -1;

	public int[] Cabin = new int[0];

	public bool AimTarget;

	public bool HoldCap;

	public float AimSettle = 0.14f;

	public float AimWaitMax = 1.5f;

	public bool OffsetAll = true;

	public int[] OffsetParts = new int[0];

	public int CabinPart = -1;

	public int GunPart = -1;

	public bool GunDraw;

	public Vec3 GunDrawOffset = Vec3.Zero;

	public int[] GunDrawParts = new int[0];

	public bool BoltsFollow;

	public bool TwinCentre;

	public bool EngOn;

	public bool EngLoaded;

	public string[] EngNames = new string[0];

	public int[] EngIds = new int[0];

	public float[] EngSpeeds = new float[0];

	public float EngHyst = 0.4f;

	public float EngMinBand = 0.75f;

	public float EngOverlap = 0.15f;

	public float EngHeight = 1f;

	public float EngMinDist;

	public float EngMaxDist;

	public float EngCull = 150f;

	public float EngRiderless = 8f;

	public string EngPitchParam = "";

	public string EngVolParam = "";

	public float EngPitchMin = 0.9f;

	public float EngPitchMax = 1.1f;

	public float EngVolIdle = 0.7f;

	public float EngVolFull = 1f;

	public float EngParamFull = 7.5f;

	public int StartId = -1;

	public int StopId = -1;

	public int TurretId = -1;

	public string StartName = "-";

	public string StopName = "-";

	public string TurretName = "-";

	public float StartStopDist = 60f;

	public float TurretMinRate = 0.26f;

	public float TurretDist = 35f;

	public bool StopOnDeath;

	public bool Hover;

	public bool Turret360 = true;

	public bool Crew2a;

	public bool Gunner;

	public bool AutoTurret;

	public bool SideFire;

	public bool Standoff;

	public bool StandPlayerSide = true;

	public float HoverH = 0.6f;

	public float BobAmp = 0.04f;

	public float BobPeriod = 2.6f;

	public float BankK = 0.04f;

	public float BankMax = 0.12f;

	public float PitchK = 0.015f;

	public float PitchMax = 0.05f;

	public float TurretRate = 1.05f;

	public float GunUp = 0.436f;

	public float GunDown = 0.175f;

	public float GunRate = 0.7f;

	public int[] Side = new int[0];

	public float SideArc = 0.262f;

	public float SideUp = 0.175f;

	public float SideDown = 0.175f;

	public float SideRate = 1.05f;

	public string GunnerAction = "act_sw_atrt_gun_ready_continue";

	public string GunnerPoint = "hatch";

	public Vec3 GunnerOffset = Vec3.Zero;

	public float GunnerPelvisZ = 1.57f;

	public float StandMin = 40f;

	public float StandMax = 90f;

	public float StandBack = 60f;

	public float StandThink = 1f;

	public float StandStep = 25f;

	public string Id;

	public WkAnim Anim;

	public string Prefix;

	public readonly List<string> Items = new List<string>();

	public readonly List<string> Monsters = new List<string>();

	public bool Rider = true;

	public bool Aim = true;

	public bool Ground = true;

	public bool HideMount = true;

	public bool HideRider;

	public bool CopyWeapons;

	public string RiderAction = "act_sw_atrt_gun_ready_continue";

	public float RiderPelvisZ = 1.57f;

	public Vec3 SeatOffset = Vec3.Zero;

	public float TurnRate = 2.2f;

	public float MinMove = 0.15f;

	public float TurnClipYaw = 0.9f;

	public float TurnStartRate = 0.35f;

	public float Blend = 0.25f;

	public float AimYawMax = 0.6f;

	public float AimPitchUp = 0.35f;

	public float AimPitchDown = 0.45f;

	public float AimRate = 3f;

	public float TiltMax = 0.3f;

	public float ProbeFront = 1f;

	public float ProbeSide = 0.6f;

	public float MaxSpeed;

	public float DeathTime = 1.2f;

	public float DeathDrop = 0.9f;

	public float DeathPitch = 0.35f;

	public float DeathRoll = 0.25f;

	public float DeathSplay = 0.6f;

	public float WreckSeconds;

	public int Parts => Anim.Parts.Length;
}
