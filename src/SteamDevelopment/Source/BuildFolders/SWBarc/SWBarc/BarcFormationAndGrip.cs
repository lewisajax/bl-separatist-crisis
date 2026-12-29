using System;
using System.Collections.Generic;
using System.IO;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SWBarc;

public class BarcFormationAndGrip : MissionBehavior
{
	private sealed class GripState
	{
		public Agent Mount;

		public bool HasGrip;

		public bool Applied;

		public MatrixFrame Grip;

		public float NeutralTime;

		public float DiagnosticTime;
	}

	private sealed class SpacingState
	{
		public ArrangementOrder.ArrangementOrderEnum Order;

		public int Target;

		public bool Initialized;

		public bool Refused;
	}

	private readonly Dictionary<Agent, GripState> grips = new Dictionary<Agent, GripState>();

	private readonly Dictionary<Formation, SpacingState> formations = new Dictionary<Formation, SpacingState>();

	private readonly List<Agent> stale = new List<Agent>();

	private readonly HashSet<Agent> seen = new HashSet<Agent>();

	private readonly HashSet<Formation> barcFormations = new HashSet<Formation>();

	private bool loaded;

	private bool spacingEnabled = true;

	private bool gripEnabled = true;

	private bool sharedValid;

	private MatrixFrame sharedGrip;

	private float sharedScale;

	private float timer;

	private int applied;

	private int refused;

	private int samples;

	private int spaced;

	private int errors;

	private int logs;

	private int gripChecks;

	private readonly Dictionary<int, string> actionNames = new Dictionary<int, string>();

	public override MissionBehaviorType BehaviorType => MissionBehaviorType.Other;

	private static string ModuleRoot => System.IO.Path.GetFullPath(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(typeof(Entry).Assembly.Location), "..", ".."));

	private void Load()
	{
		loaded = true;
		try
		{
			string path = System.IO.Path.Combine(ModuleRoot, "ModuleData", "swsc_barc_followup.txt");
			if (!File.Exists(path))
			{
				return;
			}
			string[] array = File.ReadAllLines(path);
			foreach (string text in array)
			{
				if (text.Trim() == "spacing=0")
				{
					spacingEnabled = false;
				}
				if (text.Trim() == "grip=0")
				{
					gripEnabled = false;
				}
			}
		}
		catch (Exception ex)
		{
			Log("config: " + ex.Message);
		}
	}

	private void Log(string line)
	{
		if (logs++ >= 28)
		{
			return;
		}
		try
		{
			File.AppendAllText(System.IO.Path.Combine(ModuleRoot, "barc_spacing_grip.log"), DateTime.Now.ToString("HH:mm:ss") + " " + line + Environment.NewLine);
		}
		catch
		{
		}
	}

	private static bool IsBike(Agent a)
	{
		if (a != null && a.IsActive() && a.IsMount && a.Monster != null)
		{
			return a.Monster.StringId == "swsc_barc_speeder_monster";
		}
		return false;
	}

	private static bool IsBarcRider(Agent a)
	{
		if (a != null && a.IsHuman && a.IsActive())
		{
			return IsBike(a.MountAgent);
		}
		return false;
	}

	private static bool HasBarcPistol(Agent a)
	{
		EquipmentIndex primaryWieldedItemIndex = a.GetPrimaryWieldedItemIndex();
		if (primaryWieldedItemIndex == EquipmentIndex.None)
		{
			return false;
		}
		MissionWeapon missionWeapon = a.Equipment[primaryWieldedItemIndex];
		if (!missionWeapon.IsEmpty && missionWeapon.Item != null)
		{
			return missionWeapon.Item.StringId == "swsc_barc_dl18_pistol";
		}
		return false;
	}

	private static bool Contains(string s, string token)
	{
		if (s != null)
		{
			return s.IndexOf(token, StringComparison.Ordinal) >= 0;
		}
		return false;
	}

	private string ActionName(ActionIndexCache action)
	{
		if (action.Index <= 0)
		{
			return "";
		}
		if (!actionNames.TryGetValue(action.Index, out var value))
		{
			value = action.GetName() ?? "";
			actionNames[action.Index] = value;
		}
		return value;
	}

	private static bool IsCarry(string s)
	{
		if (!Contains(s, "barc_rider_carry") && !Contains(s, "camel_rider_stand_crossbow"))
		{
			return Contains(s, "camel_rider_idle_crossbow");
		}
		return true;
	}

	private static bool IsCombat(string s)
	{
		if (!Contains(s, "barc_rider_aim") && !Contains(s, "barc_rider_ready") && !Contains(s, "barc_rider_release") && !Contains(s, "barc_rider_reload"))
		{
			return Contains(s, "barc_rider_lower");
		}
		return true;
	}

	private static bool Forward(Agent rider, Agent bike)
	{
		Vec3 lookDirection = rider.LookDirection;
		Vec3 f = bike.Frame.rotation.f;
		float num = (float)Math.Sqrt((lookDirection.x * lookDirection.x + lookDirection.y * lookDirection.y) * (f.x * f.x + f.y * f.y));
		if (num > 0.0001f)
		{
			return (lookDirection.x * f.x + lookDirection.y * f.y) / num > 0.97f;
		}
		return false;
	}

	private static bool Valid(MatrixFrame f)
	{
		if (!float.IsNaN(f.origin.x) && !float.IsNaN(f.origin.y) && !float.IsNaN(f.origin.z))
		{
			return f.origin.LengthSquared < 9f;
		}
		return false;
	}

	private static MatrixFrame SeatFrame(Agent bike)
	{
		return bike.AgentVisuals.GetGlobalFrame().TransformToParent(bike.GetBoneEntitialFrame(bike.Monster.RiderSitBoneIndex, useBoneMapping: true));
	}

	private static MatrixFrame HandFrame(Agent rider)
	{
		MatrixFrame globalFrame = rider.AgentVisuals.GetGlobalFrame();
		Skeleton skeleton = rider.AgentVisuals.GetSkeleton();
		return globalFrame.TransformToParent(skeleton.GetBoneEntitialFrameWithIndex(rider.Monster.OffHandBoneIndex));
	}

	private static void ClearGrip(Agent a, GripState st)
	{
		if (st.Applied && a != null && a.IsActive())
		{
			a.ClearHandInverseKinematics();
		}
		st.Applied = false;
	}

	private void Grip(Agent a, float dt)
	{
		Agent mountAgent = a.MountAgent;
		if (!grips.TryGetValue(a, out var value))
		{
			value = new GripState();
			value.Mount = mountAgent;
			grips.Add(a, value);
		}
		if (value.Mount != mountAgent)
		{
			ClearGrip(a, value);
			value = new GripState();
			value.Mount = mountAgent;
			grips[a] = value;
		}
		if ((!a.WieldedWeapon.IsEmpty && !HasBarcPistol(a)) || a.AgentVisuals == null || mountAgent.AgentVisuals == null || a.Monster == null || a.Monster.OffHandBoneIndex < 0 || mountAgent.Monster.RiderSitBoneIndex < 0)
		{
			ClearGrip(a, value);
			value.NeutralTime = 0f;
			return;
		}
		Agent.ActionCodeType currentActionType = a.GetCurrentActionType(0);
		Agent.ActionCodeType currentActionType2 = a.GetCurrentActionType(1);
		if (currentActionType == Agent.ActionCodeType.Mount || currentActionType == Agent.ActionCodeType.Dismount || currentActionType2 == Agent.ActionCodeType.Mount || currentActionType2 == Agent.ActionCodeType.Dismount)
		{
			ClearGrip(a, value);
			value.NeutralTime = 0f;
			return;
		}
		string s = ActionName(a.GetCurrentAction(0));
		string text = ActionName(a.GetCurrentAction(1));
		bool flag = currentActionType == Agent.ActionCodeType.ReadyRanged || currentActionType == Agent.ActionCodeType.ReleaseRanged || currentActionType == Agent.ActionCodeType.Reload || currentActionType2 == Agent.ActionCodeType.ReadyRanged || currentActionType2 == Agent.ActionCodeType.ReleaseRanged || currentActionType2 == Agent.ActionCodeType.Reload || IsCombat(s) || IsCombat(text);
		var bike = mountAgent.AgentVisuals.GetGlobalFrame();
        var left = HandFrame(a);
        var gripPoint = new Vec3(-0.275f,0.615f,2.085f);
        left.origin = bike.TransformToParent(in gripPoint);
        MatrixFrame right = MatrixFrame.Zero;
        if (!flag && a.Monster.MainHandBoneIndex >= 0 && a.WieldedOffhandWeapon.IsEmpty)
        {
            var wrist = a.AgentVisuals.GetSkeleton().GetBoneEntitialFrameWithIndex(a.Monster.MainHandBoneIndex);
            right = a.AgentVisuals.GetGlobalFrame().TransformToParent(in wrist);
            gripPoint.x = -gripPoint.x;
            right.origin = bike.TransformToParent(in gripPoint);
        }
        if (a.SetHandInverseKinematicsFrame(in left,in right)) {
            if (!value.HasGrip) { value.HasGrip=true; samples++; }
            value.Applied=true; applied++;
        } else {
            refused++; ClearGrip(a,value);
        }
    }

    private void Space(Formation f)
	{
		if (f == null || f.CountOfUnits < 2)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (Agent unitsWithoutDetachedOne in f.GetUnitsWithoutDetachedOnes())
		{
			if (unitsWithoutDetachedOne != null && unitsWithoutDetachedOne.IsActive())
			{
				num++;
				if (IsBarcRider(unitsWithoutDetachedOne))
				{
					num2++;
				}
			}
		}
		if (num < 2 || num2 != num)
		{
			return;
		}
		ArrangementOrder.ArrangementOrderEnum orderEnum = f.ArrangementOrder.OrderEnum;
		int unitSpacingOf = ArrangementOrder.GetUnitSpacingOf(orderEnum);
		int num3 = BarcMath.TargetSpacing(unitSpacingOf, f.UnitDiameter);
		if (f.UnitSpacing >= num3)
		{
			return;
		}
		if (!formations.TryGetValue(f, out var value))
		{
			value = new SpacingState();
			formations.Add(f, value);
		}
		bool flag = !value.Initialized || value.Order != orderEnum || value.Target != num3;
		if (!flag && value.Refused)
		{
			return;
		}
		float width = f.Width;
		float num4 = Math.Max(0f, f.UnitDiameter);
		int num5 = Math.Max(1, Math.Min(num, (int)Math.Round((width - num4) / Math.Max(0.1f, num4 + f.Interval)) + 1));
		int unitSpacing = f.UnitSpacing;
		f.SetPositioning(null, null, num3);
		if (flag && num5 > 1 && (orderEnum == ArrangementOrder.ArrangementOrderEnum.Line || orderEnum == ArrangementOrder.ArrangementOrderEnum.Loose || orderEnum == ArrangementOrder.ArrangementOrderEnum.Scatter))
		{
			float num6 = num4 + (float)(num5 - 1) * (num4 + f.Interval);
			if (f.MaximumWidth > 0.1f)
			{
				num6 = Math.Min(f.MaximumWidth, num6);
			}
			if (num6 > f.Width + 0.05f)
			{
				f.SetFormOrder(FormOrder.FormOrderCustom(num6));
			}
		}
		value.Initialized = true;
		value.Order = orderEnum;
		value.Target = num3;
		value.Refused = f.UnitSpacing < num3;
		spaced++;
		if (flag)
		{
			Log("BARC-only formation units=" + num + " spacing " + unitSpacing + " -> " + f.UnitSpacing + " target=" + num3 + " interval=" + f.Interval + " distance=" + f.Distance);
		}
	}

	public override void OnMissionTick(float dt)
	{
		if (!loaded)
		{
			Load();
		}
		if (dt <= 0f || Mission == null || (!spacingEnabled && !gripEnabled))
		{
			return;
		}
		timer += dt;
		bool flag = spacingEnabled && timer >= 0.35f;
		if (flag)
		{
			timer = 0f;
			barcFormations.Clear();
		}
		seen.Clear();
		try
		{
			foreach (Agent agent in Mission.Agents)
			{
				if (!IsBarcRider(agent))
				{
					continue;
				}
				if (flag && agent.Formation != null)
				{
					barcFormations.Add(agent.Formation);
				}
				if (!gripEnabled)
				{
					continue;
				}
				seen.Add(agent);
				try
				{
					Grip(agent, dt);
				}
				catch (Exception ex)
				{
					if (++errors <= 3)
					{
						Log("grip error: " + ex.Message);
					}
					if (grips.TryGetValue(agent, out var value))
					{
						try
						{
							ClearGrip(agent, value);
						}
						catch
						{
						}
					}
				}
			}
			if (flag)
			{
				foreach (Formation barcFormation in barcFormations)
				{
					try
					{
						Space(barcFormation);
					}
					catch (Exception ex2)
					{
						if (++errors <= 3)
						{
							Log("spacing error: " + ex2.Message);
						}
					}
				}
			}
			stale.Clear();
			foreach (KeyValuePair<Agent, GripState> grip in grips)
			{
				if (!seen.Contains(grip.Key))
				{
					ClearGrip(grip.Key, grip.Value);
					stale.Add(grip.Key);
				}
			}
			foreach (Agent item in stale)
			{
				grips.Remove(item);
			}
		}
		catch (Exception ex3)
		{
			if (++errors <= 3)
			{
				Log("tick error: " + ex3.Message);
			}
		}
	}

	private void Cleanup()
	{
		foreach (KeyValuePair<Agent, GripState> grip in grips)
		{
			try
			{
				ClearGrip(grip.Key, grip.Value);
			}
			catch
			{
			}
		}
		grips.Clear();
		formations.Clear();
		Log("summary spacing applies=" + spaced + " grip samples=" + samples + " IK accepted frames=" + applied + " refused frames=" + refused + " errors=" + errors);
	}

	protected override void OnEndMission()
	{
		Cleanup();
		base.OnEndMission();
	}

	public override void OnRemoveBehavior()
	{
		Cleanup();
		base.OnRemoveBehavior();
	}
}
